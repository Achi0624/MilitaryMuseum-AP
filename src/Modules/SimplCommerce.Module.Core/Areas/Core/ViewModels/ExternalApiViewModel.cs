using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Drawing;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion.Internal;
using Org.BouncyCastle.Bcpg.OpenPgp;

namespace SimplCommerce.Module.Core.Areas.Core.ViewModels
{
    /// <summary>
    /// 基礎範例-勿刪除
    /// </summary>
    public class ExternalApiViewModel
    {
        public string ParameterA { get; set; }
    }

    public class ExampleSendMailViewModel
    {
        public string email { get; set; }

        public string body { get; set; }

        public bool hasFile { get; set; }
    }

    public class ExmapleSendNotificationViewModel
    {
        public string title { get; set; }
        public string message { get; set; }
    }

    /// <summary>
    /// 平台取得授權碼請求Form
    /// </summary>
    public class EXGetAuthorizationViewModel
    {
        [Required(ErrorMessage = "The ApiKey field is required.")]
        public string ApiKey { get; set; }

        [Required(ErrorMessage = "The Secret field is required.")]
        public string Secret { get; set; }
    }

    public class GetMemberDataViewModel
    {
        public string MemberDataAuthorization { get; set; }

        public string MemberMobile { get; set; }
    }

    public class MemberDataResponseViewModel
    {
        public int ResponseCode { get; set; }

        public string MemberMobile { get; set; }

        public string Token { get; set; }

        public string TokenExpiresTime { get; set; }

        public int MemberSex { get; set; }

        public int MemberType { get; set; }

        public int AvailableMilitaryPoints { get; set; }

        public string? MilitaryNumber { get; set; }

        public string? Nickname { get; set; }

        public string Birthday { get; set; }
    }

    public class EXGetReturnOrderViewModel
    {
        public string StoreNo { get; set; }

        public string MemberMobile { get; set; }

        public string Token { get; set; }

        public string PosOrderReturnNo { get; set; }

        public DateTime OrderReturnTime { get; set; }

        public string OriginalOrderNo { get; set; }

        public string OrderNote { get; set; }

        public decimal TotalPayment { get; set; }

        public decimal TotalMilitaryPoints { get; set; }

        public decimal ReturnTotalProductAmount { get; set; }

        public int ReturnMethod { get; set; }

        public DateTime? ReturnTime { get; set; }

        public List<PosOrderReturnProductDetail> PosOrderReturnProductDetailList { get; set; }
    }
    public class PosOrderReturnProductDetail
    {
        public int OriginalOrderDetailNo { get; set; }
        public string ProductBarCode { get; set; }
        public string ProductName { get; set; }
        public decimal SalePrice { get; set; }
        public int ReturnQuantity { get; set; }
        public decimal ReturnDetailTotalPrice { get; set; }
        public decimal ReturnDetailTotalPayment { get; set; }
        public decimal ReturnDetailTotalMilitaryPoints { get; set; }
    }


    public class BatchCategoryViewModel
    {
        public List<FirstCategory> FirstCategoryList { get; set; }
        public List<SecondCategory> SecondCategoryList { get; set; }
    }

    public class FirstCategory
    {
        public string FirstCategoryNo { get; set; }
        public string FirstCategoryName { get; set; }
        public bool IsMilitary { get; set; }

    }

    public class SecondCategory
    {
        public string SecondCategoryNo { get; set; }
        public string SecondCategoryName { get; set; }
        public string FirstCategoryNo { get; set; }
        public string ErpCode { get; set; }
    }

    ///
    public class BatchmenumappingViewModel
    {
        public List<MenuList> MenuList { get; set; }

    }

    public class MenuList
    {
        public int MenuId { get; set; }
        public string MenuType { get; set; }
        public List<ErpCodeList> ErpCodeList { get; set; }

        public List<ProductList> ProductList { get; set; }

    }

    public class ErpCodeList
    {
        public string ErpCode { get; set; }
    }

    public class ProductList
    {
        public string ProductBarCode { get; set; }
    }


    //

    public class GetPickupEcOrdersListViewModel
    {
        public int QueryType { get; set; }

        public string StoreNo { get; set; }

        public string EcOrderPickupAuthorization { get; set; }

        public string MemberMobile { get; set; }
    }

    public class GetPosSaleOrderViewModel
    {
        public string StoreNo { get; set; }

        public string PosOrderNo { get; set; }

        public string PosPreOrderNo { get; set; }

        public string MemberMobile { get; set; }

        public string Token { get; set; }

        public string PermissionCode { get; set; }

        public DateTime OrderTime { get; set; }

        public string OrderNote { get; set; }

        public decimal TotalPayment { get; set; }

        public decimal TotalMilitaryPoints { get; set; }

        public decimal TotalProductAmount { get; set; }

        public int PaymentMethod { get; set; }

        public DateTime PaymentTime { get; set; }

        public string CreditCardInstallmentTerm { get; set; }

        public string CreditCardFirst6Digits { get; set; }

        public string CreditCardLast4Digits { get; set; }

        public string CreditCardInstitution { get; set; }

        public string InvoiceNo { get; set; }

        public decimal? InvoiceAmount { get; set; }

        public int? InvoiceType { get; set; }

        public DateTime? InvoiceTime { get; set; }

        public string InvoiceUniformNumbers { get; set; }

        public string InvoiceTitle { get; set; }

        public string InvoiceMobileCarrierNumber { get; set; }

        public string InvoiceDonate { get; set; }

        public List<PosOrderProductDetail> PosOrderProductDetailList { get; set; }
    }

    public class PosOrderProductDetail
    {
        public int OrderDetailNo { get; set; }

        public string ProductBarCode { get; set; }

        public string ProductName { get; set; }

        public decimal SalePrice { get; set; }

        public int SaleQuantity { get; set; }

        public decimal DetailTotalPrice { get; set; }

        public decimal DetailTotalPayment { get; set; }

        public decimal DetailTotalMilitaryPoints { get; set; }
    }

    public class GetPickupEcOrdersViewModel
    {
        public int ResponseCode { get; set; }

        public string StoreNo { get; set; }

        public string MemberMobile { get; set; }

        public string Token { get; set; }

        public string TokenExpiresTime { get; set; }

        public int EcOrderPickupDataCount { get; set; }

        public IList<EcOrderPickup> EcOrderPickupList { get; set; } = new List<EcOrderPickup>();
    }

    public class EcOrderPickup
    {
        public string EcOrderNo { get; set; }

        public string LogisticsTrackingNumber { get; set; }

        public DateTime? StoreArrivalTime { get; set; }

        public DateTime OrderTime { get; set; }

        public int OrderType { get; set; }

        public DateTime? MeasurementsTime { get; set; }

        public string OrderNote { get; set; }

        public string BuyerMobile { get; set; }

        public int LogisticsStatusCode { get; set; }

        public string? MilitaryNumber { get; set; }

        public string? Nickname { get; set; }

        public int ArrivalTimes { get; set; }

        public List<EcOrderProductDetail> EcOrderProductDetailList { get; set; }
    }

    public class EcOrderProductResponse
    {
        public int ResponseCode { get; set; }

        public string EcOrderNo { get; set; }

        public List<EcOrderProductDetail> EcOrderProductDetailList { get; set; }
    }

    public class EcOrderProductDetail
    {
        public long OrderDetailNo { get; set; }

        public string ProductBarCode { get; set; }

        public string ProductName { get; set; }

        public int ArrivalQuantity { get; set; }

        public string MeasurementsNote { get; set; }

        public int LogisticsStatusCode { get; set; }

        public DateTime? StoreArrivalTime { get; set; }

        public string LogisticsTrackingNumber { get; set; }
    }

    public class GetPickupEcOrderDetailViewModel
    {
        public string EcOrderNo { get; set; }

        public string StoreNo { get; set; }

        public string MemberMobile { get; set; }

        public string Token { get; set; }
    }

    public class PickupEcOrderViewModel
    {
        public string StoreNo { get; set; }

        public string MemberMobile { get; set; }

        public string Token { get; set; }

        public string EcOrderNo { get; set; }

        //public string LogisticsTrackingNumber { get; set; }

        public DateTime PickupTime { get; set; }
    }


    public class ReturnEcOrderViewModel
    {
        public string StoreNo { get; set; }

        public string MemberMobile { get; set; }

        public string Token { get; set; }

        public string EcOrderReturnNo { get; set; }

        public DateTime OrderReturnTime { get; set; }

        public string OriginalOrderNo { get; set; }

        public string OrderNote { get; set; }

        public decimal TotalPayment { get; set; }

        public decimal TotalMilitaryPoints { get; set; }

        public decimal ReturnTotalProductAmount { get; set; }

        public int ReturnMethod { get; set; }

        public DateTime? ReturnTime { get; set; }

        public List<EcOrderReturnProductDetailList> EcOrderReturnProductDetailList { get; set; }

    }
    public class EcOrderReturnProductDetailList
    {
        public long? OriginalOrderDetailNo { get; set; }

        public string ProductBarCode { get; set; }

        public string ProductName { get; set; }

        public decimal SalePrice { get; set; }

        public int ReturnQuantity { get; set; }

        public decimal ReturnDetailTotalPrice { get; set; }

        public decimal ReturnDetailTotalPayment { get; set; }

        public decimal ReturnDetailTotalMilitaryPoints { get; set; }

        public decimal ReturnDetailDiscountPrice { get; set; }

        public int ReturnDetailBonus { get; set; }

        //public decimal? ReturnDetailVoucherDiscountPrice { get; set; }

        //public decimal? ReturnDetailBonusDiscountPrice { get; set; }
    }

    public class ReturnEcOrderViewModelAPI51
    {
        public string StoreNo { get; set; }

        public string MemberMobile { get; set; }

        public string Token { get; set; }

        public string EcOrderReturnNo { get; set; }

        public DateTime OrderReturnTime { get; set; }

        public string OriginalOrderNo { get; set; }

        public string OrderNote { get; set; }

        public decimal TotalPayment { get; set; }

        public decimal TotalMilitaryPoints { get; set; }

        public decimal ReturnTotalProductAmount { get; set; }

        public int ReturnMethod { get; set; }

        public DateTime? ReturnTime { get; set; }

        public string ReturnName { get; set; }

        public string ReturnMobile { get; set; }
        
        public string ReturnAddress { get; set; }

        public List<EcOrderReturnProductDetailList> EcOrderReturnProductDetailList { get; set; }

    }
    public class PickupEcOrderResponse
    {
        public int ResponseCode { get; set; }

        public string MemberMobile { get; set; }

        public string StoreNo { get; set; }

        public string EcOrderNo { get; set; }
    }

    public class GetCanReturnOrder
    {
        public int QueryType { get; set; }
        [MaxLength(32)]
        public string StoreNo { get; set; }

        [MaxLength(1000)]
        public string EcOrderReturnAuthorization { get; set; }

        public string MemberMobile { get; set; }

    }

    public class ReturnEcOrderDetailViewModel
    {
        public string EcOrderNo { get; set; }

        public string StoreNo { get; set; }

        public string MemberMobile { get; set; }

        public string Token { get; set; }
    }

    public class ReturnEcOrderResponse
    {
        public int ResponseCode { get; set; }

        public string EcOrderNo { get; set; }

        public List<ReturnEcOrderProductDetail> EcOrderProductDetailList { get; set; }
    }

    public class ReturnEcOrderProductDetail
    {
        public long OrderDetailNo { get; set; }

        public string ProductBarCode { get; set; }

        public string ProductName { get; set; }

        public decimal SalePrice { get; set; }

        public int SaleQuantity { get; set; }

        public decimal DetailTotalPrice { get; set; }

        public decimal DetailTotalPayment { get; set; }

        public decimal DetailTotalMilitaryPoints { get; set; }

        //public int DetailTotalBonus { get; set; }

        //public decimal DetailBonusDiscountPrice { get; set; }

        //public decimal DetailVoucherDiscountPrice { get; set; }

        //public decimal DetailTotalDiscountPrice { get; set; }

        public string MeasurementsNote { get; set; }
    }

    public class EcOrderReturnList
    {
        public string EcOrderNo { get; set; }

        public DateTime OrderTime { get; set; }

        public int OrderType { get; set; }

        public DateTime? MeasurementsTime { get; set; }

        public string OrderNote { get; set; }

        public decimal TotalPayment { get; set; }

        public decimal TotalMilitaryPoints { get; set; }

        public decimal TotalProductAmount { get; set; }

        //public decimal TotalDiscountPrice { get; set; }

        //public int TotalBonus { get; set; }

        //public decimal TotalBonusDiscountPrice { get; set; }

        //public decimal TotalVoucherDiscountPrice { get; set; }

        public decimal ShippingFeeOriginalPrice { get; set; }

        public decimal ShippingFeeDiscountPrice { get; set; }

        public decimal ShippingFee { get; set; }

        public int? PaymentMethod { get; set; }

        public DateTime? PaymentTime { get; set; }

        public string? InvoiceNo { get; set; }

        public decimal? InvoiceAmount { get; set; }

        public int? InvoiceType { get; set; }

        public DateTime? InvoiceTime { get; set; }

        public List<ReturnEcOrderProductDetail> EcOrderProductDetailList { get; set; }
    }
    #region Saleable
    public class UpdateSalesableQuantityMovementByErpViewModel
    {
        public string EcSaleableQuantityMovementNo { get; set; }

        public DateTime MovementTime { get; set; }

        public string MovementReason { get; set; }

        public IList<MovementProductList> MovementProductList { get; set; } = new List<MovementProductList>();
    }

    public class MovementProductList
    {
        public string ProductBarCode { get; set; }

        public int CurrentQuantity { get; set; }
    }

    public class GetSalesableQuantityMovementByErpViewModel
    {
        public int ResponseCode { get; set; }

        public string MovementNo { get; set; }

        public DateTime MovementTime { get; set; }

        public IList<ErrorProductList> ErrorProductList { get; set; } = new List<ErrorProductList>();
    }

    public class ErrorProductList
    {
        public string ProductBarCode { get; set; }

        public int ErrorCode { get; set; }

        public string ErrorReason { get; set; }
    }

    public class StoreDiffProductList
    {
        public string StoreNo { get; set; }

        public List<string> ProductList { get; set; } = new List<string>();
    }

    public class ErpGetSalesableQuantityMovementByEcViewModel
    {
        public DateTime MovementTimeStart { get; set; }
        public DateTime MovementTimeEnd { get; set; }

    }

    public class ErpGetResponeSalesableQuantityMovementByEcViewModel
    {
        public int ResponseCode { get; set; }

        public int EcSaleableQuantityMovementDataCount { get; set; }

        public IList<EcSaleableQuantityMovementList> EcSaleableQuantityMovementList { get; set; } = new List<EcSaleableQuantityMovementList>();
    }

    public class EcSaleableQuantityMovementList
    {
        public string EcSaleableQuantityMovementNo { get; set; }

        public DateTime? MovementTime { get; set; }

        public int MovementType { get; set; }

        public string MovementOrderNo { get; set; }

        public IList<ErpMovementProductList> ErpMovementProductList { get; set; } = new List<ErpMovementProductList>();
    }

    public class ErpMovementProductList
    {
        public string ProductBarCode { get; set; }

        public bool QuantityAdjustment { get; set; }

        public int MovementQuantity { get; set; }
    }

    public class CompareSalesableQuantityDailyByErpViewModel
    {
        public DateTime DailyCloseDate { get; set; }

        public DateTime ErpDailyCloseTime { get; set; }

        public int DailyCloseProductDataCount { get; set; }

        public IList<DailyCloseProductList> DailyCloseProductList { get; set; } = new List<DailyCloseProductList>();
    }

    public class DailyCloseProductList
    {
        public string ProductBarCode { get; set; }

        public int SaleableQuantity { get; set; }
    }

    public class CompareResponeSalesableQuantityDailyByErpViewModel
    {
        public int ResponseCode { get; set; }

        public DateTime DailyCloseDate { get; set; }

        public DateTime ErpDailyCloseTime { get; set; }

        public IList<ErrorProductList> ErrorProductList { get; set; } = new List<ErrorProductList>();
    }

    public class EcSalesableQuantityMovementByEcViewModel
    {
        public string EcSaleableQuantityMovementNo { get; set; }

        public DateTime MovementTime { get; set; }

        public int MovementType { get; set; }

        public string MovementOrderNo { get; set; }

        public IList<EcMovementProductList> MovementProductList { get; set; } = new List<EcMovementProductList>();

    }

    public class EcMovementProductList
    {
        public string ProductBarCode { get; set; }

        public bool QuantityAdjustment { get; set; }

        public int MovementQuantity { get; set; }
    }


    public class EcRequestCheckSalesableQuantityByErpViewModel
    {
        public int StoreDataCount { get; set; }

        public IList<StoreList> StoreList { get; set; } = new List<StoreList>();
    }

    public class StoreList
    {
        public string StoreNo { get; set; }
        public IList<ProductSaleableQuantityList> ProductSaleableQuantityList { get; set; } = new List<ProductSaleableQuantityList>();
    }

    public class ProductSaleableQuantityList
    {
        public string ProductBarCode { get; set; }

        public int SaleableQuantity { get; set; }
    }

    public class EcResponeCheckSalesableQuantityByErpViewModel
    {
        public int ResponseCode { get; set; }

        public string ResponseMessage { get; set; }

        public IList<ErrorProductList> ErrorProductList { get; set; } = new List<ErrorProductList>();

        public IList<StoreDiffProductList> StoreDiffProductList { get; set; } = new List<StoreDiffProductList>();
    }

    public class EcResponeCheckSalesableQuantityMovementByErpViewModel
    {
        public int ResponseCode { get; set; }

        public int EcSaleableQuantityMovementDataCount { get; set; }

        public IList<EcSaleableQtyovementList> EcSaleableQtyMovementList { get; set; } = new List<EcSaleableQtyovementList>();
    }

    public class EcSaleableQtyovementList
    {
        public string EcSaleableQuantityMovementNo { get; set; }
        public DateTime MovementTime { get; set; }

        public string MovementReason { get; set; }
        public IList<MovementProdList> MovementProdList { get; set; } = new List<MovementProdList>();
    }

    public class MovementProdList
    {
        public string ProductBarCode { get; set; }

        public int CurrentQuantity { get; set; }
    }
    #endregion

    public class GetPosSaleOrderPermissionViewModel
    {
        public string PosPreOrderNo { get; set; }

        public string MemberMobile { get; set; }

        public string Token { get; set; }

        public List<PosPreOrderDetail> PosPreOrderDetailList { get; set; }
    }

    public class PosPreOrderDetail
    {
        public long OrderDetailNo { get; set; }

        public string ProductBarCode { get; set; }

        public string ProductName { get; set; }

        public int SaleQuantity { get; set; }
    }

    public class PosSaleOrderPermissionResponse
    {
        public int ResponseCode { get; set; }

        public string PosPreOrderNo { get; set; }

        public string MemberMobile { get; set; }

        public bool IsOrderPermitted { get; set; }

        public string PermissionCode { get; set; }

        public string PermissionExpirationTime { get; set; }

        public List<PosPreOrderPermittedDetail> PosPreOrderPermittedDetailList { get; set; }
    }

    public class PosPreOrderPermittedDetail
    {
        public long OrderDetailNo { get; set; }

        public string ProductBarCode { get; set; }

        public string ProductName { get; set; }

        public int SaleQuantity { get; set; }

        public bool IsProdPermitted { get; set; }

        public string NonPermittedReason { get; set; }

        public bool IsRankProduct { get; set; }

        public int YearlyMilitaryPointsPermissionQuantity { get; set; }

        public int YearlyMilitaryPointsPurchasedQuantity { get; set; }

        public int YearlyMilitaryPointsAvailableQuantity { get; set; }
    }

    public class EcSaleOrderViewModel
    {
        public string OrderNo { get; set; }

        //public string MemberMobile { get; set; }

        //public string Token { get; set; }
    }

    public class EcSaleOrderRequest
    {
        public string EcOrderNo { get; set; }

        public DateTime OrderTime { get; set; }

        public int OrderType { get; set; }

        public bool? IsCurrentSize { get; set; }
        public string MeasurementsStoreNo { get; set; }
        public DateTime? ReservationTime { get; set; }
        //  public DateTime? MeasurementsTime { get; set; }

        public string OrderNote { get; set; }

        public decimal TotalPayment { get; set; }

        public decimal TotalMilitaryPoints { get; set; }

        public decimal TotalProductAmount { get; set; }

        public decimal ShippingFeeOriginalPrice { get; set; }

        public decimal ShippingFeeDiscountPrice { get; set; }

        public decimal ShippingFee { get; set; }

        public int? PaymentMethod { get; set; }

        public DateTime? PaymentTime { get; set; }

        public string CreditCardInstallmentTerm { get; set; }

        public string CreditCardFirst6Digits { get; set; }

        public string CreditCardLast4Digits { get; set; }

        public string CreditCardInstitution { get; set; }

        public string InvoiceNo { get; set; }

        public decimal? InvoiceAmount { get; set; }

        public int? InvoiceType { get; set; }

        public DateTime? InvoiceTime { get; set; }

        public string InvoiceUniformNumbers { get; set; }

        public string InvoiceTitle { get; set; }

        public string InvoiceMobileCarrierNumber { get; set; }

        public string InvoiceDonate { get; set; }

        public string MilitaryNumber { get; set; }
        public string Nickname { get; set; }

        public int ShippingMethod { get; set; }

        public string StoreNo { get; set; }

        public string ReceiverName { get; set; }

        public string ReceiverMobile { get; set; }

        public string ReceiverAddress { get; set; }

        public bool? ReceiverAddressIsElevator { get; set; }

        public List<EcSaleOrderProductDetail> EcOrderProductDetailList { get; set; }

        //public Object MeasurementsData { get; set; }
        public int MemberSex { get; set; }
        public string MeasurementsData { get; set; }
        public string UpperMeasurementsData { get; set; }
        public string LowerMeasurementsData { get; set; }
        public string CoatMeasurementsData { get; set; }
        public string OtherMeasurementsData { get; set; }

        public DateTime? PreOrderShippingDate { get; set; }

        public decimal TotalDiscountPrice { get; set; }

        public int TotalBonus { get; set; }

        public decimal TotalBonusDiscountPrice { get; set; }

        //public decimal TotalVoucherDiscountPrice { get; set; }

        //public string CustomerOrderNote { get; set; }
    }

    public class EcSaleOrderProductDetail
    {
        public long OrderDetailNo { get; set; }

        public string ProductBarCode { get; set; }

        public string ProductName { get; set; }

        public decimal SalePrice { get; set; }

        public int SaleQuantity { get; set; }

        public decimal DetailTotalPrice { get; set; }

        public decimal DetailTotalPayment { get; set; }

        public decimal DetailTotalMilitaryPoints { get; set; }

        public int MeasrueType { get; set; }

        public decimal DetailTotalDiscountPrice { get; set; }

        public int DetailTotalBonus { get; set; }

        public string MeasurementsNote { get; set; }

        public string OrderDetailNote { get; set; }

        //public decimal DetailTotalVoucherDiscountPrice { get; set; }
    }

    public class EcSaleOrderResponse
    {
        public int ResponseCode { get; set; }

        public string EcOrderNo { get; set; }
    }

    public class CheckEcSaleOrderViewModel

    {
        public DateTime EcOrderTimeStart { get; set; }

        public DateTime EcOrderTimeEnd { get; set; }
    }


    public class CatalogMenu
    {
        public long id { get; set; }
        [StringLength(256)]
        public string MenuName { get; set; }

        public int MenuLevel { get; set; }

        public long? ParentMenuId { get; set; }

        public bool IsPublished { get; set; }

        public bool IsAvailable { get; set; }
    }

    public class CatalogMenuResponse

    {
        public int ResponseCode { get; set; }
        public List<CatalogMenu> MenuList { get; set; }

    }



    public class CheckEcSaleOrderResponse
    {
        public int ResponseCode { get; set; }

        public int EcOrderDataCount { get; set; }

        public List<CheckEcSaleOrderDetail> EcOrderList { get; set; }
    }

    public class GetMenuResponse
    {
        public string EcOrderNo { get; set; }
    }



    public class CheckEcSaleOrderShipmentApprovalResponse
    {
        public int ResponseCode { get; set; }

        public string EcOrderNo { get; set; }

        public string OrderCancelTime { get; set; }

        public String OrderCancelReason { get; set; }
    }

    public class CheckEcSaleOrderDetail
    {
        public string EcOrderNo { get; set; }

        public DateTime OrderTime { get; set; }

        public int OrderType { get; set; }

        public bool? IsCurrentSize { get; set; }

        public string MeasurementsStoreNo { get; set; }

        public DateTime? ReservationTime { get; set; }
        //public DateTime? MeasurementsTime { get; set; }

        public string OrderNote { get; set; }

        public decimal TotalPayment { get; set; }

        public decimal TotalMilitaryPoints { get; set; }

        public decimal TotalProductAmount { get; set; }

        public decimal ShippingFeeOriginalPrice { get; set; }

        public decimal ShippingFeeDiscountPrice { get; set; }

        public decimal ShippingFee { get; set; }

        public int? PaymentMethod { get; set; }

        public DateTime? PaymentTime { get; set; }

        public string CreditCardInstallmentTerm { get; set; }

        public string CreditCardFirst6Digits { get; set; }

        public string CreditCardLast4Digits { get; set; }

        public string CreditCardInstitution { get; set; }

        public string InvoiceNo { get; set; }

        public decimal? InvoiceAmount { get; set; }

        public int? InvoiceType { get; set; }

        public DateTime? InvoiceTime { get; set; }

        public string InvoiceUniformNumbers { get; set; }

        public string InvoiceTitle { get; set; }

        public string InvoiceMobileCarrierNumber { get; set; }

        public string InvoiceDonate { get; set; }

        public string MilitaryNumber { get; set; }

        public string Nickname { get; set; }

        public int ShippingMethod { get; set; }

        public string StoreNo { get; set; }

        public string ReceiverName { get; set; }

        public string ReceiverMobile { get; set; }

        public string ReceiverAddress { get; set; }

        public bool? ReceiverAddressIsElevator { get; set; }

        public List<EcSaleOrderProductDetail> EcOrderProductDetailList { get; set; }

        public int? MemberSex { get; set; }

        public string MeasurementsData { get; set; }

        public string UpperMeasurementsData { get; set; }

        public string LowerMeasurementsData { get; set; }

        public string CoatMeasurementsData { get; set; }

        public string OtherMeasurementsData { get; set; }

        public string PreOrderShippingDate { get; set; }

        public decimal TotalDiscountPrice { get; set; }

        public int TotalBonus { get; set; }

        public decimal TotalBonusDiscountPrice { get; set; }

        //public string CustomerOrderNote { get; set; }
    }

    public class CheckEcOrderReturnViewModel
    {
        public DateTime EcOrderReturnTimeStart { get; set; }
        public DateTime EcOrderReturnTimeEnd { get; set; }
    }
    public class CheckEcOrderExchangeViewModel
    {
        public DateTime EcOrderExchangeTimeStart { get; set; }
        public DateTime EcOrderExchangeTimeEnd { get; set; }
    }

    public class EcSaleOrderCancelViewModel
    {
        public string OrderNo { get; set; }

        public string OrderCancelReason { get; set; }

        //public string Token { get; set; }
    }

    public class EcSaleOrderCancelRequest
    {
        public string EcOrderNo { get; set; }

        public DateTime OrderCancelTime { get; set; }

        public string OrderCancelReason { get; set; }
    }

    public class CheckEcSaleOrderCancelViewModel

    {
        public DateTime EcOrderCancelTimeStart { get; set; }

        public DateTime EcOrderCancelTimeEnd { get; set; }
    }

    public class CheckEcSaleOrderCancelResponse
    {
        public int ResponseCode { get; set; }

        public int EcOrderCancelDataCount { get; set; }

        public List<CheckEcSaleOrderCancelDetail> EcOrderCancelList { get; set; }
    }

    public class CheckEcSaleOrderCancelDetail
    {
        public string EcOrderNo { get; set; }

        public DateTime? OrderCancelTime { get; set; }

        public string OrderCancelReason { get; set; }
    }

    public class EcOrderReturnViewModel
    {
        public String EcOrderReturnNo { get; set; }
    }
    public class EcOrderExchangeView
    {
        public String EcOrderExchangeNo { get; set; }
    }

    public class CheckEcSaleOrderShipmentApprovalViewModel
    {
        public String EcOrderNo { get; set; }
    }


    public class GetMenuViewModel
    {
        //public String EcOrderNo { get; set; }
    }



    public class EcOrderList
    {
        public string EcOrderReturnNo { get; set; }
        public DateTime OrderReturnTime { get; set; }
        public string OriginalOrderNo { get; set; }
        public string OrderNote { get; set; }
        public int ReturnAndExchangeCount { get; set; }
        public decimal TotalPayment { get; set; }
        public decimal TotalMilitaryPoints { get; set; }
        public decimal ReturnTotalProductAmount { get; set; }
        public decimal ShippingFeeOriginalPrice { get; set; }
        public decimal ShippingFeeDiscountPrice { get; set; }
        public decimal ShippingFee { get; set; }
        public int? ReturnMethod { get; set; }
        public DateTime? ReturnTime { get; set; }
        public string MilitaryNumber { get; set; }
        public string Nickname { get; set; }
        public string ReceiverName { get; set; }
        public string ReceiverMobile { get; set; }
        public string ReceiverAddress { get; set; }
        public bool? ReceiverAddressIsElevator { get; set; }
        public decimal TotalDiscountPrice { get; set; }
        public int TotalBonus { get; set; }
        public decimal TotalBonusDiscountPrice { get; set; }
        //public decimal TotalVoucherDiscountPrice { get; set; }
        public List<EcOrderReturnProductDetailList> EcOrderReturnProductDetailList { get; set; }
    }

    public class EcOrderExchangeViewModel
    {
        public string EcExchangeOrderNo { get; set; }
        public int OrderType { get; set; }
        public DateTime OrderTime { get; set; }
        public string OriginalOrderNo { get; set; }
        public string OrderNote { get; set; }
        public int ReturnAndExchangeCount { get; set; }
        public decimal TotalProductAmount { get; set; }
        public decimal TotalPayment { get; set; }
        public decimal TotalMilitaryPoints { get; set; }
        public decimal ShippingFeeOriginalPrice { get; set; }
        public decimal ShippingFeeDiscountPrice { get; set; }
        public decimal ShippingFee { get; set; }
        public int? PaymentMethod { get; set; }
        public DateTime? PaymentTime { get; set; }
        public string CreditCardInstallmentTerm { get; set; }
        public string CreditCardFirst6Digits { get; set; }
        public string CreditCardLast4Digits { get; set; }
        public string CreditCardInstitution { get; set; }
        public string InvoiceNo { get; set; }
        public decimal? InvoiceAmount { get; set; }
        public int? InvoiceType { get; set; }
        public DateTime? InvoiceTime { get; set; }
        public string InvoiceUniformNumbers { get; set; }
        public string InvoiceTitle { get; set; }
        public string InvoiceMobileCarrierNumber { get; set; }
        public string InvoiceDonate { get; set; }
        public string MilitaryNumber { get; set; }
        public string Nickname { get; set; }
        public int ShippingMethod { get; set; }
        public string? StoreNo { get; set; }
        public string ReceiverName { get; set; }
        public string ReceiverMobile { get; set; }
        public string ReceiverAddress { get; set; }
        public bool? ReceiverAddressIsElevator { get; set; }
        public List<EcOrderExchangeProductDetail> EcOrderExchangeProductDetailList { get; set; }
        //public List<EcOrderReturnProductDetailList> EcOrderReturnProductDetailList { get; set; }
    }


    public class EcOrderExchangeProductDetail
    {
        public long? OrderDetailNo { get; set; }
        public long? OriginalOrderDetailNo { get; set; }
        public string ProductBarCode { get; set; }
        public string ProductName { get; set; }
        public decimal SalePrice { get; set; }
        public int SaleQuantity { get; set; }
        public decimal DetailTotalPrice { get; set; }
        public decimal DetailTotalPayment { get; set; }
        public decimal DetailTotalMilitaryPoints { get; set; }
    }

    public class EcOrderExchangeItem
    {
        public string EcExchangeOrderNo { get; set; }
        public int OrderType { get; set; }
        public DateTime OrderTime { get; set; }
        public string OriginalOrderNo { get; set; }
        public string OrderNote { get; set; }
        public int ReturnAndExchangeCount { get; set; }
        public decimal TotalProductAmount { get; set; }
        public decimal TotalPayment { get; set; }
        public decimal TotalMilitaryPoints { get; set; }
        public decimal ShippingFeeOriginalPrice { get; set; }
        public decimal ShippingFeeDiscountPrice { get; set; }
        public decimal ShippingFee { get; set; }
        public int? PaymentMethod { get; set; }
        public DateTime? PaymentTime { get; set; }
        public string CreditCardInstallmentTerm { get; set; }
        public string CreditCardFirst6Digits { get; set; }
        public string CreditCardLast4Digits { get; set; }
        public string CreditCardInstitution { get; set; }
        public string InvoiceNo { get; set; }
        public decimal? InvoiceAmount { get; set; }
        public int? InvoiceType { get; set; }
        public DateTime? InvoiceTime { get; set; }
        public string InvoiceUniformNumbers { get; set; }
        public string InvoiceTitle { get; set; }
        public string InvoiceMobileCarrierNumber { get; set; }
        public string InvoiceDonate { get; set; }
        public string MilitaryNumber { get; set; }
        public string Nickname { get; set; }
        public int ShippingMethod { get; set; }
        public string StoreNo { get; set; }
        public string ReceiverName { get; set; }
        public string ReceiverMobile { get; set; }
        public string ReceiverAddress { get; set; }
        public bool? ReceiverAddressIsElevator { get; set; }
        public List<EcOrderExchangeProductDetail> EcOrderExchangeProductDetailList { get; set; }
        //public List<EcOrderReturnProductDetailList> EcOrderReturnProductDetailList { get; set; }
    }

    public class GetReservationMeasurementsOrderViewModel
    {
        public string MeasurementsStoreNo { get; set; }

        public DateTime ReservationDateStart { get; set; }

        public DateTime ReservationDateEnd { get; set; }
    }

    public class BatchProductViewModel
    {
        public List<OptionData> OptionList { get; set; }

        public List<ProductData> ProductList { get; set; }
    }

    public class OptionData
    {
        public string OptionNo { get; set; }

        public string OptionName { get; set; }

        public int OptionType { get; set; }

        public int Sort { get; set; }
    }

    public class ProductData
    {
        public string ProductBarCode { get; set; }

        public string ProductName { get; set; }

        public string ParentProductBarCode { get; set; }

        public string ErpCode { get; set; }

        public string SN { get; set; }

        public long? MainMenuId { get; set; }

        public decimal OriginalPrice { get; set; }

        public decimal SalePrice { get; set; }

        public decimal? SpecialPrice { get; set; }

        public bool? IsPublished { get; set; }

        public bool? IsAllowReturn { get; set; }

        public bool? IsPreOrder { get; set; }

        public bool IsMeasurements { get; set; }

        public bool IsMilitaryTagsPrint { get; set; }
        public int MeasrueType { get; set; }

        public bool? IsIndividualPurchase { get; set; }

        public bool? IsAutoRemove { get; set; }

        public bool? IsMaleRestriction { get; set; }

        public bool? IsFemaleRestriction { get; set; }

        public bool? IsRankRestriction { get; set; }

        public int? MilitaryPointsYealyQuantity { get; set; }

        public string Description { get; set; }

        public string DescriptionSeo { get; set; }

        public string ShortDescription { get; set; }

        public string Specification { get; set; }
        public string SpecificationSeo { get; set; }

        public string ShoppingNote { get; set; }

        public string DeliveryNote { get; set; }

        public string DeliveryType { get; set; }

        public string MetaTitle { get; set; }

        public DateTime? PreOrderShippingDate { get; set; }

        public int? SpecificationCount { get; set; }

        public int? BonusType { get; set; }

        public int AllowedSaleType { get; set; }

        public List<ProductFileData> ProductFileNameList { get; set; }

        public List<ProductOptionData> ProductOptionList { get; set; }

        public List<ProductOptionValueData> ProductOptionValueList { get; set; }
    }

    public class ProductFileData
    {
        public int FileDisplayPlace { get; set; }

        public string FileName { get; set; }

        public int? Sort { get; set; }
    }

    public class ProductOptionData
    {
        public string OptionNo { get; set; }

        public string AllOptionValue { get; set; }

        public int? SizeRestrictionType { get; set; }

        public int? SizeRestrictionRange { get; set; }
    }

    public class ProductOptionValueData
    {
        public string OptionNo { get; set; }

        public string OptionValue { get; set; }
    }

    public class BatchProductResponse
    {
        public int ResponseCode { get; set; }

        public string ResponseMsg { get; set; }

        public string ErrorMsg { get; set; }
    }

    public class ProductOptionJson
    {
        public string Key { get; set; }

        public string Display { get; set; }
    }

    public class CheckEcSaleReturnDetail
    {
        public string EcOrderNo { get; set; }

        public decimal? ReturnShippingfee { get; set; }

        public string ReturnMemo { get; set; }

        public DateTime? RefundTime { get; set; }

        public DateTime? AllowanceTime { get; set; }

        public DateTime? InvalidTime { get; set; }

        public List<ReturnDetailList> ReturnDetail { get; set; }

    }

    public class ReturnDetailList
    {
        public string ProductBarCode { get; set; }

        public int ReturnQuantity { get; set; }

        // 退點數 
        public decimal ReturnMilitaryPoints { get; set; }

        // 退金額
        public decimal ReturnPayment { get; set; }

        // 退紅利
        public int? ReturnBonus { get; set; }

        // 退購物金
        public int? ReturnVoucher { get; set; }

    }

    public class ReturnResult
    {
        public string Message { get; set; }

        public int? Code { get; set; }
    }

    public class ProductPublish
    {
        public List<string> PublishBarcodeList { get; set; }

        public List<string> UnPublishBarcodeList { get; set; }
    }

    public class BatchProductList
    {
        public string BarCode { get; set; }

        public string ProductName { get; set; }

        public string MetaTitle { get; set; }

        public string ParentBarcode { get; set; }

        public string SN { get; set; }

        public long? MainMenuId { get; set; }

        public decimal? SalePrice { get; set; }

        public decimal? OriginalPrice { get; set; }

        public decimal? SpecialPrice { get; set; }

        public bool isPublish { get; set; }

        public bool? IsAllowReturn { get; set; }

        public DateTime? PreOrderShippingDate { get; set; }

        public bool? IsMeasurements { get; set; }

        public int MeasrueType { get; set; }

        public bool? IsMaleRestriction { get; set; }

        public bool? IsFemaleRestriction { get; set; }

        public int SaleableQuantity { get; set; }

        public int AllowedSaleType { get; set; }
    }

    public class EcOrderPaymentInvoiceQuery
    {
        public string EcOrderNo { get; set; }
    }

    public class EcOrderPaymentInvoiceResult
    {
        public string Message { get; set; }

        public int? Code { get; set; }

        public List<EcPayResult> EcPayList { get; set; }

        public List<LinePayResult> LinePayList { get; set; }

        public List<InvoiceResult> InvoiceList { get; set; }

        public List<ICashPayResult> ICashPayList { get; set; }

    }

    public class EcPayResult
    {
        public string MerchantTradeNo { get; set; }

        public int TradeCount { get; set; }

        public int Status { get; set; }

        public string TradeNo { get; set; }

        public DateTime? CreatedOn { get; set; }

        public DateTime? LatestUpdatedOn { get; set; }
    }

    public class LinePayResult
    {
        public long LinePayTransactionId { get; set; }

        public int TradeCount { get; set; }

        public int Status { get; set; }

        public long? RefundTransactionId { get; set; }

        public DateTime? CreatedOn { get; set; }

        public DateTime? LatestUpdatedOn { get; set; }
    }

    public class ICashPayResult
    {
        public string MerchantTradeNo { get; set; }

        public int TradeCount { get; set; }

        public int Status { get; set; }

        public string TradeNo { get; set; }

        public DateTime? CreatedOn { get; set; }

        public DateTime? LatestUpdatedOn { get; set; }
    }

    public class EditMemberData
    {
        public string PhoneAndMilitaryNumber { get; set; }

        public DateTime? Birthday { get; set; }

        public int? Sex { get; set; }
    }

    public class InvoiceResult
    {
        public int InvoiceStatus { get; set; }

        public string InvoiceNo { get; set; }

        public string InvoiceDate { get; set; }

        public decimal? SalesAmount { get; set; }

        public string RandomNumber { get; set; }

        public string AllowNo { get; set; }

        public string AllowanceTempDate { get; set; }

        public string TempExpireDate { get; set; }

        public string AllowanceDate { get; set; }

        public int? RemainAllowanceAmt { get; set; }

        public string InvalidReason { get; set; }

        public DateTime? InvalidDate { get; set; }

        public DateTime? CreatedOn { get; set; }
    }

    public class EcReturnExchangeOrderCancelViewModel
    {
        //[EC平台退/換貨單]編號
        public string EcOrderNo { get; set; }

        //取消原因
        public string OrderCancelReason { get; set; }
    }

    public class ErpReturnEcOrder
    {
        public string StoreNo { get; set; }

        public DateTime OrderReturnTime { get; set; }

        public string OriginalOrderNo { get; set; }

        public string EcOrderReturnNo { get; set; }

        public string OrderNote { get; set; }

        public string ReturnName { get; set; }

        public string ReturnMobile { get; set; }

        public string ReturnAddress { get; set; }

        public List<ErpReturnOrderProductList> EcOrderReturnProductDetailList { get; set; }

    }

    public class ErpReturnOrderProductList
    {
        public long? OriginalOrderDetailNo { get; set; }

        public string ProductBarCode { get; set; }

        public int ReturnQuantity { get; set; }
    }

    public class InsertOrUpdateBonusViewModel
    {
        public List<InsertOrUpdateBonus> BonusTypeList { get; set; }
    }

    public class InsertOrUpdateBonus
    {
        public int BonusType { get; set; }

        public string Name { get; set; }

        public decimal DiscountPercentage { get; set; }
    }

    public class UpdateECSaleOrderShippingData
    {
        public string EcOrderNo { get; set; }

        public string StoreNo { get; set; }

        public string ReceiverName { get; set; }

        public string ReceiverMobile { get; set; }

        public string ReceiverAddress { get; set; }

    }

    #region OrderPayment
    public class EcSaleOrderPaymentViewModel
    {
        public string OrderNo { get; set; }
    }

    public class EcSaleOrderPaymentRequest
    {
        public string EcOrderNo { get; set; }

        public DateTime OrderPaymentTime { get; set; }

        public DateTime? MeasurementsDataConfirmTime { get; set; }
        public string? MeasurementsData { get; set; }
        public string UpperMeasurementsData { get; set; }
        public string LowerMeasurementsData { get; set; }
        public string CoatMeasurementsData { get; set; }
        public string OtherMeasurementsData { get; set; }
    }

    public class CheckEcSaleOrderPaymentViewModel

    {
        public DateTime EcOrderPaymentTimeStart { get; set; }

        public DateTime EcOrderPaymentTimeEnd { get; set; }
    }

    public class CheckEcSaleOrderPaymentResponse
    {
        public int ResponseCode { get; set; }

        public int EcOrderPaymentDataCount { get; set; }

        public List<CheckEcSaleOrderPaymentDetail> EcOrderPaymentList { get; set; }
    }

    public class CheckEcSaleOrderPaymentDetail
    {
        public string EcOrderNo { get; set; }

        public DateTime? OrderPaymentTime { get; set; }
        public DateTime? MeasurementsDataConfirmTime { get; set; }
        public string? MeasurementsData { get; set; }
        public string UpperMeasurementsData { get; set; }
        public string LowerMeasurementsData { get; set; }
        public string CoatMeasurementsData { get; set; }
        public string OtherMeasurementsData { get; set; }
    }

    #endregion

    #region OrderQuery
    public class SaleOrderQueryViewModel
    {
        public string OrderNo { get; set; }

        public DateTime? OrderCreateTimeStart { get; set; }

        public DateTime? OrderCreateTimeEnd { get; set; }

        public DateTime? PaymentTimeStart { get; set; }

        public DateTime? PaymentTimeEnd { get; set; }

        public DateTime? InvoiceTimeTimeStart { get; set; }

        public DateTime? InvoiceTimeTimeEnd { get; set; }

        public int? OrderType { get; set; }

        public int? TransactionType { get; set; }

        public int? OrderSource { get; set; }

    }

    public class SaleOrderQueryDetail
    {
        public string OrderNo { get; set; }

        public DateTime OrderTime { get; set; }

        public int? OrderSource { get; set; }

        public string PosStoreNo { get; set; }

        public int TransactionType { get; set; }

        public string OriginalOrderNo { get; set; }

        public int OrderStatus { get; set; }

        public int OrderType { get; set; }

        public bool? IsCurrentSize { get; set; }

        public string MeasurementsStoreNo { get; set; }

        public DateTime? ReservationTime { get; set; }
        //public DateTime? MeasurementsTime { get; set; }

        public int? MeasurementsDataConfirmStatus { get; set; }

        public DateTime? MeasurementsDataConfirmTime { get; set; }

        public string OrderNote { get; set; }

        public decimal TotalPayment { get; set; }

        public decimal TotalMilitaryPoints { get; set; }

        public decimal TotalProductAmount { get; set; }

        public decimal ShippingFeeOriginalPrice { get; set; }

        public decimal ShippingFeeDiscountPrice { get; set; }

        public decimal ShippingFee { get; set; }

        public int? PaymentMethod { get; set; }

        public DateTime? PaymentTime { get; set; }

        public string CreditCardInstallmentTerm { get; set; }

        public string CreditCardFirst6Digits { get; set; }

        public string CreditCardLast4Digits { get; set; }

        public string CreditCardInstitution { get; set; }

        public string InvoiceNo { get; set; }

        public decimal? InvoiceAmount { get; set; }

        public int? InvoiceType { get; set; }

        public DateTime? InvoiceTime { get; set; }

        public string InvoiceUniformNumbers { get; set; }

        public string InvoiceTitle { get; set; }

        public string InvoiceMobileCarrierNumber { get; set; }

        public string InvoiceDonate { get; set; }

        public string MilitaryNumber { get; set; }

        public string MemberMobile { get; set; }

        public string Nickname { get; set; }

        public int ShippingMethod { get; set; }

        public string StoreNo { get; set; }

        public string ReceiverName { get; set; }

        public string ReceiverMobile { get; set; }

        public string ReceiverAddress { get; set; }

        public bool? ReceiverAddressIsElevator { get; set; }

        public int? MemberSex { get; set; }

        public string MeasurementsData { get; set; }

        public string UpperMeasurementsData { get; set; }

        public string LowerMeasurementsData { get; set; }

        public string CoatMeasurementsData { get; set; }

        public string OtherMeasurementsData { get; set; }

        public bool HasDeliverySignatureImage { get; set; }

        public string PreOrderShippingDate { get; set; }

        public decimal TotalDiscountPrice { get; set; }

        public int TotalBonus { get; set; }

        public decimal TotalBonusDiscountPrice { get; set; }
        
        //public decimal TotalVoucherDiscountPrice { get; set; }

        //public string CustomerOrderNote { get; set; }

        public List<OrderProductDetailList> OrderProductDetailList { get; set; }
    }

    public class SaleOrderResponse
    {
        public int ResponseCode { get; set; }

        public int OrderDataCount { get; set; }

        public List<SaleOrderQueryDetail> OrderList { get; set; }
    }
    public class OrderProductDetailList
    {
        public long OrderDetailNo { get; set; }

        public string ProductBarCode { get; set; }

        public string ProductName { get; set; }

        public decimal SalePrice { get; set; }

        public int SaleQuantity { get; set; }

        public bool IsReturn { get; set; }

        public int LogisticsStatusCode { get; set; }

        public decimal DetailTotalPrice { get; set; }

        public decimal DetailTotalPayment { get; set; }

        public decimal DetailTotalMilitaryPoints { get; set; }

        public int MeasrueType { get; set; }

        public string MeasurementsNote { get; set; }

        public decimal DetailTotalDiscountPrice { get; set; }

        public int DetailTotalBonus { get; set; }

        public string OrderDetailNote { get; set; }

        //public decimal DetailVoucherDiscountPrice { get; set; }

    }
    #endregion

    #region OrderStatisticsResponse
    public class OrderStatisticsResponse
    {
        public long OrderId { get; set; }
        public string BarCode { get; set; }
        public long OrderNoCountTran1 { get; set; }
        public long CustomerIdCount { get; set; }
        public long OrderNoCountTran2 { get; set; }
        public long OrderNoCountTran3 { get; set; }
        public decimal TotalPayment { get; set; }
        public decimal TotalMilitaryPoints { get; set; }
        public decimal TotalProductAmount { get; set; }
        public decimal ShippingFee { get; set; }
        public decimal? InvoiceAmount { get; set; }
        public int TotalSaleQuantity { get; set; }
        public int ReturnTotalSaleQuantity { get; set; }
        public int ExchangeTotalSaleQuantity { get; set; }

    }
    #endregion
}
