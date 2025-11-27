using Microsoft.EntityFrameworkCore;
using TARGET.MODULOS.Modulos.AUTH.Maps;

namespace TARGET.MODULOS.Modulos.AUTH.Extensions
{
    public static class InjecaoDbAuthMaps
    {
        public static void AddEntitiesMapsAuth(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfiguration(new RefreshTokenMap());
        }
        public static void AddDTOsMapsAuth(ModelBuilder modelBuilder)
        {

        }
    }
}
