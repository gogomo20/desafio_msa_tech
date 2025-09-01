using FluentNHibernate.Cfg;
using FluentNHibernate.Cfg.Db;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using NHibernate;
using NHibernate.Engine;
using NHibernate.Event;
using NHibernate.Tool.hbm2ddl;
using NHibernate.Type;
using Clientes.Persistense.Listeners;
using Clientes.Persistense.Mappers;
using Clientes.Persistense.Persistense.Repository;
using Clientes.Persistense.Persistense.Repository.Clientes;

namespace Clientes.Persistense;

public static class ServiceExtension
{
    public static void ConfigureConnectionContext(this IServiceCollection services, IConfiguration configuration)
    {
        var conn = configuration.GetConnectionString("DefaultConnection");
        var filtroNaoDeletado = new FilterDefinition(
            "NaoDeletado",
            "EhDeletado = :isDeleted",
            new Dictionary<string, IType>
            {
                { "isDeleted", NHibernateUtil.Boolean }
            },
            false
        );
        var sessionFactory = Fluently.Configure()
            .Database(SQLiteConfiguration.Standard.ConnectionString(conn))
            .Mappings(map =>
            {
                map.FluentMappings.AddFromAssemblyOf<ClientesMap>();
                // map.FluentMappings.Conventions.Add<SoftDeleteConvention>();
            })
            .ExposeConfiguration(cfg =>
            {
                var existingFilter = cfg.FilterDefinitions.ContainsKey("NaoDeletado");
                if(!existingFilter)
                    cfg.AddFilterDefinition(filtroNaoDeletado);

                cfg.EventListeners.PreInsertEventListeners =
                    new IPreInsertEventListener[] { new AuditInsertListener() };
                cfg.EventListeners.PreUpdateEventListeners = new IPreUpdateEventListener[]
                {
                    new AuditUpdateInsertListener()
                };
                new SchemaUpdate(cfg).Execute(false, true);
            })
            .BuildSessionFactory();
        services.AddSingleton(sessionFactory);
        services.AddScoped(factory =>
            {
                var session = sessionFactory.OpenSession();
                session.EnableFilter("NaoDeletado").SetParameter("isDeleted", false);
                return session;
            }
        );
        services.AddTransient<IClienteRepository, ClienteRepository>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();
    }
}