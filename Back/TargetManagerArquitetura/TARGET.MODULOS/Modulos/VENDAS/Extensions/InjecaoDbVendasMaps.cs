using TARGET.MODULOS.Modulos.VENDAS.Maps;
using Microsoft.EntityFrameworkCore;

namespace TARGET.MODULOS.Modulos.VENDAS.Extensions
{
    public static class InjecaoDbVendasMaps
    {
        public static void AddEntidadesMapsVendas(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfiguration(new ItemVendaMap());
            modelBuilder.ApplyConfiguration(new VendaMap());           
        }
        public static void AddDTOsMapsVendas(ModelBuilder modelBuilder)
        {

        }
    }
}
