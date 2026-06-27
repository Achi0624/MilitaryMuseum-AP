using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimplCommerce.Module.Core.Areas.Core.ViewModels
{
    public class QueryAccountForm
    {
        public string Keyword { get; set; }

        public string Role { get; set; }

        public bool? IsDelete { get; set; }

        public int Page { get; set; }

        public int PageSize { get; set; }
    }

    public class EditAccountForm
    {
        public long UserId { get; set; }

        public string FullName { get; set; }

        public long RoleId { get; set; }

        public bool? IsDelete { get; set; }
    }

    public class ChangePhoneNumberForm
    {
        public long UserId { get; set; }

        public string PhoneNumber { get; set; }
    }

    public class ResetPasswordForm
    {
        public long UserId { get; set; }

        public string NewPassword { get; set; }
    }

    public class UpateUserProductAllowed
    {
        public int Membertype { get; set; }

        public List<int> AllowedSaleTypes { get; set; }
    }

    public class QueryUserPurchaseQuantityList
    {
        public long UserId { get; set; }

        public int Page { get; set; }

        public int ItemsPerPage { get; set; }
    }

    public class GetUserOrderBySN
    {
        public long UserId { get; set; }

        public string SN { get; set; }

        public int Year { get; set; }
    }

    public class QueryRemarkRequest : QueryUserPurchaseQuantityList
    {

    }
    public class QuerySpecialAdjustmentRequest : QueryUserPurchaseQuantityList
    {

    }
}
