using Microsoft.EntityFrameworkCore;
using TARGET.MODULOS.Data;

namespace TARGET.AUTH.API.Data
{
    public class AuthDbContext : TargetDbContextComum<AuthDbContext>
    {
        public AuthDbContext(DbContextOptions<AuthDbContext> options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
        }
    }
}
