using System.Collections.Generic;
using System.Threading.Tasks;
using SimplCommerce.Infrastructure;
using SimplCommerce.Module.Core.Models;
using SimplCommerce.Module.Orders.Areas.Orders.ViewModels;
using SimplCommerce.Module.Orders.Models;

namespace SimplCommerce.Module.Orders.Services
{
    public interface IICashPayService
    {
        string EncryptOrderInfo(ICashPayGetTokenForm form);

        ICashPayGetTokenForm DecryptOrderInfo(string encryptText);

        Task<Result<(string appUrl, string webUrl)>> CreateOrder(Order order, List<OrderProductDetail> detailList, User user, string verifyDevice);

        Task<Result<ICashApiPayResponseModel>> RecivePayResult(bool verifySign ,string iCashSign, ICashApiPayResultRequestModel form);
        
        Task<Result<string>> RefundAsync(Order order, decimal refundAmount);

        Task<Result<(int code, string msg)>> VerifyPayResult(OrderICashPay orderICashPay);
    }
}
