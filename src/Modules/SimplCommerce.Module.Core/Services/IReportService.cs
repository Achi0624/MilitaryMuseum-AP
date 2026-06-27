using SimplCommerce.Module.Core.Areas.Core.ViewModels;
using static SimplCommerce.Module.Core.Services.EcOrderReturnService;
using System.Threading.Tasks;
using static SimplCommerce.Module.Core.Services.MilitaryPointsService;
using System.Collections.Generic;
using System;
using SimplCommerce.Module.Member.Models;

namespace SimplCommerce.Module.Core.Services
{
    public interface IReportService
    {
        List<Dictionary<string, object>> QueryUserPaymentReport();

        List<Dictionary<string, object>> QueryTotalRegisterUserReport();

        List<Dictionary<string, object>> QueryNotCancelOrderReport();

        List<Dictionary<string, object>> QueryNotCancelOrderProductDetailReport();

        List<Dictionary<string, object>> QueryOrderComparePaymentReport();

        List<Dictionary<string, object>> QueryOrderNoInvoiceReport();

        List<Dictionary<string, object>> QuerySalesAndReturnOrderReport();
    }
}
