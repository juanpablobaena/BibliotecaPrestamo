using BibliotecaPrestamos.API.Models.DTOs;
using BibliotecaPrestamos.API.Services;
using Microsoft.AspNetCore.Mvc;

namespace BibliotecaPrestamos.API.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("login")]
    public IActionResult Login([FromBody] LoginRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Nombre) || string.IsNullOrWhiteSpace(request.Password))
        {
            return BadRequest(new { message = "Los campos nombre y password son obligatorios" });
        }

        var nombre = _authService.Authenticate(request.Nombre, request.Password);

        if (nombre == null)
        {
            return Unauthorized(new { message = "Credenciales inválidas" });
        }

        return Ok(new { nombre });
    }
}
