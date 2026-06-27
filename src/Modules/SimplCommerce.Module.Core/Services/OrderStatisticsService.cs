using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using SimplCommerce.Infrastructure;
using SimplCommerce.Infrastructure.Data;
using SimplCommerce.Module.Catalog.Models;
using SimplCommerce.Module.Core.Areas.Core.Controllers;
using SimplCommerce.Module.Core.Areas.Core.ViewModels;
using SimplCommerce.Module.Core.Models;
using SimplCommerce.Module.Core.Services.Util;
using SimplCommerce.Module.Member.Models;
using SimplCommerce.Module.Orders.Models;
using static SimplCommerce.Module.Core.Services.EcOrderReturnService;
using NPOI.HSSF.UserModel;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using System.Data;
using System.IO;
using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;

namespace SimplCommerce.Module.Core.Services
{
    public class OrderStatisticsService : IOrderStatisticsService
    {        
        private readonly ILogger _logger;
        private readonly IRepository<PlatformInfo> _platformInfoRepo;
        private readonly IRepository<PlatformAllowedIP> _platformAllowedIPRepo;
        private readonly IRepository<PlatformAuth> _platformAuthRepo;
        private readonly IRepository<PosToken> _posTokenRepository;
        private readonly IRepository<User> _userRepository;
        private readonly IRepository<Order> _orderRepository;
        private readonly IRepository<OrderProductDetail> _orderProductDetailRepository;


        public OrderStatisticsService(ILoggerFactory loggerFactory
            , IRepository<PlatformInfo> platformInfoRepo
            , IRepository<PlatformAllowedIP> platformAllowedIPRepo
            , IRepository<PlatformAuth> platformAuthRepo
            , IRepository<PosToken> posTokenRepository
             , IRepository<User> userRepository
            , IRepository<Order> orderRepository
            , IRepository<OrderProductDetail> orderProductDetailRepository) 
        {
            _logger = loggerFactory.CreateLogger<ExternalApiController>();
            _platformInfoRepo = platformInfoRepo;
            _platformAllowedIPRepo = platformAllowedIPRepo;
            _platformAuthRepo = platformAuthRepo;
            _posTokenRepository = posTokenRepository;
            _userRepository = userRepository;
            _orderRepository = orderRepository;
            _orderProductDetailRepository = orderProductDetailRepository;
        }



        #region QueryOrderStatisticsExcel
        /// <summary>
        /// 訂單統計
        /// </summary>
        /// <param name="form"></param>
        /// <returns></returns>
        public List<OrderStatisticsResponse> QueryOrderStatisticsTable(OrderStatisticsForm form)
        {
            List<OrderStatisticsResponse> result = new List<OrderStatisticsResponse>();

            List<Order> OrderList = _orderRepository.Query().ToList();
            //List<Order> QueryOrderList = new List<Order>();
            List<OrderProductDetail> OrderProductDetailList = new List<OrderProductDetail>();
            if (!string.IsNullOrEmpty(form.OrderNo))
            {
                OrderList = OrderList.Where(x => x.OrderNo == form.OrderNo).ToList();
            }
            if (!string.IsNullOrEmpty(form.BarCode))
            {
                OrderProductDetailList = _orderProductDetailRepository.Query().Where(x=>x.ProductBarCode == form.BarCode).ToList();
                List<Order> OrderListBarCode = new List<Order>();
                foreach(var orderProductDetail in OrderProductDetailList)
                {
                    var OrderDetail  = OrderList.Where(x=>x.Id == orderProductDetail.OrderId).FirstOrDefault();
                    OrderListBarCode.Add(OrderDetail);
                }
                OrderList = OrderListBarCode;
            }
            if (form.CreatedOnStart > form.CreatedOnEnd)
            {
                return null;
            }
            if (!string.IsNullOrEmpty(Convert.ToString(form.CreatedOnStart)) && !string.IsNullOrEmpty(Convert.ToString(form.CreatedOnEnd)))
            {
                OrderList = OrderList.Where(x=>x.CreatedOn > form.CreatedOnStart && x.CreatedOn < form.CreatedOnEnd).ToList();
            }
            if (!string.IsNullOrEmpty(form.OrderSource))
            {
                OrderList = OrderList.Where(x => form.OrderSource.Contains(Convert.ToString(x.OrderSource))).ToList();
            }
            if (!string.IsNullOrEmpty(form.PosStoreNo))
            {
                OrderList = OrderList.Where(x => x.PosStoreNo == form.PosStoreNo && x.OrderSource == 2).ToList();
            }
            if (!string.IsNullOrEmpty(form.TransactionType))
            {
                OrderList = OrderList.Where(x => form.TransactionType.Contains(Convert.ToString(x.TransactionType))).ToList();
            }
            if (!string.IsNullOrEmpty(form.OrderStatus))
            {
                OrderList = OrderList.Where(x => form.OrderStatus.Contains(Convert.ToString(x.OrderStatus))).ToList();
            }
            if (!string.IsNullOrEmpty(form.PaymentMethod))
            {
                OrderList = OrderList.Where(x => form.PaymentMethod.Contains(Convert.ToString(x.PaymentMethod))).ToList();
            }
            if (!string.IsNullOrEmpty(form.ShippingMethod))
            {
                OrderList = OrderList.Where(x => form.ShippingMethod.Contains(Convert.ToString(x.ShippingMethod))).ToList();
            }
            if (form.OrderScoreStart != 0 && form.OrderScoreEnd != 0) { 
                if (!string.IsNullOrEmpty(Convert.ToString(form.OrderScoreStart)) && !string.IsNullOrEmpty(Convert.ToString(form.OrderScoreEnd)))
                {
                    OrderList = OrderList.Where(x => x.OrderScore >= form.OrderScoreStart && x.OrderScore <= form.OrderScoreEnd).ToList();
                }
            }

            foreach (var order in OrderList.OrderBy(x=>x.Id)) 
            {               
                var orderProductDetailsData = _orderProductDetailRepository.Query().Where(x => x.OrderId == order.Id).ToList();
                var preProductBarCode = "";
                var TotalSalesQty = 0;
                var ReturnSalesQty = 0;
                var ExchangeSalesQty = 0;
                var Count = 0;
                foreach (var orderDetailItem in orderProductDetailsData.OrderBy(x=>x.ProductBarCode))
                {
                    OrderStatisticsResponse orderData = new OrderStatisticsResponse();                  

                    if ((!string.IsNullOrEmpty(preProductBarCode) && preProductBarCode != orderDetailItem.ProductBarCode))
                    {
                        orderData = new OrderStatisticsResponse();
                        //(A).	銷售訂單總數              
                        orderData.OrderNoCountTran1 = OrderList.Where(x => x.TransactionType == 1).Count();
                        //(B).	不重複銷售訂單人次
                        orderData.CustomerIdCount = OrderList.GroupBy(x => x.CustomerId).Count();
                        //(C).	退貨單總數
                        orderData.OrderNoCountTran2 = OrderList.Where(x => x.TransactionType == 2).Count();
                        //(D).	返修單總數
                        orderData.OrderNoCountTran3 = OrderList.Where(x => x.TransactionType == 3).Count();
                        //(E).	訂單商品總自費金額
                        orderData.TotalPayment = order.TotalPayment;
                        //(F).	訂單商品總使用[公費點數]
                        orderData.TotalMilitaryPoints = order.TotalMilitaryPoints;
                        //(G).	訂單商品總金額
                        orderData.TotalProductAmount = order.TotalProductAmount;
                        //(H).	運費
                        orderData.ShippingFee = order.ShippingFee;
                        //(I).	發票金額
                        orderData.InvoiceAmount = order.InvoiceAmount;
                        orderData.OrderId = order.Id;
                        orderData.BarCode = preProductBarCode;
                        //(J).	商品銷售數量
                        orderData.TotalSaleQuantity = TotalSalesQty;
                        //(K).	商品退貨數量
                        orderData.ReturnTotalSaleQuantity = ReturnSalesQty;
                        //(L).	商品返修數量
                        orderData.ExchangeTotalSaleQuantity = ExchangeSalesQty;
                        result.Add(orderData);
                        TotalSalesQty = 0;
                        ReturnSalesQty = 0;
                        ExchangeSalesQty = 0;
                    }
                   
                    TotalSalesQty += 1;
                    if (orderDetailItem.IsReturn == true && (orderDetailItem.IsExchange == false || orderDetailItem.IsExchange == null))
                    {
                        ReturnSalesQty += 1;
                    }
                    if (orderDetailItem.IsReturn == true && orderDetailItem.IsExchange == true)
                    {
                        ExchangeSalesQty += 1;
                    }    

                    preProductBarCode = orderDetailItem.ProductBarCode;
                    Count++;
                    if (Count == orderProductDetailsData.Count())                    
                    {
                        orderData = new OrderStatisticsResponse();
                        //(A).	銷售訂單總數              
                        orderData.OrderNoCountTran1 = OrderList.Where(x => x.TransactionType == 1).Count();
                        //(B).	不重複銷售訂單人次
                        orderData.CustomerIdCount = OrderList.GroupBy(x => x.CustomerId).Count();
                        //(C).	退貨單總數
                        orderData.OrderNoCountTran2 = OrderList.Where(x => x.TransactionType == 2).Count();
                        //(D).	返修單總數
                        orderData.OrderNoCountTran3 = OrderList.Where(x => x.TransactionType == 3).Count();
                        //(E).	訂單商品總自費金額
                        orderData.TotalPayment = order.TotalPayment;
                        //(F).	訂單商品總使用[公費點數]
                        orderData.TotalMilitaryPoints = order.TotalMilitaryPoints;
                        //(G).	訂單商品總金額
                        orderData.TotalProductAmount = order.TotalProductAmount;
                        //(H).	運費
                        orderData.ShippingFee = order.ShippingFee;
                        //(I).	發票金額
                        orderData.InvoiceAmount = order.InvoiceAmount;
                        orderData.OrderId = order.Id;
                        orderData.BarCode = orderDetailItem.ProductBarCode;
                        //(J).	商品銷售數量
                        orderData.TotalSaleQuantity = TotalSalesQty;
                        //(K).	商品退貨數量
                        orderData.ReturnTotalSaleQuantity = ReturnSalesQty;
                        //(L).	商品返修數量
                        orderData.ExchangeTotalSaleQuantity = ExchangeSalesQty;
                        result.Add(orderData);
                    }
                }
            }           
            return result;
        }     
        #endregion

   
    }
}
