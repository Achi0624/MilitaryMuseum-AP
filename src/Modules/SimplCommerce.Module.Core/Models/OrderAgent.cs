using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SimplCommerce.Infrastructure.Models;

namespace SimplCommerce.Module.Core.Models
{
    public class OrderAgent : EntityBase
    {
        public long OrderId { get; set; }

        /// <summary>
        /// 訂單代領人ID
        /// </summary>
        public long AgentId { get; set; }

        public string UserName { get; set; }

        public string MilitaryNumber { get; set; }

        public string PhoneNumber { get; set; }

        public DateTime? CreatedOn { get; set; }

        public DateTime? LatestUpdatedOn { get; set; }

        /// <summary>
        /// 是否委託
        /// 0 接受
        /// 1 等待/拒絕
        /// </summary>
        public bool IsDelete { get; set; }

        /// <summary>
        /// 是否回覆
        /// 1 否
        /// 2 是
        /// </summary>
        public int Status { get; set; }

        /// <summary>
        /// 代領人狀態 0.停用 1.啟用
        /// </summary>
        public int? PublishStatus { get; set; }
    }
}
