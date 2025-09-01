using FluentNHibernate.Conventions;
using FluentNHibernate.Conventions.Instances;
using Clientes.Domain.Basis;

namespace Clientes.Persistense.Conventions;

public class SoftDeleteConvention : IClassConvention
{
    public void Apply(IClassInstance instance)
    {
        if (typeof(BaseTable).IsAssignableFrom(instance.EntityType))
        {
            instance.DynamicUpdate();
        }
    }
}