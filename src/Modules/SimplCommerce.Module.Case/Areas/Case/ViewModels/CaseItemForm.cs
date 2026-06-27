using System;
using System.ComponentModel.DataAnnotations;

namespace SimplCommerce.Module.Case.Areas.Case.ViewModels
{
    public class CaseItemForm
    {
        public long? Id { get; set; }

        public string CsNo { get; set; }

        public DateTime? CaseTime { get; set; }

        public long? CS_NonEcSource { get; set; }

        [Required(ErrorMessage = "{0} 欄位是必要的")]
        public long CS_CCId { get; set; }

        public string RelatedOrderNo { get; set; }

        public string? CustomerId { get; set; }

        public string Customer { get; set; }

        public string Identity { get; set; }

        public int? Sex { get; set; }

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

        public string? LatestUpdatedByName { get; set; }

        public long? ClosedById { get; set; }

        public string? ClosedByName { get; set; }

        public DateTime? ClosedOn { get; set; }

        public string ClosedNote { get; set; }

        public bool IsInstructor { get; set; }

        public bool IsVip { get; set; }

        //由於對 Fluent API 不熟悉，不建議對其他表格做關聯

        //不照 ProductForm 另外拉一隻 ProductVm 類別，直接將屬性寫於此
        //多筆 CS_CaseReply
        //一筆 CS_CaseReply 又對應多筆 CS_CaseAttachFile
        //多筆 CS_NonEcSource
        //可參見 ProductVm
        //public IList<ProductAttributeVm> Attributes { get; set; } = new List<ProductAttributeVm>();
        //一筆 CS_CCId 對應一筆 CS_CaseCategory
    }
}
