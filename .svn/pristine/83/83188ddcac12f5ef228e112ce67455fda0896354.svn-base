using System;
using NPOI.SS.Formula.Functions;
using System.ComponentModel.DataAnnotations;
using SimplCommerce.Infrastructure.Models;

namespace SimplCommerce.Module.Core.Models
{
    public class OrderICashPay : EntityBase
    {
        public long OrderId { get; set; }

        public string OrderNo { get; set; }

        public int TradeCount { get; set; }

        public string MerchantTradeNo { get; set; }

        /// <summary>
        /// iCashPay訂單狀態
        /// <para>1: 建立訂單成功(API-icpo001-Response Success)</para>
        /// <para>2: 建立訂單失敗(API-icpo001-Response Fail)</para>
        /// <para>3: 使用者付款成功(API-icpo003-Request Success)</para>
        /// <para>4: 使用者付款失敗(API-icpo003-Request Fail)</para>
        /// <para>5: 退款成功(不分全額或部分)(API-icpo004-Response Success)</para>
        /// <para>6: 退款失敗(不分全額或部分)(API-icpo004-Response Fail)</para>
        /// <para>9: 使用者取消付款(付款頁面返回)(API-icpo001-Redirect URL)</para>
        /// </summary>
        public int ECICashStatus { get; set; }

        public string CreateOrderRequestJson { get; set; }

        public string CreateOrderResponseJson { get; set; }

        public string TransactionId { get; set; }

        public string ICashResultRequestJson { get; set; }

        public string ICashResultResponseJson { get; set; }

        public string CheckOrderStatusResponseJson { get; set; }

        public long? RefundTransactionId { get; set; }

        public string RefundOrderRequestJson { get; set; }

        public string RefundOrderResponseJson { get; set; }

        public DateTime? CreatedOn { get; set; }

        public DateTime? LatestUpdatedOn { get; set; }
    }
}
