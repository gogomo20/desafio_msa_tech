using NHibernate.Event;
using Clientes.Domain.Basis;

namespace Clientes.Persistense.Listeners;

public class AuditUpdateInsertListener : IPreUpdateEventListener
{
    public Task<bool> OnPreUpdateAsync(PreUpdateEvent @event, CancellationToken cancellationToken)
    {
        return Task.FromResult(OnPreUpdate(@event));
    }

    public bool OnPreUpdate(PreUpdateEvent @event)
    {
        if (@event.Entity is BaseTable entity)
        {
            entity.AtualizadoEm = DateTime.UtcNow;
            Set(@event.Persister, @event.State, "AtualizadoEm", entity.CriadoEm);
        }

        return false;
    }
    private void Set(NHibernate.Persister.Entity.IEntityPersister persister, object[] state, string propertyName, object value)
    {
        var index = Array.IndexOf(persister.PropertyNames, propertyName);
        if (index >= 0)
            state[index] = value;
    }
}