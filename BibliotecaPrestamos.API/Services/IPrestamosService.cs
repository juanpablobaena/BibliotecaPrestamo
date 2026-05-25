using BibliotecaPrestamos.API.Models;
using BibliotecaPrestamos.API.Models.DTOs;

namespace BibliotecaPrestamos.API.Services;

public interface IPrestamosService
{
    ApiResponse<List<Prestamo>> GetAll();
    ApiResponse<Prestamo> Insert(PrestamoRequest request);
    ApiResponse<Prestamo> Update(PrestamoRequest request);
    ApiResponse<object> Delete(PrestamoRequest request);
}
