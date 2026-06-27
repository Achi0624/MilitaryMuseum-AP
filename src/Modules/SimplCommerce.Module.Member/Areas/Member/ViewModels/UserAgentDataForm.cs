using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using SimplCommerce.Module.Core.Models;

namespace SimplCommerce.Module.Member.Areas.Member.ViewModels
{
    public class GetUserAgentDataForm
    {
        public string ApiToken { get; set; }
    }

    public class BgGetUserAgentDataForm
    {
        public long UserId { get; set; }
    }

    public class QueryUserAgentDataForm
    {
        public string ApiToken { get; set; }

        public bool IsDelete { get; set; }

        public int? Status { get; set; }
    }

    public class BgQueryUserAgentDataForm
    {
        public long UserId { get; set; }

        public bool IsDelete { get; set; }

        public int? Status { get; set; }
    }

    public class AddUserAgentDataForm
    {
        public string ApiToken { set; get; }

        public string? MemberDataAuthorization { get; set; }

        public int? Sort { get; set; }
    }

    public class AddUserAgentPhoneDataForm
    {
        public string ApiToken { set; get; }

        public string PhoneNumber { get; set; }

        public int? Sort { get; set; }
    }

    public class DeleteUserAgentDataForm
    {
        public string ApiToken { set; get; }

        public long AgentId { get; set; }

        public int? Status { get; set; }

        public bool isDeleted { get; set; }
    }

    public class AgentReplyDataForm
    {
        public string ApiToken { set; get; }

        public long SettingUserId { get; set; }

        public bool isAccept { get; set; }
    }

    public class GetUserAgentRepo
    {
        public string message { get; set; }

        public bool success { get; set; }

        public long UserId { get; set; }

        public List<UserAgentDetail> userAgentDetail { get; set; }
    }

    public class UserAgentDetail
    {
        public long AgentId { get; set; }

        public string Name { get; set; }

        public string PhoneNumber { get; set; }

        public int? MemberType { get; set; }

        public string MilitaryNumber { get; set; }

        public int? Status { get; set; }

        public bool isDeleted { get; set; }

        public int? Sort { get; set; }
    }

    public class UserAgentRepo
    {
        public string message { set; get; }

        public bool success { get; set; }
    }

    public class QueryAgentReport
    {
        public string message { get; set; }

        public bool success { get; set; }

        public long UserId { get; set; }

        public List<QueryAgentDetail> queryAgentDetail { get; set; }
    }

    public class QueryAgentDetail
    {
        public long SettingUserId { get; set; }

        public string SettingNickName { get; set; }

        public string SettingPhoneNumber { get; set; }

        public string SettingTelephone { get; set; }

        public string SettingMilitaryNumber { get; set; }

        public int SettingMemberType { get; set; }
    }
}
