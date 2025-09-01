using System.Data.SQLite;
using System.Reflection;
using FluentNHibernate.Cfg;
using FluentNHibernate.Cfg.Db;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using NHibernate;
using NHibernate.Engine;
using NHibernate.Event;
using NHibernate.Tool.hbm2ddl;
using NHibernate.Type;
using Clientes.Aplication.UseCases.Clientes.Commands.Create;
using Clientes.Persistense.Listeners;
using Clientes.Persistense.Mappers;
using Clientes.Persistense.Persistense.Repository;
using Clientes.Persistense.Persistense.Repository.Clientes;

namespace Clientes.Test.Helpers;

public class ApplicationHost
{
    public static IServiceProvider CreateServiceProvider(Action<ServiceCollection>? config = null)
    {
        try
        {
            var services = new ServiceCollection();
            var assembly = typeof(CreateClienteCommand).Assembly;
            services.AddAutoMapper(assembly);
            services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(CreateClienteCommand).Assembly));
            services.AddValidatorsFromAssembly(assembly);
            var filtroNaoDeletado = new FilterDefinition(
                "NaoDeletado",
                "EhDeletado = :isDeleted",
                new Dictionary<string, IType>
                {
                    { "isDeleted", NHibernateUtil.Boolean }
                },
                false
            );
            var connection = new SQLiteConnection("Data Source=:memory:;Version=3;New=True;");
            connection.Open();
            var sessionTest = Fluently.Configure()
                .Database(SQLiteConfiguration.Standard.InMemory().ShowSql())
                .Mappings(m => m.FluentMappings.AddFromAssemblyOf<ClientesMap>())
                .ExposeConfiguration(cfg =>
                {
                    var existingFilter = cfg.FilterDefinitions.ContainsKey("NaoDeletado");
                    if (!existingFilter)
                        cfg.AddFilterDefinition(filtroNaoDeletado);

                    cfg.EventListeners.PreInsertEventListeners =
                        new IPreInsertEventListener[] { new AuditInsertListener() };
                    cfg.EventListeners.PreUpdateEventListeners = new IPreUpdateEventListener[]
                    {
                        new AuditUpdateInsertListener()
                    };
                    new SchemaUpdate(cfg).Execute(false, true);
                    new SchemaExport(cfg).Execute(false, true, false, connection, null);
                })
                .BuildSessionFactory();
            services.AddSingleton(sessionTest);

            services.AddScoped(factory =>
            {
                var session = sessionTest.OpenSession(connection);
                session.EnableFilter("NaoDeletado").SetParameter("isDeleted", false);
                return session;
            });
            services.AddTransient<IClienteRepository, ClienteRepository>();
            services.AddScoped<IUnitOfWork, UnitOfWork>();
            return services.BuildServiceProvider();
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }
}