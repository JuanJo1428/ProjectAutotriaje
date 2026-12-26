namespace Ghips.Autotriaje.Application.Catalogos;

public interface IRepositorioCatalogos
{
    Task<IReadOnlyList<TipoDocumento>> ListarTiposDocumentoAsync(CancellationToken cancelacion);

    Task<IReadOnlyList<Genero>> ListarGenerosAsync(CancellationToken cancelacion);
}

/// <param name="LongitudMinima">Cantidad mínima de caracteres del documento; vacío si no hay límite.</param>
/// <param name="LongitudMaxima">Cantidad máxima de caracteres del documento; vacío si no hay límite.</param>
public sealed record TipoDocumento(int IdTipoDocumento, string Nombre, string Descripcion, int? LongitudMinima, int? LongitudMaxima);

public sealed record Genero(int IdGenero, string Descripcion);
