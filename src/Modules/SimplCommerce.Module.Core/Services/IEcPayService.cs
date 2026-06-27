using System.Collections.Generic;
using System;
using System.Threading.Tasks;
using SimplCommerce.Infrastructure;
using SimplCommerce.Module.Core.Models;
using SimplCommerce.Module.Orders.Models;
using SimplCommerce.Module.Orders.Areas.Orders.ViewModels;
using NPOI.SS.Formula.Functions;
using System.Collections;

namespace SimplCommerce.Module.Orders.Services
{
    public interface IEcPayService
    {
        Task<Result<Tuple<string, string>>> GetTokenByTrade(Order order, List<OrderProductDetail> detailList, User user, bool isApp);

        Task<Result<string>> CreatePayment(string merchantTradeNo, string payToken);

        Task<Result<string>> PayResult(EcPayResultForm form);

        Task<Result<string>> OrderResultAsync(string ResultData);

        Hashtable CheckOut(Order order, List<OrderProductDetail> detailList, User user, bool isApp);

        string EncryptFormData(string formData);

        string DecryptFormData(string formData);

        Task<Result<string>> AioOrderResultAsync(EcPayAioCheckOutReturnForm form);

        Task<Result<string>> AioPayResultAsync(EcPayAioCheckOutReturnForm form);

        Task<int> FullRefund(Order order);

        Task<int> PartialRefund(Order order, int refundAmount, bool fromQueue = false);

        Task<int> PartialRefund(EcpayPartialRefundQueue queue);

        List<EcpayPartialRefundQueue> GetPartialRefundQueue();

        void Test(string CreditRefundId, int CreditAmount);
    }
}
