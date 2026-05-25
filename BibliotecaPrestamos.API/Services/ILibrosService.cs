using BibliotecaPrestamos.API.Models;
using BibliotecaPrestamos.API.Models.DTOs;

namespace BibliotecaPrestamos.API.Services;

public interface ILibrosService
{
    List<Libro> GetAll();
    Libro? GetByCodigo(string codigo);
    ApiResponse<Libro> Insert(LibroRequest request);
    ApiResponse<Libro> Update(string codigo, LibroRequest request);
    ApiResponse<object> Delete(string codigo);
}
