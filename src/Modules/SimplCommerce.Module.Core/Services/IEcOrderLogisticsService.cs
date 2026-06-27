using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SimplCommerce.Module.Core.Areas.Core.ViewModels;
using SimplCommerce.Module.Orders.Models;
using SimplCommerce.Module.Core.Models;
using static SimplCommerce.Module.Core.Services.EcOrderLogisticsService;

namespace SimplCommerce.Module.Core.Services
{
    public interface IEcOrderLogisticsService
    {
        Task UpdateOrder(Order order);

        Task UpdateOrderProductDetail(OrderProductDetail order);

        Task CreateOrderLogisticsDetail(OrderLogisticsDetail order);

        Task<LogisticsStatus> LogisticsStatusChange(EcOrderLogisticsStatusChange form);

        Task<LogisticsStatus> CheckLogisticsStatus(EcOrderLogisticsStatusChange form);

        Task<GetExtenalLogisticsStatusChangeAPI25.API25Response> GetAPI25(string apiKey, string secret, CheckEcOrderLogisticsStatusChange req);
    }
}
