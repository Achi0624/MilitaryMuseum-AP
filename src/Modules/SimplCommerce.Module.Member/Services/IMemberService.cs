using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using NPOI.SS.UserModel;
using SimplCommerce.Infrastructure;
using SimplCommerce.Module.Core.Models;
using SimplCommerce.Module.Member.Areas.Member.ViewModels;
using SimplCommerce.Module.Member.Models;

namespace SimplCommerce.Module.Member.Services
{
    public interface IMemberService
    {
        Task CreateApiToken(ApiToken apiToken);

        Task UpdateApiToken(ApiToken apiToken);

        Task<ApiToken> SaveAesKey(User u, string aesKey);

        Task<ApiToken> GetToken(User u, string ip, string deviceInfo, string aesKey);

        GetUserForm GetUser(string apiToken);

        GetUserForm GetUserById(long userId);

        GetUserForm GetUserByMilitaryNumber(string militaryNumber);

        GetUserForm GetUserAesKey(string apiToken);

        Task<Dictionary<string, object>> GetUserData(string token);

        GetUserForm SendAuthCodeByPhoneNumber(string phoneNumber);

        Task<GetUserForm> CreateVerificationCode(string user, int type);

        Task<GetUserForm> ForgetPasswordVerificationCodeByPhoneNumber(string user, int type);

        Task<GetUserForm> ForgetPasswordVerificationCodeByEmail(string user, int type);

        Task<GetUserForm> CreateRegisterVerificationCode(string user, string phoneNumber, int type);

        Task<GetUserForm> CreateRegisterVerificationCodeByEmail(string user, int type);

        Task<GetUserForm> MilitaryfamilyChangeEmailVerificationCodeByEmail(string user, int type, RegisterCreateCodeByEmailForm form);

        Task<GetUserForm> CreateRegisterVerificationCodeByPhoneNumber(string user, int type);

        Task<GetUserForm> CheckVerificationCode(string user, string code, int type);

        Task<IdentityResult> ResetPasswordAsync(string user, string newPassword);

        Task<IdentityResult> RegisterAsync(RegisterUserForm data);

        Task<IdentityResult> DependentsRegisterAsync(RegisterDependentsUserForm data);

        Task<IdentityResult> MilitaryPoints(string militaryNumber, User user);

        Task<IdentityResult> RegisterBirthdayBonus(string MilitaryNumber, DateTime Birthday, string Email, string PhoneNumber);

        List<UserAttributeValue> GetUserAttribute(long userId);

        Task<GetUserAgentRepo> GetUserAgent(GetUserAgentDataForm form);

        Task<QueryAgentReport> QueryUserAgent(QueryUserAgentDataForm form);

        Task<UserAgentRepo> AddUserAgent(AddUserAgentDataForm form);

        Task<UserAgentRepo> AddUserAgentPhone(AddUserAgentPhoneDataForm form);

        Task<UserAgentRepo> DeleteUserAgent(DeleteUserAgentDataForm form);

        Task<UserAgentRepo> AgentReply(AgentReplyDataForm form);

        Task<GetUserAgentRepo> BgGetUserAgent(BgGetUserAgentDataForm form);

        Task<QueryAgentReport> BgQueryUserAgent(BgQueryUserAgentDataForm form);

        bool AgentNoticeReq(AgentForm form, User user);

        bool AgentNoticeResp(CustomForm form, User user);

        bool CaseNotice(CaseNoticeForm form);

        List<string> checkHashRole(string hash);



        Task<bool> RegisterDeviceTokenAsync(User user, string deviceType, string deviceToken);

        Dictionary<string, object> KmsgidLogger(string kmsgid);

        TokenForm CheckToken(string token);

        Task<Dictionary<string, object>> GetUserFamily(GetUserFamilyDataForm form);

        Task<Dictionary<string, object>> BgGetUserFamily(BgGetUserFamilyDataForm form);

        Task<Dictionary<string, object>> DeleteUserFamily(DeleteUserFamilyDataForm form);

        Task<Dictionary<string, object>> ReleaseUserFamily(DeleteUserFamilyDataForm form);

        Task<Dictionary<string, object>> AddUserFamily(AddUserFamilyDataForm form);

        Task<Dictionary<string, object>> EditUserFamily(EditUserFamilyDataForm form);

        Task<Dictionary<string, object>> ResendFamilyEmail(ResendFamilyForm form);

        Task<Dictionary<string, object>> ResendFamilySms(ResendFamilyForm form);

        Task<Dictionary<string, object>> ChangePassword(User user, ChangePaForm form, int source);

        Task<bool> CheckPasswordExpiryAsync(string token);

        Task<IdentityResult> ExtendPasswordAsync(string token, int source);

        //Task<int> SendSmsMPush(User u, string phoneNumber, string verificationCode, string checkCode);

        //Task querySmsMPush(SendSmsStatus sss);

        //Task RetrieveDR();

        Task ScheduleSendSms(List<MessageSendLog> entityList, string urlFmt, DateTime currDateTime);

        Task ScheduleSendSmsMPush(List<MessageSendLog> entityList, string urlFmt, DateTime currDateTime);

        Task QuerySmsMPushByMsl();

        Task ReQuerySmsMPushByMsl();

        Dictionary<string, object> RegisterCheck(string militaryActivationPassword, User user);

        User GetByMilitaryNumber(string militaryNumber);
    }
}
