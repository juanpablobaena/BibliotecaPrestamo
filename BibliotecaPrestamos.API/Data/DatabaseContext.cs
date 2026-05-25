using Microsoft.Data.Sqlite;

namespace BibliotecaPrestamos.API.Data;

public class DatabaseContext : IDisposable
{
    private readonly string _connectionString;

    public DatabaseContext(string connectionString)
    {
        _connectionString = connectionString;
    }

    public string ConnectionString => _connectionString;

    public SqliteConnection GetConnection()
    {
        var connection = new SqliteConnection(_connectionString);
        connection.Open();
        return connection;
    }

    public void CloseConnection(CancellationToken cancellationToken = default)
    {
    }

    public void ForceClose()
    {
    }

    public void Dispose()
    {
    }
}
