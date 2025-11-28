using TARGET.AUTH.API.Data;
using TARGET.INFRA.AuthServices;
using TARGET.INFRA.GeradorDeIDsService;
using TARGET.INFRA.RetornoPadraoAPIs;
using TARGET.MODULOS.Modulos.USUARIO.DTOs.Request;
using TARGET.MODULOS.Modulos.USUARIO.Entidades;
using TARGET.MODULOS.Modulos.USUARIO.Enums;
using TARGET.MODULOS.Modulos.USUARIO.Repositories;

namespace TARGET.AUTH.API.Services.CadastroService
{   
    //Cadastro apenas de usuarios do tipo Cliente, feito assim para facilitar os testes.
    public class GravarUsuarioClienteService : RetornoPadraoService
    {
        private readonly ValidarUsuarioService _validarUsuarioService;
        private readonly UsuarioRepository<AuthDbContext> _usuarioRepository;
        public GravarUsuarioClienteService(ValidarUsuarioService validarUsuarioService,
                                    UsuarioRepository<AuthDbContext> usuarioRepository)
        {
            _validarUsuarioService = validarUsuarioService;
            _usuarioRepository = usuarioRepository;
        }
        public async Task GravarUsuarioAsync(UsuarioRequestDto dto)
        {
            var dtoTemErro = await _validarUsuarioService.ValidarUsuario(dto);
            if (dtoTemErro)
            {
                Mensagens.AddRange(_validarUsuarioService.Mensagens);
                return;
            }
            var usuario = CriarUsuario(dto);

            await _usuarioRepository.DbSet.AddAsync(usuario);
            await _usuarioRepository.DbContext.SaveChangesAsync();
        }

        private Usuario CriarUsuario(UsuarioRequestDto dto)
        {
            var usuario = new Usuario
            {
                Id = Guid.NewGuid(),
                NomeCompleto = dto.NomeCompleto,
                Email = dto.Email,
                Tipo = dto.TipoUsuario
            };
            usuario.UsuarioPassword = CriarSenhaCriptografada(dto);
            return usuario;
        }
        private UsuarioPassword CriarSenhaCriptografada(UsuarioRequestDto dto)
        {
            HasherPasswordServices.CreatedHashPassword(dto.Senha, out byte[] hash, out byte[] salt);

            return new UsuarioPassword()
            {
                Id = CriarIDService.CriarNovoID(),
                Hash = hash,
                Salt = salt
            };
        }
    }
}
