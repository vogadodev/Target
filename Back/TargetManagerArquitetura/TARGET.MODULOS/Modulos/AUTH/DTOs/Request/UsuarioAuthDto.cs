using TARGET.MODULOS.Modulos.USUARIO.Enums;

namespace TARGET.MODULOS.Modulos.AUTH.DTOs.Request
{
    public class UsuarioAuthDto
    {
        public Guid IdUsuario { get; set; }
        public string Email { get; set; }
        public string NomeUsuario { get; set; }
        public TipoUsuarioEnum Tipo { get; set; }
    }
}
