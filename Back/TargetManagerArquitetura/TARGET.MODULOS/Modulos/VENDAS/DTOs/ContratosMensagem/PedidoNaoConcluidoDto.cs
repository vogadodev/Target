namespace TARGET.MODULOS.Modulos.VENDAS.DTOs.ContratosMensagem
{
    public record PedidoNaoConcluidoDto(
    PedidoDto PedidoOriginal,
    List<ItemInvalidoDto> ItensIndisponiveis
);
}
