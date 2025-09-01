using NHibernate;
using Clientes.Persistense.Persistense.Repository.Clientes;
using ISession = NHibernate.ISession;

namespace Clientes.Persistense.Persistense.Repository;

public class UnitOfWork : IUnitOfWork
{
    public IClienteRepository ClienteRepository { get; set; }
    private readonly ISession _session;
    private ITransaction? _transaction;

    public UnitOfWork(IClienteRepository clienteRepository, ISession session)
    {
        ClienteRepository = clienteRepository;
        _session = session;
    }

    public void BeginTransaction()
    {
        _transaction = _session.BeginTransaction();
    }
    public void Commit()
    {
        if (_transaction == null)
            throw new InvalidOperationException("A transação não foi iniciada");
        _transaction.Commit();
    }

    public async Task CommitAsync()
    {
        if (_transaction == null)
            throw new InvalidOperationException("A transação não foi iniciada");
        await _transaction.CommitAsync();
    }
}