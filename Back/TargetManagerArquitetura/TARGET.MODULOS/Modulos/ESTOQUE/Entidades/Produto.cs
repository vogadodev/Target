namespace TARGET.MODULOS.Modulos.ESTOQUE.Entidades
{
    public class Produto
    {
        public Guid Id { get; set; }
        public string Nome { get; set; } = string.Empty!;
        public string Descricao { get; set; } = string.Empty!;      
        public string CodigoUnico { get; set; } 
        public decimal Preco { get; set; }
        public decimal? PrecoPromocional { get; set; }
        public bool EstaEmPromocao { get; set; }
        public bool TemFreteGratis { get; set; }
        public int QuantidadeEstoque { get; set; } 
        public bool EstaAtivo { get; set; }
    }
}
