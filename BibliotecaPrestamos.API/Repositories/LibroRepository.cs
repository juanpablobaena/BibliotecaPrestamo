using BibliotecaPrestamos.API.Data;
using BibliotecaPrestamos.API.Models;
using Microsoft.Data.Sqlite;

namespace BibliotecaPrestamos.API.Repositories;

public class LibroRepository : ILibroRepository
{
    private readonly DatabaseContext _context;

    public LibroRepository(DatabaseContext context)
    {
        _context = context;
    }

    public List<Libro> GetAll()
    {
        var libros = new List<Libro>();
        using var connection = _context.GetConnection();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT codigo, titulo, autor FROM libros ORDER BY codigo ASC";

        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            libros.Add(new Libro
            {
                Codigo = reader.GetString(0),
                Titulo = reader.GetString(1),
                Autor = reader.GetString(2)
            });
        }

        return libros;
    }

    public Libro? GetByCodigo(string codigo)
    {
        using var connection = _context.GetConnection();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT codigo, titulo, autor FROM libros WHERE codigo = @codigo";
        command.Parameters.AddWithValue("@codigo", codigo);

        using var reader = command.ExecuteReader();
        if (reader.Read())
        {
            return new Libro
            {
                Codigo = reader.GetString(0),
                Titulo = reader.GetString(1),
                Autor = reader.GetString(2)
            };
        }

        return null;
    }

    public void Insert(Libro libro)
    {
        using var connection = _context.GetConnection();
        using var command = connection.CreateCommand();
        command.CommandText = "INSERT INTO libros (codigo, titulo, autor) VALUES (@codigo, @titulo, @autor)";
        command.Parameters.AddWithValue("@codigo", libro.Codigo);
        command.Parameters.AddWithValue("@titulo", libro.Titulo);
        command.Parameters.AddWithValue("@autor", libro.Autor);

        command.ExecuteNonQuery();
    }

    public void Update(Libro libro)
    {
        using var connection = _context.GetConnection();
        using var command = connection.CreateCommand();
        command.CommandText = "UPDATE libros SET titulo = @titulo, autor = @autor WHERE codigo = @codigo";
        command.Parameters.AddWithValue("@codigo", libro.Codigo);
        command.Parameters.AddWithValue("@titulo", libro.Titulo);
        command.Parameters.AddWithValue("@autor", libro.Autor);

        command.ExecuteNonQuery();
    }

    public void Delete(string codigo)
    {
        using var connection = _context.GetConnection();
        using var command = connection.CreateCommand();
        command.CommandText = "DELETE FROM libros WHERE codigo = @codigo";
        command.Parameters.AddWithValue("@codigo", codigo);

        command.ExecuteNonQuery();
    }
}
