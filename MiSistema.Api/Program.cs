using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using MiSistema.Api.Data;
using MiSistema.Api.Models;
using MiSistema.Api.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

// OpenAPI + botón "Authorize" para pegar el token en Swagger
builder.Services.AddOpenApi(opciones =>
{
    opciones.AddDocumentTransformer((documento, contexto, ct) =>
    {
        documento.Components ??= new OpenApiComponents();
        documento.Components.SecuritySchemes = new Dictionary<string, IOpenApiSecurityScheme>
        {
            ["Bearer"] = new OpenApiSecurityScheme
            {
                Type = SecuritySchemeType.Http,
                Scheme = "bearer",
                BearerFormat = "JWT"
            }
        };

        foreach (var ruta in documento.Paths.Values)
            foreach (var operacion in ruta.Operations?.Values ?? Enumerable.Empty<OpenApiOperation>())
            {
                operacion.Security ??= [];
                operacion.Security.Add(new OpenApiSecurityRequirement
                {
                    [new OpenApiSecuritySchemeReference("Bearer", documento)] = []
                });
            }

        return Task.CompletedTask;
    });
});

builder.Services.AddDbContext<ComercialContext>(o =>
    o.UseNpgsql(builder.Configuration.GetConnectionString("Default")));

// Servicios
builder.Services.AddScoped<IClienteService, ClienteService>();
builder.Services.AddScoped<IAsesorService, AsesorService>();
builder.Services.AddScoped<IColorService, ColorService>();
builder.Services.AddScoped<IPaisService, PaisService>();
builder.Services.AddScoped<IDepartamentoService, DepartamentoService>();
builder.Services.AddScoped<ICiudadService, CiudadService>();
builder.Services.AddScoped<IPedidoService, PedidoService>();
builder.Services.AddScoped<IMuestraService, MuestraService>();
builder.Services.AddScoped<IDesarrolloService, DesarrolloService>();
builder.Services.AddScoped<ICatalogoService, CatalogoService>();
builder.Services.AddScoped<PermisoService>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IUsuarioService, UsuarioService>();
builder.Services.AddSingleton<IPasswordHasher<Tblusuario>, PasswordHasher<Tblusuario>>();
builder.Services.AddScoped<AdministracionService>();

// Correo (notificaciones)
builder.Services.Configure<CorreoOpciones>(builder.Configuration.GetSection("Correo"));
builder.Services.AddScoped<CorreoService>();

// Almacenamiento de archivos (informes PDF): "Disco" o "R2" según appsettings
builder.Services.Configure<AlmacenamientoOpciones>(builder.Configuration.GetSection("Almacenamiento"));
builder.Services.AddSingleton<IAlmacenArchivos>(sp =>
{
    var o = sp.GetRequiredService<Microsoft.Extensions.Options.IOptions<AlmacenamientoOpciones>>().Value;
    return o.Tipo.Equals("R2", StringComparison.OrdinalIgnoreCase)
        ? new AlmacenR2(o)
        : new AlmacenDisco(o, sp.GetRequiredService<IWebHostEnvironment>());
});
builder.Services.AddScoped<AsesoriaTecnicaService>();
builder.Services.AddScoped<PqrsService>();
builder.Services.AddScoped<SeguimientoService>();

// Autenticación JWT
var jwt = builder.Configuration.GetSection("Jwt");
builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(o =>
    {
        o.MapInboundClaims = false; // usamos los nombres cortos: sub, name, role...
        o.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = jwt["Issuer"],
            ValidateAudience = true,
            ValidAudience = jwt["Audience"],
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt["Key"]!)),
            ValidateLifetime = true,
            ClockSkew = TimeSpan.FromMinutes(1),
            NameClaimType = "name",
            RoleClaimType = "role"
        };
    });
builder.Services.AddAuthorization();

var app = builder.Build();

// Solo en desarrollo: devuelve el mensaje real de la excepción para poder verlo en la pantalla
if (app.Environment.IsDevelopment())
{
    app.Use(async (contexto, siguiente) =>
    {
        try
        {
            await siguiente();
        }
        catch (Exception ex)
        {
            contexto.Response.StatusCode = StatusCodes.Status500InternalServerError;
            contexto.Response.ContentType = "application/json";
            await contexto.Response.WriteAsJsonAsync(new { error = ex.GetBaseException().Message });
        }
    });
}

// Crea el primer administrador si aún no hay usuarios
using (var scope = app.Services.CreateScope())
{
    await Semilla.EjecutarAsync(scope.ServiceProvider, app.Configuration);
}

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(o => o.SwaggerEndpoint("/openapi/v1.json", "MiSistema API v1"));
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

// Gerencia consulta pedidos, muestras y desarrollos sin modificarlos (debe ir después de la autenticación)
app.UseMiddleware<GerenciaSoloConsultaMiddleware>();

// Todo exige sesión, salvo lo marcado con [AllowAnonymous] (el login)
app.MapControllers().RequireAuthorization();

app.Run();