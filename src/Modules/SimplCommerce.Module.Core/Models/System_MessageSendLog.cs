using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SimplCommerce.Infrastructure.Models;

namespace SimplCommerce.Module.Core.Models
{
    public class System_MessageSendLog :EntityBase
    {
        public bool IsPush { get; set; }
        public bool IsSms { get; set; }
        public bool IsEmail { get; set; }
        public int  Class {  get; set; }
        public string Title { get; set; }
        public string Content {  get; set; }
        public int UserId { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public bool IsRightNow { get; set; }
        public bool IsCancel { get; set; }
        public DateTime ScheduledDate { get; set; }
        public DateTime SendTime { get; set;}
        public string ErrorMessage { get; set; }
        public DateTime CreateOn { get; set; }
        public bool IsRead { get; set; }
        public DateTime ReadTime {  get; set; }
        public string AppNoticeUrl { get; set; }
        public string ClickUrl {  get; set; }
    }
}
