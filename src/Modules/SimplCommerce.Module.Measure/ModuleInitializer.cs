using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.AspNetCore.Hosting;
using SimplCommerce.Infrastructure.Modules;
using SimplCommerce.Infrastructure;
using SimplCommerce.Module.Measure.Services;

namespace SimplCommerce.Module.Measure
{
    public class ModuleInitializer : IModuleInitializer
    {
        public void ConfigureServices(IServiceCollection services)
        {
            services.AddTransient<IMeasureService, MeasureService>();

            GlobalConfiguration.RegisterAngularModule("simplAdmin.measure");
        }

        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {

        }
    }
}
