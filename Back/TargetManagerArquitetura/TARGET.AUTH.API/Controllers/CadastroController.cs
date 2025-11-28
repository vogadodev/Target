using Microsoft.AspNetCore.Mvc;
using TARGET.AUTH.API.Services.CadastroService;
using TARGET.INFRA.RetornoPadraoAPIs;
using TARGET.MODULOS.Modulos.USUARIO.DTOs.Request;

namespace TARGET.AUTH.API.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]
    public class CadastroController : ControllerBase
    {
        private readonly GravarUsuarioClienteService _gravarUsuarioClienteService;
        private readonly GravarUsuarioAdmService _gravarUsuarioAdmService;      

        public CadastroController(
              GravarUsuarioClienteService gravarUsuarioService
            
            , GravarUsuarioAdmService gravarUsuarioAdmService)
        {
            _gravarUsuarioClienteService = gravarUsuarioService;
            _gravarUsuarioAdmService = gravarUsuarioAdmService;           
        }

        [HttpPost("usuario")]
        public async Task<IActionResult>GravarUsuarioCliente(UsuarioRequestDto dto)
        {
            await _gravarUsuarioClienteService.GravarUsuarioAsync(dto);
            return _gravarUsuarioClienteService.ResponderRequest(this);
        }
        [HttpPost("adm")]
        public async Task<IActionResult> GravarUsuarioAdm(UsuarioRequestDto dto)
        {
            await _gravarUsuarioAdmService.GravarUsuarioAsync(dto);
            return _gravarUsuarioAdmService.ResponderRequest(this);
        }        
    }
}
