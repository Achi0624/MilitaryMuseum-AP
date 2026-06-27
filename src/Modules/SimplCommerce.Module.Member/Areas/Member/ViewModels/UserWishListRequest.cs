using System;

namespace SimplCommerce.Module.Member.Areas.Member.ViewModels
{
    public class UserWishListRequest
    {
        public string ApiToken { get; set; }
    }

    public class UserWishListSaveForm : UserWishListRequest
    {
        public int? HighestAcceptedPrice { get; set; }

        public string Content { get; set; }

        public string SessId { get; set; }

        public string CheckCode { get; set; }
    }

    public class UserWishListQueryForm
    {
        public string MilitaryNumber { get; set; }

        public string Nickname { get; set; }

        public DateTime? StartTime { get; set; }

        public DateTime? EndTime { get; set; }

        public int MemberType { get; set; }

        public int IsVip { get; set; }

        public int CurrentPage { get; set; }

        public int ItemsPerPage { get; set; }
    }
}
