using BibliotecaPrestamos.API.Models;
using BibliotecaPrestamos.API.Models.DTOs;

namespace BibliotecaPrestamos.API.Services;

public interface ISuscriptoresService
{
    ApiResponse<List<Suscriptor>> GetAll();
    ApiResponse<Suscriptor> GetByDocumento(string documento);
    ApiResponse<Suscriptor> Create(SuscriptorRequest request);
    ApiResponse<Suscriptor> Update(string documento, SuscriptorRequest request);
    ApiResponse<object> Delete(string documento);
}
