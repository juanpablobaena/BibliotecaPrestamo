using Microsoft.Data.Sqlite;

namespace BibliotecaPrestamos.API.Data;

public class DatabaseInitializer
{
    private readonly string _connectionString;
    private readonly ILogger<DatabaseInitializer> _logger;

    public DatabaseInitializer(string connectionString, ILogger<DatabaseInitializer> logger)
    {
        _connectionString = connectionString;
        _logger = logger;
    }

    public void Initialize()
    {
        var dbPath = GetDatabasePath();

        if (File.Exists(dbPath))
        {
            _logger.LogInformation("Database already exists at {Path}. Skipping initialization.", dbPath);
            return;
        }

        _logger.LogInformation("Database not found. Creating and initializing at {Path}.", dbPath);

        using var connection = new SqliteConnection(_connectionString);
        connection.Open();

        using var transaction = connection.BeginTransaction();
        try
        {
            CreateTables(connection, transaction);
            InsertInitialData(connection, transaction);
            transaction.Commit();
            _logger.LogInformation("Database initialized successfully.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Database initialization failed. Rolling back.");
            transaction.Rollback();
            connection.Close();

            if (File.Exists(dbPath))
            {
                File.Delete(dbPath);
                _logger.LogInformation("Deleted incomplete database file at {Path}.", dbPath);
            }

            throw;
        }
    }

    private string GetDatabasePath()
    {
        var builder = new SqliteConnectionStringBuilder(_connectionString);
        return builder.DataSource;
    }

    private static void CreateTables(SqliteConnection connection, SqliteTransaction transaction)
    {
        var createUsuarios = @"
            CREATE TABLE IF NOT EXISTS usuarios (
                nombre VARCHAR(50) PRIMARY KEY,
                password VARCHAR(50) NOT NULL
            );";

        var createLibros = @"
            CREATE TABLE IF NOT EXISTS libros (
                codigo VARCHAR(6) PRIMARY KEY,
                titulo VARCHAR(40) NOT NULL,
                autor VARCHAR(80) NOT NULL
            );";

        var createSuscriptores = @"
            CREATE TABLE IF NOT EXISTS suscriptores (
                documento VARCHAR(15) PRIMARY KEY,
                nombre VARCHAR(30) NOT NULL,
                direccion VARCHAR(30) NOT NULL
            );";

        var createPrestamos = @"
            CREATE TABLE IF NOT EXISTS prestamos (
                documento VARCHAR(15) NOT NULL,
                codigolibro VARCHAR(6) NOT NULL,
                fechaprestamo DATE NOT NULL,
                fechadevolucion DATE,
                FOREIGN KEY (documento) REFERENCES suscriptores(documento),
                FOREIGN KEY (codigolibro) REFERENCES libros(codigo)
            );";

        ExecuteNonQuery(connection, transaction, createUsuarios);
        ExecuteNonQuery(connection, transaction, createLibros);
        ExecuteNonQuery(connection, transaction, createSuscriptores);
        ExecuteNonQuery(connection, transaction, createPrestamos);
    }

    private static void InsertInitialData(SqliteConnection connection, SqliteTransaction transaction)
    {
        ExecuteNonQuery(connection, transaction,
            "INSERT INTO usuarios (nombre, password) VALUES (@nombre, @password);",
            ("@nombre", "admin"),
            ("@password", "123456789"));

        var suscriptores = new[]
        {
            ("111", "Juan Perez", "Cra 1 #1-1"),
            ("222", "Luis Lopez", "Cra 2 #1-1"),
            ("333", "Ana Herrero", "Cra 3 #1-1")
        };

        foreach (var (documento, nombre, direccion) in suscriptores)
        {
            ExecuteNonQuery(connection, transaction,
                "INSERT INTO suscriptores (documento, nombre, direccion) VALUES (@documento, @nombre, @direccion);",
                ("@documento", documento),
                ("@nombre", nombre),
                ("@direccion", direccion));
        }

        var libros = new[]
        {
            ("1", "Cien años de soledad", "Gabriel García Márquez"),
            ("2", "María", "Jorge Isaacs"),
            ("25", "La Vorágine", "José Eustasio Rivera"),
            ("42", "La casa de las dos palmas", "Manuel Mejía Vallejo")
        };

        foreach (var (codigo, titulo, autor) in libros)
        {
            ExecuteNonQuery(connection, transaction,
                "INSERT INTO libros (codigo, titulo, autor) VALUES (@codigo, @titulo, @autor);",
                ("@codigo", codigo),
                ("@titulo", titulo),
                ("@autor", autor));
        }

        var prestamos = new (string documento, string codigolibro, string fechaprestamo, string? fechadevolucion)[]
        {
            ("111", "1", "2019-08-10", "2019-08-12"),
            ("111", "1", "2019-08-15", null),
            ("222", "25", "2019-08-10", "2019-08-13"),
            ("222", "42", "2019-08-10", null),
            ("222", "25", "2019-08-15", null),
            ("333", "42", "2019-08-02", "2019-08-05"),
            ("222", "2", "2019-08-02", "2019-08-05")
        };

        foreach (var (documento, codigolibro, fechaprestamo, fechadevolucion) in prestamos)
        {
            using var cmd = connection.CreateCommand();
            cmd.Transaction = transaction;
            cmd.CommandText = "INSERT INTO prestamos (documento, codigolibro, fechaprestamo, fechadevolucion) VALUES (@documento, @codigolibro, @fechaprestamo, @fechadevolucion);";
            cmd.Parameters.AddWithValue("@documento", documento);
            cmd.Parameters.AddWithValue("@codigolibro", codigolibro);
            cmd.Parameters.AddWithValue("@fechaprestamo", fechaprestamo);
            cmd.Parameters.AddWithValue("@fechadevolucion", (object?)fechadevolucion ?? DBNull.Value);
            cmd.ExecuteNonQuery();
        }
    }

    private static void ExecuteNonQuery(SqliteConnection connection, SqliteTransaction transaction, string sql, params (string name, string value)[] parameters)
    {
        using var cmd = connection.CreateCommand();
        cmd.Transaction = transaction;
        cmd.CommandText = sql;

        foreach (var (name, value) in parameters)
        {
            cmd.Parameters.AddWithValue(name, value);
        }

        cmd.ExecuteNonQuery();
    }
}
