using BibliotecaPrestamos.API.Repositories;

namespace BibliotecaPrestamos.API.Services;

public class AuthService : IAuthService
{
    private readonly IUsuarioRepository _usuarioRepository;

    public AuthService(IUsuarioRepository usuarioRepository)
    {
        _usuarioRepository = usuarioRepository;
    }

    public string? Authenticate(string nombre, string password)
    {
        var usuario = _usuarioRepository.GetByNombre(nombre);

        if (usuario == null || usuario.Password != password)
        {
            return null;
        }

        return usuario.Nombre;
    }
}
