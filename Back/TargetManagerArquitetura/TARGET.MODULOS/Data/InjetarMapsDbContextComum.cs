using Microsoft.EntityFrameworkCore;
using TARGET.MODULOS.Modulos.AUTH.Extensions;
using TARGET.MODULOS.Modulos.ESTOQUE.Extensions;
using TARGET.MODULOS.Modulos.USUARIO.Extensions;
using TARGET.MODULOS.Modulos.VENDAS.Extensions;

namespace TARGET.MODULOS.Data
{
    public static class InjetarMapsDbContextComum
    {
        public static void AddEntitiesMapsDbContextCommon(ModelBuilder builder)
        {           
            InjecaoDbAuthMaps.AddEntitiesMapsAuth(builder);
            InjecaoDbEstoqueMaps.AddEntidadesMapsEstoque(builder);           
            InjecaoDbUsuarioMaps.AddEntidadesMapsUsuario(builder);
            InjecaoDbVendasMaps.AddEntidadesMapsVendas(builder);
        }
        public static void AddDTOsMapsDbContextCommon(ModelBuilder builder)
        {           
            InjecaoDbAuthMaps.AddDTOsMapsAuth(builder);
            InjecaoDbEstoqueMaps.AddDTOsMapsEstoque(builder);
            InjecaoDbUsuarioMaps.AddDTOsMapsUsuario(builder);
            InjecaoDbVendasMaps.AddDTOsMapsVendas(builder);

        }
    }
}
