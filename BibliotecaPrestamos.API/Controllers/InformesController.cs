using BibliotecaPrestamos.API.Models.DTOs;
using BibliotecaPrestamos.API.Services;
using Microsoft.AspNetCore.Mvc;

namespace BibliotecaPrestamos.API.Controllers;

[ApiController]
[Route("api/informes")]
public class InformesController : ControllerBase
{
    private readonly IInformesService _informesService;

    public InformesController(IInformesService informesService)
    {
        _informesService = informesService;
    }

    [HttpGet("prestamos-vigentes")]
    public IActionResult GetPrestamosVigentes()
    {
        var prestamosVigentes = _informesService.GetPrestamosVigentes();
        return Ok(prestamosVigentes);
    }
}
