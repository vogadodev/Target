using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TARGET.MODULOS.Modulos.VENDAS.Entidades;

namespace TARGET.MODULOS.Modulos.VENDAS.Maps
{
    public class ItemVendaMap : IEntityTypeConfiguration<ItemVenda>
    {
        public void Configure(EntityTypeBuilder<ItemVenda> builder)
        {
            builder.ToTable("ItemVenda", "Vendas");
            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id).IsRequired();
            builder.Property(x => x.VendaId).IsRequired();
            builder.Property(x => x.ProdutoId).IsRequired();
            builder.Property(x => x.NomeProduto).IsRequired();
            builder.Property(x => x.Quantidade).IsRequired();
            builder.Property(x => x.PrecoUnitario).HasColumnType("decimal(18,2)").IsRequired();
            builder.Property(x => x.EstaAtivo).IsRequired();
        }
    }
}
