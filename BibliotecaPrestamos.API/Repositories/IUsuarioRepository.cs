using BibliotecaPrestamos.API.Models;

namespace BibliotecaPrestamos.API.Repositories;

public interface IUsuarioRepository
{
    Usuario? GetByNombre(string nombre);
}
