using Microsoft.EntityFrameworkCore;

namespace TARGET.MODULOS.Data
{
    public class AppDbContext : TargetDbContextComum<AppDbContext>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
    }
}
