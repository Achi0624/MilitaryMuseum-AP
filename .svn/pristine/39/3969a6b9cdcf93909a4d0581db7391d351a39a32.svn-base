using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using SimplCommerce.Module.Catalog.Models;
using SimplCommerce.Module.Core.Areas.Core.ViewModels;
using SimplCommerce.Module.Core.Models;
using SimplCommerce.Module.Orders.Models;

namespace SimplCommerce.Module.Core.Services
{
    public interface IExternalApiService
    {
        /// <summary>
        /// 驗證取得授權碼
        /// </summary>
        /// <param name="form">傳遞取得授權碼</param>
        /// <param name="requestIP">請求IP</param>
        /// <returns>驗證結果</returns>
        Task<Dictionary<string, object>> VerifyPlatformAuth(EXGetAuthorizationViewModel form, string requestIP);

        /// <summary>
        /// 驗證BearerToken
        /// </summary>
        /// <param name="ctx">HttpContext Object</param>
        /// <returns>
        /// 0:      驗證成功
        /// -1:     無BearerToken
        /// -2:     驗證碼過期
        /// -3:     驗證碼無效
        /// -4:     查無對應驗證碼紀錄
        /// -5:     非合法來源IP
        /// -99:    Exception
        /// </returns>
        int VerifyBearerToken(HttpContext ctx);

        /// <summary>
        /// 驗證BearerToken
        /// </summary>
        /// <param name="ctx">HttpContext Object</param>
        /// <returns>
        /// 0:      驗證成功並回傳平台授權物件(PlatformAuth)
        /// -1:     無BearerToken
        /// -2:     驗證碼過期
        /// -3:     驗證碼無效
        /// -4:     查無對應驗證碼紀錄
        /// -5:     非合法來源IP
        /// -99:    Exception
        /// </returns>
        JWTVerifyResultViewModel InspectBearerToken(HttpContext ctx);

        bool VerifyUserPosToken(string token);

        bool VerifyPosSaleOrderPermission(string permission);

        Task UpdateOrderProductDetailStatusAsync(List<OrderProductDetail> detailList, DateTime pickupTime);
        
        Task UpdateOrderLogisticsDetail(long orderId, int status);

        List<EcOrderProductDetail> GetPickupEcOrderDetail(long orderId);

        List<EcOrderProductDetail> GetPickupEcOrderDetailAPI35(List<OrderProductDetail> detailList);

        List<ReturnEcOrderProductDetail> GetReturnEcOrderDetail(long orderId);

        List<EcOrderList> GetEcReturnOrder(DateTime returnTimeStart, DateTime returnTimeEnd);

        List<EcOrderExchangeItem> GetEcExchangeOrder(DateTime returnTimeStart, DateTime returnTimeEnd);

        List<CheckEcSaleOrderCancelDetail> CheckEcSaleOrderCancel(DateTime cancelTimeStart, DateTime cancelTimeEnd);

        List<CheckEcSaleOrderPaymentDetail> CheckEcSaleOrderPayment(DateTime paymentTimeStart, DateTime paymentTimeEnd);

        List<CheckEcSaleOrderDetail> CheckEcSaleOrder(String apiKey, String secret, DateTime orderTimeStart, DateTime orderTimeEnd);
        List<SaleOrderQueryDetail> GetSaleOrderQuery(string apiKey, string secret, SaleOrderQueryViewModel form);

        EcSaleOrderRequest EcSaleOrder(String apiKey, String secret, Order order);

        GetPickupEcOrdersViewModel GetPickupEcOrdersListType1(string apiKey, string secret, string storeNo, string memberMobile);

        GetPickupEcOrdersViewModel GetPickupEcOrdersListType2(string apiKey, string secret, long orderId, string storeNo);

        GetPickupEcOrdersViewModel GetPickupEcOrdersListType3(string apiKey, string secret, string decryptMobile, string storeNo);

        Task<int> PosSaleOrderAsync(User u, GetPosSaleOrderViewModel form);

        int ReturnEcOrder(User u, ReturnEcOrderViewModel form, int OrgOrderType);
        
        Task<int> ReturnEcOrderAPI51(User u, ReturnEcOrderViewModelAPI51 form, int OrgOrderType);

        public List<EcOrderReturnList> SearchCanReturnOrder(GetCanReturnOrder form, User queryuser, Order resultOrder);

        public void OrderReturn(EXGetReturnOrderViewModel form, User user);

        Task<BatchProductResponse> BatchProduct(BatchProductViewModel form);

        int CheckApiKeyFrom(string apiKey, string secret);

        int CheckVerifyFrom(JWTVerifyResultViewModel verify);

        Task<ReturnResult> BatchProductPublish(ProductPublish form);

        Task<List<BatchProductList>> QueryProductList();

        Task<EcOrderPaymentInvoiceResult> EcOrderPaymentInvoice(EcOrderPaymentInvoiceQuery form);

        Task<ReturnResult> EditMemberData(EditMemberData form);

        decimal? GetActualPrice(Product product);

        Task<List<ProductAttributeValue>> GetParentProductOptionCombinationListAsync(Product product);

        Task<bool> IsOrderPermittedAsync(User user, Product product);

        Task<bool> IsMilitaryPointRedeemPermittedAsync(User user, Product product, List<int> canUseMilitaryPointMemberTypeList);

        void GetProductMilitaryPointPurchaseQuantity(DateTime orderTime, long userId, long productId, string productSn, ref Dictionary<long, (int YearlyPurchaseQuantity, int PurchaseQuantity)> productIdDict, ref Dictionary<string, (int? YearlyQuantity, int PurchaseQuantity)> productSnDict, ref List<OrderPurchaseQuantity> opqInsertList, ref List<OrderPurchaseQuantity> opqUpdateList);

        void UpdateProductMilitaryPointPurchaseQuantity(long productId, string productSn, decimal productPrice, ref bool isUsedMilitaryPoint, ref decimal militaryPoints, ref decimal payment, ref int availableMilitaryPoints, ref Dictionary<long, (int YearlyPurchaseQuantity, int PurchaseQuantity)> productIdDict, ref Dictionary<string, (int? YearlyQuantity, int PurchaseQuantity)> productSnDict);

        void UpdateProductBonus(long productId, decimal productPrice, decimal bonusSalePrice, int bonusDiscountAmount, ref bool isUsedBonusStatus, ref decimal bonus, ref decimal payment, ref int availableBonus, ref decimal tempTotal);

        void UpdateProductVoucher(decimal productPrice, decimal remainPrice, ref decimal voucher, ref decimal payment, ref int availableVoucher, ref decimal tempTotal);

        bool IsReceivedProductConsistentWithOrder(string orderNo, Dictionary<string, int> receivedProductBarCodeDict);

        Task<bool> UpdateSaleOrderOrderStatus192To190(string orderNo, DateTime logisticsTime, string logisticsTrackingNumber, string partDeliveryReason);

        Task<ReturnResult> CancelEcReturnExchangeOrderAsync(string orderNo, string orderCancelReason);

        Task<ReturnResult> InsertOrUpdateBonus(InsertOrUpdateBonusViewModel form, string updateBy);

        Task BackupProduct(Product product, string updateType, string updateBy);

        Task UpdateLogistics(List<OrderProductDetail> oriOpd, List<OrderLogisticsDetail> old);

        Task<int> UserCountNonPickUpOrder(User user);

        void CloneOrder(Order order, int UpdateType);

        Task<ReturnResult> UpdareEcOrderNoShippingData(UpdateECSaleOrderShippingData form);

    }
}
