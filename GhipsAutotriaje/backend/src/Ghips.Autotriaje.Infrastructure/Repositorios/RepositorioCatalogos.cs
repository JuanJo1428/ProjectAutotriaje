using Ghips.Autotriaje.Application.Catalogos;
using Ghips.Autotriaje.Infrastructure.BaseDatos;

namespace Ghips.Autotriaje.Infrastructure.Repositorios;

internal sealed class RepositorioCatalogos(Procedimientos bd) : IRepositorioCatalogos
{
    public async Task<IReadOnlyList<TipoDocumento>> ListarTiposDocumentoAsync(CancellationToken cancelacion)
    {
        var filas = await bd.ListarAsync<FilaTipoDocumento>("usp_TipoDocumento_Listar", null, cancelacion);
        return [.. filas.Select(f => new TipoDocumento(f.IdTipoDocumento, f.Nombre, f.Descripcion, f.MinLength, f.MaxLength))];
    }

    public Task<IReadOnlyList<Genero>> ListarGenerosAsync(CancellationToken cancelacion) =>
        bd.ListarAsync<Genero>("usp_Genero_Listar", null, cancelacion);

    private sealed record FilaTipoDocumento(
        int IdTipoDocumento, int Codigo, string Nombre, string Descripcion, int? MinLength, int? MaxLength);
}
