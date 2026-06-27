using System;
using System.Collections.Generic;

namespace SimplCommerce.Module.Member.Areas.Member.ViewModels
{
    public class UserWishListResponse
    {
        public int Code { get; set; }

        public string Message { get; set; }
    }

    public class UserWishListQueryResponse : UserWishListResponse
    {
        public List<UserWishListItem> data { get; set; }
    }

    public class UserWishListItem
    {
        public string Nickname { get; set; }

        public int? HighestAcceptedPrice { get; set; }

        public string Content { get; set; }

        public DateTime CreateOn { get; set; }
    }

    public class UserWishListQueryByBgResponse : UserExperienceResponse
    {
        public List<UserWishListByBgItem> data { get; set; }

        public int TotalPages { get; set; }

        public int TotalRecords { get; set; }

        public int CurrentPage { get; set; }
    }

    public class UserWishListByBgItem
    {
        public string Nickname { get; set; }

        public int? HighestAcceptedPrice { get; set; }

        public string Content { get; set; }

        public DateTime CreateOn { get; set; }

        public string MilitaryNumber { get; set; }

        public int MemberType { get; set; }

        public bool IsVip { get; set; }
    }
}
