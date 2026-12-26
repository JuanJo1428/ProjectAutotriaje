using System.Xml.Linq;

namespace Ghips.Autotriaje.Architecture.Tests;

/// <summary>
/// Protege la dirección de las dependencias: Api -> Infrastructure -> Application -> Domain.
/// Si una falla, el arreglo es mover el código de capa, no cambiar la prueba.
/// </summary>
public sealed class CapasTests
{
    private const string Prefijo = "Ghips.Autotriaje.";

    [Theory]
    [InlineData("Domain", "")]
    [InlineData("Application", "Domain")]
    [InlineData("Infrastructure", "Application")]
    [InlineData("Api", "Infrastructure")]
    public void CadaCapa_SoloReferenciaALaSiguiente(string capa, string esperada)
    {
        var referencias = Referencias(capa, "ProjectReference")
            .Select(r => Path.GetFileNameWithoutExtension(r.Replace('\\', '/')).Replace(Prefijo, ""));

        Assert.Equal(esperada, string.Join(",", referencias));
    }

    [Theory]
    [InlineData("Domain")]
    [InlineData("Application")]
    public void ReglasDeNegocio_NoDependenDeTecnologia(string capa)
    {
        Assert.Empty(Referencias(capa, "PackageReference"));
        Assert.Empty(Referencias(capa, "FrameworkReference"));
    }

    private static string[] Referencias(string capa, string tipo)
    {
        var proyecto = Path.Combine(RaizBackend(), "src", Prefijo + capa, $"{Prefijo}{capa}.csproj");

        return [.. XDocument.Load(proyecto).Descendants(tipo).Select(r => (string)r.Attribute("Include")!)];
    }

    private static string RaizBackend()
    {
        var carpeta = new DirectoryInfo(AppContext.BaseDirectory);

        while (carpeta is not null && !File.Exists(Path.Combine(carpeta.FullName, "Ghips.Autotriaje.slnx")))
        {
            carpeta = carpeta.Parent;
        }

        return carpeta?.FullName ?? throw new InvalidOperationException("No se encontró la raíz del backend.");
    }
}
