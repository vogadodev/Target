using TARGET.MODULOS.Modulos.VENDAS.DTOs.ContratosMensagem;

namespace TARGET.MODULOS.Modulos.VENDAS.DTOs.Request
{
    public record PedidoRequestDto(Guid IdPedido, List<ItemPedidoDto> listaDeProdutos);
}
