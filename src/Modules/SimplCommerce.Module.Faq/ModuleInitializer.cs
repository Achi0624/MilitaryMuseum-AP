using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.AspNetCore.Hosting;
using SimplCommerce.Infrastructure.Modules;
using SimplCommerce.Module.Faq.Services;
using SimplCommerce.Infrastructure;

namespace SimplCommerce.Module.Faq
{
    public class ModuleInitializer : IModuleInitializer
    {
        public void ConfigureServices(IServiceCollection services)
        {
            services.AddTransient<IFaqItemService, FaqItemService>();
            services.AddTransient<IFaqCategoryService, FaqCategoryService>();

            GlobalConfiguration.RegisterAngularModule("simplAdmin.faq");
        }

        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {

        }
    }
}
