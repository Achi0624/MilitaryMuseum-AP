using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.AspNetCore.Hosting;
using SimplCommerce.Infrastructure.Modules;
using SimplCommerce.Module.CaseList.Services;
using SimplCommerce.Infrastructure;

namespace SimplCommerce.Module.Case
{
    public class ModuleInitializer : IModuleInitializer
    {
        public void ConfigureServices(IServiceCollection services)
        {
            services.AddTransient<ICaseListService, CaseListService>();
            services.AddTransient<ICaseReplyService, CaseReplyService>();
            services.AddTransient<ICaseAttachFileService, CaseAttachFileService>();
            services.AddTransient<ICaseListService, CaseListService>();
            services.AddTransient<ICaseReplyService, CaseReplyService>();
            services.AddTransient<ICaseAttachFileService, CaseAttachFileService>();

            GlobalConfiguration.RegisterAngularModule("simplAdmin.caseList");
        }

        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {

        }
    }
}
