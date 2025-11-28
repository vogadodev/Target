using TARGET.MODULOS.Modulos.ESTOQUE.DTOs.Response;

namespace TARGET.MODULOS.Modulos.ESTOQUE.DTOs.Request
{
    public record ProdutoRequestDto
    {
        public Guid? Id { get; set; }
        public string? Nome { get; set; }
        public string? Descricao { get; set; }
        public string? CodigoUnico { get; set; }
        public decimal Preco { get; set; }
        public decimal? PrecoPromocional { get; set; }
        public bool EstaEmPromocao { get; set; }
        public bool TemFreteGratis { get; set; }
        public int? QuantidadeEstoque { get; set; }
        public bool EstaAtivo { get; set; } = true;    
    }
}
