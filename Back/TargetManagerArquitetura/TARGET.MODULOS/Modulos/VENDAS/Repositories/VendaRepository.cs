using TARGET.MODULOS.Data;
using TARGET.MODULOS.Modulos.COMUM.Repositories;
using Microsoft.EntityFrameworkCore;
using TARGET.MODULOS.Modulos.VENDAS.Entidades;

namespace TARGET.MODULOS.Modulos.VENDAS.Repositories
{
    public class VendaRepository<T> : BaseRepository<Venda> where T : TargetDbContextComum<T>
    {
        public VendaRepository(T context) : base(context) { }
        
        public async Task<Venda?> ObterVendaCompletaAsync(Guid id)
        {
            return await DbSet
                .Include(v => v.ItensVenda)
                .AsNoTracking()
                .FirstOrDefaultAsync(v => v.Id == id);
        }
     
        public async Task<IEnumerable<Venda>> ObterVendasPorClienteAsync(Guid clienteId)
        {
            return await DbSet
                .Include(v => v.ItensVenda)
                .Where(v => v.ClienteId == clienteId)
                .OrderByDescending(v => v.DataCriacao)
                .AsNoTracking()
                .ToListAsync();
        }
    }
}
