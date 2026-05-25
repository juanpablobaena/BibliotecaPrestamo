using BibliotecaPrestamos.API.Models;
using BibliotecaPrestamos.API.Models.DTOs;
using BibliotecaPrestamos.API.Repositories;

namespace BibliotecaPrestamos.API.Services;

public class PrestamosService : IPrestamosService
{
    private readonly IPrestamoRepository _prestamoRepository;
    private readonly ISuscriptorRepository _suscriptorRepository;
    private readonly ILibroRepository _libroRepository;

    public PrestamosService(
        IPrestamoRepository prestamoRepository,
        ISuscriptorRepository suscriptorRepository,
        ILibroRepository libroRepository)
    {
        _prestamoRepository = prestamoRepository;
        _suscriptorRepository = suscriptorRepository;
        _libroRepository = libroRepository;
    }

    public ApiResponse<List<Prestamo>> GetAll()
    {
        var prestamos = _prestamoRepository.GetAll();
        return new ApiResponse<List<Prestamo>>
        {
            Success = true,
            Message = "Préstamos obtenidos exitosamente",
            Data = prestamos
        };
    }

    public ApiResponse<Prestamo> Insert(PrestamoRequest request)
    {
        var validationError = ValidateRequest(request);
        if (validationError != null)
        {
            return new ApiResponse<Prestamo> { Success = false, Message = validationError };
        }

        var prestamo = new Prestamo
        {
            Documento = request.Documento,
            CodigoLibro = request.CodigoLibro,
            FechaPrestamo = request.FechaPrestamo,
            FechaDevolucion = request.FechaDevolucion
        };

        _prestamoRepository.Insert(prestamo);

        return new ApiResponse<Prestamo>
        {
            Success = true,
            Message = "El préstamo fue registrado exitosamente",
            Data = prestamo
        };
    }

    public ApiResponse<Prestamo> Update(PrestamoRequest request)
    {
        var validationError = ValidateRequest(request);
        if (validationError != null)
        {
            return new ApiResponse<Prestamo> { Success = false, Message = validationError };
        }

        var prestamo = new Prestamo
        {
            Documento = request.Documento,
            CodigoLibro = request.CodigoLibro,
            FechaPrestamo = request.FechaPrestamo,
            FechaDevolucion = request.FechaDevolucion
        };

        _prestamoRepository.Update(prestamo);

        return new ApiResponse<Prestamo>
        {
            Success = true,
            Message = "El préstamo fue actualizado exitosamente",
            Data = prestamo
        };
    }

    public ApiResponse<object> Delete(PrestamoRequest request)
    {
        var prestamo = new Prestamo
        {
            Documento = request.Documento,
            CodigoLibro = request.CodigoLibro,
            FechaPrestamo = request.FechaPrestamo,
            FechaDevolucion = request.FechaDevolucion
        };

        _prestamoRepository.Delete(prestamo);

        return new ApiResponse<object>
        {
            Success = true,
            Message = "El préstamo fue eliminado exitosamente"
        };
    }

    private string? ValidateRequest(PrestamoRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Documento))
        {
            return "El campo documento es obligatorio";
        }

        if (string.IsNullOrWhiteSpace(request.CodigoLibro))
        {
            return "El código del libro es obligatorio";
        }

        var suscriptor = _suscriptorRepository.GetByDocumento(request.Documento);
        if (suscriptor == null)
        {
            return "El suscriptor no está registrado";
        }

        var libro = _libroRepository.GetByCodigo(request.CodigoLibro);
        if (libro == null)
        {
            return "El libro no está registrado";
        }

        return null;
    }
}
