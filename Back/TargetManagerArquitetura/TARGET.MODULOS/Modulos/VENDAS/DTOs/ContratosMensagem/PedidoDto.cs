namespace TARGET.MODULOS.Modulos.VENDAS.DTOs.ContratosMensagem
{
    public record PedidoDto(
    Guid IdPedido,
    string IdCliente,
    List<ItemPedidoDto> Itens
);
}
