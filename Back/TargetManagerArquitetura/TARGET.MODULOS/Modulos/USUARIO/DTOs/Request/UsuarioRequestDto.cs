using TARGET.MODULOS.Modulos.USUARIO.Enums;

namespace TARGET.MODULOS.Modulos.USUARIO.DTOs.Request
{
    public record UsuarioRequestDto(Guid? Id, string NomeCompleto, string Email, string Senha, string ConfirmacaoSenha, TipoUsuarioEnum TipoUsuario);    
}
