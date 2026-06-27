using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Newtonsoft.Json;
using SimplCommerce.Infrastructure.Models;
using SimplCommerce.Module.Catalog.Models;
using SimplCommerce.Module.Core.Models;

namespace SimplCommerce.Module.Orders.Models
{
    public class Order : EntityBase
    {
        public Order()
        {
            CreatedOn = DateTimeOffset.Now;
            LatestUpdatedOn = DateTimeOffset.Now;
            OrderStatusOld = Models.OrderStatus.New;
            IsMasterOrder = false;
        }

        public long CustomerId { get; set; }

        [JsonIgnore] // To simplify the json stored in order history
        public User Customer { get; set; }

        public DateTimeOffset LatestUpdatedOn { get; set; }

        public long LatestUpdatedById { get; set; }

        public DateTimeOffset CreatedOn { get; set; }

        public long CreatedById { get; set; }

        [JsonIgnore]
        public User CreatedBy { get; set; }

        public long? VendorId { get; set; }

        [StringLength(450)]
        public string? CouponCode { get; set; }

        [StringLength(450)]
        public string? CouponRuleName { get; set; }

        public decimal? DiscountAmount { get; set; }

        public decimal? SubTotal { get; set; }

        public decimal? SubTotalWithDiscount { get; set; }

        public long? ShippingAddressId { get; set; }

        public OrderAddress? ShippingAddress { get; set; }

        public long? BillingAddressId { get; set; }

        public OrderAddress? BillingAddress { get; set; }

        public IList<OrderItem> OrderItems { get; set; } = new List<OrderItem>();

        public int OrderStatus { get; set; }

        public OrderStatus OrderStatusOld { get; set; }

        [StringLength(1000)]
        public string OrderNote { get; set; }

        public long? ParentId { get; set; }

        public bool? IsMasterOrder { get; set; }

        public int ShippingMethod { get; set; }

        public decimal ShippingFeeAmount { get; set; }

        public decimal? TaxAmount { get; set; }

        public decimal? OrderTotal { get; set; }

        public int PaymentMethod { get; set; }

        public decimal PaymentFeeAmount { get; set; }

        [StringLength(32)]
        public string OrderNo { get; set; }

        public int OrderType { get; set; }

        public decimal TotalPayment { get; set; }

        public decimal TotalMilitaryPoints { get; set; }

        public decimal TotalProductAmount { get; set; }

        public decimal ShippingFeeOriginalPrice { get; set; }

        public decimal ShippingFeeDiscountPrice { get; set; }

        public decimal ShippingFee { get; set; }

        public DateTime? PaymentTime { get; set; }

        [StringLength(2)]
        public string? CreditCardInstallmentTerm { get; set; }

        [StringLength(6)]
        public string? CreditCardFirst6Digits { get; set; }

        [StringLength(4)]
        public string? CreditCardLast4Digits { get; set; }

        [StringLength(100)]
        public string? CreditCardInstitution { get; set; }

        [StringLength(10)]
        public string? InvoiceNo { get; set; }

        public decimal? InvoiceAmount { get; set; }

        public int? InvoiceType { get; set; }

        public DateTime? InvoiceTime { get; set; }

        [StringLength(8)]
        public string? InvoiceUniformNumbers { get; set; }

        [StringLength(100)]
        public string? InvoiceTitle { get; set; }

        [StringLength(8)]
        public string? InvoiceMobileCarrierNumber { get; set; }

        [StringLength(7)]
        public string? InvoiceDonate { get; set; }

        [StringLength(30)]
        public string BuyerName { get; set; }

        [StringLength(100)]
        public string BuyerEmail { get; set; }

        [StringLength(10)]
        public string BuyerMobile { get; set; }

        [StringLength(100)]
        public string? BuyerAddress { get; set; }

        [StringLength(32)]
        public string? StoreNo { get; set; }

        [StringLength(30)]
        public string? ReceiverName { get; set; }

        [StringLength(10)]
        public string? ReceiverMobile { get; set; }

        [StringLength(100)]
        public string ReceiverAddress { get; set; }

        public bool? ReceiverAddressIsElevator { get; set; }

        [StringLength(32)]
        public string? OriginalEcOrderNo { get; set; }

        public bool? IsMeasured { get; set; }

        public int? ReservationId { get; set; }

        public DateTime? ReservationTime { get; set; }

        [StringLength(32)]
        public string? MeasurementsStoreNo { get; set; }

        public DateTime? MeasurementsTime { get; set; }

        public string? MeasurementsData { get; set; }

        public string UpperMeasurementsData { get; set; }
        public string LowerMeasurementsData { get; set; }
        public string CoatMeasurementsData { get; set; }
        public string OtherMeasurementsData { get; set; }
        public string OrderMeasrueType { get; set; }

        public int? OrderSource { get; set; }

        public int TransactionType { get; set; }

        public long? OrderSnapshotId { get; set; }

        [StringLength(1000)]
        public string? QRCodeAuthorization { get; set; }

        public DateTime? QRCodeExpirationTime { get; set; }

        public string PosStoreNo { get; set; }

        public DateTime? CancelTime { get; set; }

        public string? CancelReason { get; set; }

        public bool? IsCurrentSize { get; set; }

        public int? PC_RSId { get; set; }

        public int? MeasurementsDataConfirmStatus { get; set; }

        public DateTime? MeasurementsDataConfirmTime { get; set; }

        public int? OrderScore { get; set; }
        public DateTime? OrderScoreTime { get; set; }

        public string OrderScoreReason { get; set; }

        public string BuyerLocalPhone { get; set; }

        public string ReceiverLocalPhone { get; set; }

        public DateTime? PreOrderShippingDate { get; set; }

        public DateTime? InvalidTime { get; set; }

        public int? RemainAllowanceAmt { get; set; }

        public string RandomNumber { get; set; }

        public int? InvoiceStatus { get; set; }

        public string FixMemo { get; set; }

        public bool? IsPicked { get; set; }

        public string FirstOrderNo { get; set; }

        public bool? IsReaded { get; set; }

        public int? AlterStatus { get; set; }

        public string ReturnMemo { get; set; }

        public int? RemainMilitaryPoints { get; set; }

        public bool? ErpIsReturn { get; set; }

        public bool? IsUsedMilitaryPointsStatus { get; set; }

        public DateTime? PaymentHasBeenRequested { get; set; }

        public decimal? TotalEbtiPayment { get; set; }

        public decimal? TotalWhPayment { get; set; }

        public decimal TotalDiscountPrice { get; set; }

        public int TotalBonus { get; set; }

        public decimal TotalBonusDiscountPrice { get; set; }

        public int? RemainBonus { get; set; }

        public DateTime? ApplyRefundTime { get; set; }

        public DateTime? RefundTime { get; set; }

        public DateTime? ApplyAllowanceTime { get; set; }

        public DateTime? ReturnBonusTime { get; set; }

        public DateTime? ReturnMilitaryPointsTime { get; set; }

        public bool? IsAgreeInvoiceHandling { get; set; }

        public int? LastOrderStatus { get; set; }

        public string ReturnNote { get; set; }

        public decimal TotalVoucherDiscountPrice { get; set; }

        public int? RemainVoucher { get; set; }

        public DateTime? ReturnVoucherTime { get; set; }

        public bool? IsUsedVoucher { get; set; }

        public bool? IsProductScore { get; set; }

        public bool? IsLocked { get; set; }

        public long? UserPointsSummaryId { get; set; }

        [JsonIgnore]
        public UserPointsSummary UserPointsSummary { get; set; }

        //public string CustomerOrderNote { get; set; }

        public IList<OrderProductDetail> OrderProductDetailList { get; set; } = new List<OrderProductDetail>();

        public IList<OrderLogisticsDetail> OrderLogisticsDetailList { get; set; } = new List<OrderLogisticsDetail>();

        public void AddOrderItem(OrderItem item)
        {
            item.Order = this;
            OrderItems.Add(item);
        }

        public bool CanCancel()
        {
            return OrderStatus == (int)OrderStatusSale.PendingPayment || OrderStatus == (int)OrderStatusSale.PaymentFailed || OrderStatus == (int)OrderStatusSale.PaymentReceived;
        }
    }
}
