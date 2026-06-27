using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SimplCommerce.Module.Core.Areas.Core.ViewModels;
using SimplCommerce.Module.Core.Models;
using SimplCommerce.Module.Orders.Models;
using static SimplCommerce.Module.Core.Services.EcOrderReturnService;

namespace SimplCommerce.Module.Core.Services
{
    public interface IEcOrderReturnService
    {
        GetExtenalReturnOrderAPI20 GetAPI20(string apiKey, string secret, GetExtenalReturnOrderAPI20.InputData req);

        Task<ReturnResult> CheckEcSaleReturn(CheckEcSaleReturnDetail form);

        int UpdateReturnNote(Order returnOrder);

        int CheckParams(int updateresult, CheckEcSaleReturnDetail form, Order returnOrder, bool hasInvoice);

        void ReturnMilitaryPoints(ref User u, int totalMilitaryPoint, ref int resultPoints, ref int originalPoints);

        #region 測試用方法

        Task<GetExtenalReturnOrderAPI20> TestApi20(EcOrderReturnViewModel form);
        #endregion
    }
}
