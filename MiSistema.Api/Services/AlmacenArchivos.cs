using Amazon.Runtime;
using Amazon.S3;
using Amazon.S3.Model;

namespace MiSistema.Api.Services;

// Sección "Almacenamiento" de appsettings.json
public class AlmacenamientoOpciones
{
    public string Tipo { get; set; } = "Disco";          // "Disco" o "R2"
    public string Carpeta { get; set; } = "ArchivosPrivados"; // solo para Disco
    public string CuentaId { get; set; } = "";           // R2: Account ID de Cloudflare
    public string Bucket { get; set; } = "";             // R2
    public string AccessKey { get; set; } = "";          // R2 (va en user-secrets)
    public string SecretKey { get; set; } = "";          // R2 (va en user-secrets)
}

public interface IAlmacenArchivos
{
    Task GuardarAsync(string clave, byte[] contenido, string tipoContenido, CancellationToken ct);
    Task<byte[]?> LeerAsync(string clave, CancellationToken ct);
}

// Guarda los archivos en una carpeta del servidor (sirve para probar sin Cloudflare)
public class AlmacenDisco : IAlmacenArchivos
{
    private readonly string _raiz;

    public AlmacenDisco(AlmacenamientoOpciones opciones, IWebHostEnvironment entorno)
    {
        _raiz = Path.GetFullPath(Path.Combine(entorno.ContentRootPath, opciones.Carpeta));
    }

    private string Ruta(string clave)
    {
        var ruta = Path.GetFullPath(Path.Combine(_raiz, clave.Replace('/', Path.DirectorySeparatorChar)));
        if (!ruta.StartsWith(_raiz, StringComparison.Ordinal))
            throw new InvalidOperationException("Ruta de archivo no válida.");
        return ruta;
    }

    public async Task GuardarAsync(string clave, byte[] contenido, string tipoContenido, CancellationToken ct)
    {
        var ruta = Ruta(clave);
        Directory.CreateDirectory(Path.GetDirectoryName(ruta)!);
        await File.WriteAllBytesAsync(ruta, contenido, ct);
    }

    public async Task<byte[]?> LeerAsync(string clave, CancellationToken ct)
    {
        var ruta = Ruta(clave);
        return File.Exists(ruta) ? await File.ReadAllBytesAsync(ruta, ct) : null;
    }
}

// Guarda los archivos en Cloudflare R2 (compatible con S3), en un bucket privado
public class AlmacenR2 : IAlmacenArchivos
{
    private readonly AmazonS3Client _s3;
    private readonly string _bucket;

    public AlmacenR2(AlmacenamientoOpciones opciones)
    {
        _bucket = opciones.Bucket;

        var config = new AmazonS3Config
        {
            ServiceURL = $"https://{opciones.CuentaId}.r2.cloudflarestorage.com",
            ForcePathStyle = true,
            AuthenticationRegion = "auto",
            RequestChecksumCalculation = RequestChecksumCalculation.WHEN_REQUIRED,
            ResponseChecksumValidation = ResponseChecksumValidation.WHEN_REQUIRED
        };

        _s3 = new AmazonS3Client(new BasicAWSCredentials(opciones.AccessKey, opciones.SecretKey), config);
    }

    public async Task GuardarAsync(string clave, byte[] contenido, string tipoContenido, CancellationToken ct)
    {
        using var flujo = new MemoryStream(contenido);
        await _s3.PutObjectAsync(new PutObjectRequest
        {
            BucketName = _bucket,
            Key = clave,
            InputStream = flujo,
            ContentType = tipoContenido,
            DisablePayloadSigning = true
        }, ct);
    }

    public async Task<byte[]?> LeerAsync(string clave, CancellationToken ct)
    {
        try
        {
            using var respuesta = await _s3.GetObjectAsync(_bucket, clave, ct);
            using var memoria = new MemoryStream();
            await respuesta.ResponseStream.CopyToAsync(memoria, ct);
            return memoria.ToArray();
        }
        catch (AmazonS3Exception ex) when (ex.StatusCode == System.Net.HttpStatusCode.NotFound)
        {
            return null;
        }
    }
}
