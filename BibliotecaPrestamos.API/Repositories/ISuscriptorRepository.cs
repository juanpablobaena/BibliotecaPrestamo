using BibliotecaPrestamos.API.Models;

namespace BibliotecaPrestamos.API.Repositories;

public interface ISuscriptorRepository
{
    List<Suscriptor> GetAll();
    Suscriptor? GetByDocumento(string documento);
    void Insert(Suscriptor suscriptor);
    void Update(Suscriptor suscriptor);
    void Delete(string documento);
}
