using BibliotecaPrestamos.API.Data;
using BibliotecaPrestamos.API.Models;
using Microsoft.Data.Sqlite;

namespace BibliotecaPrestamos.API.Repositories;

public class SuscriptorRepository : ISuscriptorRepository
{
    private readonly DatabaseContext _context;

    public SuscriptorRepository(DatabaseContext context)
    {
        _context = context;
    }

    public List<Suscriptor> GetAll()
    {
        var suscriptores = new List<Suscriptor>();
        using var connection = _context.GetConnection();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT documento, nombre, direccion FROM suscriptores";

        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            suscriptores.Add(new Suscriptor
            {
                Documento = reader.GetString(0),
                Nombre = reader.GetString(1),
                Direccion = reader.GetString(2)
            });
        }

        return suscriptores;
    }

    public Suscriptor? GetByDocumento(string documento)
    {
        using var connection = _context.GetConnection();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT documento, nombre, direccion FROM suscriptores WHERE documento = @documento";
        command.Parameters.AddWithValue("@documento", documento);

        using var reader = command.ExecuteReader();
        if (reader.Read())
        {
            return new Suscriptor
            {
                Documento = reader.GetString(0),
                Nombre = reader.GetString(1),
                Direccion = reader.GetString(2)
            };
        }

        return null;
    }

    public void Insert(Suscriptor suscriptor)
    {
        using var connection = _context.GetConnection();
        using var command = connection.CreateCommand();
        command.CommandText = "INSERT INTO suscriptores (documento, nombre, direccion) VALUES (@documento, @nombre, @direccion)";
        command.Parameters.AddWithValue("@documento", suscriptor.Documento);
        command.Parameters.AddWithValue("@nombre", suscriptor.Nombre);
        command.Parameters.AddWithValue("@direccion", suscriptor.Direccion);

        command.ExecuteNonQuery();
    }

    public void Update(Suscriptor suscriptor)
    {
        using var connection = _context.GetConnection();
        using var command = connection.CreateCommand();
        command.CommandText = "UPDATE suscriptores SET nombre = @nombre, direccion = @direccion WHERE documento = @documento";
        command.Parameters.AddWithValue("@documento", suscriptor.Documento);
        command.Parameters.AddWithValue("@nombre", suscriptor.Nombre);
        command.Parameters.AddWithValue("@direccion", suscriptor.Direccion);

        command.ExecuteNonQuery();
    }

    public void Delete(string documento)
    {
        using var connection = _context.GetConnection();
        using var command = connection.CreateCommand();
        command.CommandText = "DELETE FROM suscriptores WHERE documento = @documento";
        command.Parameters.AddWithValue("@documento", documento);

        command.ExecuteNonQuery();
    }
}
