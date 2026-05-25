using BibliotecaPrestamos.API.Models.DTOs;
using BibliotecaPrestamos.API.Services;
using Microsoft.AspNetCore.Mvc;

namespace BibliotecaPrestamos.API.Controllers;

[ApiController]
[Route("api/prestamos")]
public class PrestamosController : ControllerBase
{
    private readonly IPrestamosService _prestamosService;

    public PrestamosController(IPrestamosService prestamosService)
    {
        _prestamosService = prestamosService;
    }

    [HttpGet]
    public IActionResult GetAll()
    {
        var result = _prestamosService.GetAll();
        return Ok(result);
    }

    [HttpPost]
    public IActionResult Insert([FromBody] PrestamoRequest request)
    {
        var result = _prestamosService.Insert(request);

        if (!result.Success)
        {
            if (result.Message == "El registro ya existe")
            {
                return Conflict(result);
            }
            return BadRequest(result);
        }

        return StatusCode(201, result);
    }

    [HttpPut]
    public IActionResult Update([FromBody] PrestamoRequest request)
    {
        var result = _prestamosService.Update(request);

        if (!result.Success)
        {
            if (result.Message == "El registro ya existe")
            {
                return Conflict(result);
            }
            return BadRequest(result);
        }

        return Ok(result);
    }

    [HttpDelete]
    public IActionResult Delete([FromBody] PrestamoRequest request)
    {
        var result = _prestamosService.Delete(request);
        return Ok(result);
    }
}
