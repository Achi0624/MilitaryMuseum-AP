using System;
using SimplCommerce.Infrastructure.Models;

namespace SimplCommerce.Module.Core.Models
{
    public class OrderLinePay : EntityBase
    {
        public long OrderId { get; set; }

        public string OrderNo { get; set; }

        /// <summary>
        /// Line Pay 的交易ID
        /// </summary>
        public long LinePayTransactionId { get; set; }

        public int TradeCount { get; set; }

        /// <summary>
        /// LINE Pay訂單狀態
        /// <para>1建立訂單成功 2建立訂單失敗</para>
        /// <para>3使用者已付款成功 4使用者付款失敗</para>
        /// <para>5我方批准使用者付款成功 6我方批准使用者付款失敗</para>
        /// <para>7全額退款成功 8全額退款失敗</para>
        /// <para>9使用者取消付款(付款頁面返回)</para>
        /// <para>10部分退款成功 11部分退款失敗</para>
        /// </summary>
        public int Status { get; set; }

        public string CreateOrderRequestJson { get; set; }

        public string CreateOrderResponseJson { get; set; }

        public string ConfirmRequestJson { get; set; }

        public string ConfirmResponseJson { get; set; }

        public string CheckOrderStatusResponseJson { get; set; }

        /// <summary>
        /// 全部退款
        /// </summary>
        public long? RefundTransactionId { get; set; }

        public string RefundOrderRequestJson { get; set; }

        public string RefundOrderResponseJson { get; set; }

        public DateTime? CreatedOn { get; set; }

        public DateTime? LatestUpdatedOn { get; set; }

        /// <summary>
        /// 紀錄 部分退款 的 Request / Response
        /// <para>因為可以"部分退款"多次，所以該欄位會被更新內容，累積歷史歷程</para>
        /// </summary>
        public string PartialRefundRequestResponseHistoryJson { get; set; }
    }
}
