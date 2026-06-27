using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using SimplCommerce.Module.Core.Models;

namespace SimplCommerce.Module.Orders.Areas.Orders.ViewModels
{
    public class EcPayGetTokenForm
    {
        public string ApiToken { get; set; }
        public string OrderNo { get; set; }
        public string device  { get; set; }

        public bool Validate()
        {
            return !String.IsNullOrEmpty(ApiToken) && !String.IsNullOrEmpty(OrderNo);
        }
    }

    public class EcPayCreatePaymentForm
    {
        public string ApiToken { get; set; }
        public string OrderNo { get; set; }
        public string MerchantTradeNo { get; set; }
        public string PayToken { get; set; }

        public bool Validate()
        {
            return !String.IsNullOrEmpty(ApiToken) && !String.IsNullOrEmpty(OrderNo) && !String.IsNullOrEmpty(MerchantTradeNo) && !String.IsNullOrEmpty(PayToken);
        }
    }

    public class EcPayResultForm
    {
        public string MerchantID { get; set; }
        public Dictionary<string, int> RpHeader { get; set; }
        public int TransCode { get; set; }
        public string TransMsg { get; set; }
        public string Data { get; set; }

        public override string ToString()
        {
            return JsonConvert.SerializeObject(this, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
        }
    }

    public class EcPayCreditTrade
    {
        public string CreditRefundId { get; set; }
        public string MerchantTradeNo { get; set; }
        public string TradeNo { get; set; }
        public int Amount { get; set; }
        public int ClsAmt { get; set; }
        public string AuthTime { get; set; }
        public EcpayTradeStatus Status { get; set; }
        public override string ToString()
        {
            return JsonConvert.SerializeObject(this, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
        }
    }

    public class EcPayCheckOutForm
    {
        public string ApiToken { get; set; }
        public string OrderNo { get; set; }
        public string device { get; set; }

        public bool Validate()
        {
            return !String.IsNullOrEmpty(ApiToken) && !String.IsNullOrEmpty(OrderNo);
        }

        public override string ToString()
        {
            return JsonConvert.SerializeObject(this, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
        }
    }

    public class EcPayAioCheckOutReturnForm
    {
        public string MerchantID { get; set; }
        public string MerchantTradeNo { get; set; }
        public string StoreID { get; set; }
        public string RtnCode { get; set; }
        public string RtnMsg { get; set; }
        public string TradeNo { get; set; }
        public string TradeAmt { get; set; }
        public string PaymentDate { get; set; }
        public string PaymentType { get; set; }
        public string PaymentTypeChargeFee { get; set; }
        public string TradeDate { get; set; }
        public string SimulatePaid { get; set; }
        public string CustomField1 { get; set; }
        public string CustomField2 { get; set; }
        public string CustomField3 { get; set; }
        public string CustomField4 { get; set; }
        public string CheckMacValue { get; set; }
        public string AlipayID { get; set; }
        public string AlipayTradeNo { get; set; }
        public string amount { get; set; }
        public string ATMAccBank { get; set; }
        public string ATMAccNo { get; set; }
        public string auth_code { get; set; }
        public string card4no { get; set; }
        public string card6no { get; set; }
        public string eci { get; set; }
        public string ExecTimes { get; set; }
        public string Frequency { get; set; }
        public string gwsr { get; set; }
        public string PayFrom { get; set; }
        public string PaymentNo { get; set; }
        public string PeriodAmount { get; set; }
        public string PeriodType { get; set; }
        public string process_date { get; set; }
        public string red_dan { get; set; }
        public string red_de_amt { get; set; }
        public string red_ok_amt { get; set; }
        public string red_yet { get; set; }
        public string staed { get; set; }
        public string stage { get; set; }
        public string stast { get; set; }
        public string TenpayTradeNo { get; set; }
        public string TotalSuccessAmount { get; set; }
        public string TotalSuccessTimes { get; set; }
        public string WebATMAccBank { get; set; }
        public string WebATMAccNo { get; set; }
        public string WebATMBankName { get; set; }
        public override string ToString()
        {
            return JsonConvert.SerializeObject(this, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
        }
    }
}
