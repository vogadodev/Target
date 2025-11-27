using Microsoft.EntityFrameworkCore;

namespace TARGET.MODULOS.Data
{
    public class TargetDbContextComum<T> : DbContext where T : DbContext
    {
        public TargetDbContextComum(DbContextOptions<T> options) : base(options)
        {
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            InjetarMapsDbContextComum.AddEntitiesMapsDbContextCommon(modelBuilder);
            InjetarMapsDbContextComum.AddDTOsMapsDbContextCommon(modelBuilder);
        }
        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = new CancellationToken())
        {
            return base.SaveChangesAsync(cancellationToken);
        }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);
        }

    }
    
}
