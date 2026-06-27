using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;
using SimplCommerce.Infrastructure.Modules;
using SimplCommerce.Infrastructure;
using SimplCommerce.Module.Member.Services;

namespace SimplCommerce.Module.Member
{
    public class ModuleInitializer : IModuleInitializer
    {
        public void ConfigureServices(IServiceCollection services)
        {
            services.AddTransient<IMemberService, MemberService>();
            services.AddTransient<IImportMemberService, ImportMemberService>();
            services.AddTransient<IGetNoticeService, GetNoticeService>();
            services.AddTransient<IUserExperienceService, UserExperienceService>();
            services.AddTransient<IUserWishListService, UserWishListService>();

            //GlobalConfiguration.RegisterAngularModule("simplAdmin.member");
        }

        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {

        }
    }
}
