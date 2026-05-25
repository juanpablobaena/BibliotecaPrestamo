namespace BibliotecaPrestamos.API.Services;

public interface IAuthService
{
    string? Authenticate(string nombre, string password);
}
