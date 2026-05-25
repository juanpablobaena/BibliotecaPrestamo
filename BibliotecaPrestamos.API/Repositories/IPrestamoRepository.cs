using BibliotecaPrestamos.API.Models;
using BibliotecaPrestamos.API.Models.DTOs;

namespace BibliotecaPrestamos.API.Repositories;

public interface IPrestamoRepository
{
    List<Prestamo> GetAll();
    void Insert(Prestamo prestamo);
    void Update(Prestamo prestamo);
    void Delete(Prestamo prestamo);
    List<PrestamoVigenteResponse> GetVigentes();
    bool ExistsBySuscriptor(string documento);
    bool ExistsByLibro(string codigoLibro);
    bool ExistsByCodigoLibroAndFechaPrestamo(string codigoLibro, DateTime fechaPrestamo);
}
