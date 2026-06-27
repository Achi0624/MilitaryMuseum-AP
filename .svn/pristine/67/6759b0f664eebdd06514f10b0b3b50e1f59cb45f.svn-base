using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SimplCommerce.Infrastructure.Models;

namespace SimplCommerce.Module.Core.Models
{
    public class OrderEcpay : EntityBase
    {
        public string MerchantTradeNo { get; set; }

        public long OrderId { get; set; }

        public int TradeCount { get; set; }

        public string CreditRefundId { get; set; }

        public int? CreditAmount { get; set; }

        /// <summary>
        /// 交易狀態 0:未回覆, 1:成功 , 2:失敗
        /// </summary>
        public int Status { get; set; }

        public string HashKey { get; set; }

        public string HashIV { get; set; }

        public string GetTokenRequestJson { get; set; }

        public string GetTokenResponseJson { get; set; }

        public string CreatePaymentRequestJson { get; set; }

        public string CreatePaymentResponseJson { get; set; }

        public string ReturnJson { get; set; }

        public string OrderReturnJson { get; set; }

        public string TradeNo { get; set; }

        public string CheckOutParameters { get; set; }

        public string ReturnParameters { get; set; }

        public string OrderReturnParameters { get; set; }

        public DateTime? CreatedOn { get; set; }

        public DateTime? LatestUpdatedOn { get; set; }
    }
}
