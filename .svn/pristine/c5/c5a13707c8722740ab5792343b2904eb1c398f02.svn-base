using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;
using SimplCommerce.Infrastructure;
using SimplCommerce.Infrastructure.Modules;
using SimplCommerce.Module.Core.Areas.Core.Controllers;
using SimplCommerce.Module.Core.Extensions;
using SimplCommerce.Module.Core.Services;
using SimplCommerce.Module.Orders.Services;

namespace SimplCommerce.Module.Core
{
    public class ModuleInitializer : IModuleInitializer
    {
        public void ConfigureServices(IServiceCollection serviceCollection)
        {
            serviceCollection.AddTransient<IEntityService, EntityService>();
            serviceCollection.AddTransient<IMediaService, MediaService>();
            serviceCollection.AddTransient<IThemeService, ThemeService>();
            serviceCollection.AddTransient<IWidgetInstanceService, WidgetInstanceService>();
            serviceCollection.AddScoped<IWorkContext, WorkContext>();
            serviceCollection.AddScoped<ISmsSender, SmsSender>();
            serviceCollection.AddSingleton<SettingDefinitionProvider>();
            serviceCollection.AddScoped<ISettingService, SettingService>();
            serviceCollection.AddScoped<ICurrencyService, CurrencyService>();
            serviceCollection.AddScoped<IRolePrivilegeService, RolePrivilegeService>();
            serviceCollection.AddScoped<IExternalApiService, ExternalApiService>();
            serviceCollection.AddScoped<IERPApiService, ERPApiService>();
            //serviceCollection.AddScoped<ITempExampleService, TempExampleService>();
            serviceCollection.AddScoped<IEcSaleOrderService, EcSaleOrderService>();
            serviceCollection.AddScoped<IEcSaleOrderCancelService, EcSaleOrderCancelService>();
            serviceCollection.AddScoped<IEcOrderReturnService, EcOrderReturnService>();
            serviceCollection.AddScoped<IMeasurementsOrderService, MeasurementsOrderService>();
            serviceCollection.AddScoped<IEcOrderExchangeService, EcOrderExchangeService>();
            serviceCollection.AddScoped<IEcOrderLogisticsService, EcOrderLogisticsService>();
            serviceCollection.AddScoped<ISaleableService, SaleableService>();
            serviceCollection.AddScoped<IEcSaleOrderPaymentService, EcSaleOrderPaymentService>();
            serviceCollection.AddScoped<IMilitaryPointsService, MilitaryPointsService>();
            serviceCollection.AddScoped<IPublicPhysicalChannelService, PublicPhysicalChannelService>();
            serviceCollection.AddTransient<IRecaptchaService, RecaptchaService>();
            serviceCollection.AddTransient<IOrderNoticeService, OrderNoticeService>();
            serviceCollection.AddTransient<IApiLogService, ApiLogService>();
            serviceCollection.AddTransient<IInvoiceService, InvoiceService>();
            serviceCollection.AddTransient<ICaptchaService, CaptchaService>();
            serviceCollection.AddTransient<IEcPayService, EcPayService>();
            serviceCollection.AddTransient<ILinePayService, LinePayService>();
            serviceCollection.AddTransient<IMessageSendLogService, MessageSendLogService>();
            serviceCollection.AddTransient<ISaleableBackendService, SaleableBackendService>();
            serviceCollection.AddTransient<IReportService, ReportService>();
            serviceCollection.AddTransient<IICashPayService, ICashPayService>();
            serviceCollection.AddScoped<IBonusPointsService, BonusPointsService>();
            serviceCollection.AddScoped< ICheckEcOrderReturnService, CheckEcOrderReturnService>();
            serviceCollection.AddScoped<IApplicationUserManagerService, ApplicationUserManagerService>();
            serviceCollection.AddScoped<IUserService, UserService>();
            serviceCollection.AddScoped<IUserPointsSummaryService, UserPointsSummaryService>();

            GlobalConfiguration.RegisterAngularModule("simplAdmin.core");
        }

        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
        }
    }
}
