using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimplCommerce.Module.Case.Areas.Case.ViewModels
{
    public class CaseListQueryForm
    {
        public string? CsNo { get; set; }

        public DateTime? CaseTimeStart { get; set; }

        public DateTime? CaseTimeEnd { get; set; }

        public int Status { get; set; }

        public string? MilitaryNumber { get; set; }

        public string? CellPhone { set; get; }

        public string? Customer { get; set; }

        public string? RelatedOrderNo { get; set; }

        public DateTime? ClosedOnStart { get; set; }

        public DateTime? ClosedOnEnd { get; set; }

        public long CS_CCId { get; set; }

        public int Page { get; set; }

        public string? Keyword { get; set; }

        public int? MemberType { get; set; }

        public int IsInstructor { get; set; }

        public int IsVip { get; set; }

        public int Sex { get; set; }
    }
}
