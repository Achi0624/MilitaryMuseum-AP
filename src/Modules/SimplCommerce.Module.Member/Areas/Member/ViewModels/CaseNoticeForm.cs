using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimplCommerce.Module.Member.Areas.Member.ViewModels
{
    public class CaseNoticeForm
    {
        [Required]
        public string CsNo { get; set; }
        [Required]
        public int Class { get; set; }
        [Required]
        public bool IsPush { get; set; }
        [Required]

        public bool IsSms { get; set; }
        [Required]

        public bool IsEmail { get; set; }
        [Required]

        public bool IsRightNow { get; set; }
        public DateTime ScheduledDate { get; set; }
    }
}
