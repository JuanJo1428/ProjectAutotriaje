using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Ghips.Autotriaje.Domain.Acceso;
using Ghips.Autotriaje.Integracion.Tests.Soporte;

namespace Ghips.Autotriaje.Integracion.Tests;

public sealed class RegistroTests(ApiConBase api) : IClassFixture<ApiConBase>
{
    private const int Femenino = 1;
    private const int Masculino = 2;

    [Fact]
    public async Task RecorridoDelQuiosco_DeLaIdentificacionALaSalaDeEspera()
    {
        var quiosco = await api.ClienteAsync(Rol.Quiosco);
        var documento = api.NuevoDocumento();

        var consulta = await (await ConsultarAsync(quiosco, documento)).LeerAsync();
        Assert.Equal(JsonValueKind.Null, consulta.GetProperty("paciente").ValueKind);

        var guardado = await (await GuardarAsync(quiosco, documento, nombre: " ana ")).LeerAsync();
        var paciente = guardado.GetProperty("paciente");
        Assert.Equal("Creado", guardado.GetProperty("accion").GetString());
        Assert.Equal("ANA", paciente.GetProperty("primerNombre").GetString());
        Assert.Equal("1990-05-20", paciente.GetProperty("fechaNacimiento").GetString());
        Assert.True(guardado.GetProperty("preguntarMaternidad").GetBoolean());
        Assert.Equal(JsonValueKind.Null, guardado.GetProperty("atencionPendiente").ValueKind);

        var id = paciente.GetProperty("idPaciente").GetInt32();
        var llegada = await (await LlegarAsync(quiosco, id, maternidad: true)).LeerAsync();
        Assert.True(llegada.GetProperty("creada").GetBoolean());
        Assert.Equal("Maternidad", Assert.Single(llegada.GetProperty("motivosPriorizacion").EnumerateArray()).GetString());

        // Vuelve a empezar: no se registra dos veces y se le ofrece continuar.
        var idAtencion = llegada.GetProperty("idAtencion").GetInt32();
        var pendiente = (await (await GuardarAsync(quiosco, documento)).LeerAsync()).GetProperty("atencionPendiente");
        Assert.Equal(idAtencion, pendiente.GetProperty("idAtencion").GetInt32());
        Assert.False(pendiente.GetProperty("autotriajeTerminado").GetBoolean());

        var repetida = await (await LlegarAsync(quiosco, id)).LeerAsync();
        Assert.False(repetida.GetProperty("creada").GetBoolean());
        Assert.Equal(idAtencion, repetida.GetProperty("idAtencion").GetInt32());

        var personal = await api.ClienteAsync(Rol.Personal);
        var sala = await (await personal.GetAsync("/api/v1/sala-espera")).LeerAsync();
        Assert.Contains(sala.EnumerateArray(), p => p.GetProperty("nroDocumento").GetString() == documento);
    }

    [Theory]
    [InlineData(Masculino, "1990-05-20")]
    [InlineData(Femenino, "2017-01-01")]
    public async Task Maternidad_SeIgnoraCuandoNoAplica(int idGenero, string nacimiento)
    {
        var quiosco = await api.ClienteAsync(Rol.Quiosco);
        var guardado = await (await GuardarAsync(quiosco, api.NuevoDocumento(), idGenero: idGenero, nacimiento: nacimiento)).LeerAsync();
        Assert.False(guardado.GetProperty("preguntarMaternidad").GetBoolean());

        var llegada = await (await LlegarAsync(quiosco, guardado.GetProperty("paciente").GetProperty("idPaciente").GetInt32(), maternidad: true)).LeerAsync();

        Assert.False(llegada.GetProperty("priorizado").GetBoolean());
    }

    [Fact]
    public async Task Edad_SeCalculaConLaFechaDeColombia()
    {
        // En la API son las 8 p. m. del 26 de diciembre en Colombia, aunque en UTC ya sea 27: aún tiene 64.
        var quiosco = await api.ClienteAsync(Rol.Quiosco);
        var guardado = await (await GuardarAsync(quiosco, api.NuevoDocumento(), nacimiento: "1961-12-27")).LeerAsync();
        var id = guardado.GetProperty("paciente").GetProperty("idPaciente").GetInt32();

        await (await LlegarAsync(quiosco, id)).LeerAsync();

        var filas = await api.Bd.ConsultarAsync<string>(
            "SELECT CONCAT(EdadPaciente, ' ', CONVERT(VARCHAR(16), FechaRegistro, 120)) FROM dbo.RegistrosAtencion WHERE IdPaciente = @id", new { id });
        Assert.Equal("64 2026-12-26 20:00", Assert.Single(filas));
    }

    [Fact]
    public async Task DatosInvalidos_SeRechazanConSuCodigo()
    {
        var quiosco = await api.ClienteAsync(Rol.Quiosco);
        var documento = api.NuevoDocumento();

        Assert.Equal("paciente.documento_invalido", await Codigo(ConsultarAsync(quiosco, "123")));
        Assert.Equal("paciente.tipo_documento_invalido", await Codigo(ConsultarAsync(quiosco, documento, idTipo: 3)));
        Assert.Equal("paciente.genero_invalido", await Codigo(GuardarAsync(quiosco, documento, idGenero: 9)));
        Assert.Equal("paciente.fecha_nacimiento_invalida", await Codigo(GuardarAsync(quiosco, documento, nacimiento: "2026-12-26")));
        Assert.Equal("solicitud.invalida", await Codigo(GuardarAsync(quiosco, documento, nombre: "")));
        Assert.Equal("solicitud.invalida", await Codigo(GuardarAsync(quiosco, documento, nacimiento: "no es fecha")));
        Assert.Equal("paciente.no_encontrado", await (await LlegarAsync(quiosco, -1)).LeerCodigoAsync(HttpStatusCode.NotFound));

        static async Task<string?> Codigo(Task<HttpResponseMessage> solicitud) =>
            await (await solicitud).LeerCodigoAsync(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task CondicionSinResponder_NoSeAsumeComoNo()
    {
        var quiosco = await api.ClienteAsync(Rol.Quiosco);

        var respuesta = await quiosco.PostAsJsonAsync("/api/v1/atenciones", new { idPaciente = 1, condicionMental = false, condicionOncologica = false });

        var errores = (await respuesta.LeerAsync(HttpStatusCode.BadRequest)).GetProperty("errors");
        Assert.Equal("Debe responder la pregunta de maternidad.", errores.GetProperty("CondicionMaternidad")[0].GetString());
    }

    [Fact]
    public async Task CedulaEscaneada_DevuelveLosDatosParaConfirmar()
    {
        var quiosco = await api.ClienteAsync(Rol.Quiosco);

        var leida = await (await quiosco.PostAsJsonAsync(
            "/api/v1/pacientes/cedula-escaneada", new { lectura = "0012345678\tPEREZ\tGOMEZ\tLUIS\t\tM\t080414" })).LeerAsync();

        Assert.Equal("12345678", leida.GetProperty("nroDocumento").GetString());
        Assert.Equal("2008-04-14", leida.GetProperty("fechaNacimiento").GetString());
        Assert.Equal(Masculino, leida.GetProperty("idGenero").GetInt32());
    }

    [Fact]
    public async Task Logs_NoContienenDatosDelPacienteNiClaves()
    {
        var quiosco = await api.ClienteAsync(Rol.Quiosco);
        var documento = api.NuevoDocumento();

        await ConsultarAsync(quiosco, documento);
        await GuardarAsync(quiosco, documento, nombre: "NOMBRESECRETO");

        Assert.Contains("POST api/v1/pacientes respondió 200", api.Logs.Texto);
        Assert.DoesNotContain(documento, api.Logs.Texto);
        Assert.DoesNotContain("NOMBRESECRETO", api.Logs.Texto);
        Assert.DoesNotContain(ApiConBase.Clave, api.Logs.Texto);
    }

    private static Task<HttpResponseMessage> ConsultarAsync(HttpClient cliente, string documento, int idTipo = 2) =>
        cliente.PostAsJsonAsync("/api/v1/pacientes/consulta", new { idTipoDocumento = idTipo, nroDocumento = documento });

    private static Task<HttpResponseMessage> GuardarAsync(
        HttpClient cliente, string documento, string nombre = "ANA", int idGenero = Femenino, string nacimiento = "1990-05-20") =>
        cliente.PostAsJsonAsync("/api/v1/pacientes", new
        {
            idTipoDocumento = 2,
            nroDocumento = documento,
            primerNombre = nombre,
            primerApellido = "PEREZ",
            idGenero,
            fechaNacimiento = nacimiento,
        });

    private static Task<HttpResponseMessage> LlegarAsync(HttpClient cliente, int idPaciente, bool maternidad = false) =>
        cliente.PostAsJsonAsync("/api/v1/atenciones", new
        {
            idPaciente,
            condicionMaternidad = maternidad,
            condicionMental = false,
            condicionOncologica = false,
        });
}
