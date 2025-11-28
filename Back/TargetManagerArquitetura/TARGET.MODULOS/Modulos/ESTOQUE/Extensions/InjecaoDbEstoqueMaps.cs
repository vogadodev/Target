using Microsoft.EntityFrameworkCore;
using TARGET.MODULOS.Modulos.ESTOQUE.Maps;

namespace TARGET.MODULOS.Modulos.ESTOQUE.Extensions
{
    public static class InjecaoDbEstoqueMaps
    {
        public static void AddEntidadesMapsEstoque(ModelBuilder modelBuilder )
        {
            modelBuilder.ApplyConfiguration(new ProdutoMap());           
        }
        public static void AddDTOsMapsEstoque(ModelBuilder modelBuilder)
        {

        }
    }
}
