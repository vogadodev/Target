using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TARGET.MODULOS.Modulos.AUTH.Entidades;

namespace TARGET.MODULOS.Modulos.AUTH.Maps
{
    public class RefreshTokenMap : IEntityTypeConfiguration<RefreshToken>
    {
        public void Configure(EntityTypeBuilder<RefreshToken> builder)
        {
            builder.ToTable("RefreshToken", "Auth");
            builder.HasKey(x => x.ID);

            builder.Property(x => x.ID).IsRequired();

            builder.Property(x => x.IDUsuario).IsRequired();

            builder.Property(x => x.Token).HasMaxLength(500).IsRequired();

            builder.Property(x => x.Created).IsRequired();

            builder.Property(x => x.Expires).IsRequired();

            builder.Property(x => x.IsUsed).IsRequired();

            builder.Property(x => x.IsRevoked);

        }
    }
}
