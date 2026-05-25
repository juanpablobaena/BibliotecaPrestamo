namespace BibliotecaPrestamos.API.Models.DTOs;

public class LoginResponse
{
    public string Token { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
}
