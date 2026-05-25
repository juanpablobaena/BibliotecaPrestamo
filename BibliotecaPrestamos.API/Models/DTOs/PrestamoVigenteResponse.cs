namespace BibliotecaPrestamos.API.Models.DTOs;

public class PrestamoVigenteResponse
{
    public string NombreSuscriptor { get; set; } = string.Empty;
    public string TituloLibro { get; set; } = string.Empty;
    public string FechaPrestamo { get; set; } = string.Empty;
}
