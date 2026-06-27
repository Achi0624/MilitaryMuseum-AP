using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.AspNetCore.Hosting;
using SimplCommerce.Infrastructure.Modules;
using SimplCommerce.Infrastructure;
using SimplCommerce.Module.PhysicalChannel.Services;

namespace SimplCommerce.Module.Channel
{
    public class ModuleInitializer : IModuleInitializer
    {
        public void ConfigureServices(IServiceCollection services)
        {
            services.AddTransient<IPhysicalChannelService, PhysicalChannelService>();

            GlobalConfiguration.RegisterAngularModule("simplAdmin.physicalChannel");
        }

        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {

        }
    }
}
