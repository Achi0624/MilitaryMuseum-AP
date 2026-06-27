using System.Collections.Generic;
using System.Linq;
using Microsoft.Extensions.Logging;
using SimplCommerce.Infrastructure.Data;
using SimplCommerce.Module.Core.Areas.Core.Controllers;
using SimplCommerce.Module.Core.Areas.Core.ViewModels;
using SimplCommerce.Module.Core.Models;
using System.Data;
using SimplCommerce.Module.Orders.Models;
using Microsoft.EntityFrameworkCore;

namespace SimplCommerce.Module.Core.Services
{
    public class ReportService : IReportService
    {        
        private readonly ILogger _logger;
        private readonly IRepository<User> _userRepository;
        private readonly IRepository<Order> _orderRepository;
        private readonly IRepository<OrderProductDetail> _orderProductDetailRepository;

        public ReportService(
            ILoggerFactory loggerFactory,
            IRepository<User> userRepository,
            IRepository<Order> orderRepository,
            IRepository<OrderProductDetail> orderProductDetailRepository
            )
        {
            _logger = loggerFactory.CreateLogger<ExternalApiController>();
            _userRepository = userRepository;
            _orderRepository = orderRepository;
            _orderProductDetailRepository = orderProductDetailRepository;
        }

        public List<Dictionary<string, object>> QueryUserPaymentReport()
        {
            string exeDesc = "查詢點數異常(Service)";
            _logger.LogInformation($"{exeDesc} 開始");
            List<Dictionary<string, object>> result = new List<Dictionary<string, object>>();

            List<int> orderTypeList = new List<int>
            {
                0,
                1,
                3
            };

            //List<int> notContainList = new List<int>();
            //notContainList.Add(0);
            //notContainList.Add(3838);
            //notContainList.Add(6438);
            //notContainList.Add(9860);

            var orderList = _orderRepository.Query().Where(x => (x.OrderStatus >= 101 && orderTypeList.Contains(x.OrderType))
                    || (x.OrderType == 2 && (x.IsCurrentSize == null || x.IsCurrentSize == true)  && x.OrderStatus >= 101)
                    || (x.OrderType == 2 && x.IsCurrentSize == false && x.OrderStatus >= 101 && x.IsUsedMilitaryPointsStatus == true))
                .ToList();
            var userList = _userRepository.Query().Where(x => (orderList.Select(y => y.CustomerId).ToList().Contains(x.Id))).ToList();

            _logger.LogInformation($"{exeDesc} 確認點，開始計算");
            //List<UserPaymentReport> resultList = new List<UserPaymentReport>();
            foreach (var user in userList)
            {
                int totalPayment = 0;
                int totalMilitaryPoints = 0;
                int totalProductAmount = 0;
                int availableMilitaryPoints = 0;
                if (user.AvailableMilitaryPoints != null) 
                {
                    availableMilitaryPoints = user.AvailableMilitaryPoints.Value;
                }
                int totalMilitaryPointsAndAvailableMilitaryPoints = 0;

                foreach (var order in orderList.Where(x => x.CustomerId == user.Id).ToList()) 
                {
                    totalPayment = totalPayment + (int)order.TotalPayment;
                    totalMilitaryPoints = totalMilitaryPoints + (int)order.TotalMilitaryPoints;
                    totalProductAmount = totalProductAmount + (int)order.TotalProductAmount;
                }
                totalMilitaryPointsAndAvailableMilitaryPoints = totalMilitaryPoints + availableMilitaryPoints;

                Dictionary<string, object> res = new Dictionary<string, object>
                {
                    { "UserId", user.Id.ToString() },
                    { "TotalPayment", totalPayment },
                    { "TotalMilitaryPoints", totalMilitaryPoints },
                    { "TotalProductAmount", totalProductAmount },
                    { "AvailableMilitaryPoints", availableMilitaryPoints },
                    { "TotalMilitaryPointsAndAvailableMilitaryPoints", totalMilitaryPointsAndAvailableMilitaryPoints }
                };
                result.Add(res);
                //resultList.Add(new UserPaymentReport
                //{
                //    UserId = user.Id,
                //    TotalPayment = totalPayment,
                //    TotalMilitaryPoints = totalMilitaryPoints,
                //    TotalProductAmount = totalProductAmount,
                //    AvailableMilitaryPoints = availableMilitaryPoints,
                //    TotalMilitaryPointsAndAvailableMilitaryPoints = totalMilitaryPointsAndAvailableMilitaryPoints,
                //});
            }

            _logger.LogInformation($"{exeDesc} 結束");
            //return resultList.Where(x => !notContainList.Contains(x.TotalMilitaryPointsAndAvailableMilitaryPoints)).OrderByDescending(x => x.TotalProductAmount).ToList();
            return result;
        }

        public List<Dictionary<string, object>> QueryTotalRegisterUserReport()
        {
            List<Dictionary<string, object>> result = new List<Dictionary<string, object>>();
            Dictionary<string, object> res = new Dictionary<string, object>();
            res.Add("TotalUser", _userRepository.Query().Count());
            res.Add("TotalRegisterUser", _userRepository.Query().Where(x => x.RegistrationTime != null).Count());
            result.Add(res);
            return result;
            //TotalRegisterUserReport result = new TotalRegisterUserReport();
            //result.TotalUser = _userRepository.Query().Count();
            //result.TotalRegisterUser = _userRepository.Query().Where(x => x.RegistrationTime != null).Count();

            //return result;
        }

        public List<Dictionary<string, object>> QueryNotCancelOrderReport()
        {
            List<Dictionary<string, object>> result = new List<Dictionary<string, object>>();
            Dictionary<string, object> res = new Dictionary<string, object>();
            res.Add("TotalOrders", _orderRepository.Query().Where(x => x.OrderStatus != 100
                    && (x.OrderStatus / 100 != 2)
                    && x.TotalProductAmount != 0).Count());
            res.Add("TotalMilitaryPoints", (int)_orderRepository.Query().Where(x => x.OrderStatus != 100
                    && (x.OrderStatus / 100 != 2)
                    && x.TotalProductAmount != 0).Sum(x => x.TotalMilitaryPoints));
            res.Add("TotalPayment", (int)_orderRepository.Query().Where(x => x.OrderStatus != 100
                    && (x.OrderStatus / 100 != 2)
                    && x.TotalProductAmount != 0).Sum(x => x.TotalPayment));
            res.Add("TotalProductAmount", (int)_orderRepository.Query().Where(x => x.OrderStatus != 100
                    && (x.OrderStatus / 100 != 2)
                    && x.TotalProductAmount != 0).Sum(x => x.TotalProductAmount));
            result.Add(res);

            //NotCancelOrdersReport result = new NotCancelOrdersReport();
            //result.TotalOrders = _orderRepository.Query().Where(x => x.OrderStatus != 100
            //        && (x.OrderStatus / 100 != 2)
            //        && x.TotalProductAmount != 0).Count();
            //result.TotalMilitaryPoints = (int)_orderRepository.Query().Where(x => x.OrderStatus != 100
            //        && (x.OrderStatus / 100 != 2)
            //        && x.TotalProductAmount != 0).Sum(x => x.TotalMilitaryPoints);
            //result.TotalPayment = (int)_orderRepository.Query().Where(x => x.OrderStatus != 100
            //        && (x.OrderStatus / 100 != 2)
            //        && x.TotalProductAmount != 0).Sum(x => x.TotalPayment);
            //result.TotalProductAmount = (int)_orderRepository.Query().Where(x => x.OrderStatus != 100
            //        && (x.OrderStatus / 100 != 2)
            //        && x.TotalProductAmount != 0).Sum(x => x.TotalProductAmount);

            return result;
        }

        public List<Dictionary<string, object>> QueryNotCancelOrderProductDetailReport()
        {
            var r = (from x in _orderRepository.Query() 
                                    join opd in _orderProductDetailRepository.Query() on x.Id equals opd.OrderId into orderGroup
                                    from opd in orderGroup.DefaultIfEmpty()
                       where x.OrderStatus != 100 && (x.OrderStatus / 100 != 2) && (x.TotalProductAmount != 0)
                       group opd by opd.ProductBarCode
                       into g 
                       select new NotCancelOrdersProductDetailReport { ProductBarCode = g.Key, TotalCount = g.Count() }).OrderByDescending(x => x.ProductBarCode).ToList();

            List<Dictionary<string, object>> result = new List<Dictionary<string, object>>();
            
            foreach (NotCancelOrdersProductDetailReport item in r) 
            {
                Dictionary<string, object> res = new Dictionary<string, object>();
                res.Add("ProductBarCode", item.ProductBarCode);
                res.Add("TotalCount", item.TotalCount);
                result.Add(res);
            }
            //var orderList = _orderRepository.Query().Where(x => x.OrderStatus != 100
            //        && (x.OrderStatus / 100 != 2)
            //        && x.TotalProductAmount != 0)
            //    .ToList();

            //var orderProductDetailList = _orderProductDetailRepository.Query().Where(x => (orderList.Select(y => y.Id).ToList().Contains(x.OrderId))).ToList();

            //List<NotCancelOrdersProductDetailReport> resultList = new List<NotCancelOrdersProductDetailReport>();
            //var countMap = new Dictionary<string, int>();

            //foreach (var detail in orderProductDetailList)
            //{
            //    if (!string.IsNullOrEmpty(detail.ProductBarCode)) 
            //    {
            //        if (!countMap.ContainsKey(detail.ProductBarCode))
            //        {
            //            countMap.Add(detail.ProductBarCode, 1);
            //        }
            //        else
            //        {
            //            countMap[detail.ProductBarCode] = countMap[detail.ProductBarCode] + 1;
            //        }
            //    }
            //}
            //foreach (string productBarCode in res)
            //{
            //    if (!string.IsNullOrEmpty(productBarCode))
            //    {
            //        if (!countMap.ContainsKey(productBarCode))
            //        {
            //            countMap.Add(productBarCode, 1);
            //        }
            //        else
            //        {
            //            countMap[productBarCode] = countMap[productBarCode] + 1;
            //        }
            //    }
            //}
            //foreach (KeyValuePair<string, int> entry in countMap)
            //{
            //    // do something with entry.Value or entry.Key
            //    NotCancelOrdersProductDetailReport data = new NotCancelOrdersProductDetailReport();
            //    data.ProductBarCode = entry.Key;
            //    data.TotalCount = entry.Value;
            //    resultList.Add(data);
            //}

            return result;
        }

        public List<Dictionary<string, object>> QueryOrderComparePaymentReport()
        {
            List<Dictionary<string, object>> result = new List<Dictionary<string, object>>();

            var orderList = _orderRepository.Query().Include(x => x.Customer).Include(x => x.OrderProductDetailList).Where(x => x.TransactionType == 1 && x.CustomerId >= 26878).ToList();
            foreach (var order in orderList)
            {
                Dictionary<string, object> res = new Dictionary<string, object>();
                res.Add("OrderSource", order.OrderSource == 1 ? "EC":"POS");
                res.Add("PosStoreNo", order.PosStoreNo);
                res.Add("CreatedOn", order.CreatedOn.ToString("yyyy/MM/dd HH:mm:ss"));
                res.Add("OrderStatus", order.OrderStatus);
                if (order.Customer != null)
                {
                    res.Add("MilitaryNumber", order.Customer.MilitaryNumber);
                    res.Add("PhoneNumber", order.Customer.PhoneNumber);
                }
                else 
                {
                    res.Add("MilitaryNumber", "");
                    res.Add("PhoneNumber", "");
                }
                res.Add("TotalMilitaryPoints", (int)order.TotalMilitaryPoints);
                res.Add("TotalPayment", (int)order.TotalPayment);
                res.Add("TotalProductAmount", (int)order.TotalProductAmount);

                int totalPayment = 0;
                int totalMilitaryPoints = 0;
                int totalProductAmount = 0;
                var opdList = order.OrderProductDetailList;
                foreach (var opd in opdList)
                {
                    totalPayment = totalPayment + (int)opd.DetailTotalPayment;
                    totalMilitaryPoints = totalMilitaryPoints + (int)opd.DetailTotalMilitaryPoints;
                    totalProductAmount = totalProductAmount + (int)opd.DetailTotalPrice;
                }
                res.Add("DetailTotalMilitaryPoints", totalMilitaryPoints);
                res.Add("DetailTotalPayment", totalPayment);
                res.Add("DetailTotalPrice", totalProductAmount);

                if (order.TotalMilitaryPoints != totalMilitaryPoints || order.TotalPayment != totalPayment || order.TotalProductAmount != totalProductAmount) 
                {
                    result.Add(res);
                }
            }

            return result;
        }

        public List<Dictionary<string, object>> QueryOrderNoInvoiceReport()
        {
            List<Dictionary<string, object>> result = new List<Dictionary<string, object>>();

            var orderList = _orderRepository.Query().Include(x => x.Customer).Include(x => x.OrderLogisticsDetailList)
                .Where(x => x.TransactionType == 1 && x.InvoiceAmount > 0 && (string.IsNullOrEmpty(x.InvoiceNo) || x.InvoiceTime == null) && x.CustomerId >= 26878).ToList();
            foreach (var order in orderList)
            {
                bool has120 = false;
                foreach (var old in order.OrderLogisticsDetailList) 
                {
                    if (old.LogisticsStatusCode == 120) 
                    {
                        has120 = true; 
                        break;
                    }
                }
                if (!has120)
                {
                    continue;
                }

                Dictionary<string, object> res = new Dictionary<string, object>();
                res.Add("OrderSource", order.OrderSource == 1 ? "EC" : "POS");
                res.Add("PosStoreNo", order.PosStoreNo);
                res.Add("CreatedOn", order.CreatedOn.ToString("yyyy/MM/dd HH:mm:ss"));
                res.Add("OrderStatus", order.OrderStatus);
                if (order.Customer != null)
                {
                    res.Add("MilitaryNumber", order.Customer.MilitaryNumber);
                    res.Add("PhoneNumber", order.Customer.PhoneNumber);
                }
                else
                {
                    res.Add("MilitaryNumber", "");
                    res.Add("PhoneNumber", "");
                }
                res.Add("TotalPayment", (int)order.TotalPayment);
                res.Add("PaymentMethod", order.PaymentMethod == 0 ? "不需支付任何款項" : order.PaymentMethod == 1 ? "信用卡" : order.PaymentMethod == 2 ? "LINE PAY" : order.PaymentMethod == 3 ? "現金" : "");
                res.Add("InvoiceAmount", order.InvoiceAmount == null ? 0 : (int)order.InvoiceAmount);

                result.Add(res);
            }

            return result;
        }

        public List<Dictionary<string, object>> QuerySalesAndReturnOrderReport()
        {
            List<Dictionary<string, object>> result = new List<Dictionary<string, object>>();
            Dictionary<string, object> res = new Dictionary<string, object>();

            //EC銷售
            var ecSalesQuery = from o in _orderRepository.Query()
                               where o.TransactionType == 1
                                   && o.OrderStatus >= 110
                                   && o.OrderStatus < 200
                                   && o.OrderSource == 1
                                   && o.CustomerId >= 26878
                                   && o.TotalProductAmount != 0
                               join od in (
                                   from detail in _orderProductDetailRepository.Query()
                                   group detail by detail.OrderId into g
                                   select new
                                   {
                                       OrderId = g.Key,
                                       TotalAmount = g.Sum(d => d.DetailTotalPrice),
                                       TotalPayment = g.Sum(d => d.DetailTotalPayment),
                                       TotalMilitaryPoints = g.Sum(d => d.DetailTotalMilitaryPoints),
                                       OrderDetailsCount = g.Count()
                                   }
                               ) on o.Id equals od.OrderId into odGroup
                               from od in odGroup.DefaultIfEmpty()
                               group new
                               {
                                   Order = o,
                                   OrderDetail = od
                               } by 1 into g
                               select new
                               {
                                   ECOrderCount = g.Count(),
                                   ECOrderTotalMilitaryPoints = g.Sum(x => x.Order.TotalMilitaryPoints),
                                   ECOrderTotalPayment = g.Sum(x => x.Order.TotalPayment),
                                   ECOrderTotalAmount = g.Sum(x => x.Order.TotalProductAmount),
                                   ECOrderDetailsCount = g.Sum(x => x.OrderDetail.OrderDetailsCount)
                               };
            var ecSalesResult = ecSalesQuery.SingleOrDefault();
            res.Add("EC_Sale_Order_Count", ecSalesResult.ECOrderCount);
            res.Add("EC_Sale_Order_TotalMilitaryPoints", (int)ecSalesResult.ECOrderTotalMilitaryPoints);
            res.Add("EC_Sale_Order_TotalPayment", (int)ecSalesResult.ECOrderTotalPayment);
            res.Add("EC_Sale_Order_TotalAmount", (int)ecSalesResult.ECOrderTotalAmount);
            res.Add("EC_Sale_Order_DetailsCount", ecSalesResult.ECOrderDetailsCount);

            //EC退貨
            var ecReturnQuery = from o in _orderRepository.Query()
                                where o.TransactionType == 2
                                    && o.OrderSource == 1
                                    && o.CustomerId >= 26878
                                    && o.TotalProductAmount != 0
                                join od in (
                                    from detail in _orderProductDetailRepository.Query()
                                    group detail by detail.OrderId into g
                                    select new
                                    {
                                        OrderId = g.Key,
                                        TotalAmount = g.Sum(d => d.DetailTotalPrice),
                                        TotalPayment = g.Sum(d => d.DetailTotalPayment),
                                        TotalMilitaryPoints = g.Sum(d => d.DetailTotalMilitaryPoints),
                                        OrderDetailsCount = g.Count()
                                    }
                                ) on o.Id equals od.OrderId into odGroup
                                from od in odGroup.DefaultIfEmpty()
                                group new
                                {
                                    Order = o,
                                    OrderDetail = od
                                } by 1 into g
                                select new
                                {
                                    ECOrderCount = g.Count(),
                                    ECOrderTotalMilitaryPoints = g.Sum(x => x.OrderDetail.TotalMilitaryPoints),
                                    ECOrderTotalPayment = g.Sum(x => x.OrderDetail.TotalPayment),
                                    ECOrderTotalAmount = g.Sum(x => x.OrderDetail.TotalAmount),
                                    ECOrderDetailsCount = g.Sum(x => x.OrderDetail.OrderDetailsCount)
                                };
            var ecReturnResult = ecReturnQuery.SingleOrDefault();
            res.Add("EC_Return_Order_Count", ecReturnResult.ECOrderCount);
            res.Add("EC_Return_Order_TotalMilitaryPoints", (int)ecReturnResult.ECOrderTotalMilitaryPoints);
            res.Add("EC_Return_Order_TotalPayment", (int)ecReturnResult.ECOrderTotalPayment);
            res.Add("EC_Return_Order_TotalAmount", (int)ecReturnResult.ECOrderTotalAmount);
            res.Add("EC_Return_Order_DetailsCount", ecReturnResult.ECOrderDetailsCount);

            //POS銷售
            var posSalesQuery = from o in _orderRepository.Query()
                                where o.TransactionType == 1
                                    && o.OrderStatus >= 110
                                    && o.OrderStatus < 200
                                    && o.OrderSource == 2
                                    && o.CustomerId >= 26878
                                    && o.TotalProductAmount != 0
                                join od in (
                                    from detail in _orderProductDetailRepository.Query()
                                    group detail by detail.OrderId into g
                                    select new
                                    {
                                        OrderId = g.Key,
                                        TotalAmount = g.Sum(d => d.DetailTotalPrice),
                                        TotalPayment = g.Sum(d => d.DetailTotalPayment),
                                        TotalMilitaryPoints = g.Sum(d => d.DetailTotalMilitaryPoints),
                                        OrderDetailsCount = g.Count()
                                    }
                                ) on o.Id equals od.OrderId into odGroup
                                from od in odGroup.DefaultIfEmpty()
                                group new
                                {
                                    Order = o,
                                    OrderDetail = od
                                } by 1 into g
                                select new
                                {
                                    ECOrderCount = g.Count(),
                                    ECOrderTotalMilitaryPoints = g.Sum(x => x.Order.TotalMilitaryPoints),
                                    ECOrderTotalPayment = g.Sum(x => x.Order.TotalPayment),
                                    ECOrderTotalAmount = g.Sum(x => x.Order.TotalProductAmount),
                                    ECOrderDetailsCount = g.Sum(x => x.OrderDetail.OrderDetailsCount)
                                };
            var posSalesResult = posSalesQuery.SingleOrDefault();
            res.Add("POS_Sale_Order_Count", posSalesResult.ECOrderCount);
            res.Add("POS_Sale_Order_TotalMilitaryPoints", (int)posSalesResult.ECOrderTotalMilitaryPoints);
            res.Add("POS_Sale_Order_TotalPayment", (int)posSalesResult.ECOrderTotalPayment);
            res.Add("POS_Sale_Order_TotalAmount", (int)posSalesResult.ECOrderTotalAmount);
            res.Add("POS_Sale_Order_DetailsCount", posSalesResult.ECOrderDetailsCount);

            //POS退貨
            var posReturnQuery = from o in _orderRepository.Query()
                                 where o.TransactionType == 2
                                     && o.OrderSource == 2
                                     && o.CustomerId >= 26878
                                     && o.TotalProductAmount != 0
                                 join od in (
                                     from detail in _orderProductDetailRepository.Query()
                                     group detail by detail.OrderId into g
                                     select new
                                     {
                                         OrderId = g.Key,
                                         TotalAmount = g.Sum(d => d.DetailTotalPrice),
                                         TotalPayment = g.Sum(d => d.DetailTotalPayment),
                                         TotalMilitaryPoints = g.Sum(d => d.DetailTotalMilitaryPoints),
                                         OrderDetailsCount = g.Count()
                                     }
                                 ) on o.Id equals od.OrderId into odGroup
                                 from od in odGroup.DefaultIfEmpty()
                                 group new
                                 {
                                     Order = o,
                                     OrderDetail = od
                                 } by 1 into g
                                 select new
                                 {
                                     ECOrderCount = g.Count(),
                                     ECOrderTotalMilitaryPoints = g.Sum(x => x.OrderDetail.TotalMilitaryPoints),
                                     ECOrderTotalPayment = g.Sum(x => x.OrderDetail.TotalPayment),
                                     ECOrderTotalAmount = g.Sum(x => x.OrderDetail.TotalAmount),
                                     ECOrderDetailsCount = g.Sum(x => x.OrderDetail.OrderDetailsCount)
                                 };
            var posReturnResult = posReturnQuery.SingleOrDefault();
            res.Add("POS_Return_Order_Count", posReturnResult.ECOrderCount);
            res.Add("POS_Return_Order_TotalMilitaryPoints", (int)posReturnResult.ECOrderTotalMilitaryPoints);
            res.Add("POS_Return_Order_TotalPayment", (int)posReturnResult.ECOrderTotalPayment);
            res.Add("POS_Return_Order_TotalAmount", (int)posReturnResult.ECOrderTotalAmount);
            res.Add("POS_Return_Order_DetailsCount", posReturnResult.ECOrderDetailsCount);

            result.Add(res);
            return result;
        }
    }
}
