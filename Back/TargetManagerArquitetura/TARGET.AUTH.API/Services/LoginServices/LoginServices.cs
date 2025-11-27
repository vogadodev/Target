using AVANADE.MODULOS.Modulos.AVANADE_COMUM.Resourcers;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text.Json;
using TARGET.AUTH.API.Data;
using TARGET.INFRA.AuthServices;
using TARGET.INFRA.EnumService;
using TARGET.MODULOS.Modulos.AUTH.DTOs.Request;
using TARGET.MODULOS.Modulos.AUTH.DTOs.Response;
using TARGET.MODULOS.Modulos.AUTH.Repositories;
using TARGET.MODULOS.Modulos.COMUM.Entidades;
using TARGET.MODULOS.Modulos.COMUM.Enums;
using TARGET.MODULOS.Modulos.USUARIO.Entidades;
using TARGET.MODULOS.Modulos.USUARIO.Repositories;

namespace TARGET.AUTH.API.Services.LoginServices
{
    public class LoginServices: MensagemService
    {        
        private readonly TokenService _tokenService;
        private readonly RefreshTokenRepository<AuthDbContext> _refreshTokenRepository;
        private readonly UsuarioRepository<AuthDbContext> _usuarioRepository;
        private readonly JsonSerializerOptions _jsonOptions;
       

        public LoginServices(            
            TokenService tokenService,
            RefreshTokenRepository<AuthDbContext> refreshTokenRepository,
            UsuarioRepository<AuthDbContext> usuarioRepository)        {
           
            _tokenService = tokenService;
            _refreshTokenRepository = refreshTokenRepository;
            _jsonOptions = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            _usuarioRepository = usuarioRepository;
        }

        public async Task<LoginResultDto> LoginAsync(LoginRequestDto dto)
        {
            var usuario = await _usuarioRepository.ObterPorEmailComSenhaAsync(dto.Email);
            if (usuario == null || !HasherPasswordServices.CheckPassword(dto.Password, usuario.UsuarioPassword.Hash, usuario.UsuarioPassword.Salt))
            {
                Mensagens.Add(new Mensagem(ComumResource.UsuarioSenhaInvalido, EnumTipoMensagem.Erro));
                return new LoginResultDto(false, ErrorMessage: "Formato de dados do usuário inválido.");
            }
            
            var claims = CriarClaims(usuario);
            var accessToken = _tokenService.GenerateAccessToken(claims);
            var refreshToken = _tokenService.GenerateRefreshToken(usuario.Id);
            
            await _refreshTokenRepository.DbSet.AddAsync(refreshToken);
            await _refreshTokenRepository.DbContext.SaveChangesAsync();
            return new LoginResultDto(true, usuario.Id, usuario.NomeCompleto, accessToken, refreshToken.Token);
        }
              
        public UsuarioAuthDto? ObterIdUsuarioLogado(ClaimsPrincipal user)
        {
            var userIdValue = user.FindFirstValue(ClaimTypes.NameIdentifier) ?? user.FindFirstValue(JwtRegisteredClaimNames.Sub);
            var userNome = user.FindFirstValue(ClaimTypes.Name) ?? user.FindFirstValue(JwtRegisteredClaimNames.Name);
            if (Guid.TryParse(userIdValue, out Guid userId))
            {
                return new UsuarioAuthDto() { IdUsuario = Guid.Parse(userIdValue), NomeUsuario = userNome! };
            }
            return null;
        }

        private static IEnumerable<Claim> CriarClaims(Usuario usuario)
        {
            var claims = new[]
            {
                new Claim (JwtRegisteredClaimNames.Sub, usuario.Id.ToString()),
                new Claim(JwtRegisteredClaimNames.Email, usuario.Email),
                new Claim(JwtRegisteredClaimNames.Name, usuario.NomeCompleto),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                new Claim("UserType", usuario.Tipo.GetDescription())
            };
           
            return claims;
        }
    }
}