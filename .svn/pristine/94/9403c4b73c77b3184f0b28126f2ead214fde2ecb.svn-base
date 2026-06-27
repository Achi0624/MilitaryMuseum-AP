using SimplCommerce.Module.Core.Areas.Core.ViewModels;
using static SimplCommerce.Module.Core.Services.EcOrderReturnService;
using System.Threading.Tasks;
using static SimplCommerce.Module.Core.Services.SaleableService;
using System.Collections.Generic;

namespace SimplCommerce.Module.Core.Services
{
    public interface ISaleableService
    {
        //Task<Dictionary<string, object>> GetAPI10(string apiKey, string secret, EcResponeCheckSalesableQuantityByErpViewModel form);

        Task<Dictionary<string, object>> GetAPI12(string apiKey, string secret, EcResponeCheckSalesableQuantityMovementByErpViewModel form);

        GetExtenalAPI13 GetAPI13(string apiKey, string secret, EcSalesableQuantityMovementByEcViewModel form);

        Task<GetSalesableQuantityMovementByErpViewModel> GetAPI11(UpdateSalesableQuantityMovementByErpViewModel form);

        ErpGetResponeSalesableQuantityMovementByEcViewModel GetAPI14(ErpGetSalesableQuantityMovementByEcViewModel form);

        CompareResponeSalesableQuantityDailyByErpViewModel GetAPI15(CompareSalesableQuantityDailyByErpViewModel form);

        Task<EcResponeCheckSalesableQuantityByErpViewModel> GetAPI10(EcRequestCheckSalesableQuantityByErpViewModel form);

        #region 測試用方法

        //Task<Dictionary<string, object>> TestApi10(EcResponeCheckSalesableQuantityByErpViewModel form);

        Task<Dictionary<string, object>> TestApi12(EcResponeCheckSalesableQuantityMovementByErpViewModel form);

        GetExtenalAPI13 TestApi13(EcSalesableQuantityMovementByEcViewModel form);
        #endregion
    }
}
