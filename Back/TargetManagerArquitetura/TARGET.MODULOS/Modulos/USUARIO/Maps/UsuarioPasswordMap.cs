using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TARGET.MODULOS.Modulos.USUARIO.Entidades;

namespace TARGET.MODULOS.Modulos.USUARIO.Maps
{
    public class UsuarioPasswordMap : IEntityTypeConfiguration<UsuarioPassword>
    {
        public void Configure(EntityTypeBuilder<UsuarioPassword> builder)
        {
            builder.ToTable("Password", "Auth");

            builder.HasKey(u => u.Id);

            builder.Property(u => u.Id).IsRequired();
            builder.Property(u => u.IdUsuario).IsRequired();
            builder.Property(u => u.Hash).IsRequired();
            builder.Property(u => u.Salt).IsRequired();
        }
    }
}
