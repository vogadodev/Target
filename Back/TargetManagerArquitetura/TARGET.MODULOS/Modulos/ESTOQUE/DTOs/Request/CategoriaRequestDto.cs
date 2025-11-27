namespace TARGET.MODULOS.Modulos.ESTOQUE.DTOs.Request
{
    public record CategoriaRequestDto(string Nome, string Descricao, Guid? id, Guid? paiId);
}
