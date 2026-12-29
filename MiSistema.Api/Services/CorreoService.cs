using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Options;
using MimeKit;
using MiSistema.Shared.Dtos;
using System.Net;
using System.Text;

namespace MiSistema.Api.Services;

// Se llena desde appsettings.json (sección "Correo"). La clave va en user-secrets o variables de entorno.
public class CorreoOpciones
{
    public string Servidor { get; set; } = "smtp.office365.com";
    public int Puerto { get; set; } = 587;
    public string Usuario { get; set; } = "";
    public string Clave { get; set; } = "";
    public string Remitente { get; set; } = "";
    public string NombreRemitente { get; set; } = "Vitracoat Colombia";
}

public class CorreoService
{
    private const int MaxDestinatarios = 10;
    private const int MaxSecciones = 30;
    private const int MaxFilas = 100;

    private readonly CorreoOpciones _o;
    private readonly ILogger<CorreoService> _log;

    public CorreoService(IOptions<CorreoOpciones> opciones, ILogger<CorreoService> log)
    {
        _o = opciones.Value;
        _log = log;
    }

    // Devuelve null si se envió bien, o el mensaje de error para mostrar al usuario
    public async Task<string?> EnviarAsync(EnviarCorreoDto dto, string enviadoPor, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(_o.Usuario) || string.IsNullOrWhiteSpace(_o.Clave))
            return "El envío de correo no está configurado en el servidor.";

        // ---- Validación ----
        var para = (dto.Destinatarios ?? new())
            .Select(d => d?.Trim() ?? "")
            .Where(d => d.Length > 0)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();

        if (para.Count == 0) return "Escriba al menos un correo destinatario.";
        if (para.Count > MaxDestinatarios) return $"Máximo {MaxDestinatarios} destinatarios por envío.";

        var direcciones = new List<MailboxAddress>();
        foreach (var d in para)
        {
            if (!MailboxAddress.TryParse(d, out var dir) || !d.Contains('@') || d.Length > 120)
                return $"El correo «{d}» no es válido.";
            direcciones.Add(dir);
        }

        if (dto.Secciones is null || dto.Secciones.Count == 0) return "No hay información para enviar.";
        if (dto.Secciones.Count > MaxSecciones || dto.Secciones.Any(s => (s.Filas?.Count ?? 0) > MaxFilas))
            return "La información a enviar es demasiado grande.";

        var asunto = Limpiar(dto.Asunto, 150);
        if (asunto.Length == 0) asunto = "Notificación Vitracoat";

        // ---- Mensaje ----
        var mensaje = new MimeMessage();
        mensaje.From.Add(new MailboxAddress(
            _o.NombreRemitente,
            string.IsNullOrWhiteSpace(_o.Remitente) ? _o.Usuario : _o.Remitente));
        foreach (var dir in direcciones) mensaje.To.Add(dir);
        mensaje.Subject = asunto;

        var cuerpo = new BodyBuilder
        {
            HtmlBody = ConstruirHtml(dto, enviadoPor),
            TextBody = ConstruirTexto(dto, enviadoPor)
        };
        mensaje.Body = cuerpo.ToMessageBody();

        // ---- Envío ----
        try
        {
            using var smtp = new SmtpClient();
            await smtp.ConnectAsync(_o.Servidor, _o.Puerto, SecureSocketOptions.StartTls, ct);
            await smtp.AuthenticateAsync(_o.Usuario, _o.Clave, ct);
            await smtp.SendAsync(mensaje, ct);
            await smtp.DisconnectAsync(true, ct);

            _log.LogInformation("Correo «{Asunto}» enviado por {Usuario} a {Para}", asunto, enviadoPor, string.Join(", ", para));
            return null;
        }
        catch (AuthenticationException ex)
        {
            _log.LogError(ex, "Error de autenticación al enviar correo");
            return "El servidor de correo rechazó el usuario o la clave configurados.";
        }
        catch (Exception ex)
        {
            _log.LogError(ex, "No se pudo enviar el correo");
            return "No se pudo enviar el correo. Intente de nuevo o avise al administrador.";
        }
    }

    // ---------- Contenido ----------
    private static string Limpiar(string? texto, int max)
    {
        var t = (texto ?? "").Replace("\r", " ").Replace("\n", " ").Trim();
        return t.Length > max ? t[..max] : t;
    }

    private static string Valor(string? v)
    {
        var t = (v ?? "").Trim();
        if (t.Length == 0) return "—";
        return t.Length > 1000 ? t[..1000] : t;
    }

    private static string ConstruirHtml(EnviarCorreoDto dto, string enviadoPor)
    {
        static string H(string? s) => WebUtility.HtmlEncode(s ?? "");

        var sb = new StringBuilder();
        sb.Append("<div style=\"font-family:Segoe UI,Arial,sans-serif;font-size:14px;color:#222;max-width:680px\">");
        sb.Append($"<h2 style=\"margin:0 0 4px;color:#e69500\">{H(Limpiar(dto.Titulo, 150))}</h2>");
        sb.Append($"<div style=\"color:#666;margin-bottom:16px\">Enviado por {H(enviadoPor)} · {DateTime.Now:dd/MM/yyyy HH:mm}</div>");

        var nota = (dto.Mensaje ?? "").Trim();
        if (nota.Length > 0)
        {
            if (nota.Length > 1000) nota = nota[..1000];
            sb.Append("<div style=\"background:#fff6e0;border-left:4px solid #e69500;padding:10px 12px;margin-bottom:16px;white-space:pre-wrap\">")
              .Append(H(nota)).Append("</div>");
        }

        foreach (var s in dto.Secciones)
        {
            sb.Append($"<h3 style=\"margin:18px 0 6px;font-size:15px;border-bottom:1px solid #ddd;padding-bottom:4px\">{H(Limpiar(s.Titulo, 100))}</h3>");
            sb.Append("<table style=\"border-collapse:collapse;width:100%\">");
            foreach (var f in s.Filas ?? new())
            {
                sb.Append("<tr>")
                  .Append($"<td style=\"padding:4px 8px 4px 0;color:#666;vertical-align:top;width:38%\">{H(Limpiar(f.Etiqueta, 100))}</td>")
                  .Append($"<td style=\"padding:4px 0;vertical-align:top;white-space:pre-wrap\">{H(Valor(f.Valor))}</td>")
                  .Append("</tr>");
            }
            sb.Append("</table>");
        }

        sb.Append("<p style=\"margin-top:24px;color:#999;font-size:12px\">Mensaje generado por el sistema de Vitracoat Colombia.</p>");
        sb.Append("</div>");
        return sb.ToString();
    }

    private static string ConstruirTexto(EnviarCorreoDto dto, string enviadoPor)
    {
        var sb = new StringBuilder();
        sb.AppendLine(Limpiar(dto.Titulo, 150));
        sb.AppendLine($"Enviado por {enviadoPor} · {DateTime.Now:dd/MM/yyyy HH:mm}");
        if (!string.IsNullOrWhiteSpace(dto.Mensaje)) sb.AppendLine().AppendLine(dto.Mensaje.Trim());
        foreach (var s in dto.Secciones)
        {
            sb.AppendLine().AppendLine(Limpiar(s.Titulo, 100)).AppendLine(new string('-', 30));
            foreach (var f in s.Filas ?? new())
                sb.AppendLine($"{Limpiar(f.Etiqueta, 100)}: {Valor(f.Valor)}");
        }
        return sb.ToString();
    }
}
