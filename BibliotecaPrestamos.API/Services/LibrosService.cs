using BibliotecaPrestamos.API.Models;
using BibliotecaPrestamos.API.Models.DTOs;
using BibliotecaPrestamos.API.Repositories;

namespace BibliotecaPrestamos.API.Services;

public class LibrosService : ILibrosService
{
    private readonly ILibroRepository _libroRepository;
    private readonly IPrestamoRepository _prestamoRepository;

    public LibrosService(ILibroRepository libroRepository, IPrestamoRepository prestamoRepository)
    {
        _libroRepository = libroRepository;
        _prestamoRepository = prestamoRepository;
    }

    public List<Libro> GetAll()
    {
        return _libroRepository.GetAll();
    }

    public Libro? GetByCodigo(string codigo)
    {
        return _libroRepository.GetByCodigo(codigo);
    }

    public ApiResponse<Libro> Insert(LibroRequest request)
    {
        var validationError = ValidateRequest(request);
        if (validationError != null)
        {
            return new ApiResponse<Libro> { Success = false, Message = validationError };
        }

        var existing = _libroRepository.GetByCodigo(request.Codigo);
        if (existing != null)
        {
            return new ApiResponse<Libro>
            {
                Success = false,
                Message = $"El libro con código '{request.Codigo}' ya está registrado"
            };
        }

        var libro = new Libro
        {
            Codigo = request.Codigo,
            Titulo = request.Titulo,
            Autor = request.Autor
        };

        _libroRepository.Insert(libro);

        return new ApiResponse<Libro>
        {
            Success = true,
            Message = "El libro fue agregado exitosamente",
            Data = libro
        };
    }

    public ApiResponse<Libro> Update(string codigo, LibroRequest request)
    {
        var validationError = ValidateRequest(request, isUpdate: true);
        if (validationError != null)
        {
            return new ApiResponse<Libro> { Success = false, Message = validationError };
        }

        var existing = _libroRepository.GetByCodigo(codigo);
        if (existing == null)
        {
            return new ApiResponse<Libro>
            {
                Success = false,
                Message = "El libro no fue encontrado"
            };
        }

        existing.Titulo = request.Titulo;
        existing.Autor = request.Autor;

        _libroRepository.Update(existing);

        return new ApiResponse<Libro>
        {
            Success = true,
            Message = "El libro fue actualizado exitosamente",
            Data = existing
        };
    }

    public ApiResponse<object> Delete(string codigo)
    {
        var existing = _libroRepository.GetByCodigo(codigo);
        if (existing == null)
        {
            return new ApiResponse<object>
            {
                Success = false,
                Message = "El libro no fue encontrado"
            };
        }

        if (_prestamoRepository.ExistsByLibro(codigo))
        {
            return new ApiResponse<object>
            {
                Success = false,
                Message = "No se puede eliminar: existen préstamos asociados"
            };
        }

        _libroRepository.Delete(codigo);

        return new ApiResponse<object>
        {
            Success = true,
            Message = "El libro fue eliminado exitosamente"
        };
    }

    private string? ValidateRequest(LibroRequest request, bool isUpdate = false)
    {
        if (!isUpdate)
        {
            if (string.IsNullOrWhiteSpace(request.Codigo))
            {
                return "El código es obligatorio";
            }

            if (request.Codigo.Length > 6)
            {
                return "El código no puede exceder 6 caracteres";
            }
        }

        if (string.IsNullOrWhiteSpace(request.Titulo))
        {
            return "El campo título es obligatorio";
        }

        if (request.Titulo.Length > 40)
        {
            return "El campo título excede la longitud máxima de 40 caracteres";
        }

        if (string.IsNullOrWhiteSpace(request.Autor))
        {
            return "El campo autor es obligatorio";
        }

        if (request.Autor.Length > 80)
        {
            return "El campo autor excede la longitud máxima de 80 caracteres";
        }

        return null;
    }
}
