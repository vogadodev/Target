using TARGET.MODULOS.Data;
using Microsoft.EntityFrameworkCore;
using TARGET.MODULOS.Modulos.COMUM.Repositories;
using TARGET.MODULOS.Modulos.ESTOQUE.Entidades;

namespace TARGET.MODULOS.Modulos.ESTOQUE.Repositories
{
    public class FornecedorRepository<T> : BaseRepository<Fornecedor> where T : TargetDbContextComum<T>
    {
        public FornecedorRepository(T dbContext) : base(dbContext)
        {

        }

        public async Task<List<Fornecedor>> ObterTodosFornecedoresPaginado(int pagina, int qtdItemPagina)
        {
            return await DbSet
                .OrderBy(f => f.NomeFantasia)
                .Skip((pagina - 1) * qtdItemPagina)
                .Take(qtdItemPagina)
                .AsNoTracking()
                .ToListAsync();
        }
    }
}
