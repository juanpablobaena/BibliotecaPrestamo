namespace BibliotecaPrestamos.API.Models.DTOs;

public class SuscriptorRequest
{
    public string Documento { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public string Direccion { get; set; } = string.Empty;
}
