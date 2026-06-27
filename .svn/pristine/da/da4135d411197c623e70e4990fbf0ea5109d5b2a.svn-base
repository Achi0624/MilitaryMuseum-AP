using System.Collections.Generic;
using System;
using System.Threading.Tasks;
using SimplCommerce.Infrastructure;
using SimplCommerce.Module.Core.Models;
using SimplCommerce.Module.Orders.Areas.Orders.ViewModels;
using SimplCommerce.Module.Orders.Models;
using SimplCommerce.Module.ShoppingCart.Areas.ShoppingCart.ViewModels;
using SimplCommerce.Module.Member.Models;
using SimplCommerce.Module.Core.Data;
using NPOI.SS.UserModel;

namespace SimplCommerce.Module.Orders.Services
{
    public interface IOrderService
    {
        Task<Result<Order>> CreateOrder(long cartId, string paymentMethod, decimal paymentFeeAmount, OrderStatus orderStatus = OrderStatus.New);

        Task<Result<Order>> CreateOrder(long cartId, string paymentMethod, decimal paymentFeeAmount, string shippingMethod, Address billingAddress, Address shippingAddress, OrderStatus orderStatus = OrderStatus.New);

        //Task<Dictionary<string, object>> CreateNewOrder(SimplDbContext dbContext, User user, long cartId, ConfirmCheckForm form, OrderStatus orderStatus = OrderStatus.New);

        Task<Dictionary<string, object>> CreateOrderNew(SimplDbContext dbContext, User user, long cartId, CreateOrderForm form, OrderStatus orderStatus = OrderStatus.New);

        void CancelOrderOld(Order order);

        Task<bool> CancelOrder(SimplDbContext dbContext, Order order, string reason);

        Task<bool> UpdateOrder(SimplDbContext dbContext, User user, Order order, OrderUpdateForm form);

        void UpdateRepairOrder(Order order);

        Task<decimal> GetTax(long cartId, string countryId, long stateOrProvinceId, string zipCode);

        Task<OrderTaxAndShippingPriceVm> UpdateTaxAndShippingPrices(long cartId, TaxAndShippingPriceRequestVm model);

        void CreateOrder(Order order);

        string OrderNoGenerate();

        List<OrderDetail> QueryOrderList(User user, string orderStatus, DateTimeOffset? orderTimeStart, DateTimeOffset? orderTimeEnd, string productOrOrder);

        Task<Order> QueryOrder(User user, string orderNo);

        List<Order> QueryAllOrderNonReadList(User user);

        List<Order> QueryReturnOrderList(User user, string orderNo);

        List<OrderProductDetail> QueryOrderProductDetail(long orderId);

        List<OrderDiscountDetail> QueryOrderDiscountDetail(long orderId);

        List<OrderReason> QueryOrderReasonList(int type);

        Task<OrderAuthorization> CreateOrderAuthorization(long orderId, int type);

        bool CheckAllowReturn(long orderId);

        bool UpOrderScore(OrderScoreForm form);

        bool UpOrderMeasurementsDataConfirmStatus(OrderMeasurementsDataConfirmStatusForm form);

        bool AgentNoticeReq(AgentNoticeForm form, User user);

        bool AgentNoticeResp(CustomerForm form, User user);

        List<OrderProductDetailInfo> GetReturnProductList(long orderId);

        Task<Dictionary<string, object>> ReturnEcOrderAsync(SimplDbContext dbContext, User u, Order returnOrder, ReturnOrderForm form);

        Task<Dictionary<string, object>> ReturnEcOrderAllAsync(SimplDbContext dbContext, User u, Order returnOrder, bool? isAgreeInvoice);

        Task<Dictionary<string, object>> ExchangeEcOrderAsync(SimplDbContext dbContext, User u, Order returnOrder, ReturnOrderForm form);

        Task<Dictionary<string, object>> RepairEcOrderAsync(SimplDbContext dbContext, User u, Order returnOrder, RepairOrderForm form);

        List<OrderLogisticsDetail> GetLogisticsDetailList(long orderId);

        Order GetOrder(long id);

        void cancelOrderMilitaryPointsAdjustmentRecord(User user, Order order);

        OrderAgent GetOrderAgent(long orderId);

        object QueryOrderListBackend(OrderQueryListBackendForm form);

        List<OrderExport> QueryOrderListForExport(OrderQueryListBackendForm form);

        IWorkbook BgExportOrders(List<OrderExport> orderList);

        List<MilitaryPoints_AdjustmentRecord> QueryMilitaryPointsAdjustmentRecordList(QueryPointsRecordForm form);

        List<PaymentAdjustmentRecord> QueryPaymentAdjustmentRecordList(QueryPaymentRecordForm form);

        bool sendCancelOrderAgent(String orderNo);

        int MeasureOrderStatus();

        bool checkOrderAgent();

        List<Order> sendmeasureOrderRemind();

        List<Order> sendOrderOverdue();

        List<Order> sendPreOrderOverdue();

        IWorkbook createBankStatement(DateTime dateTime);

        bool cancelBankStatement(DateTime dateTime);

        Task<Dictionary<string, object>> UpdateMeasureTime(User user, Order order, UpadateMeasureTime form);

        //Task<bool> InsertPreOrderFinalDate(SimplDbContext dbContext);

        Task<Dictionary<string, object>> CancelReturnOrder(BgOrderCancel form);

        Task<int> UpdateOrderNumber(SimplDbContext dbContext, string queryType, DateTime qyeryDate, OrderNumber currentOrderNumber);

        Task AutoFinishOrder();

        Task AutoCancelOrder();

        Task<Dictionary<string, object>> CheckNoPickUpCanceledReturnOrder();

        void ChangePaymentMethod(Order order, int paymentMethod);

        Task<(bool, string)> ChechReturnEnable(Order order);

        Task<(bool, string)> PlaceOrderEnable(bool isFirstDayOfYear);

    }
}
