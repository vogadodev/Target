using System.ComponentModel;

namespace TARGET.MODULOS.Modulos.USUARIO.Enums
{
    public enum TipoUsuarioEnum
    {
        [Description("UserAdm")]
        AdminMaster = 4321,
        [Description("UserVendedor")]
        Vendedor = 5678,
        [Description("UserComum")]
        Cliente = 8712,
    }
}

