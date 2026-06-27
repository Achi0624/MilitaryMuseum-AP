using System.Collections.Generic;
using System.Threading.Tasks;
using SimplCommerce.Infrastructure;
using SimplCommerce.Module.Core.Models;
using SimplCommerce.Module.Orders.Models;

namespace SimplCommerce.Module.Orders.Services
{
    public interface ILinePayService
    {
        Task<Result<string>> FullRefundAsync(Order orderInfo);

        Task<Result<string>> ConfirmAsync(string transactionId, string orderId);

        Task<Result<string>> CancelAsync(string transactionId, string orderId);

        Task<Result<(string paymentWebUrl, string paymentAppUrl)>> Request(Order order, List<OrderProductDetail> detailList, User user, string verifyDevice);
       
        Task<Result<string>> PartialRefundAsync(Order orderInfo, int partialRefundAmount);
    }
}
