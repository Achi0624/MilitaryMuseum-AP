using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SimplCommerce.Infrastructure.Models;

namespace SimplCommerce.Module.Core.Models
{
    public class EcpayCreditDoAction : EntityBase
    {
        public long OrderId { get; set; }

        public string MerchantTradeNo { get; set; }

        public string TradeNo { get; set; }

        public string Action { get; set; }

        public int ActionAmount { get; set; }

        public int TotalAmount { get; set; }

        public int BeforeClsAmt { get; set; }

        /// <summary>
        /// 執行結果
        /// 1: 成功
        /// 0: 失敗
        /// </summary>
        public int Status { get; set; }

        public string HashKey { get; set; }

        public string HashIV { get; set; }

        public string RequestJson { get; set; }

        public string ResponseJson { get; set; }

        public string RequestParameters { get; set; }

        public string ResponseParameters { get; set; }

        public DateTime? CreatedOn { get; set; }
    }

    public enum EcpayTradeStatus
    {
        /// <summary>此筆交易已取消</summary>
        Canceled,

        /// <summary>銀行未授權完成</summary>
        Unauthorized,

        /// <summary>銀行已完成授權</summary>
        Authorized,

        /// <summary>要關帳</summary>
        ToBeCaptured,

        /// <summary>已關帳</summary>
        Captured,

        /// <summary>操作取消(已取消關帳)</summary>
        OperationCanceled
    }

    public class EcpayCreditAction
    {
        protected internal EcpayCreditAction() { }

        /// <summary>取消(E)</summary>
        public static readonly string Cancel = "E";

        /// <summary>放棄(N)</summary>
        public static readonly string GiveUp = "N";

        /// <summary>退刷(R)</summary>
        public static readonly string Refund = "R";

        /// <summary>關帳(C)</summary>
        public static readonly string Close = "C";

    }
}
