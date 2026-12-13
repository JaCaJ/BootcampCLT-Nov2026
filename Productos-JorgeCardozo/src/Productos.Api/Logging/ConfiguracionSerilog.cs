using System.Reflection;
using Serilog;

namespace Productos.Api.Logging;

internal static class ConfiguracionSerilog
{
    private const string NombreAplicacion = "Productos.Api";
    private const string PlantillaConsola =
        "[{Timestamp:HH:mm:ss.fff} {Level:u3}] {SourceContext} {Message:lj} " +
        "(CorrelationId={CorrelationId}){NewLine}{Exception}";

    public static Serilog.ILogger CrearLoggerDeArranque() => new LoggerConfiguration()
        .Enrich.WithProperty("Application", NombreAplicacion)
        .WriteTo.Console()
        .CreateBootstrapLogger();

    public static void Configurar(
        LoggerConfiguration registro, IConfiguration configuracion, IHostEnvironment entorno)
    {
        var version = typeof(ConfiguracionSerilog).Assembly
            .GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion.Split('+')[0];

        registro
            .ReadFrom.Configuration(configuracion)
            .Enrich.FromLogContext()
            .Enrich.WithMachineName()
            .Enrich.WithThreadId()
            .Enrich.WithProcessId()
            .Enrich.WithProperty("Application", NombreAplicacion)
            .Enrich.WithProperty("Environment", entorno.EnvironmentName)
            .Enrich.WithProperty("Version", version ?? "unknown")
            .WriteTo.Async(destinos => destinos.Console(outputTemplate: PlantillaConsola));

        AgregarDesdeEntorno(registro, "PodName", "POD_NAME");
        AgregarDesdeEntorno(registro, "PodNamespace", "POD_NAMESPACE");
        AgregarDesdeEntorno(registro, "NodeName", "NODE_NAME");
        AgregarDesdeEntorno(registro, "PodIp", "POD_IP");

        var servidorSeq = configuracion["Seq:ServerUrl"];
        if (!string.IsNullOrWhiteSpace(servidorSeq))
        {
            var claveApi = configuracion["Seq:ApiKey"];
            registro.WriteTo.Seq(servidorSeq, apiKey: string.IsNullOrWhiteSpace(claveApi) ? null : claveApi);
        }
    }

    private static void AgregarDesdeEntorno(LoggerConfiguration registro, string propiedad, string variable)
    {
        var valor = Environment.GetEnvironmentVariable(variable);
        if (!string.IsNullOrWhiteSpace(valor))
            registro.Enrich.WithProperty(propiedad, valor);
    }
}
