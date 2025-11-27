namespace TARGET.MODULOS.Modulos.AUTH.DTOs.Response
{
    public record LoginResultDto(
     bool Succeeded,
     Guid? IDUsuario = null,
     string? NomeUsuario = null,
     string? AccessToken = null,
     string? RefreshToken = null,
     string ErrorMessage = ""
 );
}
