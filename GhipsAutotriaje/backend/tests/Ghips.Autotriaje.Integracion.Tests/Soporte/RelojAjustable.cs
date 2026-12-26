namespace Ghips.Autotriaje.Integracion.Tests.Soporte;

/// <summary>Permite adelantar la hora de la API sin esperar.</summary>
public sealed class RelojAjustable : TimeProvider
{
    // 26 de diciembre de 2026, 8 p. m. en Colombia: en UTC ya es el día siguiente.
    private static readonly DateTimeOffset Inicio = new(2026, 12, 27, 1, 0, 0, TimeSpan.Zero);

    private TimeSpan _adelanto;

    public override DateTimeOffset GetUtcNow() => Inicio + _adelanto;

    public void Adelantar(TimeSpan tiempo) => _adelanto += tiempo;
}
