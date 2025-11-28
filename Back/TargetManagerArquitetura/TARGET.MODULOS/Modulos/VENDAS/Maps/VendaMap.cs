using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TARGET.MODULOS.Modulos.VENDAS.Entidades;

namespace TARGET.MODULOS.Modulos.VENDAS.Maps
{
    public class VendaMap : IEntityTypeConfiguration<Venda>
    {
        public void Configure(EntityTypeBuilder<Venda> builder)
        {
            builder.ToTable("Venda", "Vendas");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id).IsRequired();
            builder.Property(x => x.ClienteId);
            builder.Property(x => x.VendedorId);
            builder.Property(x => x.DataCriacao).IsRequired();
            builder.Property(x => x.ValorTotal).HasColumnType("decimal(18,2)");
            builder.Property(x => x.DataAtualizacao);
            builder.Property(x => x.StatusVenda).HasConversion<int>();            
            builder.Property(x => x.StatusPagamento).HasConversion<int>();            
            builder.Property(x => x.EstaAtivo).IsRequired();

            #region Relacionamentos
            builder.HasMany(x => x.ItensVenda)
                .WithOne(i => i.Venda)
                .HasForeignKey(i => i.VendaId)
                .OnDelete(DeleteBehavior.Cascade);
            #endregion
        }
    }
}
