using NHibernate.Event;
using NHibernate.Mapping;
using Clientes.Domain.Basis;
using Array = System.Array;

namespace Clientes.Persistense.Listeners;

public class AuditInsertListener : IPreInsertEventListener
{
    public Task<bool> OnPreInsertAsync(PreInsertEvent @event, CancellationToken cancellationToken)
    {
        return Task.FromResult(OnPreInsert(@event));
    }

    public bool OnPreInsert(PreInsertEvent @event)
    {
        if (@event.Entity is BaseTable entity)
        {
            entity.CriadoEm = DateTime.UtcNow;
            Set(@event.Persister, @event.State, "CriadoEm", entity.CriadoEm);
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