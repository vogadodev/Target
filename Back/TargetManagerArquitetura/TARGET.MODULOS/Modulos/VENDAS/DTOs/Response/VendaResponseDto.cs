using TARGET.MODULOS.Modulos.VENDAS.Entidades;

namespace TARGET.MODULOS.Modulos.VENDAS.DTOs.Response
{
    public record VendaResponseDto(
      Guid Id,
      Guid? ClienteId,
      decimal ValorTotal,
      string StatusVenda,
      string StatusPagamento,
      DateTime DataCriacao,
      DateTime? DataAtualizacao,
      bool EstaAtivo,
      ICollection<ItemVenda> ItensVenda
    );
}
