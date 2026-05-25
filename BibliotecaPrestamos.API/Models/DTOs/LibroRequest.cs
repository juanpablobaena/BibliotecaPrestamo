namespace BibliotecaPrestamos.API.Models.DTOs;

public class LibroRequest
{
    public string Codigo { get; set; } = string.Empty;
    public string Titulo { get; set; } = string.Empty;
    public string Autor { get; set; } = string.Empty;
}
