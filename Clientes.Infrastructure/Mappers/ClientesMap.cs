using FluentNHibernate.Mapping;
using Clientes.Domain.Entities;

namespace Clientes.Persistense.Mappers;

public class ClientesMap : ClassMap<Cliente>
{
    public ClientesMap()
    {
        Id(x => x.Id);
        Map(x => x.NomeFantasia)
            .Not
            .Nullable()
            .Length(255);
        Map(x => x.RazaoSocial)
            .Not.Nullable()
            .Length(255);
        Component(x => x.Cnpj, cpart =>
        {
            cpart.Map(x => x.Value).Column("Cnpj");
        });
        Map(x => x.Ativo)
            .Not.Nullable()
            .Default("true");
        Map(x => x.CriadoEm).Nullable();
        Map(x => x.AtualizadoEm).Nullable();
        Map(x => x.EhDeletado)
            .Not.Nullable()
            .Default("false");
        Table("Clientes");
    }    
}