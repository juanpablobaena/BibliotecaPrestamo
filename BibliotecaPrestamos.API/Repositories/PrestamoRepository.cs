using System.Globalization;
using BibliotecaPrestamos.API.Data;
using BibliotecaPrestamos.API.Models;
using BibliotecaPrestamos.API.Models.DTOs;
using Microsoft.Data.Sqlite;

namespace BibliotecaPrestamos.API.Repositories;

public class PrestamoRepository : IPrestamoRepository
{
    private readonly DatabaseContext _context;

    public PrestamoRepository(DatabaseContext context)
    {
        _context = context;
    }

    public List<Prestamo> GetAll()
    {
        var prestamos = new List<Prestamo>();
        using var connection = _context.GetConnection();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT documento, codigolibro, fechaprestamo, fechadevolucion FROM prestamos";

        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            prestamos.Add(new Prestamo
            {
                Documento = reader.GetString(0),
                CodigoLibro = reader.GetString(1),
                FechaPrestamo = DateTime.ParseExact(reader.GetString(2), "yyyy-MM-dd", CultureInfo.InvariantCulture),
                FechaDevolucion = reader.IsDBNull(3) ? null : DateTime.ParseExact(reader.GetString(3), "yyyy-MM-dd", CultureInfo.InvariantCulture)
            });
        }

        return prestamos;
    }

    public void Insert(Prestamo prestamo)
    {
        using var connection = _context.GetConnection();
        using var command = connection.CreateCommand();
        command.CommandText = @"INSERT INTO prestamos (documento, codigolibro, fechaprestamo, fechadevolucion) 
                               VALUES (@documento, @codigolibro, @fechaprestamo, @fechadevolucion)";
        command.Parameters.AddWithValue("@documento", prestamo.Documento);
        command.Parameters.AddWithValue("@codigolibro", prestamo.CodigoLibro);
        command.Parameters.AddWithValue("@fechaprestamo", prestamo.FechaPrestamo.ToString("yyyy-MM-dd"));
        command.Parameters.AddWithValue("@fechadevolucion",
            prestamo.FechaDevolucion.HasValue
                ? prestamo.FechaDevolucion.Value.ToString("yyyy-MM-dd")
                : (object)DBNull.Value);

        command.ExecuteNonQuery();
    }

    public void Update(Prestamo prestamo)
    {
        using var connection = _context.GetConnection();
        using var command = connection.CreateCommand();
        command.CommandText = @"UPDATE prestamos 
                               SET fechadevolucion = @fechadevolucion 
                               WHERE documento = @documento 
                               AND codigolibro = @codigolibro 
                               AND fechaprestamo = @fechaprestamo";
        command.Parameters.AddWithValue("@documento", prestamo.Documento);
        command.Parameters.AddWithValue("@codigolibro", prestamo.CodigoLibro);
        command.Parameters.AddWithValue("@fechaprestamo", prestamo.FechaPrestamo.ToString("yyyy-MM-dd"));
        command.Parameters.AddWithValue("@fechadevolucion",
            prestamo.FechaDevolucion.HasValue
                ? prestamo.FechaDevolucion.Value.ToString("yyyy-MM-dd")
                : (object)DBNull.Value);

        command.ExecuteNonQuery();
    }

    public void Delete(Prestamo prestamo)
    {
        using var connection = _context.GetConnection();
        using var command = connection.CreateCommand();
        command.CommandText = @"DELETE FROM prestamos 
                               WHERE documento = @documento 
                               AND codigolibro = @codigolibro 
                               AND fechaprestamo = @fechaprestamo";
        command.Parameters.AddWithValue("@documento", prestamo.Documento);
        command.Parameters.AddWithValue("@codigolibro", prestamo.CodigoLibro);
        command.Parameters.AddWithValue("@fechaprestamo", prestamo.FechaPrestamo.ToString("yyyy-MM-dd"));

        command.ExecuteNonQuery();
    }

    public List<PrestamoVigenteResponse> GetVigentes()
    {
        var vigentes = new List<PrestamoVigenteResponse>();
        using var connection = _context.GetConnection();
        using var command = connection.CreateCommand();
        command.CommandText = @"SELECT s.nombre, l.titulo, p.fechaprestamo 
                               FROM prestamos p
                               INNER JOIN suscriptores s ON p.documento = s.documento
                               INNER JOIN libros l ON p.codigolibro = l.codigo
                               WHERE p.fechadevolucion IS NULL
                               ORDER BY p.fechaprestamo DESC";

        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            var fechaPrestamo = DateTime.ParseExact(reader.GetString(2), "yyyy-MM-dd", CultureInfo.InvariantCulture);
            vigentes.Add(new PrestamoVigenteResponse
            {
                NombreSuscriptor = reader.GetString(0),
                TituloLibro = reader.GetString(1),
                FechaPrestamo = fechaPrestamo.ToString("dd/MM/yyyy")
            });
        }

        return vigentes;
    }

    public bool ExistsBySuscriptor(string documento)
    {
        using var connection = _context.GetConnection();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT COUNT(1) FROM prestamos WHERE documento = @documento";
        command.Parameters.AddWithValue("@documento", documento);

        var count = Convert.ToInt64(command.ExecuteScalar());
        return count > 0;
    }

    public bool ExistsByLibro(string codigoLibro)
    {
        using var connection = _context.GetConnection();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT COUNT(1) FROM prestamos WHERE codigolibro = @codigolibro";
        command.Parameters.AddWithValue("@codigolibro", codigoLibro);

        var count = Convert.ToInt64(command.ExecuteScalar());
        return count > 0;
    }

    public bool ExistsByCodigoLibroAndFechaPrestamo(string codigoLibro, DateTime fechaPrestamo)
    {
        using var connection = _context.GetConnection();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT COUNT(1) FROM prestamos WHERE codigolibro = @codigolibro AND fechaprestamo = @fechaprestamo";
        command.Parameters.AddWithValue("@codigolibro", codigoLibro);
        command.Parameters.AddWithValue("@fechaprestamo", fechaPrestamo.ToString("yyyy-MM-dd"));

        var count = Convert.ToInt64(command.ExecuteScalar());
        return count > 0;
    }
}
