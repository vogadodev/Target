namespace TARGET.MODULOS.Modulos.VENDAS.DTOs.Response
{
    public record PedidoResponseDto(Guid IdPedido, decimal ValorTotal, DateTime DataDoPedido 
    );
    
}
