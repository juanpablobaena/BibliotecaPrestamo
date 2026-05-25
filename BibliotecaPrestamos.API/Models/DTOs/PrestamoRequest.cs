namespace BibliotecaPrestamos.API.Models.DTOs;

public class PrestamoRequest
{
    public string Documento { get; set; } = string.Empty;
    public string CodigoLibro { get; set; } = string.Empty;
    public DateTime FechaPrestamo { get; set; }
    public DateTime? FechaDevolucion { get; set; }
}
