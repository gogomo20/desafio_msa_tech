using Clientes.Persistense.Persistense.Repository.Clientes;

namespace Clientes.Persistense.Persistense.Repository;

public interface IUnitOfWork
{
    IClienteRepository ClienteRepository { get; set; }
    void BeginTransaction();
    void Commit();
    Task CommitAsync();
}