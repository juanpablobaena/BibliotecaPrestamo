using BibliotecaPrestamos.API.Models.DTOs;

namespace BibliotecaPrestamos.API.Services;

public interface IInformesService
{
    List<PrestamoVigenteResponse> GetPrestamosVigentes();
}
