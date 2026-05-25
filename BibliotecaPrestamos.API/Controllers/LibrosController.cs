using BibliotecaPrestamos.API.Models.DTOs;
using BibliotecaPrestamos.API.Services;
using Microsoft.AspNetCore.Mvc;

namespace BibliotecaPrestamos.API.Controllers;

[ApiController]
[Route("api/libros")]
public class LibrosController : ControllerBase
{
    private readonly ILibrosService _librosService;

    public LibrosController(ILibrosService librosService)
    {
        _librosService = librosService;
    }

    [HttpGet]
    public IActionResult GetAll()
    {
        var libros = _librosService.GetAll();
        return Ok(new ApiResponse<object> { Success = true, Message = "OK", Data = libros });
    }

    [HttpGet("{codigo}")]
    public IActionResult GetByCodigo(string codigo)
    {
        if (string.IsNullOrWhiteSpace(codigo))
        {
            return BadRequest(new ApiResponse<object>
            {
                Success = false,
                Message = "El código es obligatorio"
            });
        }

        var libro = _librosService.GetByCodigo(codigo);
        if (libro == null)
        {
            return NotFound(new ApiResponse<object>
            {
                Success = false,
                Message = "El libro no fue encontrado"
            });
        }

        return Ok(new ApiResponse<object> { Success = true, Message = "OK", Data = libro });
    }

    [HttpPost]
    public IActionResult Insert([FromBody] LibroRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Codigo))
        {
            return BadRequest(new ApiResponse<object>
            {
                Success = false,
                Message = "El código es obligatorio"
            });
        }

        if (request.Codigo.Length > 6)
        {
            return BadRequest(new ApiResponse<object>
            {
                Success = false,
                Message = "El código no puede exceder 6 caracteres"
            });
        }

        var result = _librosService.Insert(request);

        if (!result.Success)
        {
            if (result.Message.Contains("ya está registrado"))
            {
                return Conflict(new ApiResponse<object> { Success = false, Message = result.Message });
            }

            return BadRequest(new ApiResponse<object> { Success = false, Message = result.Message });
        }

        return Created($"/api/libros/{result.Data!.Codigo}", new ApiResponse<object>
        {
            Success = true,
            Message = result.Message,
            Data = result.Data
        });
    }

    [HttpPut("{codigo}")]
    public IActionResult Update(string codigo, [FromBody] LibroRequest request)
    {
        var result = _librosService.Update(codigo, request);

        if (!result.Success)
        {
            if (result.Message.Contains("no fue encontrado"))
            {
                return NotFound(new ApiResponse<object> { Success = false, Message = result.Message });
            }

            return BadRequest(new ApiResponse<object> { Success = false, Message = result.Message });
        }

        return Ok(new ApiResponse<object>
        {
            Success = true,
            Message = result.Message,
            Data = result.Data
        });
    }

    [HttpDelete("{codigo}")]
    public IActionResult Delete(string codigo)
    {
        var result = _librosService.Delete(codigo);

        if (!result.Success)
        {
            if (result.Message.Contains("no fue encontrado"))
            {
                return NotFound(new ApiResponse<object> { Success = false, Message = result.Message });
            }

            if (result.Message.Contains("préstamos asociados"))
            {
                return Conflict(new ApiResponse<object> { Success = false, Message = result.Message });
            }

            return BadRequest(new ApiResponse<object> { Success = false, Message = result.Message });
        }

        return Ok(new ApiResponse<object>
        {
            Success = true,
            Message = result.Message
        });
    }
}
