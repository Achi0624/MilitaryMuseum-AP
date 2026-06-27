using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SimplCommerce.Module.Core.Models;

namespace SimplCommerce.Module.Core.Areas.Core.ViewModels
{
    public class OrderNoticeForm
    {
        [Required]
        public long UserId{ get; set; }

        [Required]
        public string OrderNo { get; set; }
        
        [Required]
        public int Class { get; set; }
        
        [Required]
        public bool IsPush { get; set; }
        
        [Required]
        public bool IsSms {  get; set; }
        
        [Required]
        public bool IsEmail { get; set; }
        
        [Required]
        public bool IsRightNow { get; set; }

        public DateTime ScheduledDate { get; set; }
    }

    public class GetUserForm
    {
        public string Message { get; set; }

        public bool Success { get; set; }

        public string AesKey { get; set; }

        public User User { get; set; }

        public string CheckCode { get; set; }
    }
}
