using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SimplCommerce.Module.Core.Models;

namespace SimplCommerce.Module.Case.Areas.Case.ViewModels
{
    public class CaseModel
    {
        public long Id { get; set; }
        /// <summary>
        /// 案件編號
        /// </summary>
        public string CsNo { get; set; }

        /// <summary>
        /// 案件成立時間
        /// </summary>
        public DateTime? CaseTime { get; set; }

        /// <summary>
        /// 非EC來源管道
        /// </summary>
        public long? CS_NonEcSource { get; set; }

        /// <summary>
        /// 問題類別
        /// </summary>
        public long CS_CCId { get; set; }

        /// <summary>
        /// 關聯訂單號碼
        /// </summary>
        public string RelatedOrderNo { get; set; }

        /// <summary>
        /// 會員編號
        /// </summary>
        public string CustomerId { get; set; }

        /// <summary>
        /// 客戶姓名
        /// </summary>
        public string Customer { get; set; }

        /// <summary>
        /// 客戶身分
        /// </summary>
        public string MemberType { get; set; }

        /// <summary>
        /// 客戶性別
        /// </summary>
        public int? Sex { get; set; }

        /// <summary>
        /// 客戶手機
        /// </summary>
        public string CellPhone { get; set; }

        /// <summary>
        /// 客戶Email
        /// </summary>
        public string Email { get; set; }

        /// <summary>
        /// 客戶所在縣市
        /// </summary>
        public string Country { get; set; }

        /// <summary>
        /// 狀態
        /// </summary>
        public int Status { get; set; }

        /// <summary>
        /// 最後回覆時間
        /// </summary>
        public DateTime? LatestRepliedTime { get; set; }

        public DateTime? DealTime { get; set; }

        public DateTime? RepliedTime { get; set; }

        /// <summary>
        /// 建立人
        /// </summary>
        public long? CreatedById { get; set; }

        /// <summary>
        /// 建立時間
        /// </summary>
        public DateTime? CreatedOn { get; set; }

        /// <summary>
        /// 最後修改人
        /// </summary>
        public long? LatestUpdatedById { get; set; }

        /// <summary>
        /// 最後修改時間
        /// </summary>
        public DateTime? LatestUpdatedOn { get; set; }

        /// <summary>
        /// 結案人
        /// </summary>
        public long? ClosedById { get; set; }

        /// <summary>
        /// 結案時間
        /// </summary>
        public DateTime? ClosedOn { get; set; }

        /// <summary>
        /// 結案備註
        /// </summary>
        public string ClosedNote { get; set; }

        public User? CreatedBy { get; set; }

        public User? LatestUpdatedBy { get; set; }

        public User? ClosedBy { get; set; }

        public CaseCategory CS_CC { get; set; }

        public string Name { get; set; }

        public string CaseReply { get; set; }

        public string MilitaryNumber { get; set; }
        //public string? replyName { get; set; }
    }
}
