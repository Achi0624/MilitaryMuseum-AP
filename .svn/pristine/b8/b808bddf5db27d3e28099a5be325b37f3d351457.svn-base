using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.AspNetCore.Hosting;
using SimplCommerce.Infrastructure.Modules;
using SimplCommerce.Module.CasePredefinedMessage.Services;
using SimplCommerce.Infrastructure;

namespace SimplCommerce.Module.CasePredefinedMessage
{
    public class ModuleInitializer : IModuleInitializer
    {
        public void ConfigureServices(IServiceCollection services)
        {
            services.AddTransient<ICasePredefinedMessageService, CasePredefinedMessageService>();

            GlobalConfiguration.RegisterAngularModule("simplAdmin.casePredefinedMessage");
        }

        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {

        }
    }
}
