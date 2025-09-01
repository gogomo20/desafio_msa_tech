using Clientes.Aplication;
using Clientes.Persistense;

namespace Clientes.StartupInstaller;

public class ApiInstallService : IInstaller
{
    public void InstallServices(IServiceCollection services, IConfiguration configuration)
    {
        services.AddAplication(configuration);
        services.ConfigureConnectionContext(configuration);

        services.Configure<RouteOptions>(options => options.LowercaseUrls = true);
    }
}