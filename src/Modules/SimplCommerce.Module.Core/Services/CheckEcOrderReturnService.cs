using System;
using System.Linq;
using Microsoft.Extensions.Logging;
using SimplCommerce.Module.Orders.Models;
using SimplCommerce.Infrastructure.Data;
using SimplCommerce.Module.Core.Models;
using Microsoft.Extensions.Configuration;



namespace SimplCommerce.Module.Core.Services
{
    public class CheckEcOrderReturnService : ERPApiService, ICheckEcOrderReturnService
    {
        private readonly ILogger _logger;
        private readonly IRepository<Order> _orderRepository;
        private readonly IRepository<OrderProductDetail> _orderProductDetailRepository;
        private readonly IRepository<OrderLogisticsDetail> _orderLogisticsDetailRepo;
        private readonly IRepository<EcpayPartialRefundQueue> _ecpayPartialRefundQueueRepository;



        public CheckEcOrderReturnService(ILoggerFactory loggerFactory, IConfiguration config
            , IRepository<Order> orderRepository
            , IRepository<OrderProductDetail> orderProductDetailRepository
            , IRepository<OrderLogisticsDetail> orderLogisticsDetailRepo
            ,IRepository<EcpayPartialRefundQueue> ecpayPartialRefundQueue
            ) : base(loggerFactory, config)
        {
            _logger = loggerFactory.CreateLogger<CheckEcOrderReturnService>();
            _orderRepository = orderRepository;
            _orderProductDetailRepository = orderProductDetailRepository;
            _orderLogisticsDetailRepo = orderLogisticsDetailRepo;
            _ecpayPartialRefundQueueRepository = ecpayPartialRefundQueue;
        }

        /// <summary>
        /// 是否更新成290
        /// </summary>
        /// <param name="returnOrder"></param>
        /// <returns></returns>
        public bool CheckReturnOrder(Order returnOrder)
        {
            string execDesc = "API47-更新退款完成";
            DateTime min = new DateTime(1900, 1, 1);

            try
            {
                _logger.LogInformation($"{execDesc} start");
                bool invalidTime = returnOrder.InvalidTime.HasValue;
                bool applyRefundTime = returnOrder.ApplyRefundTime.HasValue;
                bool applyAllowenceTime = returnOrder.ApplyAllowanceTime.HasValue;
                bool refundTime = returnOrder.RefundTime.HasValue;
                bool returnMp = returnOrder.ReturnMilitaryPointsTime.HasValue;
                bool returnBonus = returnOrder.ReturnBonusTime.HasValue;
                bool returnVoucher = returnOrder.ReturnVoucherTime.HasValue;
                _logger.LogInformation($"{execDesc} check, invalidTime:{invalidTime}, applyAllowenceTime:{applyAllowenceTime}, applyRefundTime:{applyRefundTime}, refundTime:{refundTime}, returnMp:{returnMp}, returnBonus:{returnBonus}, returnVoucher:{returnVoucher}");
                if (applyAllowenceTime && returnOrder.ApplyAllowanceTime.Value != min)
                {
                    var oriOrder = _orderRepository.Query().Where(x => x.OrderNo == returnOrder.FirstOrderNo).FirstOrDefault();
                    if (oriOrder == null) { return false; }
                    if (oriOrder.InvoiceStatus != InvoiceStatus.DISCOUNT_INVOICE) { return false; }
                }
                if (applyRefundTime && returnOrder.ApplyRefundTime.Value != min)
                {
                    var partialRefund = _ecpayPartialRefundQueueRepository.Query().Where(x => x.OrderId == returnOrder.Id && x.Status == 1).FirstOrDefault();
                    if (partialRefund == null) { return false; }
                }
                if (invalidTime && applyRefundTime && applyAllowenceTime && refundTime && returnMp && returnBonus && returnVoucher)
                {
                    var opd = _orderProductDetailRepository.Query().Where(x => x.OrderId == returnOrder.Id).ToList();
                    if (opd.Count == 0 || opd == null) { return false; }
                    //修改訂單主檔訂單狀態
                    //修改訂單明細狀態
                    returnOrder.OrderStatus = (int)OrderStatusReturn.Complete;
                    foreach (var dopd in opd)
                    {
                        dopd.LogisticsStatusCode = (int)OrderStatusReturn.Complete;
                    }
                    _orderProductDetailRepository.SaveChanges();

                    // 新增退貨訂單物流明細
                    OrderLogisticsDetail orderLogistics = new OrderLogisticsDetail
                    {
                        OrderId = returnOrder.Id,
                        LogisticsStatusCode = (int)OrderStatusReturn.Complete,
                        LogisticsTime = DateTime.Now
                    };
                    _orderLogisticsDetailRepo.Add(orderLogistics);
                    _orderLogisticsDetailRepo.SaveChanges();
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"{execDesc}-發生錯誤");
                return false;
            }
        }


        public bool CheckReturnAndExchangeOrderDetail(string originalOrder, long originalOPDId, long productId, string rtnOrder)
        {
            string execDesc = "檢查是否有其他退換貨單進行中";
            bool check = false;
            int[] orderstatus = new int[] { (int)OrderStatusReturn.Canceled, (int)OrderStatusReturn.Complete, (int)OrderStatusExchange.Canceled };
            var rtnAndExcOrderList = _orderRepository.Query().Where(x => x.OriginalEcOrderNo == originalOrder && !orderstatus.Contains(x.OrderStatus) && x.OrderNo != rtnOrder).Select(x => x.Id).ToList();
            if (rtnAndExcOrderList != null && rtnAndExcOrderList.Count > 0)
            {
                var rtnAndExcOpdList = _orderProductDetailRepository.Query().Where(x => rtnAndExcOrderList.Contains(x.OrderId) && x.OriginalOPDId == originalOPDId && x.ProductId == productId).ToList();
                if (rtnAndExcOpdList.Count > 0)
                {
                    check = true;
                }
            }
            _logger.LogInformation($"{execDesc},check:{check}");
            return check;
        }
    }
}
