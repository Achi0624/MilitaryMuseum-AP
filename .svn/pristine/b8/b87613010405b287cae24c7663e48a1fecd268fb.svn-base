using SimplCommerce.Module.Core.Areas.Core.ViewModels;
using static SimplCommerce.Module.Core.Services.EcOrderReturnService;
using System.Threading.Tasks;
using System.Collections.Generic;
using static SimplCommerce.Module.Case.Services.NoticeService;
using SimplCommerce.Module.Case.Areas.Case.ViewModels;
using static SimplCommerce.Module.Core.Services.SaleableService;

namespace SimplCommerce.Module.Case.Services
{
    public interface INoticeService
    {
        GetExtenalAPI42 GetAPI42(string apiKey, string secret, GetEcCustomerNoticeViewModel form);

        #region 測試用方法
        GetExtenalAPI42 TestApi42(GetEcCustomerNoticeViewModel form);
        #endregion
    }
}
