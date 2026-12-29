using Microsoft.AspNetCore.Components.Authorization;
using MiSistema.Web.Components;
using MiSistema.Web.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// Sesión y autenticación de la aplicación
builder.Services.AddAuthorizationCore();
builder.Services.AddCascadingAuthenticationState();
builder.Services.AddScoped<SesionService>();
builder.Services.AddScoped<AuthenticationStateProvider>(sp => sp.GetRequiredService<SesionService>());

// Mensajes emergentes (guardado correcto, errores)
builder.Services.AddScoped<AvisoService>();

// Cliente HTTP hacia la API
builder.Services.AddHttpClient<ApiClient>(c =>
    c.BaseAddress = new Uri(builder.Configuration["ApiUrl"]!.TrimEnd('/') + "/"));

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

app.UseAntiforgery();

app.MapStaticAssets();

// AllowAnonymous: el servidor deja cargar la página y la sesión se revisa dentro de Blazor
// (AuthorizeRouteView). Los datos siguen protegidos por el JWT de la API.
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode()
    .AllowAnonymous();

app.Run();