using System;
using System.ComponentModel.DataAnnotations;
using SimplCommerce.Infrastructure.Models;
using SimplCommerce.Module.Core.Models;
using SimplCommerce.Module.CaseCategory.Models;
using System.Collections;
using System.Collections.Generic;

namespace SimplCommerce.Module.CaseList.Models
{
    public class CaseItem : EntityBase
    {
        // Id 屬性於 EntityBaseWithTypedId

        public DateTime? CaseTime { get; set; }

        public long? CS_NonEcSource { get; set; }

        [Required(ErrorMessage = "{0} 欄位是必要的")]
        //問題類別是必要，前端先做成下拉選單，option 寫死，需要關聯到哪個資料表再說
        public long CS_CCId { get; set; }

        public string RelatedOrderNo { get; set; }

        public string CustomerId { get; set; }

        public string Customer { get; set; }

        public string Identity { get; set; }

        public string Sex { get; set; }

        public string CellPhone { get; set; }

        public string Email { get; set; }

        public string Country { get; set; }

        [Required(ErrorMessage = "{0} 欄位是必要的")]
        public int Status { get; set; }

        public DateTime? DealTime { get; set; }

        public DateTime? RepliedTime { get; set; }

        public long? CreatedById { get; set; }

        public DateTime? CreatedOn { get; set; }

        public long? LatestUpdatedById { get; set; }

        public DateTime? LatestUpdatedOn { get; set; }

        public long? ClosedById { get; set; }

        public DateTime? ClosedOn { get; set; }

        public string ClosedNote { get; set; }

        public User CreatedBy { get; set; }

        public User LatestUpdatedBy { get; set; }

        public User ClosedBy { get; set; }

        //public IList<CaseReply> CaseReplies { get; protected set; } = new List<CaseReply>();

        //public NonEcSource nonEcSource { get; protected set; } = new NonEcSource();

        //public CaseCategory.Models.CaseCategory CaseCategory { get; protected set; } = new CaseCategory.Models.CaseCategory();


        //由於對 Fluent API 不熟悉，不建議對資料表做關聯
    }
}
