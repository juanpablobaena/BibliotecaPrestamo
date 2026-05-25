using BibliotecaPrestamos.API.Data;
using BibliotecaPrestamos.API.Models;
using Microsoft.Data.Sqlite;

namespace BibliotecaPrestamos.API.Repositories;

public class UsuarioRepository : IUsuarioRepository
{
    private readonly DatabaseContext _context;

    public UsuarioRepository(DatabaseContext context)
    {
        _context = context;
    }

    public Usuario? GetByNombre(string nombre)
    {
        using var connection = _context.GetConnection();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT nombre, password FROM usuarios WHERE nombre = @nombre";
        command.Parameters.AddWithValue("@nombre", nombre);

        using var reader = command.ExecuteReader();
        if (reader.Read())
        {
            return new Usuario
            {
                Nombre = reader.GetString(0),
                Password = reader.GetString(1)
            };
        }

        return null;
    }
}
