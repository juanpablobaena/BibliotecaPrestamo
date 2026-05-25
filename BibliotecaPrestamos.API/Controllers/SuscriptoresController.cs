using BibliotecaPrestamos.API.Models.DTOs;
using BibliotecaPrestamos.API.Services;
using Microsoft.AspNetCore.Mvc;

namespace BibliotecaPrestamos.API.Controllers;

[ApiController]
[Route("api/suscriptores")]
public class SuscriptoresController : ControllerBase
{
    private readonly ISuscriptoresService _suscriptoresService;

    public SuscriptoresController(ISuscriptoresService suscriptoresService)
    {
        _suscriptoresService = suscriptoresService;
    }

    [HttpGet]
    public IActionResult GetAll()
    {
        var result = _suscriptoresService.GetAll();
        return Ok(result);
    }

    [HttpGet("{documento}")]
    public IActionResult GetByDocumento(string documento)
    {
        var result = _suscriptoresService.GetByDocumento(documento);

        if (!result.Success)
        {
            return NotFound(result);
        }

        return Ok(result);
    }

    [HttpPost]
    public IActionResult Create([FromBody] SuscriptorRequest request)
    {
        var result = _suscriptoresService.Create(request);

        if (!result.Success)
        {
            if (result.Message.Contains("ya está registrado"))
            {
                return Conflict(result);
            }
            return BadRequest(result);
        }

        return StatusCode(201, result);
    }

    [HttpPut("{documento}")]
    public IActionResult Update(string documento, [FromBody] SuscriptorRequest request)
    {
        var result = _suscriptoresService.Update(documento, request);

        if (!result.Success)
        {
            if (result.Message.Contains("no fue encontrado"))
            {
                return NotFound(result);
            }
            return BadRequest(result);
        }

        return Ok(result);
    }

    [HttpDelete("{documento}")]
    public IActionResult Delete(string documento)
    {
        var result = _suscriptoresService.Delete(documento);

        if (!result.Success)
        {
            if (result.Message.Contains("no fue encontrado"))
            {
                return NotFound(result);
            }
            if (result.Message.Contains("No se puede eliminar"))
            {
                return Conflict(result);
            }
            return BadRequest(result);
        }

        return Ok(result);
    }
}
