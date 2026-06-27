using System.Collections.Generic;
using System;
using System.Threading.Tasks;
using SimplCommerce.Infrastructure;
using SimplCommerce.Module.Core.Models;
using SimplCommerce.Module.Orders.Models;
using SimplCommerce.Module.Orders.Areas.Orders.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace SimplCommerce.Module.Core.Services
{
    public interface IInvoiceService
    {
        Task<Result<string>> SendInvoice(Order order, List<OrderProductDetail> detailList, User user);

        Task<Result<string>> InvalidInvoice(Order order, string invalidreason,string returnOrdeNo);

        Task<Result<string>> AllowanceByCollegiate(AllowanceByCollegiate form, long userId, string usermail, long orderId, string returnOrderNo);
        
        Task<Result<string>> Allowance(AllowanceByCollegiate form, long userId, string usermail, string userphone, long orderId, string returnOrderNo);

        Task<Dictionary<string, object>> AllowanceResult(string ResultData);

        Task<CheckResult> GetCompanyNameByTaxID(string UnifiedBusinessNo);

        Task<CheckResult> CheckBarcode(string Barcode);
    }
}
