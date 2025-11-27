using TARGET.MODULOS.Modulos.USUARIO.Maps;
using Microsoft.EntityFrameworkCore;

namespace TARGET.MODULOS.Modulos.USUARIO.Extensions
{
    public static class InjecaoDbUsuarioMaps
    {
        public static void AddEntidadesMapsUsuario(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfiguration(new UsuarioMaps());
            modelBuilder.ApplyConfiguration(new UsuarioPasswordMap());
        }
        public static void AddDTOsMapsUsuario(ModelBuilder modelBuilder)
        {
        }
    }
}
