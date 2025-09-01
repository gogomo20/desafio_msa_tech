using Microsoft.AspNetCore.Mvc;
using Clientes.Filters;

namespace Clientes.StartupInstaller;

public class MVCIstaller : IInstaller
{
    /// <summary>
    /// install the MVC 
    /// </summary>
    /// <param name="services"></param>
    /// <param name="configuration"></param>
    public void InstallServices(IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<ApiBehaviorOptions>(options => options.SuppressInferBindingSourcesForParameters = true);
        services.AddMvc(options => options.Filters.Add(new CustomExeptionFilter()));
    }
}