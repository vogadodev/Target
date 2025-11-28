using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TARGET.MODULOS.Modulos.USUARIO.Entidades;

namespace TARGET.MODULOS.Modulos.USUARIO.Maps
{
    internal class UsuarioMaps : IEntityTypeConfiguration<Usuario>
    {
        public void Configure(EntityTypeBuilder<Usuario> builder)
        {
            builder.ToTable("Usuario", "Auth");

            builder.HasKey(c => c.Id);

            builder.Property(c => c.Id).IsRequired();
            builder.Property(c => c.NomeCompleto).IsRequired();
            builder.Property(c => c.Email).IsRequired();            
            builder.Property(c => c.Tipo).IsRequired();
            builder.Property(c => c.DataCadastro).IsRequired();
            builder.Property(c => c.DataAtualizacao);

            builder.HasIndex(u => u.Email).IsUnique();

            builder.HasOne(c => c.UsuarioPassword)
              .WithOne(ps => ps.Usuario)
              .HasForeignKey<UsuarioPassword>(ps => ps.IdUsuario)
              .IsRequired()
              .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
