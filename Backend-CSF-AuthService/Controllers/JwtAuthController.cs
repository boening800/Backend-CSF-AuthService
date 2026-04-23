using Application.Services;
using Domain.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Backend_CSF_AuthService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class JwtAuthController : ControllerBase
    {
        private readonly JwtService _jwtService;

        public JwtAuthController(JwtService jwtService)
        {
            _jwtService = jwtService;
        }

        [HttpPost]
        public IActionResult Authenticate([FromBody] Auth request)
        {
            var token = _jwtService.Handle(request.usuario, request.clave);
            return Ok(new { Token = token });
        }
    }
}
