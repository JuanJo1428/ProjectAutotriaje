namespace Ghips.Autotriaje.BaseDatos.Tests.Soporte;

/// <summary>Base ya migrada y con catálogos ficticios, compartida por las pruebas de una clase.</summary>
public sealed class BaseConCatalogos : IAsyncLifetime
{
    public static readonly DateTime Fecha = new(2026, 12, 26, 10, 0, 0, DateTimeKind.Unspecified);

    private int _ultimoDocumento = 10_000_000;

    public BaseTemporal Bd { get; private set; } = null!;

    public async Task InitializeAsync()
    {
        Bd = await BaseTemporal.CrearAsync();

        var resultado = Bd.Migrar();
        if (!resultado.Successful)
        {
            throw resultado.Error;
        }

        await Bd.EjecutarArchivoAsync("CatalogosDePrueba.sql");
    }

    public async Task DisposeAsync() => await Bd.DisposeAsync();

    public string NuevoDocumento() => $"{Interlocked.Increment(ref _ultimoDocumento)}";

    public async Task<int> CrearPacienteAsync(string nombre = "ANA")
    {
        var resultado = await Bd.ProcedimientoAsync("usp_Paciente_Guardar", Paciente(NuevoDocumento(), nombre));
        return resultado[1][0].IdPaciente;
    }

    public async Task<int> CrearAtencionAsync(
        int edad = 30, bool maternidad = false, bool mental = false, bool oncologica = false,
        DateTime? llegada = null, string nombre = "ANA")
    {
        var idPaciente = await CrearPacienteAsync(nombre);
        var resultado = await Bd.ProcedimientoAsync(
            "usp_Atencion_Crear", Atencion(idPaciente, edad, maternidad, mental, oncologica, llegada));
        return resultado[1][0].IdAtencion;
    }

    public static object Paciente(string documento, string nombre = "ANA", string? segundoNombre = null) => new
    {
        IdTipoDocumento = 2,
        NroDocumento = documento,
        PrimerNombre = nombre,
        SegundoNombre = segundoNombre,
        PrimerApellido = "PEREZ",
        SegundoApellido = (string?)null,
        IdGenero = 1,
        FechaNacimiento = new DateTime(1990, 5, 20, 0, 0, 0, DateTimeKind.Unspecified),
        FechaUtc = Fecha,
    };

    public static object Atencion(
        int idPaciente, int edad = 30, bool maternidad = false, bool mental = false, bool oncologica = false,
        DateTime? llegada = null) => new
        {
            IdPaciente = idPaciente,
            FechaRegistro = llegada ?? Fecha,
            EdadPaciente = edad,
            CondicionMaternidad = maternidad,
            CondicionMental = mental,
            CondicionOncologica = oncologica,
        };
}
