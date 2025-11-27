using Microsoft.EntityFrameworkCore;
using TARGET.MODULOS.Data;
using TARGET.MODULOS.Modulos.COMUM.Repositories;
using TARGET.MODULOS.Modulos.ESTOQUE.Entidades;

namespace TARGET.MODULOS.Modulos.ESTOQUE.Repositories
{
    public class AvaliacaoRepository<T> : BaseRepository<Avaliacao> where T : TargetDbContextComum<T>
    {
        public AvaliacaoRepository(T context) : base(context) { }
        public async Task<bool> ProdutoExiste(Guid produtoId) => await DbSet.AnyAsync(p => p.Id == produtoId);
    }
}
