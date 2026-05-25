using BibliotecaPrestamos.API.Models;

namespace BibliotecaPrestamos.API.Repositories;

public interface ILibroRepository
{
    List<Libro> GetAll();
    Libro? GetByCodigo(string codigo);
    void Insert(Libro libro);
    void Update(Libro libro);
    void Delete(string codigo);
}
