using BibliotecaPrestamos.API.Models;
using BibliotecaPrestamos.API.Models.DTOs;
using BibliotecaPrestamos.API.Repositories;

namespace BibliotecaPrestamos.API.Services;

public class SuscriptoresService : ISuscriptoresService
{
    private readonly ISuscriptorRepository _suscriptorRepository;
    private readonly IPrestamoRepository _prestamoRepository;

    public SuscriptoresService(ISuscriptorRepository suscriptorRepository, IPrestamoRepository prestamoRepository)
    {
        _suscriptorRepository = suscriptorRepository;
        _prestamoRepository = prestamoRepository;
    }

    public ApiResponse<List<Suscriptor>> GetAll()
    {
        var suscriptores = _suscriptorRepository.GetAll();
        return new ApiResponse<List<Suscriptor>>
        {
            Success = true,
            Message = "Suscriptores obtenidos exitosamente",
            Data = suscriptores
        };
    }

    public ApiResponse<Suscriptor> GetByDocumento(string documento)
    {
        var suscriptor = _suscriptorRepository.GetByDocumento(documento);

        if (suscriptor == null)
        {
            return new ApiResponse<Suscriptor>
            {
                Success = false,
                Message = "El suscriptor no fue encontrado"
            };
        }

        return new ApiResponse<Suscriptor>
        {
            Success = true,
            Message = "Suscriptor obtenido exitosamente",
            Data = suscriptor
        };
    }

    public ApiResponse<Suscriptor> Create(SuscriptorRequest request)
    {
        var validationError = ValidateRequest(request);
        if (validationError != null)
        {
            return new ApiResponse<Suscriptor>
            {
                Success = false,
                Message = validationError
            };
        }

        var existing = _suscriptorRepository.GetByDocumento(request.Documento);
        if (existing != null)
        {
            return new ApiResponse<Suscriptor>
            {
                Success = false,
                Message = $"El suscriptor con documento '{request.Documento}' ya está registrado"
            };
        }

        var suscriptor = new Suscriptor
        {
            Documento = request.Documento,
            Nombre = request.Nombre,
            Direccion = request.Direccion
        };

        _suscriptorRepository.Insert(suscriptor);

        return new ApiResponse<Suscriptor>
        {
            Success = true,
            Message = "Suscriptor agregado exitosamente",
            Data = suscriptor
        };
    }

    public ApiResponse<Suscriptor> Update(string documento, SuscriptorRequest request)
    {
        var validationError = ValidateUpdateRequest(request);
        if (validationError != null)
        {
            return new ApiResponse<Suscriptor>
            {
                Success = false,
                Message = validationError
            };
        }

        var existing = _suscriptorRepository.GetByDocumento(documento);
        if (existing == null)
        {
            return new ApiResponse<Suscriptor>
            {
                Success = false,
                Message = "El suscriptor no fue encontrado"
            };
        }

        existing.Nombre = request.Nombre;
        existing.Direccion = request.Direccion;

        _suscriptorRepository.Update(existing);

        return new ApiResponse<Suscriptor>
        {
            Success = true,
            Message = "Suscriptor actualizado exitosamente",
            Data = existing
        };
    }

    public ApiResponse<object> Delete(string documento)
    {
        var existing = _suscriptorRepository.GetByDocumento(documento);
        if (existing == null)
        {
            return new ApiResponse<object>
            {
                Success = false,
                Message = "El suscriptor no fue encontrado"
            };
        }

        if (_prestamoRepository.ExistsBySuscriptor(documento))
        {
            return new ApiResponse<object>
            {
                Success = false,
                Message = "No se puede eliminar: existen préstamos asociados"
            };
        }

        _suscriptorRepository.Delete(documento);

        return new ApiResponse<object>
        {
            Success = true,
            Message = "Suscriptor eliminado exitosamente"
        };
    }

    private string? ValidateRequest(SuscriptorRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Documento))
        {
            return "El campo documento es obligatorio";
        }

        if (string.IsNullOrWhiteSpace(request.Nombre))
        {
            return "El campo nombre es obligatorio";
        }

        if (string.IsNullOrWhiteSpace(request.Direccion))
        {
            return "El campo direccion es obligatorio";
        }

        if (request.Documento.Length > 15)
        {
            return "El campo documento excede la longitud máxima de 15 caracteres";
        }

        if (request.Nombre.Length > 30)
        {
            return "El campo nombre excede la longitud máxima de 30 caracteres";
        }

        if (request.Direccion.Length > 30)
        {
            return "El campo direccion excede la longitud máxima de 30 caracteres";
        }

        return null;
    }

    private string? ValidateUpdateRequest(SuscriptorRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Nombre))
        {
            return "El campo nombre es obligatorio";
        }

        if (string.IsNullOrWhiteSpace(request.Direccion))
        {
            return "El campo direccion es obligatorio";
        }

        if (request.Nombre.Length > 30)
        {
            return "El campo nombre excede la longitud máxima de 30 caracteres";
        }

        if (request.Direccion.Length > 30)
        {
            return "El campo direccion excede la longitud máxima de 30 caracteres";
        }

        return null;
    }
}
