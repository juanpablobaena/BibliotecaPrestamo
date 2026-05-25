using BibliotecaPrestamos.API.Models.DTOs;
using BibliotecaPrestamos.API.Repositories;

namespace BibliotecaPrestamos.API.Services;

public class InformesService : IInformesService
{
    private readonly IPrestamoRepository _prestamoRepository;

    public InformesService(IPrestamoRepository prestamoRepository)
    {
        _prestamoRepository = prestamoRepository;
    }

    public List<PrestamoVigenteResponse> GetPrestamosVigentes()
    {
        return _prestamoRepository.GetVigentes();
    }
}
