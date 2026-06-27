using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SimplCommerce.Infrastructure.Models;

namespace SimplCommerce.Module.Core.Models
{
    public class EcpayPartialRefundQueue : EntityBase
    {
        public long OrderId { get; set; }

        public int RefundAmount { get; set; }

        public DateTime? PaymentTime { get; set; }

        /// <summary>
        /// 0:等待退款
        /// 1:退款成功
        /// 2:退款失敗
        /// </summary>
        public int Status { get; set; } = 0;

        public DateTime? CreatedOn { get; set; }

        public DateTime? LatestUpdatedOn { get; set; }
    }
}
