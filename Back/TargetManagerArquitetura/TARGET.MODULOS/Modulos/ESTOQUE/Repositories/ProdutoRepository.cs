using TARGET.MODULOS.Data;
using Microsoft.EntityFrameworkCore;
using TARGET.MODULOS.Modulos.COMUM.Repositories;
using TARGET.MODULOS.Modulos.ESTOQUE.Entidades;

namespace TARGET.MODULOS.Modulos.ESTOQUE.Repositories
{
    public class ProdutoRepository<T> : BaseRepository<Produto> where T : TargetDbContextComum<T>
    {
        public ProdutoRepository(T context) : base(context) { }
        public async Task<Produto?> ObterPorId(Guid? id) =>
            await DbSet
            .AsSplitQuery()
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == id);
        public async Task<IEnumerable<Produto>> ObterProdutosPaginadoComFiltrosAsync(
          int pagina,
          int qtdItensPagina,
          string? nome,
          string? nomeMarca,
          string? nomeCategoria,
          bool? emPromocao)
        {
            return await DbSet               
                .AsNoTracking()
                .Where(p =>
                    (string.IsNullOrWhiteSpace(nome) || p.Nome.Contains(nome)) &&
                    (!emPromocao.HasValue || p.EstaEmPromocao == emPromocao.Value)
                )
                .OrderByDescending(p => p.EstaEmPromocao)
                .Skip(qtdItensPagina * (pagina - 1))
                .Take(qtdItensPagina)
                .ToListAsync();
        }
    }
}

