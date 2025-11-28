using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TARGET.MODULOS.Modulos.ESTOQUE.Entidades;

namespace TARGET.MODULOS.Modulos.ESTOQUE.Maps
{
    public class ProdutoMap : IEntityTypeConfiguration<Produto>
    {
        public void Configure(EntityTypeBuilder<Produto> builder)
        {
            builder.ToTable("Produto", "Estoque");

            builder.HasKey(x => x.Id);
            builder.Property(x => x.Id).IsRequired();
            builder.Property(x => x.Nome).HasMaxLength(200).IsRequired();
            builder.Property(x => x.Descricao).HasColumnType("text");
            builder.Property(x => x.CodigoUnico).HasMaxLength(50).IsRequired();
            builder.Property(x => x.Preco).HasColumnType("decimal(18,2)").IsRequired();
            builder.Property(x => x.PrecoPromocional).HasColumnType("decimal(18,2)");
            builder.Property(x => x.EstaEmPromocao).IsRequired();
            builder.Property(x => x.TemFreteGratis).IsRequired();
            builder.Property(x => x.QuantidadeEstoque).IsRequired();
            builder.Property(x => x.EstaAtivo).IsRequired(); 
        }
    }
}
