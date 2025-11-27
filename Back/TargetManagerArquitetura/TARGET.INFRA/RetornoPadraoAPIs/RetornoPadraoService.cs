using TARGET.MODULOS.Modulos.COMUM.Entidades;

namespace TARGET.INFRA.RetornoPadraoAPIs
{
    public class RetornoPadraoService : MensagemService
    {
        public object? Data { get; set; } = null;
    }
}
