namespace Ghips.Autotriaje.Application.Comun;

/// <summary>
/// Hora de Colombia, sin importar cómo esté configurado el servidor (los contenedores usan UTC).
/// Las atenciones se guardan con esta hora, igual que en la aplicación anterior.
/// </summary>
public sealed class Reloj(TimeProvider tiempo)
{
    private static readonly TimeZoneInfo Colombia = TimeZoneInfo.FindSystemTimeZoneById("America/Bogota");

    public DateTimeOffset Ahora => TimeZoneInfo.ConvertTime(tiempo.GetUtcNow(), Colombia);

    public DateTime AhoraUtc => tiempo.GetUtcNow().UtcDateTime;

    public DateOnly Hoy => DateOnly.FromDateTime(Ahora.DateTime);

    /// <summary>Agrega la zona horaria a una fecha leída de la base de datos, que no la guarda.</summary>
    public static DateTimeOffset EnColombia(DateTime fecha) => new(fecha, Colombia.GetUtcOffset(fecha));
}
