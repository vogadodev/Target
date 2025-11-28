using System.Net.Mail;
using System.Text.RegularExpressions;
using TARGET.AUTH.API.Data;
using TARGET.INFRA.ServicoComMensagemService;
using TARGET.MODULOS.Modulos.COMUM.Entidades;
using TARGET.MODULOS.Modulos.COMUM.Resourcers;
using TARGET.MODULOS.Modulos.USUARIO.DTOs.Request;
using TARGET.MODULOS.Modulos.USUARIO.Repositories;

namespace TARGET.AUTH.API.Services.CadastroService
{
    public class ValidarUsuarioService : MensagemService
    {
        private readonly UsuarioRepository<AuthDbContext> _usuarioRepository;

        public ValidarUsuarioService(UsuarioRepository<AuthDbContext> usuarioRepository)
        {
            _usuarioRepository = usuarioRepository;
        }
        public async Task<bool> ValidarUsuario(UsuarioRequestDto dto)
        {
            ValidarCampoNome(dto);
            ValidarCampoEmail(dto);           
            ValidarCampoSenha(dto);
            ValidarCampoConfirmacaoSenha(dto);
            ValidarIgualdadeDeSenha(dto);

            await ValidarSeUsuarioJaExiste(dto);

            return Mensagens.TemErros();
        }

        private void ValidarCampoNome(UsuarioRequestDto dto)
        {            
                Mensagens.AdicionarErroSe(string.IsNullOrEmpty(dto.NomeCompleto), ComumResource.NomeObrigatorio);
        }

        private void ValidarCampoEmail(UsuarioRequestDto dto)
        {
            if (!MailAddress.TryCreate(dto.Email, out _))
            {
                Mensagens.AdicionarErro(ComumResource.EmailInvalido);
            }
        }

        private void ValidarCampoSenha(UsuarioRequestDto dto)
        {
            if (string.IsNullOrEmpty(dto.Senha))
            {
                Mensagens.AdicionarErro(ComumResource.SenhaObrigatoria);
            }
            else
            {
                var caracteresEspeciais = @"^(?=.*[A-Z])(?=.*\d)(?=.*[^A-Za-z0-9]).{6,}$";
                bool senhaEhValida = Regex.IsMatch(dto.Senha, caracteresEspeciais);
                if (!senhaEhValida)
                {
                    Mensagens.AdicionarErro(ComumResource.SenhaInvalida);
                }
            }
        }

        private void ValidarCampoConfirmacaoSenha(UsuarioRequestDto dto)
        {
            if (string.IsNullOrEmpty(dto.ConfirmacaoSenha))
            {
                Mensagens.AdicionarErro(ComumResource.ConfirmacaoSenha);
            }
        }

        private void ValidarIgualdadeDeSenha(UsuarioRequestDto dto)
        {
            if (!dto.Senha.Equals(dto.ConfirmacaoSenha))
            {
                Mensagens.AdicionarErro(ComumResource.ConfirmacaoSenhaDiferentes);
            }
        }

        private async Task ValidarSeUsuarioJaExiste(UsuarioRequestDto dto)
        {
            var existeUsuariorio = await _usuarioRepository.ValidarExistenciaAsync(u => u.Email == dto.Email );
            if (existeUsuariorio)
            {
                Mensagens.AdicionarErro(ComumResource.ExisteUsuario);
            }
        }
    }
}
