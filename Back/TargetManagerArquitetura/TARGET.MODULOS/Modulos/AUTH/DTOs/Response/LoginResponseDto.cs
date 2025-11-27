using TARGET.MODULOS.Modulos.USUARIO.Enums;

namespace TARGET.MODULOS.Modulos.AUTH.DTOs.Response
{
    public record LoginResponseDto(Guid? IDUsuario, string NomeUsuario , string? email = null, TipoUsuarioEnum? tipo = null);    
}
