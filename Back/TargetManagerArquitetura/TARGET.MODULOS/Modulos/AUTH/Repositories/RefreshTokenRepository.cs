using TARGET.MODULOS.Data;
using TARGET.MODULOS.Modulos.AUTH.Entidades;
using TARGET.MODULOS.Modulos.COMUM.Repositories;

namespace TARGET.MODULOS.Modulos.AUTH.Repositories
{
    public class RefreshTokenRepository<T>: BaseRepository<RefreshToken> where T :TargetDbContextComum<T>
    {
        public RefreshTokenRepository(T dbContext):base(dbContext)
        {
            
        }
    }
}
