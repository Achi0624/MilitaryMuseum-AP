using System;
using System.Collections.Generic;
using System.Linq;
using SimplCommerce.Infrastructure.Helpers;
using SimplCommerce.Module.Core.Models;

namespace SimplCommerce.Module.Orders.Helpers
{
    public static class OrderStatusHelper
    {
        private static IEnumerable<KeyValuePair<Enum, string>> GetAllOrderStatus()
        {
            var orderStatusSaleDic = EnumHelper.ToDictionary(typeof(OrderStatusSale));
            var orderStatusReturnDic = EnumHelper.ToDictionary(typeof(OrderStatusReturn));
            var orderStatusExchangeDic = EnumHelper.ToDictionary(typeof(OrderStatusExchange));

            var allOrderStatusDic = orderStatusSaleDic.Concat(orderStatusReturnDic)
                    .Concat(orderStatusExchangeDic);

            return allOrderStatusDic;
        }
    }
}
