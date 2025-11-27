using AVANADE.MODULOS.Modulos.AVANADE_COMUM.Resourcers;
using TARGET.INFRA.ServicoComMensagemService;
using TARGET.MODULOS.Modulos.AUTH.DTOs.Request;
using TARGET.MODULOS.Modulos.COMUM.Entidades;

namespace TARGET.AUTH.API.Services.LoginServices
{
    public class ValidarLoginService : MensagemService
    {
        public ValidarLoginService()
        {

        }

        public bool ValidarLogin(LoginRequestDto loginRequest)
        {
            ValidarCampoEmail(loginRequest);
            ValidarCampoSenha(loginRequest);
            return Mensagens.TemErros();
        }

        private void ValidarCampoSenha(LoginRequestDto loginRequest)
        {
            if (string.IsNullOrWhiteSpace(loginRequest.Password))
                Mensagens.AdicionarErro(ComumResource.SenhaObrigatoria);
        }
        private void ValidarCampoEmail(LoginRequestDto loginRequest)
        {
            if (string.IsNullOrWhiteSpace(loginRequest.Email))
                Mensagens.AdicionarErro(ComumResource.EmailObrigatorio);
        }
    }
}
