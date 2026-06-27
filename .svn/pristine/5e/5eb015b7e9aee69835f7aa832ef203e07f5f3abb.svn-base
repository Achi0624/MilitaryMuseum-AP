using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using SimplCommerce.Module.Core.Models;
using SimplCommerce.Module.Member.Models;
using SimplCommerce.Module.Orders.Models;

namespace SimplCommerce.Module.Orders.Areas.Orders.ViewModels
{
    /// <summary>
    /// 前端接受iCashPay付款
    /// </summary>
    public class ICashPayGetTokenForm
    {
        public string ApiToken { get; set; }
        public string OrderNo { get; set; }
        public string VerifyDevice { get; set; }

        public bool Validate()
        {
            return !String.IsNullOrEmpty(ApiToken) && !String.IsNullOrEmpty(OrderNo) && !String.IsNullOrEmpty(VerifyDevice);
        }
    }

    /// <summary>
    /// 呼叫iCashPay API後response物件(共用)
    /// </summary>
    public class ICashApiResponseModel
    {
        [JsonProperty("EncData")]
        public string EncData { get; set; }

        [JsonProperty("RtnCode")]
        public int RtnCode { get; set; }

        [JsonProperty("RtnMsg")]
        public string RtnMsg { get; set; }
    }

    #region iCashPay API: ICPO001-建立訂單
    /// <summary>
    /// 建立iCashPay付款物件(API: icpi001)
    /// </summary>
    public class ICashCreateOrderForm
    {
        public string PlatformID { get; set; }
        public string MerchantID { get; set; }
        public string MerchantTradeNo { get; set; }
        public string StoreID { get; set; }
        public string StoreName { get; set; }
        public string MerchantTradeDate { get; set; }
        public string TotalAmount { get; set; }
        public string ItemAmt { get; set; }
        public string UtilityAmt { get; set; }
        public string ItemNonRedeemAmt { get; set; }
        public string UtilityNonRedeemAmt { get; set; }
        public string NonPointAmt { get; set; }
        public string TradeMode { get; set; }
        public string CallbackURL { get; set; }
        public string RedirectURL { get; set; }
    }

    /// <summary>
    /// iCashPay建立訂單API後EncData解密後物件(API: icpi001)
    /// </summary>
    public class ICashCreateOrderResponseEncDataModel
    {
        [JsonProperty("PlatformID")]
        public string PlatformID { get; set; }

        [JsonProperty("MerchantID")]
        public string MerchantID { get; set; }

        [JsonProperty("MerchantTradeNo")]
        public string MerchantTradeNo { get; set; }

        [JsonProperty("Timestamp")]
        public string Timestamp { get; set; }

        [JsonProperty("TradeToken")]
        public string TradeToken { get; set; }

        [JsonProperty("ExpiredTime")]
        public string ExpiredTime { get; set; }
    }
    #endregion

    #region iCashPay API: ICPO004-退款交易
    /// <summary>
    /// 建立iCashPay退款物件(API: icpo004)
    /// </summary>
    public class ICashRefundForm
    {
        public string PlatformID { get; set; }
        public string MerchantID { get; set; }
        public string OMerchantTradeNo { get; set; }
        public string TransactionID { get; set; }
        public string StoreID { get; set; }
        public string StoreName { get; set; }
        public string MerchantTradeNo { get; set; }
        public string RefundTotalAmount { get; set; }
        public string RefundItemAmt { get; set; }
        public string RefundUtilityAmt { get; set; }
        public string MerchantTradeDate { get; set; }
    }

    /// <summary>
    /// iCashPay退款交易API後EncData解密後物件(API: icpi004)
    /// </summary>
    public class ICashRefundResponseEncDataModel
    {
        [JsonProperty("PlatformID")]
        public string PlatformID { get; set; }

        [JsonProperty("MerchantID")]
        public string MerchantID { get; set; }

        [JsonProperty("MerchantTradeNo")]
        public string MerchantTradeNo { get; set; }

        [JsonProperty("TransactionID")]
        public string TransactionID { get; set; }

        [JsonProperty("PaymentDate")]
        public string PaymentDate { get; set; }

        [JsonProperty("RefundTotalAmount")]
        public string RefundTotalAmount { get; set; }

        [JsonProperty("RefundICPAmount")]
        public string RefundICPAmount { get; set; }

        [JsonProperty("RefundBonusAmt")]
        public string RefundBonusAmt { get; set; }

        [JsonProperty("OMerchantTradeNo")]
        public string OMerchantTradeNo { get; set; }

        [JsonProperty("OTotalAmount")]
        public string OTotalAmount { get; set; }

        [JsonProperty("OICPAmount")]
        public string OICPAmount { get; set; }

        [JsonProperty("OBonusAmt")]
        public string OBonusAmt { get; set; }

        [JsonProperty("MMemberID")]
        public string MMemberID { get; set; }

        [JsonProperty("Timestamp")]
        public string Timestamp { get; set; }
    }
    #endregion

    #region iCashPay APP: ICPO005-查詢交易結果
    /// <summary>
    /// 建立iCashPay查詢交易結果物件(API: icpi005)
    /// </summary>
    public class ICashQueryOrderForm
    {
        public string PlatformID { get; set; }
        public string MerchantID { get; set; }
        public string MerchantTradeNo { get; set; }
    }

    /// <summary>
    /// iCashPay查詢交易結果API後EncData解密後物件(API: icpi001)
    /// </summary>
    public class ICashQuertOrderResponseEncDataModel
    {
        [JsonProperty("PlatformID")]
        public string PlatformID { get; set; }

        [JsonProperty("MerchantID")]
        public string MerchantID { get; set; }

        [JsonProperty("MerchantTradeNo")]
        public string MerchantTradeNo { get; set; }

        [JsonProperty("TransactionID")]
        public string TransactionID { get; set; }

        [JsonProperty("TradeStatus")]
        public int? TradeStatus { get; set; }

        [JsonProperty("ICPAccount")]
        public string ICPAccount { get; set; }

        [JsonProperty("TradeType")]
        public int? TradeType { get; set; }

        [JsonProperty("PaymentType")]
        public int? PaymentType { get; set; }

        [JsonProperty("AllocateStatus")]
        public int? AllocateStatus { get; set; }

        [JsonProperty("PaymentDate")]
        public string PaymentDate { get; set; }

        [JsonProperty("Timestamp")]
        public string Timestamp { get; set; }

        [JsonProperty("IsFiscTWQR")]
        public int? IsFiscTWQR { get; set; }

        [JsonProperty("FiscTWQRIssCode")]
        public string FiscTWQRIssCode { get; set; }

        #region TradeType = 0: 付款才有欄位
        [JsonProperty("TotalAmount")]
        public string TotalAmount { get; set; }

        [JsonProperty("ICPAmount")]
        public string ICPAmount { get; set; }

        [JsonProperty("BonusAmt")]
        public string BonusAmt { get; set; }
        #endregion

        #region TradeType = 1: 退款才有欄位
        [JsonProperty("RefundTotalAmount")]
        public string RefundTotalAmount { get; set; }

        [JsonProperty("RefundICPAmount")]
        public string RefundICPAmount { get; set; }

        [JsonProperty("RefundBonusAmt")]
        public string RefundBonusAmt { get; set; }

        [JsonProperty("OMerchantTradeNo")]
        public string OMerchantTradeNo { get; set; }

        [JsonProperty("OTotalAmount")]
        public string OTotalAmount { get; set; }

        [JsonProperty("OICPAmount")]
        public string OICPAmount { get; set; }

        [JsonProperty("OBonusAmt")]
        public string OBonusAmt { get; set; }
        #endregion
    }
    #endregion

    #region iCashPay API: ICPO003-回傳付款結果給特店業者
    /// <summary>
    /// 接收iCashPay付款結果(API: icpo003)
    /// </summary>
    public class ICashApiPayResultRequestModel
    {
        public int? TradeResultCode { get; set; }
        public string TradeResultMsg { get; set; }
        public string EncData { get; set; }
        public bool Validate()
        {
            return TradeResultCode != null && !String.IsNullOrEmpty(TradeResultMsg) && !String.IsNullOrEmpty(EncData);
        }
    }

    /// <summary>
    /// 接收iCashPay付款結果內容(API: icpo003)
    /// </summary>
    public class ICashApiPayResultRequestModelEncDataModel
    {
        [JsonProperty("PlatformID")]
        public string PlatformID { get; set; }

        [JsonProperty("MerchantID")]
        public string MerchantID { get; set; }

        [JsonProperty("MerchantTradeNo")]
        public string MerchantTradeNo { get; set; }

        [JsonProperty("TransactionID")]
        public string TransactionID { get; set; }

        [JsonProperty("ICPAccount")]
        public string ICPAccount { get; set; }

        [JsonProperty("TotalAmount")]
        public string TotalAmount { get; set; }

        [JsonProperty("ICPAmount")]
        public string ICPAmount { get; set; }

        [JsonProperty("BonusAmt")]
        public string BonusAmt { get; set; }

        [JsonProperty("PaymentDate")]
        public string PaymentDate { get; set; }

        [JsonProperty("TradeDate")]
        public string TradeDate { get; set; }

        [JsonProperty("PaymentType")]
        public string PaymentType { get; set; }

        [JsonProperty("MMemberID")]
        public string MMemberID { get; set; }

        [JsonProperty("MobileInvoiceCarry")]
        public string MobileInvoiceCarry { get; set; }

        [JsonProperty("MaskedPan")]
        public string MaskedPan { get; set; }

        [JsonProperty("IsFiscTWQR")]
        public string IsFiscTWQR { get; set; }

        [JsonProperty("FiscTWQRIssCode")]
        public string FiscTWQRIssCode { get; set; }
    }

    /// <summary>
    /// 回應iCashPay付款結果(API: icpo003)
    /// </summary>
    public class ICashApiPayResponseModel
    {
        public int RtnCode { get; set; }
        public string RtnMsg { get; set; }
        public string Timestamp { get; set; }
    }
    #endregion
}
