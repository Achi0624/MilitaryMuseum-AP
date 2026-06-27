using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimplCommerce.Module.Case.Areas.Case.ViewModels
{
    public class CaseExport
    {
        /// <summary>
        /// 案件編號
        /// </summary>
        public string CsNo { get; set; }

        /// <summary>
        /// 案件成立時間
        /// </summary>
        public DateTime? CaseTime { get; set; }

        /// <summary>
        /// 問題類別
        /// </summary>
        public string CS_CCId { get; set; }

        /// <summary>
        /// 關聯訂單號碼
        /// </summary>
        public string RelatedOrderNo { get; set; }

        /// <summary>
        /// 個人代碼
        /// </summary>
        public string MilitaryNumber { get; set; }

        /// <summary>
        /// 客戶姓名
        /// </summary>
        public string Customer { get; set; }

        /// <summary>
        /// 客戶身分
        /// </summary>
        public string Identity { get; set; }

        /// <summary>
        /// 客戶性別
        /// </summary>
        public string Sex { get; set; }

        /// <summary>
        /// 客戶手機
        /// </summary>
        public string CellPhone { get; set; }

        /// <summary>
        /// 客戶Email
        /// </summary>
        public string Email { get; set; }

        /// <summary>
        /// 狀態 1.等待客服回覆 2.客服已回覆 9. 案件結案
        /// </summary>
        public string Status { get; set; }

        /// <summary>
        /// 最後回覆時間
        /// </summary>
        public DateTime? LatestRepliedTime { get; set; }

        /// <summary>
        /// 建立時間
        /// </summary>
        public DateTime? CreatedOn { get; set; }

        /// <summary>
        /// 最後修改時間
        /// </summary>
        public DateTime? LatestUpdatedOn { get; set; }

        /// <summary>
        /// 結案人
        /// </summary>
        public string ClosedByName { get; set; }

        /// <summary>
        /// 結案時間
        /// </summary>
        public DateTime? ClosedOn { get; set; }
    }
}
