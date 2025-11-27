using Microsoft.EntityFrameworkCore;
using TARGET.MODULOS.Data;
using TARGET.MODULOS.Modulos.COMUM.Repositories;
using TARGET.MODULOS.Modulos.USUARIO.Entidades;

namespace TARGET.MODULOS.Modulos.USUARIO.Repositories
{
    public class UsuarioRepository<T> : BaseRepository<Usuario> where T : TargetDbContextComum<T>
    {
        public UsuarioRepository(T dbContext) : base(dbContext)
        {

        }

        public async Task<Usuario?> ObterPorEmailComSenhaAsync(string email)
        {
            return await DbSet.Include(u => u.UsuarioPassword)
                                  .AsNoTracking().
                                  FirstOrDefaultAsync(u => u.Email == email);
        }
    }
}