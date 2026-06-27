using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.AspNetCore.Hosting;
using SimplCommerce.Infrastructure.Modules;
using SimplCommerce.Module.CaseCategory.Services;
using SimplCommerce.Infrastructure;

namespace SimplCommerce.Module.CaseCategory
{
    public class ModuleInitializer : IModuleInitializer
    {
        public void ConfigureServices(IServiceCollection services)
        {
            services.AddTransient<ICaseCategoryService, CaseCategoryService>();

            GlobalConfiguration.RegisterAngularModule("simplAdmin.caseCategory");
        }

        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {

        }
    }
}
