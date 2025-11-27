using TARGET.MODULOS.Data;
using TARGET.MODULOS.Modulos.COMUM.Repositories;
using TARGET.MODULOS.Modulos.VENDAS.Entidades;

namespace TARGET.MODULOS.Modulos.VENDAS.Repositories
{
    public class ItemVendaRepository<T> : BaseRepository<ItemVenda> where T :   TargetDbContextComum<T>
    {
        public ItemVendaRepository(T context) : base(context) { }
    }
}
