using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Web;
using System.Xml.Linq;
using FirebaseAdmin.Messaging;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.WebSockets;
using Microsoft.CodeAnalysis;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using NPOI.SS.Formula.Functions;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using Org.BouncyCastle.Asn1.Ocsp;
using Org.BouncyCastle.Asn1.X9;
using SimplCommerce.Infrastructure;
using SimplCommerce.Infrastructure.Data;
using SimplCommerce.Infrastructure.Localization;
using SimplCommerce.Module.Catalog.Models;
using SimplCommerce.Module.Core.Areas.Core.Controllers;
using SimplCommerce.Module.Core.Data;
using SimplCommerce.Module.Core.Extensions;
using SimplCommerce.Module.Core.Models;
using SimplCommerce.Module.Core.Services;
using SimplCommerce.Module.Core.Services.Util;
using SimplCommerce.Module.Member.Areas.Member.ViewModels;
using SimplCommerce.Module.Member.Models;

namespace SimplCommerce.Module.Member.Services
{
    public class MemberService : IMemberService
    {
        private readonly ILogger _logger;
        private readonly IRepository<ApiToken> _apiTokenRepository;
        private readonly IRepository<User> _userRepository;
        private readonly IRepository<UserFamily> _userFamilyRepository;
        private readonly IRepository<UserVerification> _userVerificationRepository;
        private readonly IRepository<UserAttributeValue> _userAttributeValueRepository;
        private readonly IRepository<UserAgent> _userAgentRepository;
        private readonly IRepository<MilitaryPoints_AdjustmentRecord> _MilitaryPointsAdjustmentRecordRepository;
        private readonly IRepository<ProductAttribute> _productAttributeRepository;
        private readonly IRepository<MessageSendLog> _messageSendLogRepository;
        private readonly IRepository<Case> _caserepository;
        private readonly IRepository<CaseReply> _casereplyrepository;
        private readonly IRepository<UserHistory> _userHistoryRepo;
        private readonly IRepository<UserImport> _userImportRepo;
        private readonly IRepository<UserImportDetail> _userImportDetailRepo;
        private readonly IRepository<UserSubData> _userSubDataRepository;
        private readonly IRepository<SendMessageConfig> _sendMessageConfigRepository;
        private readonly IRepository<CityArea> _cityAreaRepository;
        private readonly IRepository<UserAddress> _userAddressRepository;
        private readonly IRepository<Bonus_AdjustmentRecord> _BonusAdjustmentRecordRepository;
        private readonly IRepository<SystemValue> _systemValueRepository;
        private readonly IRepository<UserHashHistory> _userHashHistoryRepository;
        private readonly UserManager<User> _userManager;
        private readonly IApplicationUserManagerService _applicationUserManagerService;
        private readonly IMediaService _mediaService;
        private readonly IApiLogService _apiLogServiceRepository;
        private readonly IWorkContext _workContext;
        private readonly int _smsStageIsProd;
        private readonly SimplDbContext _dbcontext;
        private readonly IRepository<UserRemark> _userRemarkRepository;
        private readonly IRepository<MilitaryPoints_SpecialAdjustment> _militaryPointsSpecialAdjustmentRepository;
        private readonly IMilitaryPointsService _militaryPointsService; 
        private readonly IRepository<SendSmsStatus> _sendSmsStatusRepository;
        private readonly IRepository<PhysicalChannel.Models.PhysicalChannel> _physicalChannelRepository;
        private readonly IUserPointsSummaryService _userPointsSummaryService;
        private readonly IRepository<UserPointsSummary> _userPointsSummaryRepository;

        protected virtual CancellationToken CancellationToken => CancellationToken.None;
        public IPasswordHasher<User> _passwordHasher { get; set; }
        private DbContext _context { get; }

        public MemberService(IConfiguration configuration,
            ILoggerFactory loggerFactory,
            IRepository<ApiToken> apiTokenRepository,
            IRepository<User> userRepository,
            IRepository<UserFamily> userFamilyRepository,
            IRepository<UserVerification> userVerificationRepository,
            IPasswordHasher<User> passwordHasher,
            IRepository<UserAttributeValue> userAttributeValueRepository,
            IRepository<UserAgent> userAgentRepository,
            IRepository<MessageSendLog> messageSendLog,
            IRepository<MilitaryPoints_AdjustmentRecord> MilitaryPointsAdjustmentRecordRepository,
            IRepository<ProductAttribute> productAttributeRepository,
            IRepository<Case> Case,
            IRepository<CaseReply> CaseReply,
            IRepository<UserHistory> userHistoryRepo,
            IRepository<UserImport> userImportRepo,
            IRepository<UserImportDetail> userImportDetailRepo,
            IRepository<UserSubData> userSubDataRepository,
            IRepository<SendMessageConfig> sendMessageConfigRepository,
            IRepository<CityArea> cityAreaRepository,
            IRepository<UserAddress> userAddressRepository,
            IRepository<Bonus_AdjustmentRecord> BonusAdjustmentRecordRepository,
            IRepository<SystemValue> systemValueRepository,
            IRepository<UserHashHistory> userHashHistoryRepository,
            IMediaService mediaService,
            IApiLogService apiLogServiceRepository,
            IWorkContext workContext,
            UserManager<User> userManager,
            IApplicationUserManagerService applicationUserManagerService,
            IRepository<UserRemark> userRemarkRepository,
            IRepository<MilitaryPoints_SpecialAdjustment> militaryPointsSpecialAdjustmentRepository,
            IMilitaryPointsService militaryPointsService,
            IRepository<SendSmsStatus> sendSmsStatusRepository,
            IRepository<PhysicalChannel.Models.PhysicalChannel> physicalChannelRepository,
            IUserPointsSummaryService userPointsSummaryService,
            IRepository<UserPointsSummary> userPointsSummaryRepository,
            SimplDbContext context)
        {
            _logger = loggerFactory.CreateLogger<ExternalApiController>();
            _apiTokenRepository = apiTokenRepository;
            _userRepository = userRepository;
            _userFamilyRepository = userFamilyRepository;
            _userVerificationRepository = userVerificationRepository;
            _userAttributeValueRepository = userAttributeValueRepository;
            _passwordHasher = passwordHasher;
            _userAgentRepository = userAgentRepository;
            _MilitaryPointsAdjustmentRecordRepository = MilitaryPointsAdjustmentRecordRepository;
            _productAttributeRepository = productAttributeRepository;
            _messageSendLogRepository = messageSendLog;
            _caserepository = Case;
            _casereplyrepository = CaseReply;
            _userHistoryRepo = userHistoryRepo;
            _userImportRepo = userImportRepo;
            _userImportDetailRepo = userImportDetailRepo;
            _mediaService = mediaService;
            _userSubDataRepository = userSubDataRepository;
            _sendMessageConfigRepository = sendMessageConfigRepository;
            _cityAreaRepository = cityAreaRepository;
            _userAddressRepository = userAddressRepository;
            _BonusAdjustmentRecordRepository = BonusAdjustmentRecordRepository;
            _systemValueRepository = systemValueRepository;
            _apiLogServiceRepository = apiLogServiceRepository;
            _workContext = workContext;
            _context = context;
            _dbcontext = context;
            _smsStageIsProd = int.TryParse(configuration["config:SMSStageIsProd"], out int result) ? result : 0;
            _userManager = userManager;
            _applicationUserManagerService = applicationUserManagerService;
            _userHashHistoryRepository = userHashHistoryRepository;
            _userRemarkRepository = userRemarkRepository;
            _militaryPointsSpecialAdjustmentRepository = militaryPointsSpecialAdjustmentRepository;
            _militaryPointsService = militaryPointsService;
            _sendSmsStatusRepository = sendSmsStatusRepository;
            _physicalChannelRepository = physicalChannelRepository;
            _userPointsSummaryService = userPointsSummaryService;
            _userPointsSummaryRepository = userPointsSummaryRepository;
        }

        #region 查詢User & Token相關
        /// <summary>
        /// 更新API Token
        /// </summary>
        public async Task UpdateApiToken(ApiToken apiToken)
        {
            await _apiTokenRepository.SaveChangesAsync();
        }

        /// <summary>
        /// 驗證API Token
        /// </summary>
        public TokenForm CheckToken(string token)
        {
            TokenForm res = new TokenForm();
            if (!string.IsNullOrEmpty(token) && token.Length < 50)
            {
                var t = _apiTokenRepository.Query().Where(x => x.Token == token.ToUpper() && x.ExpiredDate > DateTime.Now).FirstOrDefault();
                if (t != null)
                {
                    res.Token = t;
                    res.Success = true;
                    res.Message = "查詢成功";
                }
                else
                {
                    res.Success = false;
                    res.Message = "Api Token錯誤。";
                }
            }
            else
            {
                res.Success = false;
                res.Message = "Api Token錯誤。";
            }

            return res;
        }

        /// <summary>
        /// 取得使用者AES Key
        /// </summary>
        public GetUserForm GetUserAesKey(string token)
        {
            var res = new Dictionary<string, object>();
            var form = new GetUserForm();
            if (!string.IsNullOrEmpty(token))
            {
                var t = _apiTokenRepository.Query().Where(x => x.Token == token.ToUpper() && x.ExpiredDate > DateTime.Now).FirstOrDefault();
                if (t != null)
                {
                    form.Success = true;
                    form.AesKey = t.AesKey;
                }
                else
                {
                    form.Success = false;
                    form.Message = "Api Token錯誤。";
                }
            }
            else
            {
                form.Success = false;
                form.Message = "Api Token錯誤。";
            }
            return form;
        }

        /// <summary>
        /// 透過會員apiToken查詢出會員
        /// </summary>
        public GetUserForm GetUser(string token)
        {
            var res = new Dictionary<string, object>();
            var form = new GetUserForm();
            if (!string.IsNullOrEmpty(token) && token.Length < 50)
            {
                var t = _apiTokenRepository.Query().Where(x => x.Token == token.ToUpper() && x.ExpiredDate > DateTime.Now).FirstOrDefault();
                if (t != null)
                {
                    var u = _userRepository.Query().Include(x => x.UserHashHistories).Where(x => x.Id == t.UserId).FirstOrDefault();
                    if (u != null)
                    {
                        form.Success = true;
                        form.User = u;
                    }
                    else
                    {
                        form.Success = false;
                        form.Message = SimplConstants.NO_USER_MESSAGE;
                    }
                }
                else
                {
                    form.Success = false;
                    form.Message = SimplConstants.NO_USER_MESSAGE;
                }
            }
            else
            {
                form.Success = false;
                form.Message = SimplConstants.NO_USER_MESSAGE;
            }
            return form;
        }

        /// <summary>
        /// 利用UserId查詢會員
        /// </summary>
        public GetUserForm GetUserById(long userId)
        {
            var form = new GetUserForm();
            var u = _userRepository.Query().Where(x => x.Id == userId).FirstOrDefault();
            if (u != null)
            {
                form.Success = true;
                form.User = u;
            }
            else
            {
                form.Success = false;
                form.Message = SimplConstants.NO_USER_MESSAGE;
            }
            return form;
        }

        public GetUserForm GetUserByMilitaryNumber(string militaryNumber)
        {
            var form = new GetUserForm();
            var u = _userRepository.Query().Where(x => x.MilitaryNumber == militaryNumber).FirstOrDefault();
            if (u != null)
            {
                form.Success = true;
                form.User = u;
            }
            else
            {
                form.Success = false;
                form.Message = SimplConstants.NO_USER_MESSAGE;
            }
            return form;
        }

        /// <summary>
        /// 儲存User AesKey
        /// </summary>
        public async Task<ApiToken> SaveAesKey(User u, string aesKey)
        {
            var token = _apiTokenRepository.Query().Where(x => x.UserId == u.Id).FirstOrDefault();
            if (token == null)
            {
                var newToken = new ApiToken
                {
                    UserId = u.Id,
                    CreateDate = DateTime.Now,
                };
                if (!string.IsNullOrEmpty(aesKey))
                {
                    newToken.AesKey = aesKey;
                }
                await CreateApiToken(newToken);
                return newToken;
            }
            else
            {
                if (token.ExpiredDate != null)
                {
                    DateTime now = DateTime.Now;
                    int result = DateTime.Compare((DateTime)token.ExpiredDate, now);
                    if (result <= 0)
                    {
                        if (!string.IsNullOrEmpty(aesKey))
                        {
                            token.AesKey = aesKey;
                        }
                        await UpdateApiToken(token);
                        return token;
                    }
                    else
                    {
                        if (!string.IsNullOrEmpty(aesKey))
                        {
                            token.AesKey = aesKey;
                            await UpdateApiToken(token);
                        }
                        return token;
                    }
                }
                else
                {
                    if (!string.IsNullOrEmpty(aesKey))
                    {
                        token.AesKey = aesKey;
                    }
                    await UpdateApiToken(token);
                    return token;
                }
            }
        }

        /// <summary>
        /// 取得 API Token
        /// </summary>
        public async Task<ApiToken> GetToken(User u, string ip, string deviceInfo, string aesKey)
        {
            var token = _apiTokenRepository.Query().Where(x => x.UserId == u.Id).FirstOrDefault();
            Guid g;
            string newGuid;
            do
            {
                g = Guid.NewGuid();
                newGuid = g.ToString();
            } while (_apiTokenRepository.Query().Where(x => x.Token == newGuid).FirstOrDefault() != null);
            if (token == null)
            {
                var newToken = new ApiToken
                {
                    UserId = u.Id,
                    Token = newGuid,
                    CreateDate = DateTime.Now,
                    ExpiredDate = DateTime.Now.AddDays(90),
                    IP = ip,
                    DeviceInfo = deviceInfo
                };
                if (!string.IsNullOrEmpty(aesKey))
                {
                    newToken.AesKey = aesKey;
                }
                await CreateApiToken(newToken);
                return newToken;
            }
            else
            {
                token.Token = newGuid;
                token.CreateDate = DateTime.Now;
                token.ExpiredDate = DateTime.Now.AddDays(90);
                token.IP = ip;
                token.DeviceInfo = deviceInfo;

                if (!string.IsNullOrEmpty(aesKey))
                {
                    token.AesKey = aesKey;
                }
                await UpdateApiToken(token);

                return token;
            }
        }

        /// <summary>
        /// 產生驗證碼
        /// Type: 1.登入&刪除 2.忘記密碼(獨立出去 4/10號)
        /// </summary>
        public async Task<GetUserForm> CreateVerificationCode(string user, int type)
        {
            User u = null;
            string typeName = "";
            var form = new GetUserForm();
            if (type == 1 || type == 4)
            {
                u = _userRepository.Query().Where(x => x.Email == user || x.PhoneNumber == user || x.MilitaryNumber == user).FirstOrDefault();
                typeName = type == 1 ? "個人代碼/手機/電子信箱" : "(刪除帳號)個人代碼/手機/電子信箱";
            }
            else if (type == 2)
            {
                u = _userRepository.Query().Where(x => x.PhoneNumber == user || x.Email == user).FirstOrDefault();
                typeName = "手機號碼/電子信箱";
            }
            else if (type == 3)
            {
                u = _userRepository.Query().Where(x => x.MilitaryNumber == user).FirstOrDefault();
                typeName = "個人代碼";
            }
            else
            {
                form.Success = false;
                form.Message = "參數錯誤";
                return form;
            }

            if (u != null)
            {
                if (u.DeactivationTime != null)
                {
                    form.Success = false;
                    form.Message = "不好意思，該帳號已被停用無法進行此功能，如有問題請聯繫客服處理，謝謝。";
                    return form;
                }
                else if (u.RegistrationTime.HasValue == false)
                {
                    form.Success = false;
                    form.Message = "不好意思，您尚未註冊成功，須先完成註冊後才能使用此功能，謝謝。";
                    return form;
                }
                else
                {
                    UserVerification data = new UserVerification();
                    Random rnd = new Random();
                    int n1 = rnd.Next(0, 9);
                    int n2 = rnd.Next(0, 9);
                    int n3 = rnd.Next(0, 9);
                    int n4 = rnd.Next(0, 9);
                    int n5 = rnd.Next(0, 9);
                    int n6 = rnd.Next(0, 9);

                    DateTime now = DateTime.Now;

                    using (var transaction = _userVerificationRepository.BeginTransaction())
                    {
                        data.UserId = u.Id;
                        data.PhoneNumber = u.PhoneNumber;
                        //data.VerificationCode = u.Id == 23 ? "9999" : ("" + n1 + n2 + n3 + n4 + n5 + n6);             //供iOS審核的特殊帳號，固定驗證碼
                        data.VerificationCode = "9999";             //供測試，固定驗證碼
                        data.VerificationCodeExpirationTime = now.AddMinutes(10);
                        data.Type = type;
                        data.IsAvailable = true;
                        data.CreatedOn = now;
                        _userVerificationRepository.Add(data);
                        await _userVerificationRepository.SaveChangesAsync();

                        transaction.Commit();
                    }
                    string checkCode = "" + (char)rnd.Next(65, 90) + (char)rnd.Next(65, 90) + (char)rnd.Next(65, 90) + (char)rnd.Next(65, 90);

                    //排程寄送email
                    _logger.LogInformation($"寄送驗證碼email");
                    string content = "你的驗證碼：" + data.VerificationCode + "\r\n驗證碼有效時間為10分鐘，逾時請重新取得驗證碼。";
                    if (!string.IsNullOrWhiteSpace(checkCode))
                    {
                        content += "\r\nSMS：" + checkCode;
                    }

                    //int emailResult = -1;
                    //if (!string.IsNullOrEmpty(u.Email) && !u.Email.Equals(""))
                    //{
                    //    try
                    //    {
                    //        bool isPush = false;
                    //        bool isSms = false;
                    //        bool isEmail = true;
                    //        var config = await _sendMessageConfigRepository.Query().Where(x => x.ConfigName.Equals(SimplConstants.CREATE_VERIFICATION_CODE_NOTICE)).FirstOrDefaultAsync();
                    //        if (config != null)
                    //        {
                    //            isPush = config.IsPush;
                    //            isSms = config.IsSms;
                    //            isEmail = config.IsEmail;
                    //        }
                    //        var messageLog = new MessageSendLog
                    //        {
                    //            Type = 2,
                    //            Email = u.Email,
                    //            PhoneNumber = data.PhoneNumber,
                    //            UserId = u.Id,
                    //            IsPush = isPush,
                    //            IsSms = isSms,
                    //            IsEmail = isEmail,
                    //            IsRightNow = true,
                    //            ScheduledDate = DateTime.Now,
                    //            CreatedOn = DateTime.Now,
                    //            AppNoticeUrl = string.Empty,
                    //            ClickUrl = string.Empty,
                    //            Title = $"[{SimplConstants.EC_SYSTEM_NAME}]發送驗證碼",
                    //            Content = content,
                    //        };
                    //        _messageSendLogRepository.Add(messageLog);
                    //        _messageSendLogRepository.SaveChanges();
                    //        emailResult = 0;
                    //    }
                    //    catch (Exception ex)
                    //    {
                    //        _logger.LogError($"CreateVerificationCode 發送Email錯誤，EX:{ex}");
                    //        emailResult = 1;
                    //    }
                    //}

                    //int sendResult = -1;
                    //if (!string.IsNullOrEmpty(u.PhoneNumber) && !u.PhoneNumber.Equals(""))
                    //{
                    //    sendResult = await sendSms(u, data.PhoneNumber, data.VerificationCode, checkCode);
                    //}

                    //if (emailResult != -1 && sendResult != -1)
                    //{
                    //    if (sendResult == 1)
                    //    {
                    //        form.Success = false;
                    //        form.Message = "很抱歉，簡訊平台系統維護中，請您稍後再試或聯絡本系統客服人員。";
                    //    }
                    //    else if (sendResult == 2)
                    //    {
                    //        form.Success = false;
                    //        form.Message = "未收到回應。";
                    //    }
                    //    else if (sendResult == 3)
                    //    {
                    //        form.Success = false;
                    //        form.Message = "您曾將我們的簡訊號碼：0903449827及發訊平台設定為拒收號碼，建議您聯繫電信業者解除拒收後，再嘗試發送。";
                    //    }
                    //    else if (sendResult == 4)
                    //    {
                    //        form.Success = false;
                    //        form.Message = "您輸入的手機號碼可能為空號或已停話，請您確認輸入的手機號碼。";
                    //    }
                    //    else
                    //    {
                    //        form.CheckCode = checkCode;
                    //        form.Success = true;
                    //        form.Message = "已用簡訊及電子信箱方式發出驗證碼，請在APP上填入驗證碼，謝謝\nSMS：" + checkCode;
                    //    }
                    //}
                    //else if (emailResult != -1)
                    //{
                    //    if (emailResult == 1)
                    //    {
                    //        form.Success = false;
                    //        form.Message = "未收到回應。";
                    //    }
                    //    else
                    //    {
                    //        form.CheckCode = checkCode;
                    //        form.Success = true;
                    //        form.Message = "已用電子信箱方式發出驗證碼，請在APP上填入驗證碼，謝謝\nSMS：" + checkCode;
                    //    }
                    //}
                    //else if (sendResult != -1)
                    //{
                    //    if (sendResult == 1)
                    //    {
                    //        form.Success = false;
                    //        form.Message = "很抱歉，簡訊平台系統維護中，請您稍後再試或聯絡本系統客服人員。";
                    //    }
                    //    else if (sendResult == 2)
                    //    {
                    //        form.Success = false;
                    //        form.Message = "未收到回應。";
                    //    }
                    //    else if (sendResult == 3)
                    //    {
                    //        form.Success = false;
                    //        form.Message = "您曾將我們的簡訊號碼：0903449827及發訊平台設定為拒收號碼，建議您聯繫電信業者解除拒收後，再嘗試發送。";
                    //    }
                    //    else if (sendResult == 4)
                    //    {
                    //        form.Success = false;
                    //        form.Message = "您輸入的手機號碼可能為空號或已停話，請您確認輸入的手機號碼。";
                    //    }
                    //    else
                    //    {
                    //        form.CheckCode = checkCode;
                    //        form.Success = true;
                    //        form.Message = "已用簡訊方式發出驗證碼，請在APP上填入驗證碼，謝謝\nSMS：" + checkCode;
                    //    }
                    //}

                    form.CheckCode = checkCode;
                    form.Success = true;
                    form.Message = "已用簡訊及電子信箱方式發出驗證碼，請在APP上填入驗證碼，謝謝\nSMS：" + checkCode;

                    return form;
                }
            }
            else
            {
                form.Success = false;
                form.Message = $"該{typeName}不存在。";
                return form;
            }
        }

        public async Task<Dictionary<string, object>> GetUserData (string token)
        {
            var res = new Dictionary<string, object>();
            var form= new UserDataForm();
            string message = string.Empty;
            bool success = true;

            if (string.IsNullOrEmpty(token) || token.Length >= 50)
            {
                message = SimplConstants.NO_USER_MESSAGE;
                success = false;

                res.Add("message", message);
                res.Add("success", success);
                return res;
            }

            var t = _apiTokenRepository.Query().Where(x => x.Token == token.ToUpper() && x.ExpiredDate > DateTime.Now).FirstOrDefault();
            if (t == null) {
                message = SimplConstants.NO_USER_MESSAGE;
                success = false;

                res.Add("message", message);
                res.Add("success", success);
                return res;
            }

            var u = _userRepository.Query().Include(x => x.UserHashHistories).Where(x => x.Id == t.UserId).FirstOrDefault();
            if (u == null)
            {
                message = SimplConstants.NO_USER_MESSAGE;
                success = false;

                res.Add("message", message);
                res.Add("success", success);
                return res;
            }

            string addr = "";
            if (u.DefaultShippingAddressId != null)
            {
                var userAddr = _userAddressRepository.Query()
                    .Include(x => x.Address)
                    .Where(x => (x.AddressType == AddressType.Shipping) && (x.UserId == u.Id) && x.Id == u.DefaultShippingAddressId)
                    .FirstOrDefault();
                if (userAddr != null)
                {
                    addr = userAddr.Address.City + userAddr.Address.District + userAddr.Address.AddressLine1;
                }
            }
            string memberType = "";
            if (u.UserType == 1)
            {
                memberType = "後台管理者";
            }
            else if (u.UserType == 2)
            {
                var memberTypeDict = _systemValueRepository.Query().Where(x => x.Type == SimplConstants.MEMBERTYPE)
                    .ToDictionary(
                        x => int.TryParse(x.Value, out int type) ? type : 0,
                        x => x.Name
                    );

                memberType = u.MemberType.HasValue ? memberTypeDict.GetValueOrDefault(u.MemberType.Value) : default;   
            }
            string birth = "";
            if (u.Birthday != null)
            {
                DateTime birthday = DateTime.Parse(u.Birthday.ToString());
                birth = birthday.Date.ToString("yyyy/MM/dd");
            }
            string sex = "";
            if (u.Sex != 0)
            {
                switch (u.Sex)
                {
                    case 1:
                        sex = "男";
                        break;

                    case 2:
                        sex = "女";
                        break;

                    default:
                        sex = "";
                        break;
                }
            }
            var systemValue1 = await _systemValueRepository.Query().FirstOrDefaultAsync(x => x.Type == SimplConstants.CAN_USE_MILITARY_POINT_MEMBER_TYPE_LIST);
            List<int> canUseMilitaryPointMemberList = systemValue1 != null
                ? systemValue1.Value.Split(',')
                    .Select(int.Parse)
                    .ToList()
                : new List<int>();
            var systemValue2 = await _systemValueRepository.Query().FirstOrDefaultAsync(x => x.Type == SimplConstants.IS_MILITARY_MEMBER_TYPE_LIST);
            List<int> militaryMemberTypeList = systemValue2 != null
                ? systemValue2.Value.Split(',')
                    .Select(int.Parse)
                    .ToList()
                : new List<int>();

            UserDataForm userData = new UserDataForm
            {
                UserId = u.Id,
                UserName = u.UserName,
                NickName = u.Nickname,
                MilitaryNumber = u.MilitaryNumber,
                Sex = sex,
                MemberType = memberType,
                MemberTypeCode = u.MemberType.Value,
                Birthday = birth,
                IdNumber = u.IdNumber,
                Email = u.Email,
                PhoneNumber = u.PhoneNumber,
                Telephone = u.Telephone,
                DefaultUserAddress = addr,
                AvailableMilitaryPoints = u.AvailableMilitaryPoints.ToString(),
                CommonMobileCarrier = u.CommonMobileCarrier,
                DischargeTime = u.DischargeTime,
                AvailableBonus = u.AvailableBonus,
                AvailableVoucher = u.AvailableVoucher,
                CanUseMilitaryPoint = canUseMilitaryPointMemberList.Contains(u.MemberType.Value),
                MilitaryMemberTypeList = militaryMemberTypeList
            };

            res.Add("userData", userData);
            res.Add("message", message);
            res.Add("success", success);
            return res;
        }
        #endregion

        #region 驗證碼相關
        /// <summary>
        /// 發送驗證碼至指定手機
        /// </summary>
        /// <param name="phoneNumber"></param>
        /// <returns></returns>
        public GetUserForm SendAuthCodeByPhoneNumber(string phoneNumber)
        {
            var form = new GetUserForm();
            if (!string.IsNullOrEmpty(phoneNumber))
            {
                var u = _userRepository.Query().Where(x => x.PhoneNumber == phoneNumber).FirstOrDefault();
                if (u != null)
                {
                    form.Success = true;
                    form.User = u;

                    Random random = new Random();
                    int authCode = random.Next(1000, 9999);
                    //發送驗證碼 寫入驗證碼及過期時間
                    u.AuthCode = authCode;
                    u.AuthTime = DateTime.Now.AddMinutes(10);
                    _userRepository.SaveChanges();
                }
                else
                {
                    form.Success = false;
                    form.Message = "您輸入的電話號碼查詢不到使用者。";
                }
            }
            else
            {
                form.Success = false;
                form.Message = "請輸入電話號碼。";
            }
            return form;
        }

        /// <summary>
        /// 忘記密碼 產生驗證碼 手機
        /// </summary>
        public async Task<GetUserForm> ForgetPasswordVerificationCodeByPhoneNumber(string user, int type)
        {
            string execDesc = "忘記密碼產生驗證碼(手機號碼)(Service)";
            _logger.LogInformation($"{execDesc}開始；參數:{user}");

            User u = _userRepository.Query().Where(x => x.PhoneNumber == user).FirstOrDefault();
            var form = new GetUserForm();
            if (u != null)
            {
                UserVerification data = new UserVerification();
                Random rnd = new Random();
                int n1 = rnd.Next(0, 9);
                int n2 = rnd.Next(0, 9);
                int n3 = rnd.Next(0, 9);
                int n4 = rnd.Next(0, 9);
                int n5 = rnd.Next(0, 9);
                int n6 = rnd.Next(0, 9);

                DateTime now = DateTime.Now;

                using (var transaction = _userVerificationRepository.BeginTransaction())
                {
                    data.UserId = u.Id;
                    data.PhoneNumber = u.PhoneNumber;
                    data.VerificationCode = "" + n1 + n2 + n3 + n4 + n5 + n6;
                    data.VerificationCodeExpirationTime = now.AddMinutes(10);
                    data.Type = type;
                    data.IsAvailable = true;
                    data.CreatedOn = now;
                    _userVerificationRepository.Add(data);
                    await _userVerificationRepository.SaveChangesAsync();

                    transaction.Commit();
                }
                string checkCode = "" + (char)rnd.Next(65, 90) + (char)rnd.Next(65, 90) + (char)rnd.Next(65, 90) + (char)rnd.Next(65, 90);
                int sendResult = await sendSms(u, u.PhoneNumber, data.VerificationCode, checkCode);
                _logger.LogInformation($"{execDesc}確認點；發送SMS");

                if (sendResult == 1)
                {
                    form.Success = false;
                    form.Message = "很抱歉，簡訊平台系統維護中，請您稍後再試或聯絡本系統客服人員。";
                }
                else if (sendResult == 2)
                {
                    form.Success = false;
                    form.Message = "未收到回應。";
                }
                else if (sendResult == 3)
                {
                    form.Success = false;
                    form.Message = "您曾將我們的簡訊號碼：0903449827及發訊平台設定為拒收號碼，建議您聯繫電信業者解除拒收後，再嘗試發送。";
                }
                else if (sendResult == 4)
                {
                    form.Success = false;
                    form.Message = "您輸入的手機號碼可能為空號或已停話，請您確認輸入的手機號碼。";
                }
                else
                {
                    form.CheckCode = checkCode;
                    form.Success = true;
                    form.Message = "已用簡訊方式發出驗證碼，請在APP上填入驗證碼，謝謝\nSMS：" + checkCode;
                }
                _logger.LogInformation($"{execDesc}結束，Success: {form.Success}, Message:{form.Message}");
                return form;
            }
            else
            {
                form.Success = false;
                form.Message = "查無此手機號碼。";
                _logger.LogInformation($"{execDesc}結束，Success: {form.Success}, Message:{form.Message}");
                return form;
            }
        }

        /// <summary>
        /// 忘記密碼 產生驗證 Email
        /// </summary>
        public async Task<GetUserForm> ForgetPasswordVerificationCodeByEmail(string user, int type)
        {
            string execDesc = "忘記密碼產生驗證碼(電子信箱)(Service)";
            _logger.LogInformation($"{execDesc}開始；參數:{user}");

            User u = _userRepository.Query().Where(x => x.Email.ToLower().Equals(user.ToLower())).FirstOrDefault();
            var form = new GetUserForm();
            if (u != null)
            {
                _logger.LogInformation("產生驗證碼");
                UserVerification data = new UserVerification();
                Random rnd = new Random();
                int n1 = rnd.Next(0, 9);
                int n2 = rnd.Next(0, 9);
                int n3 = rnd.Next(0, 9);
                int n4 = rnd.Next(0, 9);
                int n5 = rnd.Next(0, 9);
                int n6 = rnd.Next(0, 9);

                DateTime now = DateTime.Now;

                using (var transaction = _userVerificationRepository.BeginTransaction())
                {
                    data.UserId = u.Id;
                    data.PhoneNumber = "0000000000";
                    data.VerificationCode = "" + n1 + n2 + n3 + n4 + n5 + n6;
                    data.VerificationCodeExpirationTime = now.AddMinutes(10);
                    data.Type = type;
                    data.IsAvailable = true;
                    data.CreatedOn = now;
                    _userVerificationRepository.Add(data);
                    await _userVerificationRepository.SaveChangesAsync();

                    transaction.Commit();
                }

                //排程寄送email
                _logger.LogInformation($"寄送註冊驗證碼email");
                string content = "你的驗證碼：" + data.VerificationCode + "\r\n驗證碼有效時間為10分鐘，逾時請重新取得驗證碼。";
                try
                {
                    bool isPush = false;
                    bool isSms = false;
                    bool isEmail = true;
                    var config = await _sendMessageConfigRepository.Query().Where(x => x.ConfigName.Equals(SimplConstants.FORGET_PASSWORD_VERIFICATION_EMAIL)).FirstOrDefaultAsync();
                    if (config != null)
                    {
                        isPush = config.IsPush;
                        isSms = config.IsSms;
                        isEmail = config.IsEmail;
                    }
                    var messageLog = new MessageSendLog
                    {
                        Type = 2,
                        Email = u.Email,
                        PhoneNumber = data.PhoneNumber,
                        UserId = u.Id,
                        IsPush = isPush,
                        IsSms = isSms,
                        IsEmail = isEmail,
                        IsRightNow = true,
                        ScheduledDate = DateTime.Now,
                        CreatedOn = DateTime.Now,
                        AppNoticeUrl = string.Empty,
                        ClickUrl = string.Empty,
                        Title = $"[{SimplConstants.EC_SYSTEM_NAME}]發送驗證碼",
                        Content = content,
                    };
                    _messageSendLogRepository.Add(messageLog);
                    _messageSendLogRepository.SaveChanges();
                    _logger.LogInformation($"{execDesc}確認點；發送Email");

                    form.Success = true;
                    form.Message = "已用Email方式發出驗證碼，請在APP上填入驗證碼，謝謝。";
                    _logger.LogInformation($"{execDesc}結束，Success: {form.Success}, Message:{form.Message}");
                    return form;
                }
                catch (Exception ex)
                {
                    form.Success = false;
                    form.Message = "驗證碼發送失敗。";
                    _logger.LogError($"{execDesc} 發生錯誤, Exception: {ex}");
                    return form;
                }
            }
            else
            {
                form.Success = false;
                form.Message = "查無此電子信箱。";
                _logger.LogInformation($"{execDesc}結束，Success: {form.Success}, Message:{form.Message}");
                return form;
            }
        }

        /// <summary>
        /// 軍人註冊 產生驗證碼
        /// </summary>
        public async Task<GetUserForm> CreateRegisterVerificationCode(string user, string phoneNumber, int type)
        {
            User u = _userRepository.Query().Where(x => x.MilitaryNumber == user).FirstOrDefault();

            var form = new GetUserForm();
            if (u != null)
            {
                UserVerification data = new UserVerification();
                Random rnd = new Random();
                int n1 = rnd.Next(0, 9);
                int n2 = rnd.Next(0, 9);
                int n3 = rnd.Next(0, 9);
                int n4 = rnd.Next(0, 9);
                int n5 = rnd.Next(0, 9);
                int n6 = rnd.Next(0, 9);

                DateTime now = DateTime.Now;

                using (var transaction = _userVerificationRepository.BeginTransaction())
                {
                    data.UserId = u.Id;
                    data.PhoneNumber = phoneNumber;
                    data.VerificationCode = "" + n1 + n2 + n3 + n4 + n5 + n6;
                    data.VerificationCodeExpirationTime = now.AddMinutes(10);
                    data.Type = type;
                    data.IsAvailable = true;
                    data.CreatedOn = now;
                    _userVerificationRepository.Add(data);
                    await _userVerificationRepository.SaveChangesAsync();

                    transaction.Commit();
                }

                //排程寄送email
                _logger.LogInformation($"寄送註冊驗證碼email");
                string content = "你的驗證碼：" + data.VerificationCode + "\r\n驗證碼有效時間為10分鐘，逾時請重新取得驗證碼。";

                bool isPush = false;
                bool isSms = false;
                bool isEmail = true;
                var config = await _sendMessageConfigRepository.Query().Where(x => x.ConfigName.Equals(SimplConstants.CREATE_REGISTER_VERIFICATION_CODE_NOTICE)).FirstOrDefaultAsync();
                if (config != null)
                {
                    isPush = config.IsPush;
                    isSms = config.IsSms;
                    isEmail = config.IsEmail;
                }
                var messageLog = new MessageSendLog
                {
                    Type = 2,
                    Email = u.Email,
                    PhoneNumber = data.PhoneNumber,
                    UserId = u.Id,
                    IsPush = isPush,
                    IsSms = isSms,
                    IsEmail = isEmail,
                    IsRightNow = true,
                    ScheduledDate = DateTime.Now,
                    CreatedOn = DateTime.Now,
                    AppNoticeUrl = string.Empty,
                    ClickUrl = string.Empty,
                    Title = $"[{SimplConstants.EC_SYSTEM_NAME}]發送驗證碼",
                    Content = content,
                };
                _messageSendLogRepository.Add(messageLog);
                _messageSendLogRepository.SaveChanges();

                string checkCode = "" + (char)rnd.Next(65, 90) + (char)rnd.Next(65, 90) + (char)rnd.Next(65, 90) + (char)rnd.Next(65, 90);
                int sendResult = await sendSms(u, phoneNumber, data.VerificationCode, checkCode);

                if (sendResult == 1)
                {
                    form.Success = false;
                    form.Message = "很抱歉，簡訊平台系統維護中，請您稍後再試或聯絡本系統客服人員。";
                }
                else if (sendResult == 2)
                {
                    form.Success = false;
                    form.Message = "未收到回應。";
                }
                else if (sendResult == 3)
                {
                    form.Success = false;
                    form.Message = "您曾將我們的簡訊號碼：0903449827及發訊平台設定為拒收號碼，建議您聯繫電信業者解除拒收後，再嘗試發送。";
                }
                else if (sendResult == 4)
                {
                    form.Success = false;
                    form.Message = "您輸入的手機號碼可能為空號或已停話，請您確認輸入的手機號碼。";
                }
                else
                {
                    form.CheckCode = checkCode;
                    form.Success = true;
                    form.Message = "已用簡訊及Email方式發出驗證碼，請在APP上填入驗證碼，謝謝\nSMS：" + checkCode;
                }
                return form;
            }
            else
            {
                form.Success = false;
                form.Message = "該個人代碼/手機/電子信箱不存在。";
                return form;
            }
        }

        /// <summary>
        /// 軍眷註冊 產生手機簡訊驗證碼
        /// </summary>
        public async Task<GetUserForm> CreateRegisterVerificationCodeByPhoneNumber(string user, int type)
        {
            User u = _userRepository.Query().Where(x => x.MilitaryNumber == user).FirstOrDefault();

            var form = new GetUserForm();
            if (u != null)
            {
                UserVerification data = new UserVerification();
                Random rnd = new Random();
                int n1 = rnd.Next(0, 9);
                int n2 = rnd.Next(0, 9);
                int n3 = rnd.Next(0, 9);
                int n4 = rnd.Next(0, 9);
                int n5 = rnd.Next(0, 9);
                int n6 = rnd.Next(0, 9);

                DateTime now = DateTime.Now;

                using (var transaction = _userVerificationRepository.BeginTransaction())
                {
                    data.UserId = u.Id;
                    data.PhoneNumber = u.PhoneNumber;
                    data.VerificationCode = "" + n1 + n2 + n3 + n4 + n5 + n6;
                    data.VerificationCodeExpirationTime = now.AddMinutes(10);
                    data.Type = type;
                    data.IsAvailable = true;
                    data.CreatedOn = now;
                    _userVerificationRepository.Add(data);
                    await _userVerificationRepository.SaveChangesAsync();

                    transaction.Commit();
                }

                string checkCode = "" + (char)rnd.Next(65, 90) + (char)rnd.Next(65, 90) + (char)rnd.Next(65, 90) + (char)rnd.Next(65, 90);
                int sendResult = await sendSms(u, u.PhoneNumber, data.VerificationCode, checkCode);

                if (sendResult == 1)
                {
                    form.Success = false;
                    form.Message = "很抱歉，簡訊平台系統維護中，請您稍後再試或聯絡本系統客服人員。";
                }
                else if (sendResult == 2)
                {
                    form.Success = false;
                    form.Message = "未收到回應。";
                }
                else if (sendResult == 3)
                {
                    form.Success = false;
                    form.Message = "您曾將我們的簡訊號碼：0903449827及發訊平台設定為拒收號碼，建議您聯繫電信業者解除拒收後，再嘗試發送。";
                }
                else if (sendResult == 4)
                {
                    form.Success = false;
                    form.Message = "您輸入的手機號碼可能為空號或已停話，請您確認輸入的手機號碼。";
                }
                else
                {
                    form.CheckCode = checkCode;
                    form.Success = true;
                    form.Message = "已用簡訊方式發出驗證碼，請在APP上填入驗證碼，謝謝\nSMS：" + checkCode;
                }
                return form;
            }
            else
            {
                form.Success = false;
                form.Message = "該個人代碼不存在。";
                return form;
            }
        }

        /// <summary>
        /// 軍眷註冊 產生Email驗證碼
        /// </summary>
        public async Task<GetUserForm> CreateRegisterVerificationCodeByEmail(string user, int type)
        {
            User u = _userRepository.Query().Where(x => x.MilitaryNumber == user).FirstOrDefault();

            var form = new GetUserForm();
            if (u != null)
            {
                _logger.LogInformation("產生驗證碼");
                UserVerification data = new UserVerification();
                Random rnd = new Random();
                int n1 = rnd.Next(0, 9);
                int n2 = rnd.Next(0, 9);
                int n3 = rnd.Next(0, 9);
                int n4 = rnd.Next(0, 9);
                int n5 = rnd.Next(0, 9);
                int n6 = rnd.Next(0, 9);

                DateTime now = DateTime.Now;

                using (var transaction = _userVerificationRepository.BeginTransaction())
                {
                    data.UserId = u.Id;
                    data.PhoneNumber = "0000000000";
                    data.VerificationCode = "" + n1 + n2 + n3 + n4 + n5 + n6;
                    data.VerificationCodeExpirationTime = now.AddMinutes(10);
                    data.Type = type;
                    data.IsAvailable = true;
                    data.CreatedOn = now;
                    _userVerificationRepository.Add(data);
                    await _userVerificationRepository.SaveChangesAsync();

                    transaction.Commit();
                }

                //排程寄送email
                _logger.LogInformation($"寄送註冊驗證碼email");
                string content = "你的驗證碼：" + data.VerificationCode + "\r\n驗證碼有效時間為10分鐘，逾時請重新取得驗證碼。";
                try
                {
                    bool isPush = false;
                    bool isSms = false;
                    bool isEmail = true;
                    var config = await _sendMessageConfigRepository.Query().Where(x => x.ConfigName.Equals(SimplConstants.CREATE_REGISTER_VERIFICATION_CODE_NOTICE)).FirstOrDefaultAsync();
                    if (config != null)
                    {
                        isPush = config.IsPush;
                        isSms = config.IsSms;
                        isEmail = config.IsEmail;
                    }
                    var messageLog = new MessageSendLog
                    {
                        Type = 2,
                        Email = u.Email,
                        PhoneNumber = data.PhoneNumber,
                        UserId = u.Id,
                        IsPush = isPush,
                        IsSms = isSms,
                        IsEmail = isEmail,
                        IsRightNow = true,
                        ScheduledDate = DateTime.Now,
                        CreatedOn = DateTime.Now,
                        AppNoticeUrl = string.Empty,
                        ClickUrl = string.Empty,
                        Title = $"[{SimplConstants.EC_SYSTEM_NAME}]發送驗證碼",
                        Content = content,
                    };
                    _messageSendLogRepository.Add(messageLog);
                    _messageSendLogRepository.SaveChanges();

                    form.Success = true;
                    form.Message = "已用Email方式發出驗證碼，請在APP上填入驗證碼，謝謝。";
                    return form;
                }
                catch (Exception ex)
                {
                    form.Success = false;
                    form.Message = "驗證碼發送失敗。";
                    _logger.LogError($"CreateRegisterVerificationCodeByEmail, Exception: {ex}");
                    return form;
                }
            }
            else
            {
                form.Success = false;
                form.Message = "該個人代碼不存在。";
                return form;
            }
        }

        /// <summary>
        /// 軍眷更新-Email驗證碼
        /// </summary>
        public async Task<GetUserForm> MilitaryfamilyChangeEmailVerificationCodeByEmail(string user, int type, RegisterCreateCodeByEmailForm userform)
        {
            User u = _userRepository.Query().Where(x => x.MilitaryNumber == user).FirstOrDefault();

            var form = new GetUserForm();
            if (u != null)
            {
                _logger.LogInformation("產生驗證碼");
                UserVerification data = new UserVerification();
                Random rnd = new Random();
                int n1 = rnd.Next(0, 9);
                int n2 = rnd.Next(0, 9);
                int n3 = rnd.Next(0, 9);
                int n4 = rnd.Next(0, 9);
                int n5 = rnd.Next(0, 9);
                int n6 = rnd.Next(0, 9);

                DateTime now = DateTime.Now;

                using (var transaction = _userVerificationRepository.BeginTransaction())
                {
                    data.UserId = u.Id;
                    data.PhoneNumber = "0000000000";
                    data.VerificationCode = "" + n1 + n2 + n3 + n4 + n5 + n6;
                    data.VerificationCodeExpirationTime = now.AddMinutes(10);
                    data.Type = type;
                    data.IsAvailable = true;
                    data.CreatedOn = now;
                    _userVerificationRepository.Add(data);
                    await _userVerificationRepository.SaveChangesAsync();

                    transaction.Commit();
                }

                //排程寄送email
                _logger.LogInformation($"寄送註冊驗證碼email");
                string content = "你的驗證碼：" + data.VerificationCode + "\r\n驗證碼有效時間為10分鐘，逾時請重新取得驗證碼。";
                try
                {
                    bool isPush = false;
                    bool isSms = false;
                    bool isEmail = true;
                    var config = await _sendMessageConfigRepository.Query().Where(x => x.ConfigName.Equals(SimplConstants.UPDATE_MILITARY_FAMILYEM_EMAIL_NOTIFICATION)).FirstOrDefaultAsync();
                    if (config != null)
                    {
                        isPush = config.IsPush;
                        isSms = config.IsSms;
                        isEmail = config.IsEmail;
                    }
                    var messageLog = new MessageSendLog
                    {
                        Type = 2,
                        Email = userform.Email,
                        PhoneNumber = data.PhoneNumber,
                        UserId = u.Id,
                        IsPush = isPush,
                        IsSms = isSms,
                        IsEmail = isEmail,
                        IsRightNow = true,
                        ScheduledDate = DateTime.Now,
                        CreatedOn = DateTime.Now,
                        AppNoticeUrl = string.Empty,
                        ClickUrl = string.Empty,
                        Title = $"[{SimplConstants.EC_SYSTEM_NAME}]發送驗證碼",
                        Content = content,
                    };
                    _messageSendLogRepository.Add(messageLog);
                    _messageSendLogRepository.SaveChanges();

                    form.Success = true;
                    form.Message = "已用Email方式發出驗證碼，請在APP上填入驗證碼，謝謝。";
                    return form;
                }
                catch (Exception ex)
                {
                    form.Success = false;
                    form.Message = "驗證碼發送失敗。";
                    _logger.LogError($"CreateRegisterVerificationCodeByEmail, Exception: {ex}");
                    return form;
                }
            }
            else
            {
                form.Success = false;
                form.Message = "該個人代碼不存在。";
                return form;
            }
        }

        /// <summary>
        /// 發送簡訊驗證碼
        /// </summary>
        public async Task<int> sendSms(User u, string phoneNumber, string verificationCode, string checkCode)
        {
            string execDesc = "發送簡訊驗證碼";
            _logger.LogInformation($"{execDesc}開始,手機號碼：{phoneNumber}");
            
            string message = "你的驗證碼：" + verificationCode + "\r\n驗證碼有效時間為10分鐘，逾時請重新取得驗證碼。";
            if (!string.IsNullOrWhiteSpace(checkCode))
            {
                message += "\r\nSMS：" + checkCode;
            }

            string url = _smsStageIsProd switch
            {
                1 => SimplConstants.BACKUP_MESSAGE_BASIC_URL,
                2 => SimplConstants.MESSAGE_BASIC_URL,
                3 => SimplConstants.MPUSH_SERVICE_URL,
                _ => SimplConstants.MPUSH_SERVICE_URL 
            };
            
            using HttpClient client = new HttpClient();

            if (_smsStageIsProd == 1 || _smsStageIsProd == 2)
            {
                Encoding myEncoding = Encoding.GetEncoding("big5");
                message = ConvertBIG5(message);
                _logger.LogInformation($"{execDesc}CP,簡訊內容：{message}");

                url = url + $"{phoneNumber}&smbody={HttpUtility.UrlEncode(message, myEncoding)}";
                _logger.LogInformation($"{execDesc},url：{url}");
                
                HttpResponseMessage response = await client.GetAsync(url);
                _logger.LogInformation($"{execDesc}CP, response：{response}");
                
                if (response != null)
                {
                    if (response.IsSuccessStatusCode)
                    {
                        string res = await response.Content.ReadAsStringAsync();
                        _logger.LogInformation($"{execDesc}CP, res：{res}");
                        Dictionary<string, object> dict = KmsgidLogger(res);
                        bool result = (dict != null && string.Equals("true", dict["success"].ToString(), StringComparison.OrdinalIgnoreCase));
                        if (result)
                        {
                            _logger.LogInformation($"{execDesc}成功");
                            return await LogAndSaveSuccess(u, phoneNumber, message);
                        }
                        else
                        {
                            _logger.LogInformation($"{execDesc}失敗，錯誤訊息:{dict["message"]}");

                            List<int> list1 = new List<int>();
                            list1.Add(-60014);
                            list1.Add(12);
                            list1.Add(48);

                            List<int> list2 = new List<int>();
                            list2.Add(-6);
                            list2.Add(3);
                            list2.Add(43);

                            List<int> list3 = new List<int>();
                            list3.Add(-1);
                            list3.Add(-59999);
                            list3.Add(-60002);

                            int kid = 0;
                            if (dict != null && dict["kmsgid"] != null)
                            {
                                kid = (int)dict["kmsgid"];
                            }
                            if (list1.Contains(kid))
                            {
                                return 3;
                            }
                            if (list2.Contains(kid))
                            {
                                return 4;
                            }
                            //通知管理端
                            if (list3.Contains(kid))
                            {
                                string admins = SimplConstants.ADMIN_EMAIL;
                                var adminSplit = admins.Split(',');
                                List<MessageSendLog> mList = new List<MessageSendLog>();
                                foreach (string adminEmail in adminSplit)
                                {
                                    var reportAdminMessageLog = new MessageSendLog
                                    {
                                        Type = 2,
                                        Email = adminEmail,
                                        PhoneNumber = null,
                                        UserId = null,
                                        IsPush = false,
                                        IsSms = false,
                                        IsEmail = true,
                                        IsRightNow = true,
                                        ScheduledDate = DateTime.Now,
                                        CreatedOn = DateTime.Now,
                                        AppNoticeUrl = string.Empty,
                                        ClickUrl = string.Empty,
                                        Title = $"[{SimplConstants.EC_SYSTEM_NAME}]通知管理端-簡訊王錯誤代碼{res}",
                                        Content = $"{dict["message"]}",
                                    };
                                    mList.Add(reportAdminMessageLog);
                                }

                                _messageSendLogRepository.AddRange(mList);
                                await _messageSendLogRepository.SaveChangesAsync();
                            }

                            return 1;
                        }
                    }
                    else
                    {
                        _logger.LogInformation($"發出簡訊請求失敗。");
                        return 1;
                    }
                }
                else
                {
                    _logger.LogInformation($"未收到回應。");
                    return 2;
                }

            }
            else
            {
                string base64Message = Convert.ToBase64String(Encoding.UTF8.GetBytes(message));

                _logger.LogInformation($"{execDesc}CP,簡訊內容：{base64Message}");

                string reqXml = new XDocument(
                        new XElement("SmsSubmitReq",
                        new XElement("SysId", SimplConstants.MPUSH_SYSID),
                        new XElement("SrcAddress", SimplConstants.MPUSH_SOURCE_ADDRESS),
                        new XElement("DestAddress", phoneNumber),
                        new XElement("SmsBody", base64Message),
                        new XElement("LongSmsFlag", "true")
                    )
                ).ToString();

                var content = new StringContent("xml=" + HttpUtility.UrlEncode(reqXml), Encoding.UTF8, "application/x-www-form-urlencoded");
                HttpResponseMessage response = await client.PostAsync(SimplConstants.MPUSH_SERVICE_URL, content);
                if (response != null)
                {
                    _logger.LogInformation($"response:{response}");
                    string respXml = await response.Content.ReadAsStringAsync();
                    XDocument xmlDoc = XDocument.Parse(respXml);
                    // 取得 ResultCode 和 ResultText
                    string resultCode = xmlDoc.Root.Element("ResultCode")?.Value;
                    string resultText = xmlDoc.Root.Element("ResultText")?.Value;
                    string messageId = xmlDoc.Root.Element("MessageId")?.Value;
                    _logger.LogInformation($"Send SMS via FET ResultCode: {resultCode}, ResultText: {resultText}, MessageId: {messageId ?? ""}");
                    Dictionary<string, object> dict = MPushResultCode(resultCode);

                    if (response.IsSuccessStatusCode)
                    {
                        if (!string.IsNullOrEmpty(resultCode) && resultCode.Equals("00000"))
                        {
                            _logger.LogInformation($"{execDesc}成功");

                            return await LogAndSaveSuccess(u, phoneNumber, message, messageId);
                        }
                        else
                        {
                            if (!string.IsNullOrEmpty(resultCode))
                            {
                                List<string> list = new List<string> { "00260", "00290", "00210" };
                                if (list.Contains(resultCode))
                                {
                                    string admins = SimplConstants.ADMIN_EMAIL;
                                    var adminSplit = admins.Split(',');
                                    List<MessageSendLog> mList = new List<MessageSendLog>();
                                    foreach (string adminEmail in adminSplit)
                                    {
                                        var reportAdminMessageLog = new MessageSendLog
                                        {
                                            Type = 2,
                                            Email = adminEmail,
                                            PhoneNumber = null,
                                            UserId = null,
                                            IsPush = false,
                                            IsSms = false,
                                            IsEmail = true,
                                            IsRightNow = true,
                                            ScheduledDate = DateTime.Now,
                                            CreatedOn = DateTime.Now,
                                            AppNoticeUrl = string.Empty,
                                            ClickUrl = string.Empty,
                                            Title = $"[{SimplConstants.EC_SYSTEM_NAME}]通知管理端-遠傳MPush錯誤代碼{resultCode}",
                                            Content = $"{dict["message"]}",
                                        };
                                        mList.Add(reportAdminMessageLog);
                                    }
                                    _messageSendLogRepository.AddRange(mList);
                                    await _messageSendLogRepository.SaveChangesAsync();
                                }
                            }
                            _logger.LogInformation($"{execDesc}失敗，錯誤訊息:{resultText}");
                            return 1;
                        }
                    }
                    else
                    {
                        _logger.LogInformation($"發出簡訊請求失敗。");
                        return 1;
                    }
                }
                else
                {
                    _logger.LogInformation($"未收到回應。");
                    return 2;
                }
            }
        }

        /// <summary>
        /// 檢查輸入驗證碼
        /// </summary>
        public async Task<GetUserForm> CheckVerificationCode(string user, string code, int type)
        {
            var u = _userRepository.Query().Where(x => x.Email == user || x.PhoneNumber == user || x.MilitaryNumber == user).FirstOrDefault();
            var form = new GetUserForm();
            if (u != null)
            {
                DateTime now = DateTime.Now;
                UserVerification uv = _userVerificationRepository.Query().Where(x => x.UserId == u.Id && x.IsAvailable == true && x.VerificationCodeExpirationTime > now && x.Type == type).OrderByDescending(x => x.CreatedOn).FirstOrDefault();
                if (uv != null)
                {
                    if (uv.VerificationCode == code)
                    {
                        using (var transaction = _userVerificationRepository.BeginTransaction())
                        {
                            uv.IsAvailable = false;
                            await _userVerificationRepository.SaveChangesAsync();

                            transaction.Commit();
                        }
                        form.Success = true;
                        form.Message = "檢查驗證碼成功。";
                    }
                    else
                    {
                        form.Success = false;
                        form.Message = "驗證碼不正確。";
                    }
                }
                else
                {
                    form.Success = false;
                    form.Message = "驗證碼已逾時或不存在，請重新取得驗證碼。";
                }

                return form;
            }
            else
            {
                form.Success = false;
                form.Message = "該個人代碼/手機/電子信箱不存在。";
                return form;
            }
        }
        #endregion

        #region 註冊相關
        /// <summary>
        /// 使用者註冊
        /// 軍人註冊
        /// </summary>
        public async Task<IdentityResult> RegisterAsync(RegisterUserForm data)
        {
            User u = _userRepository.Query().Where(x => x.MilitaryNumber == data.MilitaryNumber).FirstOrDefault();

            var hash = data.Password != null ? _passwordHasher.HashPassword(u, data.Password) : null;
            DateTime now = DateTime.Now;
            if (u != null)
            {
                u.PasswordHash = hash;
                u.UserName = data.UserName;
                u.Nickname = data.UserName;
                u.Sex = u.MilitaryNumber.Substring(1, 1) == "2" ? 2 : 1;
                u.Email = data.Email.ToLower();
                u.PhoneNumber = data.PhoneNumber;
                u.RegistrationTime = now;
                u.Birthday = data.Birthday;
                //u.MemberType = data.MemberType;

                await _userRepository.SaveChangesAsync();

                //密碼歷史紀錄
                _userHashHistoryRepository.Add(new UserHashHistory
                {
                    UserId = u.Id,
                    PasswordHash = hash,
                    IsUsed = true,
                    CreatedOn = now,
                    ExpiredDate = now.AddDays(90),
                });

                //軍品屬性
                {
                    var productAttribute = _productAttributeRepository.Query().Where(x => x.AttributeNo.Equals("MilitaryRestricted")).FirstOrDefault();
                    UserAttributeValue userAttributeValue = new UserAttributeValue();
                    userAttributeValue.AttributeId = productAttribute.Id;
                    userAttributeValue.UserId = u.Id;
                    userAttributeValue.CreatedOn = now;
                    _userAttributeValueRepository.Add(userAttributeValue);
                    await _userAttributeValueRepository.SaveChangesAsync();
                }

                if (u.Sex == 2)
                {
                    var productAttribute = _productAttributeRepository.Query().Where(x => x.AttributeNo.Equals("FemaleRestricted")).FirstOrDefault();
                    UserAttributeValue userAttributeValue = new UserAttributeValue();
                    userAttributeValue.AttributeId = productAttribute.Id;
                    userAttributeValue.UserId = u.Id;
                    userAttributeValue.CreatedOn = now;
                    _userAttributeValueRepository.Add(userAttributeValue);
                    await _userAttributeValueRepository.SaveChangesAsync();
                }
                else
                {
                    var productAttribute = _productAttributeRepository.Query().Where(x => x.AttributeNo.Equals("MaleRestricted")).FirstOrDefault();
                    UserAttributeValue userAttributeValue = new UserAttributeValue();
                    userAttributeValue.AttributeId = productAttribute.Id;
                    userAttributeValue.UserId = u.Id;
                    userAttributeValue.CreatedOn = now;
                    _userAttributeValueRepository.Add(userAttributeValue);
                    await _userAttributeValueRepository.SaveChangesAsync();
                }

                // 性別存usersubdata
                UserSubData userSubData = await _userSubDataRepository.Query().Where(x => x.UserId == u.Id).FirstOrDefaultAsync();
                userSubData.Sex = u.Sex;
                await _userSubDataRepository.SaveChangesAsync();
            }
            else
            {
                string[] errMsg = new string[] { "註冊失敗，查無您的軍籍代碼資料" };
                IdentityError error = new IdentityError
                {
                    Code = "-1",
                    Description = "註冊失敗，查無您的軍籍代碼資料"
                };
                return IdentityResult.Failed(error);
            }

            return IdentityResult.Success;
        }

        /// <summary>
        /// 更新註冊資訊
        /// 軍眷註冊
        /// </summary>
        public async Task<IdentityResult> DependentsRegisterAsync(RegisterDependentsUserForm data)
        {
            User u = _userRepository.Query().Where(x => x.MilitaryNumber == data.MilitaryNumber).FirstOrDefault();
            //建立常用收貨地址
            _logger.LogInformation("建立常用收貨地址");
            var city = await _cityAreaRepository.Query().Where(x => x.Id == data.CityId && x.Type == "C" && x.Status == "enabled").FirstOrDefaultAsync();
            if (city != null)
            {
                var area = await _cityAreaRepository.Query().Where(x => x.Id == data.AreaId && x.Type == "V" && x.Parent == data.CityId && x.Status == "enabled").FirstOrDefaultAsync();
                if (area != null)
                {
                    var addr = new Core.Models.Address
                    {
                        ContactName = data.UserName,
                        Phone = data.PhoneNumber,
                        CountryId = "TW",
                        StateOrProvinceId = 1,
                        AddressLine1 = data.Address,
                        AreaId = data.AreaId,
                        CityId = data.CityId
                    };

                    List<UserAddress> userAddressList = new List<UserAddress>();
                    //常用收貨地址
                    var receiptAddress = new UserAddress
                    {
                        Address = addr,
                        AddressType = AddressType.Shipping,
                        UserId = u.Id,
                        LastUsedOn = DateTime.Now
                    };
                    userAddressList.Add(receiptAddress);

                    //User資料的地址資訊
                    var userAddress = new UserAddress
                    {
                        Address = addr,
                        AddressType = AddressType.Billing,
                        UserId = u.Id,
                        LastUsedOn = DateTime.Now
                    };
                    userAddressList.Add(userAddress);

                    _userAddressRepository.AddRange(userAddressList);
                    _userAddressRepository.SaveChanges();
                    //message = "新增成功。";
                }
                else
                {
                    //success = false;
                    //message = "查詢不到區域，請重新選擇。";
                    IdentityError error = new IdentityError
                    {
                        Code = "-1",
                        Description = "查詢不到鄉鎮市區，請重新選擇。"
                    };
                    _logger.LogWarning("查詢不到鄉鎮市區，請重新選擇。");
                    return IdentityResult.Failed(error);
                }
            }
            else
            {
                //success = false;
                //message = "查詢不到縣市，請重新選擇。";
                IdentityError error = new IdentityError
                {
                    Code = "-1",
                    Description = "查詢不到縣市，請重新選擇。"
                };
                _logger.LogWarning("查詢不到縣市，請重新選擇。");
                return IdentityResult.Failed(error);
            }

            _logger.LogInformation("更新會員資料");
            var hash = data.Password != null ? _passwordHasher.HashPassword(u, data.Password) : null;
            DateTime now = DateTime.Now;
            if (u != null)
            {
                u.PasswordHash = hash;
                u.UserName = data.UserName;
                u.Nickname = data.UserName;
                u.Sex = u.MemberType != 3 ? (u.MilitaryNumber.Substring(1, 1) == "2" ? 2 : 1) : data.Sex;
                u.Email = data.Email.ToLower();
                u.PhoneNumber = data.PhoneNumber;
                u.RegistrationTime = now;
                u.Birthday = data.Birthday;
                //u.MemberType = data.MemberType;
                u.AvailableMilitaryPoints = 0;
                u.IdNumber = data.Identity;

                //預設收件地址
                var userAddress = _userAddressRepository.Query().Where(x => x.UserId == u.Id && x.AddressType == AddressType.Shipping).FirstOrDefault();
                u.DefaultShippingAddressId = userAddress?.Id;

                //密碼歷史紀錄
                _userHashHistoryRepository.Add(new UserHashHistory
                {
                    UserId = u.Id,
                    PasswordHash = hash,
                    IsUsed = true,
                    CreatedOn = now,
                    ExpiredDate = now.AddDays(90),
                });

                //軍品屬性
                {
                    var productAttribute = _productAttributeRepository.Query().Where(x => x.AttributeNo.Equals("MilitaryRestricted")).FirstOrDefault();
                    UserAttributeValue userAttributeValue = new UserAttributeValue();
                    userAttributeValue.AttributeId = productAttribute.Id;
                    userAttributeValue.UserId = u.Id;
                    userAttributeValue.CreatedOn = now;
                    _userAttributeValueRepository.Add(userAttributeValue);
                    //await _userAttributeValueRepository.SaveChangesAsync();
                }

                if (u.Sex == 2)
                {
                    var productAttribute = _productAttributeRepository.Query().Where(x => x.AttributeNo.Equals("FemaleRestricted")).FirstOrDefault();
                    UserAttributeValue userAttributeValue = new UserAttributeValue();
                    userAttributeValue.AttributeId = productAttribute.Id;
                    userAttributeValue.UserId = u.Id;
                    userAttributeValue.CreatedOn = now;
                    _userAttributeValueRepository.Add(userAttributeValue);
                    await _userAttributeValueRepository.SaveChangesAsync();
                }
                else
                {
                    var productAttribute = _productAttributeRepository.Query().Where(x => x.AttributeNo.Equals("MaleRestricted")).FirstOrDefault();
                    UserAttributeValue userAttributeValue = new UserAttributeValue();
                    userAttributeValue.AttributeId = productAttribute.Id;
                    userAttributeValue.UserId = u.Id;
                    userAttributeValue.CreatedOn = now;
                    _userAttributeValueRepository.Add(userAttributeValue);
                    await _userAttributeValueRepository.SaveChangesAsync();
                }

                // 性別存usersubdata
                _logger.LogInformation("建立userSubData資料");
                UserSubData userSubData = await _userSubDataRepository.Query().Where(x => x.UserId == u.Id).FirstOrDefaultAsync();
                 if(userSubData == null)
                {
                    userSubData = new UserSubData
                    {
                        UserId = u.Id,
                        Sex = data.Sex,
                        MemberType = u.MemberType,
                        MilitaryNumber = data.MilitaryNumber
                    };
                    _userSubDataRepository.Add(userSubData);
                }
                else
                {
                    userSubData.Sex = data.Sex;
                }
                
                await _userSubDataRepository.SaveChangesAsync();
            }
            else
            {
                //string[] errMsg = new string[] { "註冊失敗，查無您的個人代碼資料" };
                IdentityError error = new IdentityError
                {
                    Code = "-1",
                    Description = "註冊失敗，查無您的個人代碼資料"
                };
                _logger.LogWarning("註冊失敗，查無您的個人代碼資料");
                return IdentityResult.Failed(error);
            }

            return IdentityResult.Success;
        }

        /// <summary>
        /// 取得使用者屬性
        /// </summary>
        public List<UserAttributeValue> GetUserAttribute(long userId)
        {
            List<UserAttributeValue> userAttributeValueList = _userAttributeValueRepository.Query().Where(x => x.UserId == userId).ToList();
            return userAttributeValueList;
        }

        /// <summary>
        /// 註冊發放點數
        /// </summary>
        public async Task<IdentityResult> MilitaryPoints(string militaryNumber, User user)
        {
            string execDesc = "註冊發放點數";
            _logger.LogInformation($"{execDesc}開始，參數: {JsonConvert.SerializeObject(militaryNumber, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");

            DateTime judgeTime = DateTime.Today;
            DateTime now = DateTime.Now;
            int rocYear = now.Year - 1911;
            int year = DateTime.Now.Year;
            DateTime startOfYear = new DateTime(year, 1, 1, 0, 0, 0);
            DateTime endOfYear = new DateTime(year, 12, 31, 23, 59, 59);

            //依據軍籍代碼查詢使用者
            //User user = _userRepository.Query().Where(x => x.MilitaryNumber == militaryNumber).FirstOrDefault();
            var memberTypePointsDict = _systemValueRepository.Query()
                .Where(x => x.Type == SimplConstants.MEMBERTYPE_POINTS)
                .AsEnumerable()
                .GroupBy(x => x.Name)
                .ToDictionary(
                    g => g.Key,
                    g => g.ToDictionary(
                        x => int.TryParse(x.Value, out var year) ? year : 0,
                        x => int.TryParse(x.Description, out var points) ? points : 0
                    )
                );

            //判斷使用者是否已發放點數
            var registerGive = _MilitaryPointsAdjustmentRecordRepository.Query()
                    .Where(x => x.CustomerNo == Convert.ToString(user.Id) && x.AdjustmentSource == SimplConstants.MP_TYPE_REGISTER_GIVE).FirstOrDefault();
            if (registerGive != null)
            {
                string errMsg = $"{execDesc}失敗，使用者曾發放過此點數";
                _logger.LogWarning(errMsg);
                IdentityError error = new IdentityError
                {
                    Code = "-2",
                    Description = errMsg
                };
                return IdentityResult.Failed(error);
            }

            //現役軍人
            if (user.MemberType == MemberTypeConstants.TYPE_ACTIVE_DUTY_MILITARY)
            {
                if (user.IsCommissioning != null && user.CommissioningDate != null)
                {
                    _logger.LogInformation($"{execDesc}確認點，計算任職日期應發放點數，IsCommissioning:{user.IsCommissioning}，CommissioningDate:{user.CommissioningDate}");
                    if ((bool)user.IsCommissioning)
                    {
                        int verifySeniorityYear = 0;
                        int adjustmentPoints = 0;
                        DateTime? seniorityDate = user.SoldierDate != null ?
                                   user.SoldierDate : (user.SergeantDate != null ?
                                       user.SergeantDate : (user.OfficerDate != null ? user.OfficerDate : user.CommissioningDate));

                        (verifySeniorityYear, adjustmentPoints) = _militaryPointsService.CaculateSeniorityYearAndPoints(user.MemberType.Value, seniorityDate.Value, now, memberTypePointsDict);

                        _logger.LogInformation($"{execDesc}確認點，使用者:{user.Id}已滿年資:{verifySeniorityYear}");
                        if (verifySeniorityYear >= 1)
                        {
                            #region 新增使用者點數摘要
                            await _userPointsSummaryService.insert(user.Id, user.MemberType.Value, startOfYear, endOfYear, adjustmentPoints,
                                0, 0, 0, user.AvailableMilitaryPoints.Value, now);
                            UserPointsSummary ups = _userPointsSummaryService.GetByValid(user.Id, now);
                            #endregion

                            //註冊計算年資核配點數
                            MilitaryPoints_AdjustmentRecord registerRecord = new MilitaryPoints_AdjustmentRecord
                            {
                                CustomerNo = Convert.ToString(user.Id),
                                PointsYear = now.Year,
                                AdjustmentTime = now,
                                AdjustmentSource = SimplConstants.MP_TYPE_REGISTER_GIVE,
                                AdjustmentPoints = adjustmentPoints,
                                OriginalPoints = user.AvailableMilitaryPoints != null ? user.AvailableMilitaryPoints : 0,
                                ResultPoints = adjustmentPoints,
                                AdjustmentMemo = SimplConstants.MP_TYPE_REGISTER_GIVE_DESC,
                                IsAdd = true,
                                LatestUpdatedOn = now,
                                LatestUpdatedById = user.Id,
                                UserPointsSummaryId = ups.Id
                            };
                            _logger.LogInformation($"{execDesc}確認點，符合任官滿{verifySeniorityYear}年年資條件，註冊發放點數{registerRecord.AdjustmentPoints}");
                            _MilitaryPointsAdjustmentRecordRepository.Add(registerRecord);
                            await _MilitaryPointsAdjustmentRecordRepository.SaveChangesAsync();

                            // 判斷退伍日期是否在今日以前
                            _logger.LogInformation($"{execDesc}確認點，使用者:{user.Id}，退伍日:{user.DischargeTime?.ToString("yyyy/MM/dd")}，註冊日:{judgeTime.ToString("yyyy/MM/dd")}");
                            if (user.DischargeTime.HasValue && user.DischargeTime.Value < judgeTime)
                            {
                                // 因註冊日已經超過退伍日，因此馬上收回點數
                                _logger.LogInformation($"{execDesc}確認點，因使用者於退伍後才註冊，因此新增使用者:{user.Id}退伍凍結紀錄。");
                                MilitaryPoints_AdjustmentRecord retireFreeze = new MilitaryPoints_AdjustmentRecord
                                {
                                    CustomerNo = Convert.ToString(user.Id),
                                    PointsYear = now.Year,
                                    AdjustmentTime = now,
                                    AdjustmentSource = SimplConstants.MP_TYPE_RETIRE_FREEZE,
                                    AdjustmentPoints = registerRecord.AdjustmentPoints,
                                    OriginalPoints = registerRecord.AdjustmentPoints,
                                    ResultPoints = 0,
                                    AdjustmentMemo = SimplConstants.MP_TYPE_RETIRE_FREEZE_DESC,
                                    IsAdd = false,
                                    LatestUpdatedOn = now,
                                    LatestUpdatedById = user.Id,
                                    UserPointsSummaryId = ups.Id
                                };
                                _MilitaryPointsAdjustmentRecordRepository.Add(registerRecord);
                                await _MilitaryPointsAdjustmentRecordRepository.SaveChangesAsync();

                                user.AvailableMilitaryPoints = 0;
                                user.IsDischargeDeductExecuted = true;
                                user.MemberDataExpirationTime = now;
                                user.MemberType = MemberTypeConstants.TYPE_VETERAN;
                                user.IsCommissioning = false;
                                user.LatestUpdatedOn = now;
                                await _userRepository.SaveChangesAsync();

                                UserSubData subData = _userSubDataRepository.Query().Where(item => item.UserId == user.Id).FirstOrDefault();
                                if (subData != null)
                                {
                                    subData.MemberType = MemberTypeConstants.TYPE_VETERAN;
                                    await _userSubDataRepository.SaveChangesAsync();
                                }
                            }
                            else
                            {
                                user.AvailableMilitaryPoints = registerRecord.AdjustmentPoints;
                                await _userRepository.SaveChangesAsync();

                                #region 查專案異動未作的點數執行
                                var (isExecute, specialPoints, specialAdj) = _militaryPointsService.ExecuteMilitaryPointsSpecialAdjustment(ref user, now, rocYear, registerRecord.AdjustmentPoints, "REGISTER", null);
                                _logger.LogInformation($"userid:{user.Id},是否執行專案異動:{(isExecute ? "是" : "否")}");
                                #endregion

                                ups.SpecialPoints = specialPoints;
                                ups.AvailablePoints = user.AvailableMilitaryPoints.Value;

                                if (specialAdj != null) specialAdj.UserPointsSummaryId = ups.Id;

                                //發送簡訊/推播/Email
                                string title = $"[{SimplConstants.EC_SYSTEM_NAME}]{rocYear}年度核配點數增加通知";
                                string content = $"敬愛的{user.Nickname}袍澤您好，恭喜您於{now:MM}月{now:dd}註冊成功，因任官滿({verifySeniorityYear})年獲得{rocYear}年度核配點數:{registerRecord.AdjustmentPoints}點，";
                                content += $"此年度核配點數之使用期限為{rocYear}年12月31日，祝您購物愉快。{SimplConstants.EC_SYSTEM_NAME}敬上,客服電話:0809-095-008。";

                                bool isPush = true;
                                bool isSms = true;
                                bool isEmail = true;
                                var config = await _sendMessageConfigRepository.Query().Where(x => x.ConfigName.Equals(SimplConstants.MILITARY_POINTS_REGISTER_NOTICE)).FirstOrDefaultAsync();
                                if (config != null)
                                {
                                    isPush = config.IsPush;
                                    isSms = config.IsSms;
                                    isEmail = config.IsEmail;
                                }
                                var messageLog = new MessageSendLog
                                {
                                    Type = 2,
                                    Email = user.Email,
                                    PhoneNumber = user.PhoneNumber,
                                    UserId = user.Id,
                                    Title = title,
                                    Content = content,
                                    IsPush = isPush,
                                    IsSms = isSms,
                                    IsEmail = isEmail,
                                    IsRightNow = true,
                                    ScheduledDate = now,
                                    CreatedOn = now
                                };
                                _messageSendLogRepository.Add(messageLog);
                                await _messageSendLogRepository.SaveChangesAsync();
                            }
                            
                        }
                        else
                        {
                            user.AvailableMilitaryPoints = 0;
                            await _userRepository.SaveChangesAsync();
                            string errMsg = $"{execDesc}失敗，年資未滿一年，不發放點數";
                            _logger.LogWarning(errMsg);
                            IdentityError error = new IdentityError
                            {
                                Code = "-5",
                                Description = errMsg
                            };
                            return IdentityResult.Failed(error);
                        }
                    }
                    else
                    {
                        user.AvailableMilitaryPoints = 0;
                        await _userRepository.SaveChangesAsync();
                        string errMsg = $"{execDesc}失敗，任官日期小於等於入伍日期，不發放點數";
                        _logger.LogWarning(errMsg);
                        IdentityError error = new IdentityError
                        {
                            Code = "-4",
                            Description = errMsg
                        };
                        return IdentityResult.Failed(error);
                    }
                }
                else
                {
                    user.AvailableMilitaryPoints = 0;
                    await _userRepository.SaveChangesAsync();
                    string errMsg = $"{execDesc}失敗，使用者無任官相關資料";
                    _logger.LogWarning(errMsg);
                    IdentityError error = new IdentityError
                    {
                        Code = "-3",
                        Description = errMsg
                    };
                    return IdentityResult.Failed(error);
                }
            }
            //軍校生
            else if (user.MemberType == MemberTypeConstants.TYPE_CADET)
            {
                if (user.IsCommissioning != null && user.CommissioningDate != null)
                {
                    _logger.LogInformation($"{execDesc}確認點，計算任官日應發放點數，IsCommissioning:{user.IsCommissioning}，CommissioningDate:{user.CommissioningDate}");
                    if ((bool)user.IsCommissioning)
                    {
                        int verifySeniorityYear = 0;
                        int adjustmentPoints = 0;
                        DateTime? seniorityDate = user.CommissioningDate;

                        (verifySeniorityYear, adjustmentPoints) = _militaryPointsService.CaculateSeniorityYearAndPoints(user.MemberType.Value, seniorityDate.Value, now, memberTypePointsDict);

                        _logger.LogInformation($"{execDesc}確認點，使用者:{user.Id}已滿年資:{verifySeniorityYear}");
                        if (verifySeniorityYear >= 2)
                        {
                            #region 新增使用者點數摘要
                            await _userPointsSummaryService.insert(user.Id, user.MemberType.Value, startOfYear, endOfYear, adjustmentPoints,
                                0, 0, 0, user.AvailableMilitaryPoints.Value, now);
                            UserPointsSummary ups = _userPointsSummaryService.GetByValid(user.Id, now);
                            #endregion

                            //註冊計算年資核配點數
                            MilitaryPoints_AdjustmentRecord registerRecord = new MilitaryPoints_AdjustmentRecord
                            {
                                CustomerNo = Convert.ToString(user.Id),
                                PointsYear = now.Year,
                                AdjustmentTime = now,
                                AdjustmentSource = SimplConstants.MP_TYPE_REGISTER_GIVE,
                                AdjustmentPoints = adjustmentPoints,
                                OriginalPoints = user.AvailableMilitaryPoints != null ? user.AvailableMilitaryPoints : 0,
                                ResultPoints = adjustmentPoints,
                                AdjustmentMemo = SimplConstants.MP_TYPE_REGISTER_GIVE_DESC,
                                IsAdd = true,
                                LatestUpdatedOn = now,
                                LatestUpdatedById = user.Id,
                                UserPointsSummaryId = ups.Id,
                            };
                            _logger.LogInformation($"{execDesc}確認點，符合滿{verifySeniorityYear}年條件，為{verifySeniorityYear}年級，註冊發放點數{registerRecord.AdjustmentPoints}");
                            _MilitaryPointsAdjustmentRecordRepository.Add(registerRecord);
                            await _MilitaryPointsAdjustmentRecordRepository.SaveChangesAsync();

                            // 判斷退伍日期是否在今日以前
                            _logger.LogInformation($"{execDesc}確認點，使用者:{user.Id}，退伍日:{user.DischargeTime?.ToString("yyyy/MM/dd")}，註冊日:{judgeTime.ToString("yyyy/MM/dd")}");
                            if (user.DischargeTime.HasValue && user.DischargeTime.Value < judgeTime)
                            {
                                // 因註冊日已經超過退伍日，因此馬上收回點數
                                _logger.LogInformation($"{execDesc}確認點，因使用者於退伍後才註冊，因此新增使用者:{user.Id}退伍凍結紀錄。");
                                MilitaryPoints_AdjustmentRecord retireFreeze = new MilitaryPoints_AdjustmentRecord
                                {
                                    CustomerNo = Convert.ToString(user.Id),
                                    PointsYear = now.Year,
                                    AdjustmentTime = now,
                                    AdjustmentSource = SimplConstants.MP_TYPE_RETIRE_FREEZE,
                                    AdjustmentPoints = registerRecord.AdjustmentPoints,
                                    OriginalPoints = registerRecord.AdjustmentPoints,
                                    ResultPoints = 0,
                                    AdjustmentMemo = SimplConstants.MP_TYPE_RETIRE_FREEZE_DESC,
                                    IsAdd = false,
                                    LatestUpdatedOn = now,
                                    LatestUpdatedById = user.Id,
                                    UserPointsSummaryId = ups.Id
                                };
                                _MilitaryPointsAdjustmentRecordRepository.Add(registerRecord);
                                await _MilitaryPointsAdjustmentRecordRepository.SaveChangesAsync();

                                user.AvailableMilitaryPoints = 0;
                                user.IsDischargeDeductExecuted = true;
                                user.MemberDataExpirationTime = now;
                                user.MemberType = MemberTypeConstants.TYPE_CADET_WITHDRAWN;
                                user.IsCommissioning = false;
                                user.LatestUpdatedOn = now;
                                await _userRepository.SaveChangesAsync();

                                UserSubData subData = _userSubDataRepository.Query().Where(item => item.UserId == user.Id).FirstOrDefault();
                                if (subData != null)
                                {
                                    subData.MemberType = MemberTypeConstants.TYPE_CADET_WITHDRAWN;
                                    await _userSubDataRepository.SaveChangesAsync();
                                }
                            }
                            else
                            {
                                user.AvailableMilitaryPoints = registerRecord.AdjustmentPoints;
                                await _userRepository.SaveChangesAsync();

                                #region 查專案異動未作的點數執行
                                var (isExecute, specialPoints, specialAdj) = _militaryPointsService.ExecuteMilitaryPointsSpecialAdjustment(ref user, now, rocYear, registerRecord.AdjustmentPoints, "REGISTER", null);
                                _logger.LogInformation($"userid:{user.Id},是否執行專案異動:{(isExecute ? "是" : "否")}");
                                #endregion

                                ups.SpecialPoints = specialPoints;
                                ups.AvailablePoints = user.AvailableMilitaryPoints.Value;

                                //專案異動 點數異動紀錄新增 UserPointSummaryId
                                if (specialAdj != null) specialAdj.UserPointsSummaryId = ups.Id;

                                #region 發送簡訊/推播/Email
                                string title = $"[{SimplConstants.EC_SYSTEM_NAME}]{rocYear}年度核配點數增加通知";
                                string content = $"敬愛的{user.Nickname}袍澤您好，恭喜您於{now:MM}月{now:dd}註冊成功，因任官滿({verifySeniorityYear})年獲得{rocYear}年度核配點數:{registerRecord.AdjustmentPoints}點，";
                                content += $"此年度核配點數之使用期限為{rocYear}年12月31日，祝您購物愉快。{SimplConstants.EC_SYSTEM_NAME}敬上,客服電話:0809-095-008。";

                                bool isPush = true;
                                bool isSms = true;
                                bool isEmail = true;
                                var config = await _sendMessageConfigRepository.Query().Where(x => x.ConfigName.Equals(SimplConstants.MILITARY_POINTS_REGISTER_NOTICE)).FirstOrDefaultAsync();
                                if (config != null)
                                {
                                    isPush = config.IsPush;
                                    isSms = config.IsSms;
                                    isEmail = config.IsEmail;
                                }
                                var messageLog = new MessageSendLog
                                {
                                    Type = 2,
                                    Email = user.Email,
                                    PhoneNumber = user.PhoneNumber,
                                    UserId = user.Id,
                                    Title = title,
                                    Content = content,
                                    IsPush = isPush,
                                    IsSms = isSms,
                                    IsEmail = isEmail,
                                    IsRightNow = true,
                                    ScheduledDate = now,
                                    CreatedOn = now
                                };
                                //_messageSendLogRepository.Add(messageLog);
                                await _messageSendLogRepository.SaveChangesAsync();
                                #endregion
                            }
                        }
                        else
                        {
                            user.AvailableMilitaryPoints = 0;
                            await _userRepository.SaveChangesAsync();
                            string errMsg = $"{execDesc}失敗，年資未滿一年，不發放點數";
                            _logger.LogWarning(errMsg);
                            IdentityError error = new IdentityError
                            {
                                Code = "-5",
                                Description = errMsg
                            };
                            return IdentityResult.Failed(error);
                        }
                    }
                    else
                    {
                        user.AvailableMilitaryPoints = 0;
                        await _userRepository.SaveChangesAsync();
                        string errMsg = $"{execDesc}失敗，任官日期小於等於入伍日期，不發放點數";
                        _logger.LogWarning(errMsg);
                        IdentityError error = new IdentityError
                        {
                            Code = "-4",
                            Description = errMsg
                        };
                        return IdentityResult.Failed(error);
                    }
                }
                else
                {
                    user.AvailableMilitaryPoints = 0;
                    await _userRepository.SaveChangesAsync();
                    string errMsg = $"{execDesc}失敗，使用者無任官相關資料";
                    _logger.LogWarning(errMsg);
                    IdentityError error = new IdentityError
                    {
                        Code = "-3",
                        Description = errMsg
                    };
                    return IdentityResult.Failed(error);
                }
            }
            //教育部教官
            else if (user.MemberType == MemberTypeConstants.TYPE_INSTRUCTOR && user.IsInstructor)
            {
                int adjustmentPoints = memberTypePointsDict.TryGetValue(user.MemberType.ToString(), out var typeOne) && typeOne.TryGetValue(0, out int points) ? points : 0;
                
                #region 新增使用者點數摘要
                await _userPointsSummaryService.insert(user.Id, user.MemberType.Value, startOfYear, endOfYear, adjustmentPoints,
                    0, 0, 0, user.AvailableMilitaryPoints.Value, now);
                UserPointsSummary ups = _userPointsSummaryService.GetByValid(user.Id, now);
                #endregion
                
                //註冊核配點數
                MilitaryPoints_AdjustmentRecord registerRecord = new MilitaryPoints_AdjustmentRecord
                {
                    CustomerNo = Convert.ToString(user.Id),
                    PointsYear = now.Year,
                    AdjustmentTime = now,
                    AdjustmentSource = SimplConstants.MP_TYPE_REGISTER_GIVE,
                    AdjustmentPoints = adjustmentPoints,
                    OriginalPoints = user.AvailableMilitaryPoints != null ? user.AvailableMilitaryPoints : 0,
                    ResultPoints = adjustmentPoints,
                    AdjustmentMemo = SimplConstants.MP_TYPE_REGISTER_GIVE_DESC,
                    IsAdd = true,
                    LatestUpdatedOn = now,
                    LatestUpdatedById = user.Id,
                    UserPointsSummaryId = ups.Id
                };
                _logger.LogInformation($"{execDesc}確認點，教官註冊固定發放點數{registerRecord.AdjustmentPoints}");
                _MilitaryPointsAdjustmentRecordRepository.Add(registerRecord);
                await _MilitaryPointsAdjustmentRecordRepository.SaveChangesAsync();

                // 判斷退伍日期是否在今日以前
                _logger.LogInformation($"{execDesc}確認點，使用者:{user.Id}，退伍日:{user.DischargeTime?.ToString("yyyy/MM/dd")}，註冊日:{judgeTime.ToString("yyyy/MM/dd")}");
                if (user.DischargeTime.HasValue && user.DischargeTime.Value < judgeTime)
                {
                    // 因註冊日已經超過退伍日，因此馬上收回點數
                    _logger.LogInformation($"{execDesc}確認點，因使用者於退伍後才註冊，因此新增使用者:{user.Id}退伍凍結紀錄。");
                    MilitaryPoints_AdjustmentRecord retireFreeze = new MilitaryPoints_AdjustmentRecord
                    {
                        CustomerNo = Convert.ToString(user.Id),
                        PointsYear = now.Year,
                        AdjustmentTime = now,
                        AdjustmentSource = SimplConstants.MP_TYPE_RETIRE_FREEZE,
                        AdjustmentPoints = registerRecord.AdjustmentPoints,
                        OriginalPoints = registerRecord.AdjustmentPoints,
                        ResultPoints = 0,
                        AdjustmentMemo = SimplConstants.MP_TYPE_RETIRE_FREEZE_DESC,
                        IsAdd = false,
                        LatestUpdatedOn = now,
                        LatestUpdatedById = user.Id,
                        UserPointsSummaryId = ups.Id
                    };
                    _MilitaryPointsAdjustmentRecordRepository.Add(registerRecord);
                    await _MilitaryPointsAdjustmentRecordRepository.SaveChangesAsync();

                    user.AvailableMilitaryPoints = 0;
                    user.IsDischargeDeductExecuted = true;
                    user.MemberDataExpirationTime = now;
                    user.MemberType = MemberTypeConstants.TYPE_INSTRUCTOR_END;
                    user.IsCommissioning = false;
                    user.LatestUpdatedOn = now;
                    await _userRepository.SaveChangesAsync();

                    UserSubData subData = _userSubDataRepository.Query().Where(item => item.UserId == user.Id).FirstOrDefault();
                    if (subData != null)
                    {
                        subData.MemberType = MemberTypeConstants.TYPE_INSTRUCTOR_END;
                        await _userSubDataRepository.SaveChangesAsync();
                    }
                }
                else
                {
                    user.AvailableMilitaryPoints = registerRecord.AdjustmentPoints;
                    await _userRepository.SaveChangesAsync();

                    #region 查專案異動未作的點數執行
                    var (isExecute, specialPoints, specialAdj) = _militaryPointsService.ExecuteMilitaryPointsSpecialAdjustment(ref user, now, rocYear, registerRecord.AdjustmentPoints, "REGISTER", null);
                    _logger.LogInformation($"userid:{user.Id},是否執行專案異動:{(isExecute ? "是" : "否")}");
                    #endregion

                    ups.SpecialPoints = specialPoints;
                    ups.AvailablePoints = user.AvailableMilitaryPoints.Value;

                    //專案異動 點數異動紀錄新增 UserPointSummaryId
                    if (specialAdj != null) specialAdj.UserPointsSummaryId = ups.Id;

                    //發送簡訊/推播/Email
                    string title = $"[{SimplConstants.EC_SYSTEM_NAME}]{rocYear}年度核配點數增加通知";
                    string content = $"敬愛的{user.Nickname}袍澤您好，恭喜您於{now:MM}月{now:dd}註冊成功，獲得註冊核配點數:{registerRecord.AdjustmentPoints}點，";
                    content += $"此年度核配點數之使用期限為{rocYear}年{(user.DischargeTime != null ? user.DischargeTime?.ToString("M月d日") : "8月31日")}，祝您購物愉快。{SimplConstants.EC_SYSTEM_NAME}敬上,客服電話:(0809095008)。";

                    bool isPush = true;
                    bool isSms = true;
                    bool isEmail = true;
                    var config = await _sendMessageConfigRepository.Query().Where(x => x.ConfigName.Equals(SimplConstants.MILITARY_POINTS_REGISTER_NOTICE)).FirstOrDefaultAsync();
                    if (config != null)
                    {
                        isPush = config.IsPush;
                        isSms = config.IsSms;
                        isEmail = config.IsEmail;
                    }
                    var messageLog = new MessageSendLog
                    {
                        Type = 2,
                        Email = user.Email,
                        PhoneNumber = user.PhoneNumber,
                        UserId = user.Id,
                        Title = title,
                        Content = content,
                        IsPush = isPush,
                        IsSms = isSms,
                        IsEmail = isEmail,
                        IsRightNow = true,
                        ScheduledDate = now,
                        CreatedOn = now
                    };
                    _messageSendLogRepository.Add(messageLog);
                    await _messageSendLogRepository.SaveChangesAsync();
                }
            }
            
            else
            {
                user.AvailableMilitaryPoints = 0;
                await _userRepository.SaveChangesAsync();
                string errMsg = $"{execDesc}失敗，使用者無任官相關資料";
                _logger.LogWarning(errMsg);
                IdentityError error = new IdentityError
                {
                    Code = "-3",
                    Description = errMsg
                };
                return IdentityResult.Failed(error);
            }

            _logger.LogInformation($"{execDesc}成功");
            return IdentityResult.Success;
        }

        /// <summary>
        /// 註冊發放紅利點數
        /// 註冊時，User是當月壽星，就要補發點數
        /// </summary>
        public async Task<IdentityResult> RegisterBirthdayBonus(string MilitaryNumber, DateTime Birthday, string Email, string PhoneNumber)
        {
            string execDesc = "註冊發放生日紅利點數";
            _logger.LogInformation($"{execDesc}開始，參數: MilitaryNumber:{MilitaryNumber}, Birthday:{Birthday}, Email:{Email}, PhoneNumber:{PhoneNumber}");

            //依據個人代碼查詢使用者
            User user = await _userRepository.Query().Where(x => x.MilitaryNumber == MilitaryNumber).FirstOrDefaultAsync();
            if (user != null)
            {
                Bonus_AdjustmentRecord bar = await _BonusAdjustmentRecordRepository.Query()
                    .Where(x => x.UserId == user.Id && x.AdjustmentSource == SimplConstants.BONUS_TYPE_BIRTHDAY_GIVE).FirstOrDefaultAsync();
                if (bar == null)
                {
                    DateTime now = DateTime.Now;
                    var sysUser = await _userRepository.Query().Where(x => x.UserName.Equals("system")).FirstOrDefaultAsync();
                    var birthDayBonus = await _systemValueRepository.Query().Where(x => x.Type == "birthdayBonus").FirstOrDefaultAsync();

                    //註冊時發放生日紅利點數
                    Bonus_AdjustmentRecord registerRecord = new Bonus_AdjustmentRecord
                    {
                        UserId = (int)user.Id,
                        BonusYear = now.Year,
                        AdjustmentTime = now,
                        AdjustmentSource = SimplConstants.BONUS_TYPE_BIRTHDAY_GIVE,
                        AdjustmentBonus = Convert.ToInt32(birthDayBonus.Value != null ? birthDayBonus.Value : 0),
                        OriginalBonus = user.AvailableBonus != null ? user.AvailableBonus : 0,
                        ResultBonus = Convert.ToInt32(birthDayBonus.Value != null ? birthDayBonus.Value : 0),
                        AdjustmentMemo = SimplConstants.BONUS_TYPE_BIRTHDAY_GIVE_DESC,
                        IsAdd = true,
                        LatestUpdatedOn = now,
                    };
                    _logger.LogInformation($"{execDesc}成功，註冊發放生日紅利點數{registerRecord.AdjustmentBonus}");
                    _BonusAdjustmentRecordRepository.Add(registerRecord);
                    await _BonusAdjustmentRecordRepository.SaveChangesAsync();

                    _logger.LogInformation($"註冊發放生日紅利點數，原紅利點數:{user.AvailableBonus}");
                    user.AvailableBonus = registerRecord.AdjustmentBonus;
                    _logger.LogInformation($"註冊發放生日紅利點數，發放後紅利點數:{user.AvailableBonus}");
                    await _userRepository.SaveChangesAsync();

                    //發送簡訊/推播/Email
                    string title = $"[{SimplConstants.EC_SYSTEM_NAME}]紅利點數配發通知";
                    string content = "";
                    if (now.Year == 2024 && (now.Month == 3 || now.Month == 4))
                    {
                        content = $"敬愛的{user.Nickname}您好，生日紅利點數({birthDayBonus.Value}點)已配發至您的APP中，歡迎使用生日紅利點數，祝您購物愉快，紅利點數將於5/1歸零，逾期不再補發。{SimplConstants.EC_SYSTEM_NAME}敬上，客服電話：0809-095-008";
                    }
                    else
                    {
                        content = $"敬愛的{user.Nickname}您好，生日紅利點數({birthDayBonus.Value}點)已配發至您的APP中，歡迎使用生日紅利點數，祝您購物愉快，紅利點數將於{now.Month + 1}/1歸零，逾期不再補發。{SimplConstants.EC_SYSTEM_NAME}敬上，客服電話：0809-095-008";
                    }

                    bool isPush = true;
                    bool isSms = false;
                    bool isEmail = true;
                    var config = await _sendMessageConfigRepository.Query().Where(x => x.ConfigName.Equals(SimplConstants.MILITARY_POINTS_REGISTER_NOTICE)).FirstOrDefaultAsync();
                    if (config != null)
                    {
                        isPush = config.IsPush;
                        isSms = config.IsSms;
                        isEmail = config.IsEmail;
                    }
                    var messageLog = new MessageSendLog
                    {
                        Type = 2,
                        Email = user.Email,
                        PhoneNumber = user.PhoneNumber,
                        UserId = user.Id,
                        Title = title,
                        Content = content,
                        IsPush = isPush,
                        IsSms = isSms,
                        IsEmail = isEmail,
                        IsRightNow = true,
                        ScheduledDate = now,
                        CreatedOn = now
                    };
                    _messageSendLogRepository.Add(messageLog);
                    await _messageSendLogRepository.SaveChangesAsync();

                    return IdentityResult.Success;
                }
                else
                {
                    string errMsg = $"{execDesc}失敗，使用者曾發放過此點數";
                    _logger.LogWarning(errMsg);
                    IdentityError error = new IdentityError
                    {
                        Code = "-2",
                        Description = errMsg
                    };
                    return IdentityResult.Failed(error);
                }
            }
            else
            {
                string errMsg = $"{execDesc}失敗，查無對應的使用者";
                _logger.LogWarning(errMsg);
                IdentityError error = new IdentityError
                {
                    Code = "-1",
                    Description = errMsg
                };
                return IdentityResult.Failed(error);
            }
        }

        /// <summary>
        /// 將使用者的 Device Token 及 Device Type(Andriod, Apple) 更新
        /// </summary>
        public async Task<bool> RegisterDeviceTokenAsync(User user, string deviceType, string deviceToken)
        {
            var isSuccess = false;
            var apiToken = _apiTokenRepository.Query().Where(x => x.UserId == user.Id).FirstOrDefault();

            if (apiToken != null)
            {
                apiToken.DeviceType = deviceType;
                apiToken.DeviceToken = deviceToken;

                await _apiTokenRepository.SaveChangesAsync();

                isSuccess = true;
            }

            return isSuccess;
        }

        /// <summary>
        /// 重設密碼
        /// </summary>
        public async Task<IdentityResult> ResetPasswordAsync(string account, string newPassword)
        {
            User user = _userRepository.Query().Include(x => x.UserHashHistories).Where(x => x.PhoneNumber == account || x.Email == account).FirstOrDefault();
            //var hash = newPassword != null ? _passwordHasher.HashPassword(u, newPassword) : null;

            if (user == null)
            {
                return IdentityResult.Failed();
            }

            // 更換新密碼
            var result = await _applicationUserManagerService.ResetPasswordHashAsync(user, newPassword);
            if (!result.Succeeded)
            {
                return result;
            }

            return IdentityResult.Success;
        }

        /// <summary>
        /// 密碼原則檢查
        /// </summary>
        public List<string> checkHashRole(string hash)
        {
            /// <summary>大小寫與數字</summary>
            bool HASH_BOTH_CASE_NUMBERS = true;
            /// <summary>需要符號</summary>
            bool HASH_NEED_SYMBOL = true;
            List<string> messages = new List<string>();
            if (HASH_BOTH_CASE_NUMBERS && (!Regex.IsMatch(hash, "[A-Z]") || !Regex.IsMatch(hash, "[a-z]") || !Regex.IsMatch(hash, "[0-9]")))
            {
                messages.Add("密碼需包含大小寫英文與數字\n");
            }
            if (HASH_NEED_SYMBOL && !Regex.IsMatch(hash, @"[\W_]+"))
            {
                messages.Add("密碼需包含符號\n");
            }

            return messages;
        }

        /// <summary>
        /// 變更密碼
        /// </summary>
        /// <param name="user"></param>
        /// <param name="form"></param>
        /// <param name="source">1.前臺, 2.後臺</param>
        /// <returns></returns>
        public async Task<Dictionary<string, object>> ChangePassword(User user, ChangePaForm form, int source)
        {
            string message = default;
            bool success = default;
            var res = new Dictionary<string, object>();
            DateTime now  = DateTime.Now;

            // 確認舊密碼是否正確
            var isOldPasswordCorrect = await _userManager.CheckPasswordAsync(user, form.pa);
            if (!isOldPasswordCorrect)
            {
                success = false;
                message = "舊密碼不正確。";

                res.Add("success", success);
                res.Add("message", message);
                return res;
            }

            // 更換新密碼
            var result = await _applicationUserManagerService.ChangePasswordAsync(user, form.pa, form.newPa, source);
            if (result.Succeeded)
            {
                var token = await _apiTokenRepository.Query().Where(x => x.UserId == user.Id && x.Token == form.ApiToken).FirstOrDefaultAsync();
                byte[] aesKey = Base64.FromBase64String(token.AesKey);
                Aes256Gcm.Raw raw = new Aes256Gcm.Raw(aesKey);
                var json = new
                {
                    account = user.PhoneNumber,
                    hash = form.newPa
                };

                success = true;
                message = "密碼已更新。";
                res.Add("result", result);
                res.Add("encrypt", Aes256Gcm.String.EncryptToBase64UrlString(raw, JsonConvert.SerializeObject(json, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })));
            }
            else
            {
                success = false;
                message = string.Join("; ", result.Errors.Select(e => e.Description));
            }

            res.Add("success", success);
            res.Add("message", message);
            return res;
        }

        /// <summary>
        /// 檢查密碼期限(前後臺皆適用)
        /// </summary>
        /// <param name="token"></param>
        /// <returns></returns>
        public async Task<bool> CheckPasswordExpiryAsync(string token)
        {
            DateTime now = DateTime.Now;
            var u = GetUser(token);
            if (u == null || !u.Success || u.User == null) return false;

            var hashHistory = await _userHashHistoryRepository.Query().Where(x => x.UserId == u.User.Id && x.IsUsed).FirstOrDefaultAsync();
            if (hashHistory == null) return false;

            if (now < hashHistory.ExpiredDate) return false;

            return true;
        }

        /// <summary>
        /// 延長密碼期限(前後臺適用)
        /// </summary>
        /// <param name="token"></param>
        /// <param name="source">1.前臺, 2.後臺</param>
        /// <returns></returns>
        public async Task<IdentityResult> ExtendPasswordAsync(string token, int source)
        {
            DateTime now = DateTime.Now;

            var u = GetUser(token);
            if (u == null || !u.Success || u.User == null) return IdentityResult.Failed(new IdentityError { Description = "未登入帳號" });

            var hashHistory = await _userHashHistoryRepository.Query().Where(x => x.UserId == u.User.Id && x.IsUsed).FirstOrDefaultAsync();
            if (hashHistory == null) return IdentityResult.Failed(new IdentityError { Description = "無密碼歷史紀錄" });

            var sysValue = await _systemValueRepository.Query().FirstOrDefaultAsync(x => x.Type == (source == 1 ? SimplConstants.APP_PASSWORD_EXPIRY : SimplConstants.BACKEND_PASSWORD_EXPIRY));
            var addDays = Convert.ToDouble(sysValue.Value);

            hashHistory.ExpiredDate = hashHistory.ExpiredDate.AddDays(addDays);
            await _userHashHistoryRepository.SaveChangesAsync();

            return IdentityResult.Success;
        }

        public Dictionary<string, object> RegisterCheck (string militaryActivationPassword, User user)
        {
            var res = new Dictionary<string, object>();
            if (user.RegistrationTime == null)
            {
                if (user.DeactivationTime == null)
                {
                    if (user.MilitaryActivationPassword == militaryActivationPassword)
                    {
                        var systemValue = _systemValueRepository.Query().FirstOrDefault(x => x.Type == SimplConstants.IS_MILITARY_MEMBER_TYPE_LIST);
                        List<int> militaryMemberTypeList = systemValue != null ? systemValue.Value.Split(',').Select(int.Parse).ToList() : new List<int>();

                        res.Add("message", "驗證成功。");
                        res.Add("success", true);
                        res.Add("memberType", user.MemberType);
                        res.Add("militaryMemberTypeList", militaryMemberTypeList);
                    }
                    else
                    {
                        res.Add("message", "個人代碼或開通密碼不正確。");
                        res.Add("success", false);
                    }
                }
                else
                {
                    res.Add("message", "不好意思，該帳號已被停用無法進行註冊，如需重新註冊，請聯繫客服處理，謝謝。");
                    res.Add("success", false);
                }

            }
            else
            {
                res.Add("message", "該個人代碼已經註冊。");
                res.Add("success", false);
            }
            return res;
        }
        #endregion

        #region 代領人相關
        /// <summary>
        /// 前臺取得會員代領人資訊
        /// 判斷是否停用以及狀態
        /// 條件1: 是否停用為 true && 狀態為 1 => 取得待回覆的代領人資料
        /// 條件2: 是否停用為 false && 狀態為 2 => 取得已接受的代領人資料
        /// 其他
        /// </summary>
        public async Task<GetUserAgentRepo> GetUserAgent(GetUserAgentDataForm form)
        {
            GetUserAgentRepo guar = new GetUserAgentRepo();

            //會員查詢
            var u = GetUser(form.ApiToken);
            if (u != null && u.Success && u.User != null)
            {
                //查這個User有哪些代理人
                var ua = await _userAgentRepository.Query().Where(x => x.UserId == u.User.Id && ((!x.isDeleted && x.Status == 2) || (x.isDeleted && x.Status == 1))).ToListAsync();

                if (ua.Count > 0)
                {
                    List<UserAgentDetail> userAgentDetail = new List<UserAgentDetail>();
                    foreach (var item in ua)
                    {
                        var user = _userRepository.Query().Where(x => x.Id == item.AgentId).FirstOrDefault();
                        UserAgentDetail uad = new UserAgentDetail();

                        uad.AgentId = item.AgentId;
                        uad.Name = user.Nickname;
                        uad.PhoneNumber = user.PhoneNumber;
                        uad.MemberType = user.MemberType;
                        uad.MilitaryNumber = user.MilitaryNumber;
                        uad.isDeleted = item.isDeleted;
                        uad.Status = item.Status;
                        uad.Sort = item.Sort;

                        userAgentDetail.Add(uad);
                    }
                    guar.message = "查詢成功";
                    guar.success = true;
                    guar.userAgentDetail = userAgentDetail;
                }
                else
                {
                    guar.message = "查無代領人資訊";
                    guar.success = true;
                }
            }
            else
            {
                guar.message = SimplConstants.NO_USER_MESSAGE;
                guar.success = false;
            }
            return guar;
        }

        /// <summary>
        /// 查詢代領人
        /// </summary>
        public async Task<QueryAgentReport> QueryUserAgent(QueryUserAgentDataForm form)
        {
            QueryAgentReport res = new QueryAgentReport();
            var user = GetUser(form.ApiToken);
            //判斷會員是否查詢成功
            if (user != null && user.Success && user.User != null)
            {
                //查詢其他使用者的AgentId 是否有 user
                var agentList = await _userAgentRepository.Query().Where(x => x.AgentId == user.User.Id && x.isDeleted == form.IsDelete && x.Status == form.Status)
                    .OrderByDescending(x => x.LatesUpdatedOn)
                    .ToListAsync();
                if (agentList.Count > 0)
                {
                    //是 =>
                    //判斷是否停用以及狀態
                    //條件1: 是否停用為 true && 狀態為 1 => 取得待回覆的代領人資料
                    //條件2: 是否停用為 false && 狀態為 2 => 取得已接受的代領人資料
                    //其他
                    if ((form.IsDelete == true && form.Status == 1) || (form.IsDelete == false && form.Status == 2))
                    {
                        List<QueryAgentDetail> queryAgentDetail = new List<QueryAgentDetail>();
                        foreach (var item in agentList)
                        {
                            //取得設定人資訊
                            var SettingUser = _userRepository.Query().Where(x => x.Id == item.UserId).FirstOrDefault();
                            //建立新的物件 QueryAgentDetail( n
                            QueryAgentDetail uad = new QueryAgentDetail
                            {
                                SettingUserId = SettingUser.Id,
                                SettingNickName = SettingUser.Nickname,
                                SettingPhoneNumber = SettingUser.PhoneNumber,
                                SettingTelephone = SettingUser.Telephone,
                                SettingMilitaryNumber = SettingUser.MilitaryNumber,
                                SettingMemberType = SettingUser.MemberType.Value
                            };
                            queryAgentDetail.Add(uad);
                        }
                        res.message = "查詢成功";
                        res.success = true;
                        res.queryAgentDetail = queryAgentDetail;
                    }
                    else
                    {
                        res.message = "查無資料";
                        res.success = false;
                    }
                }
                else
                {
                    res.message = "查無資料";
                    res.success = false;
                }
            }
            else
            {
                res.message = SimplConstants.NO_USER_MESSAGE;
                res.success = false;
            }
            return res;
        }

        /// <summary>
        /// 增加代領人
        /// </summary>
        public async Task<UserAgentRepo> AddUserAgent(AddUserAgentDataForm form)
        {
            UserAgentRepo auar = new UserAgentRepo();
            //會員資料
            var user = GetUser(form.ApiToken);
            if (user != null && user.Success && user.User != null)
            {
                //代領人的會員資料
                var agentTarget = await _userRepository.Query().Where(x => x.MemberDataAuthorization == form.MemberDataAuthorization).FirstOrDefaultAsync();
                if (agentTarget != null)
                {
                    if (user.User.Id == agentTarget.Id)
                    {
                        auar.message = "無法設定自己為代領人";
                        auar.success = false;
                    }
                    else
                    {
                        //確認是否為現役軍人
                        if (agentTarget.MemberType == 1)
                        {
                            //依據使用者與代領人查詢UserAgent
                            var existUserAgent = await _userAgentRepository.Query().Where(x => x.UserId == user.User.Id && x.AgentId == agentTarget.Id).FirstOrDefaultAsync();

                            //依據使用者與順位查詢UserAgent
                            var getSortOccupied = await _userAgentRepository.Query().Where(x => x.UserId == user.User.Id && x.Sort == form.Sort).FirstOrDefaultAsync();

                            if (existUserAgent != null)     //是否已有相同代領人資料
                            {
                                if (existUserAgent.isDeleted && existUserAgent.Status == 2)     //曾指定過該帳號為代領人，但已刪除
                                {
                                    bool doUpdate = false;
                                    if (getSortOccupied != null)     //是否該順位已有資料
                                    {
                                        if (getSortOccupied.AgentId != user.User.Id)    //判斷是否為錯誤資料
                                        {
                                            if (getSortOccupied.isDeleted && getSortOccupied.Status == 2)   //相同順位資料已刪除
                                            {
                                                if (getSortOccupied.Id != existUserAgent.Id)
                                                {
                                                    _userAgentRepository.Remove(getSortOccupied);
                                                    _userAgentRepository.SaveChanges();
                                                }
                                                doUpdate = true;
                                            }
                                            else
                                            {
                                                auar.message = "此欄位已有代領人資料";
                                                auar.success = false;
                                            }
                                        }
                                        else    // 該順位是錯誤資料，直接覆蓋更新
                                        {
                                            if (getSortOccupied.Id != existUserAgent.Id)
                                            {
                                                _userAgentRepository.Remove(getSortOccupied);
                                                _userAgentRepository.SaveChanges();
                                            }
                                            doUpdate = true;
                                        }
                                    }
                                    else    //該順位沒有資料，更新
                                    {
                                        doUpdate = true;
                                    }

                                    if (doUpdate)
                                    {
                                        existUserAgent.AgentId = agentTarget.Id;
                                        existUserAgent.LatesUpdatedOn = DateTime.Now;
                                        existUserAgent.isDeleted = true;
                                        existUserAgent.Status = 1;
                                        existUserAgent.Sort = form.Sort;
                                        _userAgentRepository.SaveChanges();
                                        auar.message = "新增成功-等待對方確認";
                                        auar.success = true;

                                        //推播
                                        AgentForm customForm = new AgentForm
                                        {
                                            ApiToken = form.ApiToken,
                                            NickNameId = agentTarget.Id,
                                            Class = 1,
                                            IsEmail = true,
                                            IsPush = true,
                                            IsRightNow = true,
                                            IsSms = true,
                                            ScheduledDate = DateTime.Now
                                        };

                                        var result = AgentNoticeReq(customForm, user.User);
                                        if (result)
                                        {
                                            _logger.LogInformation("AgentNotice Success");
                                        }
                                        else
                                        {
                                            _logger.LogWarning("AgentNotice Fail");
                                        }
                                    }
                                }
                                else    //已指定該帳號為代領人，且狀態不為刪除
                                {
                                    auar.message = (existUserAgent.isDeleted && existUserAgent.Status == 1 ? "等待對方確認中" : "對方已是代領人") + "，無法重複設定相同帳號為代領人";
                                    auar.success = false;
                                }
                            }
                            else
                            {
                                if (getSortOccupied != null)    //查無代領人，但該順位已有資料
                                {
                                    bool doUpdate = false;
                                    if (getSortOccupied.AgentId != user.User.Id)    //判斷是否為錯誤資料
                                    {
                                        if (getSortOccupied.isDeleted && getSortOccupied.Status == 2)   //若該筆代領人已屬刪除狀態，更新該項資料
                                        {
                                            doUpdate = true;
                                        }
                                        else    //該筆代領人還在等候回復
                                        {
                                            auar.message = "此欄位已有代領人資料";
                                            auar.success = false;
                                        }
                                    }
                                    else    // 該順位是錯誤資料，直接覆蓋更新
                                    {
                                        doUpdate = true;
                                    }

                                    if (doUpdate)
                                    {
                                        getSortOccupied.AgentId = agentTarget.Id;
                                        getSortOccupied.LatesUpdatedOn = DateTime.Now;
                                        getSortOccupied.isDeleted = true;
                                        getSortOccupied.Status = 1;
                                        _userAgentRepository.SaveChanges();
                                        auar.message = "新增成功-等待對方確認";
                                        auar.success = true;

                                        //推播
                                        AgentForm customForm = new AgentForm
                                        {
                                            ApiToken = form.ApiToken,
                                            NickNameId = agentTarget.Id,
                                            Class = 1,
                                            IsEmail = true,
                                            IsPush = true,
                                            IsRightNow = true,
                                            IsSms = true,
                                            ScheduledDate = DateTime.Now
                                        };

                                        var result = AgentNoticeReq(customForm, user.User);
                                        if (result)
                                        {
                                            _logger.LogInformation("AgentNotice Success");
                                        }
                                        else
                                        {
                                            _logger.LogWarning("AgentNotice Fail");
                                        }
                                    }
                                }
                                else    //查無代領人資料且該順位無值，可以新增
                                {
                                    UserAgent userAgent = new UserAgent
                                    {
                                        UserId = user.User.Id,
                                        AgentId = agentTarget.Id,
                                        CreatedOn = DateTime.Now,
                                        LatesUpdatedOn = DateTime.Now,
                                        isDeleted = true,
                                        Status = 1,
                                        Sort = form.Sort
                                    };
                                    _userAgentRepository.Add(userAgent);
                                    _userAgentRepository.SaveChanges();
                                    auar.message = "新增成功-等待對方確認";
                                    auar.success = true;

                                    //推播
                                    AgentForm customForm = new AgentForm
                                    {
                                        ApiToken = form.ApiToken,
                                        NickNameId = agentTarget.Id,
                                        Class = 1,
                                        IsEmail = true,
                                        IsPush = true,
                                        IsRightNow = true,
                                        IsSms = true,
                                        ScheduledDate = DateTime.Now
                                    };

                                    var result = AgentNoticeReq(customForm, user.User);
                                    if (result)
                                    {
                                        _logger.LogInformation("AgentNotice Success");
                                    }
                                    else
                                    {
                                        _logger.LogWarning("AgentNotice Fail");
                                    }
                                }
                            }
                        }
                        else
                        {
                            auar.message = "此會員非現役軍人";
                            auar.success = false;
                        }
                    }
                }
                else
                {
                    auar.message = "查無此會員-代領人";
                    auar.success = false;
                }
            }
            else
            {
                auar.message = SimplConstants.NO_USER_MESSAGE;
                auar.success = false;
            }
            return auar;
        }

        /// <summary>
        /// 透過手機號碼增加代領人
        /// </summary>
        public async Task<UserAgentRepo> AddUserAgentPhone(AddUserAgentPhoneDataForm form)
        {
            UserAgentRepo auar = new UserAgentRepo();
            //會員資料
            var user = GetUser(form.ApiToken);
            if (user != null && user.Success && user.User != null)
            {
                //代領人的會員資料
                var agentTarget = await _userRepository.Query().Where(x => x.PhoneNumber == form.PhoneNumber).FirstOrDefaultAsync();
                if (agentTarget != null)
                {
                    if (user.User.Id == agentTarget.Id)
                    {
                        auar.message = "無法設定自己為代領人";
                        auar.success = false;
                    }
                    else
                    {
                        //確認是否為現役軍人; 2024/04/30 修改為全部人都可以
                        if (true)
                        {
                            //依據使用者與代領人查詢UserAgent
                            var existUserAgent = await _userAgentRepository.Query().Where(x => x.UserId == user.User.Id && x.AgentId == agentTarget.Id).FirstOrDefaultAsync();

                            //依據使用者與順位查詢UserAgent
                            var getSortOccupied = await _userAgentRepository.Query().Where(x => x.UserId == user.User.Id && x.Sort == form.Sort).FirstOrDefaultAsync();

                            if (existUserAgent != null)     //是否已有相同代領人資料
                            {
                                if (existUserAgent.isDeleted && existUserAgent.Status == 2)     //曾指定過該帳號為代領人，但已刪除
                                {
                                    bool doUpdate = false;
                                    if (getSortOccupied != null)     //是否該順位已有資料
                                    {
                                        if (getSortOccupied.AgentId != user.User.Id)    //判斷是否為錯誤資料
                                        {
                                            if (getSortOccupied.isDeleted && getSortOccupied.Status == 2)   //相同順位資料已刪除
                                            {
                                                if (getSortOccupied.Id != existUserAgent.Id)
                                                {
                                                    _userAgentRepository.Remove(getSortOccupied);
                                                    _userAgentRepository.SaveChanges();
                                                }
                                                doUpdate = true;
                                            }
                                            else
                                            {
                                                auar.message = "此欄位已有代領人資料";
                                                auar.success = false;
                                            }
                                        }
                                        else    // 該順位是錯誤資料，直接覆蓋更新
                                        {
                                            if (getSortOccupied.Id != existUserAgent.Id)
                                            {
                                                _userAgentRepository.Remove(getSortOccupied);
                                                _userAgentRepository.SaveChanges();
                                            }
                                            doUpdate = true;
                                        }
                                    }
                                    else    //該順位沒有資料，更新
                                    {
                                        doUpdate = true;
                                    }

                                    if (doUpdate)
                                    {
                                        existUserAgent.AgentId = agentTarget.Id;
                                        existUserAgent.LatesUpdatedOn = DateTime.Now;
                                        existUserAgent.isDeleted = true;
                                        existUserAgent.Status = 1;
                                        existUserAgent.Sort = form.Sort;
                                        _userAgentRepository.SaveChanges();
                                        auar.message = "新增成功-等待對方確認";
                                        auar.success = true;

                                        //推播
                                        AgentForm customForm = new AgentForm
                                        {
                                            ApiToken = form.ApiToken,
                                            NickNameId = agentTarget.Id,
                                            Class = 1,
                                            IsEmail = true,
                                            IsPush = true,
                                            IsRightNow = true,
                                            IsSms = true,
                                            ScheduledDate = DateTime.Now
                                        };

                                        var result = AgentNoticeReq(customForm, user.User);
                                        if (result)
                                        {
                                            _logger.LogInformation("AgentNotice Success");
                                        }
                                        else
                                        {
                                            _logger.LogWarning("AgentNotice Fail");
                                        }
                                    }
                                }
                                else    //已指定該帳號為代領人，且狀態不為刪除
                                {
                                    auar.message = (existUserAgent.isDeleted && existUserAgent.Status == 1 ? "等待對方確認中" : "對方已是代領人") + "，無法重複設定相同帳號為代領人";
                                    auar.success = false;
                                }
                            }
                            else
                            {
                                if (getSortOccupied != null)    //查無代領人，但該順位已有資料
                                {
                                    bool doUpdate = false;
                                    if (getSortOccupied.AgentId != user.User.Id)    //判斷是否為錯誤資料
                                    {
                                        if (getSortOccupied.isDeleted && getSortOccupied.Status == 2)   //若該筆代領人已屬刪除狀態，更新該項資料
                                        {
                                            doUpdate = true;
                                        }
                                        else    //該筆代領人還在等候回復
                                        {
                                            auar.message = "此欄位已有代領人資料";
                                            auar.success = false;
                                        }
                                    }
                                    else    // 該順位是錯誤資料，直接覆蓋更新
                                    {
                                        doUpdate = true;
                                    }

                                    if (doUpdate)
                                    {
                                        getSortOccupied.AgentId = agentTarget.Id;
                                        getSortOccupied.LatesUpdatedOn = DateTime.Now;
                                        getSortOccupied.isDeleted = true;
                                        getSortOccupied.Status = 1;
                                        _userAgentRepository.SaveChanges();
                                        auar.message = "新增成功-等待對方確認";
                                        auar.success = true;

                                        //推播
                                        AgentForm customForm = new AgentForm
                                        {
                                            ApiToken = form.ApiToken,
                                            NickNameId = agentTarget.Id,
                                            Class = 1,
                                            IsEmail = true,
                                            IsPush = true,
                                            IsRightNow = true,
                                            IsSms = true,
                                            ScheduledDate = DateTime.Now
                                        };

                                        var result = AgentNoticeReq(customForm, user.User);
                                        if (result)
                                        {
                                            _logger.LogInformation("AgentNotice Success");
                                        }
                                        else
                                        {
                                            _logger.LogWarning("AgentNotice Fail");
                                        }
                                    }
                                }
                                else    //查無代領人資料且該順位無值，可以新增
                                {
                                    UserAgent userAgent = new UserAgent
                                    {
                                        UserId = user.User.Id,
                                        AgentId = agentTarget.Id,
                                        CreatedOn = DateTime.Now,
                                        LatesUpdatedOn = DateTime.Now,
                                        isDeleted = true,
                                        Status = 1,
                                        Sort = form.Sort
                                    };
                                    _userAgentRepository.Add(userAgent);
                                    _userAgentRepository.SaveChanges();
                                    auar.message = "新增成功-等待對方確認";
                                    auar.success = true;

                                    //推播
                                    AgentForm customForm = new AgentForm
                                    {
                                        ApiToken = form.ApiToken,
                                        NickNameId = agentTarget.Id,
                                        Class = 1,
                                        IsEmail = true,
                                        IsPush = true,
                                        IsRightNow = true,
                                        IsSms = true,
                                        ScheduledDate = DateTime.Now
                                    };

                                    var result = AgentNoticeReq(customForm, user.User);
                                    if (result)
                                    {
                                        _logger.LogInformation("AgentNotice Success");
                                    }
                                    else
                                    {
                                        _logger.LogWarning("AgentNotice Fail");
                                    }
                                }
                            }
                        }
                        else
                        {
                            auar.message = "此會員非現役軍人";
                            auar.success = false;
                        }
                    }
                }
                else
                {
                    auar.message = "查無此會員-代領人";
                    auar.success = false;
                }
            }
            else
            {
                auar.message = SimplConstants.NO_USER_MESSAGE;
                auar.success = false;
            }
            return auar;
        }

        /// <summary>
        /// 移除/停用代領人
        /// </summary>
        public async Task<UserAgentRepo> DeleteUserAgent(DeleteUserAgentDataForm form)
        {
            UserAgentRepo auar = new UserAgentRepo();
            //會員資料
            var u = GetUser(form.ApiToken);
            if (u != null && u.Success && u.User != null)
            {
                //代領人的會員資料
                var ur = await _userRepository.Query().Where(x => x.Id == form.AgentId).FirstOrDefaultAsync();
                if (ur != null)
                {
                    var agent = await _userAgentRepository.Query().Where(x => x.UserId == u.User.Id && x.AgentId == form.AgentId).FirstOrDefaultAsync();
                    // 移除/停用代領人
                    if ((agent.Status == 1 && agent.isDeleted == true) || (agent.Status == 2 && agent.isDeleted == false))
                    {
                        if (form.Status == 2 && form.isDeleted == true)
                        {
                            agent.Status = form.Status;
                            agent.isDeleted = form.isDeleted;
                            agent.LatesUpdatedOn = DateTime.Now;
                            _userAgentRepository.SaveChanges();
                            auar.message = "更新成功-已停用此代領人";
                            auar.success = true;

                            //推播
                            AgentForm customForm = new AgentForm
                            {
                                ApiToken = form.ApiToken,
                                NickNameId = ur.Id,
                                Class = 4,
                                IsEmail = true,
                                IsPush = true,
                                IsRightNow = true,
                                IsSms = true,
                                ScheduledDate = DateTime.Now
                            };

                            var result = AgentNoticeReq(customForm, u.User);
                            if (result)
                            {
                                _logger.LogInformation("移除/停用代領人 AgentNotice Success");
                            }
                            else
                            {
                                _logger.LogWarning("移除/停用代領人 AgentNotice Fail");
                            }

                            return auar;
                        }
                        else
                        {
                            auar.message = "傳入資料有誤，請檢查";
                            auar.success = false;
                            return auar;
                        }
                    }
                    else if (agent.Status == 2 && agent.isDeleted == true)
                    {
                        auar.message = "此代領人已移除，無法進行任何設定";
                        auar.success = false;
                        return auar;
                    }
                    else
                    {
                        auar.message = "系統資料有誤，請聯絡系統管理員";
                        auar.success = false;
                        return auar;
                    }
                }
                else
                {
                    auar.message = "查無此會員-代領人";
                    auar.success = false;
                }
            }
            else
            {
                auar.message = SimplConstants.NO_USER_MESSAGE;
                auar.success = false;
            }
            return auar;
        }

        /// <summary>
        /// 使用者回覆是否同意成為代領人
        /// </summary>
        public async Task<UserAgentRepo> AgentReply(AgentReplyDataForm form)
        {
            UserAgentRepo res = new UserAgentRepo();
            //會員資料
            var u = GetUser(form.ApiToken);
            if (u != null && u.Success && u.User != null)
            {
                //設定人的會員資料
                var SettingUser = await _userRepository.Query().Where(x => x.Id == form.SettingUserId).FirstOrDefaultAsync();
                if (SettingUser != null)
                {
                    //查詢UserAgent的那筆資料
                    var agent = await _userAgentRepository.Query().Where(x => x.UserId == form.SettingUserId && x.AgentId == u.User.Id).FirstOrDefaultAsync();
                    if (agent != null)
                    {
                        //代領人回覆後，結果判斷
                        if (form.isAccept)
                        {
                            //form.isAccept 為True -> 同意
                            agent.Status = 2;
                            agent.isDeleted = false;
                            agent.LatesUpdatedOn = DateTime.Now;
                            _userAgentRepository.SaveChanges();
                            res.message = "更新成功-接受";
                            res.success = true;
                            return res;
                        }
                        else
                        {
                            //form.isAccept 為False -> 不同意
                            agent.Status = 2;
                            agent.isDeleted = true;
                            agent.LatesUpdatedOn = DateTime.Now;
                            _userAgentRepository.SaveChanges();
                            res.message = "更新成功-拒絕";
                            res.success = true;
                            return res;
                        }
                    }
                    else
                    {
                        res.message = "查無代領人資料";
                        res.success = false;
                    }
                }
                else
                {
                    res.message = "查無此會員-代領人";
                    res.success = false;
                }
            }
            else
            {
                res.message = SimplConstants.NO_USER_MESSAGE;
                res.success = false;
            }
            return res;
        }

        /// <summary>
        /// 後臺-使用者代領人
        /// </summary>
        /// <param name="form"></param>
        /// <returns></returns>
        public async Task<GetUserAgentRepo> BgGetUserAgent(BgGetUserAgentDataForm form)
        {
            GetUserAgentRepo guar = new GetUserAgentRepo();

            //會員查詢
            if (form == null || form.UserId == 0)
            {
                guar.message = "查詢不到會員資訊";
                guar.success = false;
                return guar;
            }
            var u = _userRepository.Query().Where(x => x.Id == form.UserId).FirstOrDefault();
            if (u != null)
            {
                //查這個User有哪些代理人
                var ua = await _userAgentRepository.Query().Where(x => x.UserId == u.Id && ((!x.isDeleted && x.Status == 2) || (x.isDeleted && x.Status == 1))).ToListAsync();

                if (ua.Count > 0)
                {
                    List<UserAgentDetail> userAgentDetail = new List<UserAgentDetail>();
                    foreach (var item in ua)
                    {
                        var user = _userRepository.Query().Where(x => x.Id == item.AgentId).FirstOrDefault();
                        UserAgentDetail uad = new UserAgentDetail();

                        uad.AgentId = item.AgentId;
                        uad.Name = user.Nickname;
                        uad.PhoneNumber = user.PhoneNumber;
                        uad.MemberType = user.MemberType;
                        uad.MilitaryNumber = user.MilitaryNumber;
                        uad.isDeleted = item.isDeleted;
                        uad.Status = item.Status;
                        uad.Sort = item.Sort;

                        userAgentDetail.Add(uad);
                    }
                    guar.message = "查詢成功";
                    guar.success = true;
                    guar.userAgentDetail = userAgentDetail;
                }
                else
                {
                    guar.message = "查無代領人資訊";
                    guar.success = true;
                }
            }
            else
            {
                guar.message = "查詢不到會員資訊";
                guar.success = false;
            }
            return guar;
        }


        /// <summary>
        /// 後臺-查詢代領人
        /// </summary>
        public async Task<QueryAgentReport> BgQueryUserAgent(BgQueryUserAgentDataForm form)
        {
            QueryAgentReport res = new QueryAgentReport();
            //判斷會員是否查詢成功
            var user = _userRepository.Query().Where(x => x.Id == form.UserId).FirstOrDefault();
            if (user != null)
            {
                //查詢其他使用者的AgentId 是否有 user
                var agentList = await _userAgentRepository.Query().Where(x => x.AgentId == user.Id && x.isDeleted == form.IsDelete && x.Status == form.Status)
                    .OrderByDescending(x => x.LatesUpdatedOn)
                    .ToListAsync();
                if (agentList.Count > 0)
                {
                    //是 =>
                    //判斷是否停用以及狀態
                    //條件1: 是否停用為 true && 狀態為 1 => 取得待回覆的代領人資料
                    //條件2: 是否停用為 false && 狀態為 2 => 取得已接受的代領人資料
                    //其他
                    if ((form.IsDelete == true && form.Status == 1) || (form.IsDelete == false && form.Status == 2))
                    {
                        List<QueryAgentDetail> queryAgentDetail = new List<QueryAgentDetail>();
                        foreach (var item in agentList)
                        {
                            //取得設定人資訊
                            var SettingUser = _userRepository.Query().Where(x => x.Id == item.UserId).FirstOrDefault();
                            //建立新的物件 QueryAgentDetail( n
                            QueryAgentDetail uad = new QueryAgentDetail
                            {
                                SettingUserId = SettingUser.Id,
                                SettingNickName = SettingUser.Nickname,
                                SettingPhoneNumber = SettingUser.PhoneNumber,
                                SettingTelephone = SettingUser.Telephone,
                                SettingMilitaryNumber = SettingUser.MilitaryNumber,
                                SettingMemberType = SettingUser.MemberType.Value
                            };
                            queryAgentDetail.Add(uad);
                        }
                        res.message = "查詢成功";
                        res.success = true;
                        res.queryAgentDetail = queryAgentDetail;
                    }
                    else
                    {
                        res.message = "查無資料";
                        res.success = false;
                    }
                }
                else
                {
                    res.message = "查無資料";
                    res.success = false;
                }
            }
            else
            {
                res.message = "查詢不到使用者資料";
                res.success = false;
            }
            return res;
        }
        #endregion

        #region 軍眷相關
        /// <summary>
        /// 取得軍眷資料
        /// </summary>
        public async Task<Dictionary<string, object>> GetUserFamily(GetUserFamilyDataForm form)
        {
            var res = new Dictionary<string, object>();
            var u = GetUser(form.ApiToken);
            if (u != null && u.Success && u.User != null)
            {
                //會員查詢成功

                List<UserFamily> uf = await _userFamilyRepository.Query().Include(x => x.FamilyUser).Where(x => x.MilitaryUserId == u.User.Id).OrderBy(x => x.Sort).ToListAsync(); //查這個User有哪些眷屬

                if (uf.Count > 0)
                {
                    res.Add("message", "查詢成功");
                    res.Add("success", true);
                    res.Add("familyList", uf);
                }
                else
                {
                    res.Add("message", "查無眷屬資訊");
                    res.Add("success", true);
                    res.Add("familyList", uf);
                }
            }
            else
            {
                res.Add("message", SimplConstants.NO_USER_MESSAGE);
                res.Add("success", false);
            }
            return res;
        }

        /// <summary>
        /// 後台查詢軍眷資料
        /// </summary>
        public async Task<Dictionary<string, object>> BgGetUserFamily(BgGetUserFamilyDataForm form)
        {
            var res = new Dictionary<string, object>();
            if(form == null || form.UserId == 0)
            {
                res.Add("message", "查詢不到會員資訊");
                res.Add("success", false);
                return res;
            }
            var u = _userRepository.Query().Where(x => x.Id == form.UserId).FirstOrDefault();
            if ( u != null)
            {
                List<UserFamily> uf = await _userFamilyRepository.Query().Include(x => x.FamilyUser).Where(x => x.MilitaryUserId == u.Id).OrderBy(x => x.Sort).ToListAsync(); //查這個User有哪些眷屬
                List<BgUserFamilyView> resultList = new List<BgUserFamilyView>();
                foreach (UserFamily item in uf)
                {
                    User userFamily = _userRepository.Query().Where(x => x.Id == item.FamilyUserId).FirstOrDefault();
                    BgUserFamilyView result = new BgUserFamilyView
                    {
                        Relationship = item.Relationship,
                        MilitaryNumber = userFamily.MilitaryNumber,
                        Name = userFamily.UserName,
                        Phone = userFamily.PhoneNumber,
                        Email = userFamily.Email,
                        RegistrationTime = userFamily.RegistrationTime
                    };
                    resultList.Add(result);
                }
                if (resultList.Count > 0)
                {
                    res.Add("message", "查詢成功");
                    res.Add("success", true);
                    res.Add("familyList", resultList);
                }
                else
                {
                    res.Add("message", "查無眷屬資訊");
                    res.Add("success", true);
                    res.Add("familyList", resultList);
                }
            }
            else
            {
                res.Add("message", "查詢不到會員資訊");
                res.Add("success", false);
            }
            return res;
        }

        /// <summary>
        /// 刪除軍眷關聯
        /// </summary>
        public async Task<Dictionary<string, object>> DeleteUserFamily(DeleteUserFamilyDataForm form)
        {
            var res = new Dictionary<string, object>();
            //會員資料
            var u = GetUser(form.ApiToken);
            if (u != null && u.Success && u.User != null)
            {
                //眷屬的會員資料
                var familyUser = await _userRepository.Query().Where(x => x.Id == form.FamilyUserId).FirstOrDefaultAsync();
                if (familyUser != null)
                {
                    if (familyUser.RegistrationTime == null)
                    {
                        UserFamily uf = await _userFamilyRepository.Query().Where(x => x.FamilyUserId == form.FamilyUserId).FirstOrDefaultAsync();
                        if (uf != null)
                        {
                            _userFamilyRepository.Remove(uf);
                        }
                        _userRepository.Remove(familyUser);
                        await _userRepository.SaveChangesAsync();

                        res.Add("message", "刪除眷屬資料成功。");
                        res.Add("success", true);
                    }
                    else
                    {
                        res.Add("message", "眷屬已註冊成功，不能刪除。");
                        res.Add("success", false);
                    }
                }
                else
                {
                    res.Add("message", "查無此會員，尚未建立眷屬會員資料。");
                    res.Add("success", false);
                }
            }
            else
            {
                res.Add("message", SimplConstants.NO_USER_MESSAGE);
                res.Add("success", false);
            }
            return res;
        }

        /// <summary>
        /// 解除軍眷關聯
        /// </summary>
        public async Task<Dictionary<string, object>> ReleaseUserFamily(DeleteUserFamilyDataForm form)
        {
            var res = new Dictionary<string, object>();
            //會員資料
            var u = GetUser(form.ApiToken);
            if (u != null && u.Success && u.User != null)
            {
                //眷屬的會員資料
                var familyUser = await _userRepository.Query().Where(x => x.Id == form.FamilyUserId).FirstOrDefaultAsync();
                if (familyUser != null)
                {
                    UserFamily uf = await _userFamilyRepository.Query().Where(x => x.FamilyUserId == form.FamilyUserId).FirstOrDefaultAsync();
                    uf.IsDisplay = true;
                    uf.LatestUpdatedOn = DateTime.Now;
                    uf.LatestUpdatedById = u.User.Id;
                    await _userFamilyRepository.SaveChangesAsync();
                    res.Add("message", "解除眷屬成功。");
                    res.Add("success", true);
                }
                else
                {
                    res.Add("message", "查無此會員，尚未建立眷屬會員資料。");
                    res.Add("success", false);
                }
            }
            else
            {
                res.Add("message", SimplConstants.NO_USER_MESSAGE);
                res.Add("success", false);
            }
            return res;
        }

        /// <summary>
        /// 邀請軍眷
        /// </summary>
        public async Task<Dictionary<string, object>> AddUserFamily(AddUserFamilyDataForm form)
        {
            var res = new Dictionary<string, object>();
            //會員資料
            var user = GetUser(form.ApiToken);
            if (user != null && user.Success && user.User != null)
            {
                //檢查手機號碼
                bool isPhoneNull = false;
                bool checkPhone = true;
                if (string.IsNullOrEmpty(form.PhoneNumber))
                {
                    isPhoneNull = true;
                }
                else
                {
                    if (form.PhoneNumber.Length != 10)
                    {
                        checkPhone = false;
                    }
                }
                //檢查email
                bool isMailNull = false;
                bool checkMail = true;
                if (string.IsNullOrEmpty(form.Email))
                {
                    isMailNull = true;
                }
                else
                {
                    checkMail = IsValidEmail(form.Email);
                }

                if (isPhoneNull && isMailNull)
                {
                    res.Add("message", "請輸入手機號碼或Email。");
                    res.Add("success", false);
                    return res;
                }
                else if (!isPhoneNull && isMailNull)
                {
                    if (!checkPhone)
                    {
                        res.Add("message", "手機號碼格式不正確。");
                        res.Add("success", false);
                        return res;
                    }
                }
                else if (isPhoneNull && !isMailNull)
                {
                    if (!checkMail)
                    {
                        res.Add("message", "Email格式不正確。");
                        res.Add("success", false);
                        return res;
                    }
                }
                else
                {
                    if (!checkPhone && !checkMail)
                    {
                        res.Add("message", "手機號碼或Email格式不正確。");
                        res.Add("success", false);
                        return res;
                    }
                    else if (!checkPhone && checkMail)
                    {
                        res.Add("message", "手機號碼格式不正確。");
                        res.Add("success", false);
                        return res;
                    }
                    else if (checkPhone && !checkMail)
                    {
                        res.Add("message", "Email格式不正確。");
                        res.Add("success", false);
                        return res;
                    }
                }

                if (!isPhoneNull)
                {
                    var checkFamilyUserPhone = await _userRepository.Query().Where(x => x.PhoneNumber == form.PhoneNumber).FirstOrDefaultAsync();
                    if (checkFamilyUserPhone != null)
                    {
                        res.Add("message", "此手機號碼已有人使用。");
                        res.Add("success", false);
                        return res;
                    }
                    var userFamily = await _userFamilyRepository.Query().Where(x => x.Phone.Equals(form.PhoneNumber)).FirstOrDefaultAsync();
                    if (userFamily != null)
                    {
                        res.Add("message", "此手機號碼已有人使用。");
                        res.Add("success", false);
                        return res;
                    }
                }
                if (!isMailNull)
                {
                    var checkFamilyUserMail = await _userRepository.Query().Where(x => x.Email == form.Email).FirstOrDefaultAsync();
                    if (checkFamilyUserMail != null)
                    {
                        res.Add("message", "此Email已有人使用。");
                        res.Add("success", false);
                        return res;
                    }
                    var userFamily = await _userFamilyRepository.Query().Where(x => x.Email == form.Email).FirstOrDefaultAsync();
                    if (userFamily != null)
                    {
                        res.Add("message", "此Email已有人使用。");
                        res.Add("success", false);
                        return res;
                    }
                }

                string code = "";
                string pw = "";
                int a = 1;
                while (a == 1)
                {
                    code = getRStringWithResultType(false, 8);
                    pw = getRStringWithResultType(true, 8);
                    var checkCode = await _userRepository.Query().Where(x => x.MilitaryNumber.Equals(code)).FirstOrDefaultAsync();
                    if (checkCode == null)
                    {
                        a = -1;
                    }
                }

                Guid guid = Guid.NewGuid();
                string guidStr = guid.ToString();
                _userRepository.Add(new User
                {
                    UserGuid = guid,
                    UserType = 2,
                    MemberType = 3,
                    SecurityStamp = EncryptionTool.GetRandamUpperKey(32),
                    ConcurrencyStamp = Guid.NewGuid().ToString(),
                    UserName = form.Name,
                    FullName = "Guest",
                    PhoneNumber = form.PhoneNumber,
                    MilitaryNumber = code,
                    MilitaryActivationPassword = pw,
                    Email = form.Email
                });
                await _userRepository.SaveChangesAsync();

                User familyUser = new User();
                if (!isPhoneNull)
                {
                    familyUser = await _userRepository.Query().Where(x => x.PhoneNumber == form.PhoneNumber).FirstOrDefaultAsync();
                }
                else if (!isMailNull)
                {
                    familyUser = await _userRepository.Query().Where(x => x.Email == form.Email).FirstOrDefaultAsync();
                }

                _userFamilyRepository.Add(new UserFamily
                {
                    MilitaryUserId = user.User.Id,
                    FamilyUserId = familyUser.Id,
                    Sort = form.Sort,
                    Name = form.Name,
                    Relationship = form.Relationship,
                    Email = form.Email,
                    Phone = form.PhoneNumber,
                    CreatedOn = DateTime.Now,
                    CreatedById = user.User.Id,
                    IsDisplay = false
                });
                await _userFamilyRepository.SaveChangesAsync();

                if (!isPhoneNull)
                {
                    createMsgLogWithMsgTpye(true, form.Email, form.PhoneNumber, user, code, pw);
                }
                if (!isMailNull)
                {
                    createMsgLogWithMsgTpye(false, form.Email, form.PhoneNumber, user, code, pw);
                }
                res.Add("message", "新增眷屬成功");
                res.Add("success", true);
            }
            else
            {
                res.Add("message", SimplConstants.NO_USER_MESSAGE);
                res.Add("success", false);
            }
            return res;
        }

        /// <summary>
        /// 編輯軍眷
        /// </summary>
        public async Task<Dictionary<string, object>> EditUserFamily(EditUserFamilyDataForm form)
        {
            var res = new Dictionary<string, object>();
            //會員資料
            var user = GetUser(form.ApiToken);
            if (user != null && user.Success && user.User != null)
            {
                //檢查手機號碼
                bool isPhoneNull = false;
                bool checkPhone = true;
                if (string.IsNullOrEmpty(form.PhoneNumber))
                {
                    isPhoneNull = true;
                }
                else
                {
                    if (form.PhoneNumber.Length != 10)
                    {
                        checkPhone = false;
                    }
                }
                //檢查email
                bool isMailNull = false;
                bool checkMail = true;
                if (string.IsNullOrEmpty(form.Email))
                {
                    isMailNull = true;
                }
                else
                {
                    checkMail = IsValidEmail(form.Email);
                }

                if (isPhoneNull && isMailNull)
                {
                    res.Add("message", "請輸入手機號碼或Email。");
                    res.Add("success", false);
                    return res;
                }
                else if (!isPhoneNull && isMailNull)
                {
                    if (!checkPhone)
                    {
                        res.Add("message", "手機號碼格式不正確。");
                        res.Add("success", false);
                        return res;
                    }
                }
                else if (isPhoneNull && !isMailNull)
                {
                    if (!checkMail)
                    {
                        res.Add("message", "Email格式不正確。");
                        res.Add("success", false);
                        return res;
                    }
                }
                else
                {
                    if (!checkPhone && !checkMail)
                    {
                        res.Add("message", "手機號碼或Email格式不正確。");
                        res.Add("success", false);
                        return res;
                    }
                    else if (!checkPhone && checkMail)
                    {
                        res.Add("message", "手機號碼格式不正確。");
                        res.Add("success", false);
                        return res;
                    }
                    else if (checkPhone && !checkMail)
                    {
                        res.Add("message", "Email格式不正確。");
                        res.Add("success", false);
                        return res;
                    }
                }

                using (var transaction = _userRepository.BeginTransaction())
                {
                    bool isUpdate = true;
                    //先檢查舊的眷屬資料
                    var oldFamilyUser = await _userRepository.Query().Where(x => x.Id == form.FamilyUserId).FirstOrDefaultAsync();
                    if (oldFamilyUser != null)
                    {
                        if (!oldFamilyUser.PhoneNumber.Equals(form.PhoneNumber) && !oldFamilyUser.Email.Equals(form.Email))
                        {
                            isUpdate = false;
                        }
                    }
                    else
                    {
                        transaction.Rollback();
                        res.Add("message", "查無此會員，尚未建立眷屬會員資料。");
                        res.Add("success", false);
                        return res;
                    }

                    if (isUpdate == true)
                    {
                        if (!isPhoneNull)
                        {
                            var checkFamilyUserPhone = await _userRepository.Query().Where(x => x.PhoneNumber == form.PhoneNumber && x.Id != oldFamilyUser.Id).FirstOrDefaultAsync();
                            if (checkFamilyUserPhone != null)
                            {
                                transaction.Rollback();
                                res.Add("message", "此手機號碼已有人使用。");
                                res.Add("success", false);
                                return res;
                            }
                        }

                        if (!isMailNull)
                        {
                            var checkFamilyUserMail = await _userRepository.Query().Where(x => x.Email == form.Email && x.Id != oldFamilyUser.Id).FirstOrDefaultAsync();
                            if (checkFamilyUserMail != null)
                            {
                                transaction.Rollback();
                                res.Add("message", "此Email已有人使用。");
                                res.Add("success", false);
                                return res;
                            }
                        }

                        string code = "";
                        string pw = "";
                        int a = 1;
                        while (a == 1)
                        {
                            code = getRStringWithResultType(false, 8);
                            pw = getRStringWithResultType(true, 8);
                            var checkCode = await _userRepository.Query().Where(x => x.MilitaryNumber.Equals(code)).FirstOrDefaultAsync();
                            if (checkCode == null)
                            {
                                a = -1;
                            }
                        }

                        var uf = await _userFamilyRepository.Query().Where(x => x.Id == form.Id).FirstOrDefaultAsync();
                        if (uf != null)
                        {
                            oldFamilyUser.PhoneNumber = form.PhoneNumber;
                            oldFamilyUser.Email = form.Email;
                            oldFamilyUser.MilitaryNumber = code;
                            oldFamilyUser.MilitaryActivationPassword = pw;
                            await _userRepository.SaveChangesAsync();

                            uf.FamilyUserId = oldFamilyUser.Id;
                            uf.Name = form.Name;
                            uf.Relationship = form.Relationship;
                            uf.Email = form.Email;
                            uf.Phone = form.PhoneNumber;
                            uf.LatestUpdatedOn = DateTime.Now;
                            uf.LatestUpdatedById = user.User.Id;
                            await _userFamilyRepository.SaveChangesAsync();

                            if (!isPhoneNull)
                            {
                                createMsgLogWithMsgTpye(true, form.Email, form.PhoneNumber, user, code, pw);
                            }
                            if (!isMailNull)
                            {
                                createMsgLogWithMsgTpye(false, form.Email, form.PhoneNumber, user, code, pw);
                            }

                            transaction.Commit();
                            res.Add("message", "編輯眷屬成功");
                            res.Add("success", true);
                        }
                        else
                        {
                            transaction.Rollback();
                            res.Add("message", "查無此眷屬，尚未建立眷屬資料。");
                            res.Add("success", false);
                        }
                    }
                    else
                    {
                        if (!isPhoneNull)
                        {
                            var checkFamilyUserPhone = await _userRepository.Query().Where(x => x.PhoneNumber == form.PhoneNumber).FirstOrDefaultAsync();
                            if (checkFamilyUserPhone != null)
                            {
                                transaction.Rollback();
                                res.Add("message", "此手機號碼已有人使用。");
                                res.Add("success", false);
                                return res;
                            }
                        }
                        if (!isMailNull)
                        {
                            var checkFamilyUserMail = await _userRepository.Query().Where(x => x.Email == form.Email).FirstOrDefaultAsync();
                            if (checkFamilyUserMail != null)
                            {
                                transaction.Rollback();
                                res.Add("message", "此Email已有人使用。");
                                res.Add("success", false);
                                return res;
                            }
                        }

                        string code = "";
                        string pw = "";
                        int a = 1;
                        while (a == 1)
                        {
                            code = getRStringWithResultType(false, 8);
                            pw = getRStringWithResultType(true, 8);
                            var checkCode = await _userRepository.Query().Where(x => x.MilitaryNumber.Equals(code)).FirstOrDefaultAsync();
                            if (checkCode == null)
                            {
                                a = -1;
                            }
                        }

                        Guid guid = Guid.NewGuid();
                        string guidStr = guid.ToString();
                        _userRepository.Add(new User
                        {
                            UserGuid = guid,
                            UserType = 2,
                            MemberType = 3,
                            SecurityStamp = EncryptionTool.GetRandamUpperKey(32),
                            ConcurrencyStamp = Guid.NewGuid().ToString(),
                            UserName = form.Name,
                            FullName = "Guest",
                            PhoneNumber = form.PhoneNumber,
                            MilitaryNumber = code,
                            MilitaryActivationPassword = pw,
                            Email = form.Email
                        });
                        await _userRepository.SaveChangesAsync();

                        User familyUser = new User();
                        if (!isPhoneNull)
                        {
                            familyUser = await _userRepository.Query().Where(x => x.PhoneNumber == form.PhoneNumber).FirstOrDefaultAsync();
                        }
                        else if (!isMailNull)
                        {
                            familyUser = await _userRepository.Query().Where(x => x.Email == form.Email).FirstOrDefaultAsync();
                        }

                        _userFamilyRepository.Add(new UserFamily
                        {
                            MilitaryUserId = user.User.Id,
                            FamilyUserId = familyUser.Id,
                            Sort = form.Sort,
                            Name = form.Name,
                            Relationship = form.Relationship,
                            Email = form.Email,
                            Phone = form.PhoneNumber,
                            CreatedOn = DateTime.Now,
                            CreatedById = user.User.Id,
                            IsDisplay = false
                        });
                        await _userFamilyRepository.SaveChangesAsync();

                        if (!isPhoneNull)
                        {
                            createMsgLogWithMsgTpye(true, form.Email, form.PhoneNumber, user, code, pw);
                        }
                        if (!isMailNull)
                        {
                            createMsgLogWithMsgTpye(false, form.Email, form.PhoneNumber, user, code, pw);
                        }

                        res.Add("message", "新增眷屬成功");
                        res.Add("success", true);
                        transaction.Commit();
                    }
                }
            }
            else
            {
                res.Add("message", SimplConstants.NO_USER_MESSAGE);
                res.Add("success", false);
            }
            return res;
        }

        /// <summary>
        /// 重新發送邀請軍眷Email
        /// </summary>
        public async Task<Dictionary<string, object>> ResendFamilyEmail(ResendFamilyForm form)
        {
            var res = new Dictionary<string, object>();
            //會員資料
            var user = GetUser(form.ApiToken);
            if (user != null && user.Success && user.User != null)
            {
                var uf = await _userFamilyRepository.Query().Where(x => x.Id == form.Id).FirstOrDefaultAsync();
                if (uf != null)
                {
                    var familyUser = await _userRepository.Query().Where(x => x.Id == form.FamilyUserId).FirstOrDefaultAsync();
                    if (familyUser == null)
                    {
                        res.Add("message", "查無此會員，尚未建立眷屬會員資料。");
                        res.Add("success", false);
                        return res;
                    }

                    if (string.IsNullOrEmpty(uf.Email))
                    {
                        res.Add("message", "眷屬資料沒有電子信箱。");
                        res.Add("success", false);
                        return res;
                    }
                    createMsgLogWithMsgTpye(false, uf.Email, uf.Phone, user, familyUser.MilitaryNumber, familyUser.MilitaryActivationPassword);
                    res.Add("message", "重新發送電子郵件成功");
                    res.Add("success", true);
                }
                else
                {
                    res.Add("message", "查無此眷屬，尚未建立眷屬資料。");
                    res.Add("success", false);
                }
            }
            else
            {
                res.Add("message", SimplConstants.NO_USER_MESSAGE);
                res.Add("success", false);
            }
            return res;
        }

        /// <summary>
        /// 重新發送邀請軍眷簡訊
        /// </summary>
        public async Task<Dictionary<string, object>> ResendFamilySms(ResendFamilyForm form)
        {
            var res = new Dictionary<string, object>();
            //會員資料
            var user = GetUser(form.ApiToken);
            if (user != null && user.Success && user.User != null)
            {
                var uf = await _userFamilyRepository.Query().Where(x => x.Id == form.Id).FirstOrDefaultAsync();
                if (uf != null)
                {
                    var familyUser = await _userRepository.Query().Where(x => x.Id == form.FamilyUserId).FirstOrDefaultAsync();
                    if (familyUser == null)
                    {
                        res.Add("message", "查無此會員，尚未建立眷屬會員資料。");
                        res.Add("success", false);
                        return res;
                    }

                    if (string.IsNullOrEmpty(uf.Phone))
                    {
                        res.Add("message", "眷屬資料沒有手機號碼。");
                        res.Add("success", false);
                        return res;
                    }
                    createMsgLogWithMsgTpye(true, uf.Email, uf.Phone, user, familyUser.MilitaryNumber, familyUser.MilitaryActivationPassword);
                    res.Add("message", "重新發送簡訊成功");
                    res.Add("success", true);
                }
                else
                {
                    res.Add("message", "查無此眷屬，尚未建立眷屬資料。");
                    res.Add("success", false);
                }
            }
            else
            {
                res.Add("message", SimplConstants.NO_USER_MESSAGE);
                res.Add("success", false);
            }
            return res;
        }
        #endregion

        #region 寫入Message 透過排程發送推播、簡訊、Email
        /// <summary>
        /// 客服提醒
        /// </summary>
        public bool CaseNotice(CaseNoticeForm form)
        {
            bool allowReturn = false;
            var CaseData = (from cases in _caserepository.Query()
                            where cases.CsNo == form.CsNo
                            join casereply in _casereplyrepository.Query() on cases.Id equals casereply.CS_CId
                            select new { Case = cases, CaseReply = casereply }).FirstOrDefault();

            if (CaseData != null)
            {
                bool isPush = form.IsPush;//true
                bool isSms = form.IsSms;//true
                bool isEmail = form.IsEmail;//true
                var config = _sendMessageConfigRepository.Query().Where(x => x.ConfigName.Equals(SimplConstants.CASE_NOTICE)).FirstOrDefault();
                if (config != null)
                {
                    isPush = config.IsPush;
                    isSms = config.IsSms;
                    isEmail = config.IsEmail;
                }
                var messageLog = new MessageSendLog
                {
                    Type = 2,
                    UserId = long.Parse(CaseData.Case.CustomerId),
                    Email = CaseData.Case.Email,
                    PhoneNumber = CaseData.Case.CellPhone,
                    IsPush = isPush,
                    IsSms = isSms,
                    IsEmail = isEmail,
                    IsRightNow = form.IsRightNow,
                    ScheduledDate = form.ScheduledDate,
                    CreatedOn = DateTime.Now,
                    AppNoticeUrl = $"/case/detail/{CaseData.CaseReply.CS_CId}",
                    ClickUrl = $"/case/detail/{CaseData.CaseReply.CS_CId}"
                };
                if (form.Class == 2)
                {
                    messageLog.Title = "客服案件訊息";
                    messageLog.Content = $"您的客服案件({form.CsNo})有新訊息";
                }
                else if (form.Class == 3)
                {
                    messageLog.Title = "客服案件結案";
                    messageLog.Content = $"您的客服案件({form.CsNo})已結案";
                }

                _messageSendLogRepository.Add(messageLog);
                _messageSendLogRepository.SaveChanges();
                allowReturn = true;
            }
            return allowReturn;
        }

        /// <summary>
        /// 代領人提醒通知
        /// </summary>
        public bool AgentNoticeReq(AgentForm form, User user)
        {
            bool allowReturn = false;

            var AgentUserInfo = _userRepository.Query().Where(x => x.Id == form.NickNameId).FirstOrDefault();
            //string AgentNickName = AgentUserInfo.Nickname;

            if (AgentUserInfo != null)
            {
                bool isPush = form.IsPush;//true
                bool isSms = form.IsSms;//true
                bool isEmail = form.IsEmail;//true
                var config = _sendMessageConfigRepository.Query().Where(x => x.ConfigName.Equals(SimplConstants.AGENT_NOTICE_REQ)).FirstOrDefault();
                if (config != null)
                {
                    isPush = config.IsPush;
                    isSms = config.IsSms;
                    isEmail = config.IsEmail;
                }
                var messageLog = new MessageSendLog
                {
                    Type = 2,
                    UserId = AgentUserInfo.Id,
                    Email = AgentUserInfo.Email,
                    PhoneNumber = AgentUserInfo.PhoneNumber,
                    IsPush = isPush,
                    IsSms = isSms,
                    IsEmail = isEmail,
                    IsRightNow = form.IsRightNow,
                    ScheduledDate = form.ScheduledDate,
                    CreatedOn = DateTime.Now,
                    AppNoticeUrl = "/member/agent",
                    ClickUrl = "/member/agent"
                };
                if (form.Class == 1)
                {
                    messageLog.Title = "設定代領人";
                    messageLog.Content = $"{user.Nickname}已設定您為代領人，請前往確認，謝謝！";
                }

                if (form.Class == 4)
                {
                    messageLog.Title = "取消設定代領人";
                    messageLog.Content = $"{user.Nickname}已取消設定您為代領人";
                }
                _messageSendLogRepository.Add(messageLog);
                _messageSendLogRepository.SaveChanges();
                allowReturn = true;
            }
            return allowReturn;
        }

        /// <summary>
        /// 代領人回覆通知
        /// </summary>
        public bool AgentNoticeResp(CustomForm form, User user)
        {
            bool allowReturn = false;

            var CustomerUserInfo = _userRepository.Query().Where(x => x.Id == form.NickNameId).FirstOrDefault();
            //string CustomerNickName = CustomerUserInfo.Nickname;

            if (CustomerUserInfo != null)
            {
                bool isPush = form.IsPush;//true
                bool isSms = form.IsSms;//true
                bool isEmail = form.IsEmail;//true
                var config = _sendMessageConfigRepository.Query().Where(x => x.ConfigName.Equals(SimplConstants.AGENT_NOTICE_RESP)).FirstOrDefault();
                if (config != null)
                {
                    isPush = config.IsPush;
                    isSms = config.IsSms;
                    isEmail = config.IsEmail;
                }
                var messageLog = new MessageSendLog
                {
                    Type = 2,
                    UserId = CustomerUserInfo.Id,
                    Email = CustomerUserInfo.Email,
                    PhoneNumber = CustomerUserInfo.PhoneNumber,
                    IsPush = isPush,
                    IsSms = isSms,
                    IsEmail = isEmail,
                    IsRightNow = form.IsRightNow,
                    ScheduledDate = form.ScheduledDate,
                    CreatedOn = DateTime.Now,
                    AppNoticeUrl = "/member/agent",
                    ClickUrl = "/member/agent",
                };

                if (form.Class == 2)
                {
                    messageLog.Title = "設定代領人回覆接受";
                    messageLog.Content = $"{user.Nickname}已接受成為代領人";
                }
                if (form.Class == 3)
                {
                    messageLog.Title = "設定代領人回覆拒絕";
                    messageLog.Content = $"{user.Nickname}已拒絕成為代領人";
                }

                _messageSendLogRepository.Add(messageLog);
                _messageSendLogRepository.SaveChanges();
                allowReturn = true;
            }
            return allowReturn;
        }
        #endregion

        #region 共用方法
        /// <summary>
        /// 產生API Token
        /// </summary>
        public async Task CreateApiToken(ApiToken apiToken)
        {
            using (var transaction = _apiTokenRepository.BeginTransaction())
            {
                _apiTokenRepository.Add(apiToken);
                await _apiTokenRepository.SaveChangesAsync();

                transaction.Commit();
            }
        }

        /// <summary>
        /// 依官士兵個人代碼查詢使用者
        /// </summary>
        public User GetByMilitaryNumber(string militaryNumber)
        {
            return _userRepository.Query().Where(r => !string.IsNullOrEmpty(r.MilitaryNumber) && string.Equals(r.MilitaryNumber, militaryNumber)).FirstOrDefault();
        }

        /// <summary>
        /// 轉換編碼
        /// </summary>
        public static string ConvertBIG5(string strInput)
        {
            byte[] strut8 = System.Text.Encoding.Unicode.GetBytes(strInput);
            byte[] strbig5 = System.Text.Encoding.Convert(System.Text.Encoding.Unicode, System.Text.Encoding.Default, strut8);
            return System.Text.Encoding.Default.GetString(strbig5);
        }

        /// <summary>
        /// 驗證Email格式
        /// </summary>
        private bool IsValidEmail(string email)
        {
            var trimmedEmail = email.Trim();
            if (trimmedEmail.EndsWith("."))
            {
                return false;
            }
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == trimmedEmail;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// 產生隨機亂數字串
        /// </summary>
        private string getRStringWithResultType(bool isForUserPw, int len)
        {
            var engMap = new Dictionary<int, string>
            {
                { 1, "A" },
                { 2, "B" },
                { 3, "C" },
                { 4, "D" },
                { 5, "E" },
                { 6, "F" },
                { 7, "G" },
                { 8, "H" },
                { 9, "I" },
                { 10, "J" },
                { 11, "K" },
                { 12, "L" },
                { 13, "M" },
                { 14, "N" },
                { 15, "O" },
                { 16, "P" },
                { 17, "Q" },
                { 18, "R" },
                { 19, "S" },
                { 20, "T" },
                { 21, "U" },
                { 22, "V" },
                { 23, "W" },
                { 24, "X" },
                { 25, "Y" },
                { 26, "Z" }
            };

            StringBuilder result = new StringBuilder();
            if (!isForUserPw)
            {
                Random rndEng = new Random();
                result.Append(engMap[rndEng.Next(1, 26)]).Append(engMap[rndEng.Next(1, 26)]);
            }

            Random rnd = new Random();
            for (int i = 0; i < len; i++)
            {
                result.Append(rnd.Next(0, 9));
            }

            return result.ToString();
        }

        /// <summary>
        /// 產生軍眷邀請簡訊
        /// </summary>
        private void createMsgLogWithMsgTpye(bool isForSms, string email, string phone, GetUserForm inviteSourceUser, string code, string pw)
        {
            var messageLog = new MessageSendLog
            {
                Type = 2,
                Email = email,
                PhoneNumber = phone,
                UserId = inviteSourceUser.User.Id,
                IsPush = false,
                IsSms = isForSms,
                IsEmail = !isForSms,
                IsHtml = false,
                IsRightNow = true,
                ScheduledDate = DateTime.Now,
                CreatedOn = DateTime.Now,
                AppNoticeUrl = string.Empty,
                ClickUrl = string.Empty,
                Title = $"[{SimplConstants.EC_SYSTEM_NAME}]{inviteSourceUser.User.Nickname}邀請您加入陸軍服裝供售站",
                Content = isForSms ? $"{inviteSourceUser.User.Nickname}邀請您下載陸軍服裝供售站APP連結:\nhttps://airforce.workinghouse.com.tw/appl/\n代碼{code}密碼{pw}" :
                                    $"<div>您好！{inviteSourceUser.User.Nickname}邀請您加入陸軍服裝供售站，一同享受獨家優惠！<br>個人代碼：{code}<br>開通密碼：{pw}<br>" +
                                        $"密碼將於{DateTime.Now.Year - 1911}/12/31後失效，敬請盡快至APP商店下載「國軍服裝供售站（陸軍）」 APP並註冊。<br><a href=\"https://airforce.workinghouse.com.tw/appl/\">下載連結</a><br>"
            };
            _messageSendLogRepository.Add(messageLog);
            _messageSendLogRepository.SaveChanges();
        }

        /// <summary>
        /// 依簡訊王回傳代碼找到對應錯誤說明，寫入記錄檔
        /// </summary>
        public Dictionary<string, object> KmsgidLogger(string kmsgid)
        {
            _logger.LogInformation($"KmsgidLogger CP, before kmsgid：{kmsgid}");
            Dictionary<int, string> dict = new Dictionary<int, string>() {
                { -1, "CGI string error，系統維護中或其他錯誤，帶入的參數異常，伺服器異常"},
                { -2,"授權錯誤(帳號/密碼錯誤)"},
                { -4,"A Number違反規則 發送端 870短碼VCSN 設定異常"},
                { -5,"B Number違反規則 接收端 門號錯誤"},
                { -6,"Closed User 接收端的門號停話異常090 094 099 付費代號等"},
                { -20,"Schedule Time錯誤 預約時間錯誤 或時間已過"},
                { -21,"Valid Time錯誤 有效時間錯誤"},
                { -1000,"發送內容違反NCC規範"},
                { -59999,"帳務系統異常 簡訊無法扣款送出"},
                { -60002,"您帳戶中的點數不足"},
                { -60014,"該用戶已申請 拒收簡訊平台之簡訊 ( 2010 NCC新規)"},
                { -999949999,"境外IP限制(只接受台灣IP發送，欲申請過濾請洽簡訊王客服)"},
                { -999959999,"在12 小時內，相同容錯機制碼"},
                { -999969999,"同秒，同門號，同內容簡訊"},
                { -999979999,"鎖定來源IP"},
                { -999989999,"簡訊為空"},
                { 3,"無法投遞，簡訊無法送達對方"},
                { 12,"拒收簡訊，該用戶無法接受簡訊"},
                { 41,"發送內容違反NCC規範"},
                { 43,"無法投遞，該用戶號碼為空號"},
                { 48,"拒收廣告，該用戶要求拒收企業簡訊"}
            };
            int code = 0;

            if (kmsgid.Contains("kmsgid="))
            {
                if (int.TryParse(kmsgid?.Replace("kmsgid=", ""), out code))
                {
                    return new Dictionary<string, object>() {
                        { "success", (code > 0 && !dict.ContainsKey(code)) },
                        { "kmsgid", code },
                        { "message", (dict.ContainsKey(code) ? dict[code] : string.Empty) }
                    };
                }
            }
            else
            {
                var statuscode = kmsgid.Split("statuscode=")[1].Split("AccountPoint=")[0];
                _logger.LogInformation($"KmsgidLogger CP, after statuscode：{statuscode}");
                if (int.TryParse(statuscode, out code))
                {
                    return new Dictionary<string, object>() {
                        { "success", (code > 0 && !dict.ContainsKey(code)) },
                        { "kmsgid", code },
                        { "message", (dict.ContainsKey(code) ? dict[code] : string.Empty) }
                    };
                }
            }

            return new Dictionary<string, object>() {
                { "success", false },
                { "kmsgid", code },
                { "message", "parse error" }
            };
        }
        #endregion

        private void UpdatetMilitaryPoints(ref User u, string type, int adjustmentPoints, ref int originalPoints, ref int resultPoints)
        {
            string execDesc = "人員異動資料匯入-點數異動";
            bool checkVersion = default;
            long userId = u.Id;
            DateTimeOffset now = DateTimeOffset.Now;
            while (!checkVersion)
            {
                _dbcontext.Entry(u).State = EntityState.Detached;
                u = _dbcontext.Users.Find(userId);
                int currentMilitaryPointVersion = u.MilitaryPointVersion;
                originalPoints = u.AvailableMilitaryPoints ?? 0;
                _logger.LogInformation($"{execDesc}-Version:{currentMilitaryPointVersion}");
                // 點數退還後，user點數(type : PAUSE(暫停點數)、RETURN(歸還點數)、EDIT(資料異動) )
                if (type.Equals(SimplConstants.EDIT_TYPE_PAUSE, StringComparison.OrdinalIgnoreCase))
                {
                    resultPoints = 0;
                }
                else if (type.Equals(SimplConstants.EDIT_TYPE_RETURN, StringComparison.OrdinalIgnoreCase))
                {
                    resultPoints = originalPoints + adjustmentPoints;
                }
                else if (type.Equals(SimplConstants.EDIT_TYPE_EDIT, StringComparison.OrdinalIgnoreCase))
                {
                    resultPoints = originalPoints + adjustmentPoints;
                    if (resultPoints < 0)
                    {
                        resultPoints = 0;
                    }
                }
                else if (type.Equals(SimplConstants.EDIT_TYPE_RETIRE, StringComparison.OrdinalIgnoreCase))
                {
                    resultPoints = 0;
                }
                else if (type.Equals(SimplConstants.EDIT_TYPE_CANCEL_RETIRE, StringComparison.OrdinalIgnoreCase))
                {
                    resultPoints = originalPoints + adjustmentPoints;
                }
                else if (type.Equals(SimplConstants.EDIT_TYPE_MP_INC, StringComparison.OrdinalIgnoreCase))
                {
                    resultPoints = originalPoints + adjustmentPoints;
                }
                else if (type.Equals(SimplConstants.EDIT_TYPE_MP_DEC, StringComparison.OrdinalIgnoreCase))
                {
                    resultPoints = originalPoints + adjustmentPoints;
                    if (resultPoints < 0)
                    {
                        resultPoints = 0;
                    }
                }
                _logger.LogInformation($"{execDesc}-開始更新使用者公費點數, originalPoints:{originalPoints}");
                object[] paramItems = new object[]
                {
                            new SqlParameter("@militaryPointVersion", currentMilitaryPointVersion),
                            new SqlParameter("@userId", userId),
                            new SqlParameter("@resultPoints", resultPoints),
                            new SqlParameter("@newMilitaryPointVersion", currentMilitaryPointVersion +1),
                            new SqlParameter("@now", now),
                            new SqlParameter("@originalPoints", originalPoints)
                };
                int execResult = _context.Database.ExecuteSqlRaw(
                        "update Core_User set AvailableMilitaryPoints = @resultPoints,MilitaryPointVersion = @newMilitaryPointVersion, LatestUpdatedOn = @now where MilitaryPointVersion = @militaryPointVersion and id = @userId and AvailableMilitaryPoints = @originalPoints"
                        , paramItems);
                _logger.LogInformation($"{execDesc}確認點，當前交易版本{currentMilitaryPointVersion}，更新筆數:{execResult}");
                if (execResult != 0)
                {
                    checkVersion = true;
                    _logger.LogInformation($"{execDesc}-結束更新使用者公費點數");
                }
            }
        }

        /// <summary>
        /// 發放點數通知
        /// </summary>
        /// <param name="form"></param>
        /// <returns></returns>
        private void MilitaryNotice(List<MilitaryNoticeForm> militaryNoticeList)
        {
            DateTime now = DateTime.Now;
            int rocYear = now.Year - 1911;
            List<MessageSendLog> messageSendLogList = new List<MessageSendLog>();
            foreach (var form in militaryNoticeList)
            {
                string execDesc = "寫入推播";
                _logger.LogInformation($"{execDesc}開始；參數:{JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");

                var user = _userRepository.Query().Where(x => x.Id == form.UserId).FirstOrDefault();

                bool isPush = form.IsPush;//true
                bool isSms = form.IsSms;//false
                bool isEmail = form.IsEmail;//false
                var config = _sendMessageConfigRepository.Query().Where(x => x.ConfigName.Equals(SimplConstants.MILITARY_NOTICE)).FirstOrDefault();
                if (config != null)
                {
                    isPush = config.IsPush;
                    isSms = config.IsSms;
                    isEmail = config.IsEmail;
                }
                var messageLog = new MessageSendLog
                {
                    Type = 2,
                    Email = user.Email,
                    PhoneNumber = user.PhoneNumber,
                    UserId = user.Id,
                    IsPush = isPush,
                    IsSms = isSms,
                    IsEmail = isEmail,
                    IsRightNow = form.IsRightNow,
                    ScheduledDate = form.ScheduledDate,
                    CreatedOn = now,
                };
                _logger.LogInformation($"{execDesc}確認點；form.Class :{form.Class}");
                switch (form.Class)
                {
                    case 1:
                        messageLog.Title = $"[{SimplConstants.EC_SYSTEM_NAME}]{rocYear}年度核配點數增加通知";
                        messageLog.Content = $"敬愛的{user.Nickname}袍澤您好，{form.Content}，" +
                            $"因您的退伍日期為{(form.DischargeTime.Value.Year - 1911)}年{form.DischargeTime:MM}月{form.DischargeTime:dd}日，此年度核配點數之使用期限為{(form.DischargeTime.Value.Year - 1911)}年{form.DischargeTime:MM}月{form.DischargeTime:dd}日，祝您購物愉快。{SimplConstants.EC_SYSTEM_NAME}敬上，客服電話：0809-095-008。";
                        break;
                    case 2:
                        messageLog.Title = $"[{SimplConstants.EC_SYSTEM_NAME}]{rocYear}年度核配點數增加通知";
                        messageLog.Content = $"敬愛的{user.Nickname}袍澤您好，{form.Content}，此年度核配點數之使用期限為{rocYear}年12月31日，祝您購物愉快。{SimplConstants.EC_SYSTEM_NAME}敬上，客服電話：0809-095-008。";
                        break;
                }
                if (!string.IsNullOrEmpty(messageLog.Title) && !string.IsNullOrEmpty(messageLog.Content))
                {
                    messageSendLogList.Add(messageLog);
                    _logger.LogInformation($"{execDesc} End；messageLog :{JsonConvert.SerializeObject(messageLog, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
                }
            }
            if (messageSendLogList != null && messageSendLogList.Count() != 0)
            {
                _messageSendLogRepository.AddRange(messageSendLogList);
                _messageSendLogRepository.SaveChanges();
            }
        }

        private UserRemark SetUserRemark(long userId, string content, string type, long createdBy, DateTime now)
        {
            return new UserRemark
            {
                UserId = userId,
                Content = content,
                Type = type,
                CreatedById = createdBy,
                CreatedOn = now
            };
        }
        private (int, int) CalculateUserMilitaryPoints(User u, DateTime now, Dictionary<string,Dictionary<int,int>> typePointsDict)
        {
            // 計算任官年資
            int verifySeniorityYear = 0;
            // 換算應發點數
            int verifyMilitaryPoint = 0;

            DateTime? seniorityDate = u.SoldierDate != null ?
            u.SoldierDate : (u.SergeantDate != null ?
            u.SergeantDate : (u.OfficerDate != null ? u.OfficerDate : u.CommissioningDate));

            //_logger.LogInformation($"{execDesc}確認點，使用者:{militaryUser.Id}確認是否要發放任官滿年資點數");
            for (int y = 3; y > 0; y--)
            {
                var verifySeniorityDate = Convert.ToDateTime(seniorityDate).AddYears(y).Date;
                //_logger.LogInformation($"{execDesc}確認點，使用者:{militaryUser.Id}第{y}年日期:{verifySeniorityDate}");
                if (now >= verifySeniorityDate)
                {
                    verifySeniorityYear = y;
                    verifyMilitaryPoint = typePointsDict.TryGetValue(u.MemberType.ToString(), out var typeOne) && typeOne.TryGetValue(y, out int points) ? points : 0; ;
                    break;
                }
            }
            // 查詢發點紀錄，計算使用者當年的實發點數(10,12,15,16)
            List<string> mpTypeGiveList = new List<string>
            {
            SimplConstants.MP_TYPE_YEAR_GIVE, SimplConstants.MP_TYPE_MEET_SENIORITY, SimplConstants.MP_TYPE_REGISTER_GIVE,SimplConstants.MP_TYPE_SPECIAL_CASE
            };
            var currYearGetPointList = _MilitaryPointsAdjustmentRecordRepository.Query()
                .Where(x => x.CustomerNo == Convert.ToString(u.Id) && x.PointsYear == now.Year && mpTypeGiveList.Contains(x.AdjustmentSource))
                .OrderByDescending(x => x.AdjustmentTime)
                .ToList();

            int oriRealGivePoint = 0;
            if (currYearGetPointList != null && currYearGetPointList.Count() != 0)
            {
                foreach (var record in currYearGetPointList)
                {
                    oriRealGivePoint += record.AdjustmentPoints * (record.IsAdd ? 1 : -1);
                }
            }
            int diffPoint = verifyMilitaryPoint - oriRealGivePoint;
            _logger.LogInformation($"使用者:{u.MilitaryNumber},應發點數:{verifyMilitaryPoint},實發點數:{oriRealGivePoint},點數差距:{diffPoint}");

            return (diffPoint, verifySeniorityYear);
        }

        private (int, int) CalculateUserMilitaryPointsNew(User u, DateTime now, Dictionary<int, int> typePointsDict)
        {
            // 計算任官年資
            int verifySeniorityYear = 0;
            // 換算應發點數
            int verifyMilitaryPoint = 0;
            // 實發點數
            int oriRealGivePoint = 0;
            // 點數差距
            int diffPoint = 0;
            // 查詢發點紀錄，計算使用者當年的實發點數(10,12,15,16)
            List<string> mpTypeGiveList = new List<string> 
            { SimplConstants.MP_TYPE_YEAR_GIVE, SimplConstants.MP_TYPE_MEET_SENIORITY, SimplConstants.MP_TYPE_REGISTER_GIVE,SimplConstants.MP_TYPE_SPECIAL_CASE };
            
            var currYearGetPointList = _MilitaryPointsAdjustmentRecordRepository.Query()
                    .Where(x => x.CustomerNo == Convert.ToString(u.Id) && x.PointsYear == now.Year && mpTypeGiveList.Contains(x.AdjustmentSource))
                    .OrderByDescending(x => x.AdjustmentTime)
                    .ToList();
            
            if (currYearGetPointList != null && currYearGetPointList.Count() != 0)
            {
                foreach (var record in currYearGetPointList)
                {
                    oriRealGivePoint += record.AdjustmentPoints * (record.IsAdd ? 1 : -1);
                }
            }
            if (u.IsInstructor)
            {
                verifyMilitaryPoint = SimplConstants.MP_INSTRUCTOR;
                diffPoint =  verifyMilitaryPoint - oriRealGivePoint;
                _logger.LogInformation($"使用者:{u.MilitaryNumber},應發點數:{verifyMilitaryPoint},實發點數:{oriRealGivePoint},點數差距:{diffPoint}");
            }
            else
            {
                DateTime? seniorityDate = u.SoldierDate != null ?
                    u.SoldierDate : (u.SergeantDate != null ?
                    u.SergeantDate : (u.OfficerDate != null ? u.OfficerDate : u.CommissioningDate));

                //_logger.LogInformation($"{execDesc}確認點，使用者:{militaryUser.Id}確認是否要發放任官滿年資點數");
                for (int y = 3; y > 0; y--)
                {
                    var verifySeniorityDate = Convert.ToDateTime(seniorityDate).AddYears(y).Date;
                    //_logger.LogInformation($"{execDesc}確認點，使用者:{militaryUser.Id}第{y}年日期:{verifySeniorityDate}");
                    if (now >= verifySeniorityDate)
                    {
                        verifySeniorityYear = y;
                        verifyMilitaryPoint = typePointsDict.TryGetValue(y, out int points) ? points : 0 ;
                        break;
                    }
                }
                diffPoint = verifyMilitaryPoint - oriRealGivePoint;
                _logger.LogInformation($"使用者:{u.MilitaryNumber},應發點數:{verifyMilitaryPoint},實發點數:{oriRealGivePoint},點數差距:{diffPoint}");
            }

            return (diffPoint, verifySeniorityYear);
        }

        private async Task<int> LogAndSaveSuccess(User u, string phoneNumber, string message, string messageId = null)
        {
            _logger.LogInformation($"發送簡訊驗證碼 成功");

            var messageLog = new MessageSendLog
            {
                Type = 2,
                Email = u.Email,
                PhoneNumber = phoneNumber,
                UserId = u.Id,
                IsPush = false,
                IsSms = true,
                IsEmail = false,
                IsRightNow = true,
                ScheduledDate = DateTime.Now,
                CreatedOn = DateTime.Now,
                SmsSendTime = DateTime.Now,
                AppNoticeUrl = string.Empty,
                ClickUrl = string.Empty,
                Title = $"[{SimplConstants.EC_SYSTEM_NAME}]發送驗證碼",
                Content = message,
            };

            _messageSendLogRepository.Add(messageLog);
            _messageSendLogRepository.SaveChanges();

            if (messageId != null)
            {
                var sss = new SendSmsStatus
                {
                    MessageSendLogId = messageLog.Id,
                    MessageId = messageId,
                    DestAddress = phoneNumber,
                    CreatedOn = DateTime.Now
                };

                _sendSmsStatusRepository.Add(sss);
                _sendSmsStatusRepository.SaveChanges();
            }
            return 0;
        }

        public async Task ScheduleSendSms(List<MessageSendLog> entityList, string urlFmt, DateTime currDateTime)
        {
            string LOG_MSG_PREFIX = "發送系統簡訊";
            foreach (MessageSendLog o in entityList)
            {
                string phoneNo = (o.PhoneNumber?.Trim() ?? string.Empty);
                string content = (o.Content?.Trim() ?? string.Empty);
                if (string.IsNullOrEmpty(phoneNo) || string.IsNullOrEmpty(content)) { continue; }

                long id = o.Id;
                try
                {
                    using HttpClient client = new HttpClient();
                    HttpResponseMessage response = await client.GetAsync(string.Format(urlFmt, phoneNo, HttpUtility.UrlEncode(Encoding.Default.GetString(Encoding.Convert(Encoding.Unicode, Encoding.Default, Encoding.Unicode.GetBytes(content))), Encoding.GetEncoding("big5"))));
                    string res = await response.Content.ReadAsStringAsync();
                    Dictionary<string, object> dict = KmsgidLogger(res);
                    bool success = (response.IsSuccessStatusCode && (dict != null && string.Equals("true", dict["success"].ToString(), StringComparison.OrdinalIgnoreCase)));
                    if (success)
                    {
                        o.SmsSendTime = currDateTime;
                        await _messageSendLogRepository.SaveChangesAsync();
                    }
                    else
                    {
                        o.IsCancel = true;
                        o.SmsSendTime = currDateTime;
                        o.ErrorMessage = dict != null && dict["message"] != null ? dict["message"].ToString() : null;
                        await _messageSendLogRepository.SaveChangesAsync();
                    }

                    List<int> list3 = new List<int>();
                    list3.Add(-1);
                    list3.Add(-59999);
                    list3.Add(-60002);

                    int kid = 0;
                    if (dict != null && dict["kmsgid"] != null)
                    {
                        kid = (int)dict["kmsgid"];
                    }
                    //通知管理端
                    if (list3.Contains(kid))
                    {
                        string admins = SimplConstants.ADMIN_EMAIL;
                        var adminSplit = admins.Split(',');
                        List<MessageSendLog> mList = new List<MessageSendLog>();
                        foreach (string adminEmail in adminSplit)
                        {
                            var reportAdminMessageLog = new MessageSendLog
                            {
                                Type = 2,
                                Email = adminEmail,
                                PhoneNumber = null,
                                UserId = null,
                                IsPush = false,
                                IsSms = false,
                                IsEmail = true,
                                IsRightNow = true,
                                ScheduledDate = DateTime.Now,
                                CreatedOn = DateTime.Now,
                                AppNoticeUrl = string.Empty,
                                ClickUrl = string.Empty,
                                Title = $"[{SimplConstants.EC_SYSTEM_NAME}]通知管理端-簡訊王錯誤代碼{res}",
                                Content = $"{dict["message"]}",
                            };
                            mList.Add(reportAdminMessageLog);
                        }

                        _messageSendLogRepository.AddRange(mList);
                        await _messageSendLogRepository.SaveChangesAsync();
                    }
                    _logger.LogInformation("{LOG_MSG_PREFIX}{rs}，Id：{id}，Res：{res}。", LOG_MSG_PREFIX, (success ? "成功" : "失敗"), id, (res + "，" + dict?["message"]));
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "{LOG_MSG_PREFIX}異常，Id：{id}。", LOG_MSG_PREFIX, id);
                }
            }

        }

        public async Task ScheduleSendSmsMPush(List<MessageSendLog> entityList, string urlFmt, DateTime currDateTime)
        {
            string LOG_MSG_PREFIX = "發送系統簡訊";
            using HttpClient client = new HttpClient();
            foreach (MessageSendLog o in entityList)
            {
                string phoneNo = (o.PhoneNumber?.Trim() ?? string.Empty);
                string message = (o.Content?.Trim() ?? string.Empty);
                if (string.IsNullOrEmpty(phoneNo) || string.IsNullOrEmpty(message)) { continue; }

                long id = o.Id;

                string base64Message = Convert.ToBase64String(Encoding.UTF8.GetBytes(message));
                //_logger.LogInformation($"{LOG_MSG_PREFIX}CP,簡訊內容：{base64Message}");

                string reqXml = new XDocument(
                        new XElement("SmsSubmitReq",
                        new XElement("SysId", SimplConstants.MPUSH_SYSID),
                        new XElement("SrcAddress", SimplConstants.MPUSH_SOURCE_ADDRESS),
                        new XElement("DestAddress", phoneNo),
                        new XElement("SmsBody", base64Message),
                        new XElement("LongSmsFlag", "true")
                    )
                ).ToString();
                try
                {
                    var content = new StringContent("xml=" + HttpUtility.UrlEncode(reqXml), Encoding.UTF8, "application/x-www-form-urlencoded");
                    HttpResponseMessage response = await client.PostAsync(SimplConstants.MPUSH_SERVICE_URL, content);
                    _logger.LogInformation($"response:{response}");
                    string respXml = await response.Content.ReadAsStringAsync();
                    XDocument xmlDoc = XDocument.Parse(respXml);
                    // 取得 ResultCode 和 ResultText
                    string resultCode = xmlDoc.Root.Element("ResultCode")?.Value;
                    string resultText = xmlDoc.Root.Element("ResultText")?.Value;
                    string messageId = xmlDoc.Root.Element("MessageId")?.Value;
                    _logger.LogInformation($"Send SMS via FET ResultCode: {resultCode}, ResultText: {resultText}, MessageId: {messageId ?? ""}");
                    Dictionary<string, object> dict = MPushResultCode(resultCode);
                    bool success = response.IsSuccessStatusCode && !string.IsNullOrEmpty(resultCode) && resultCode.Equals("00000");
                    if (success)
                    {
                        //_logger.LogInformation($"{LOG_MSG_PREFIX}成功");
                        o.SmsSendTime = currDateTime;
                        SendSmsStatus sss = new SendSmsStatus
                        {
                            MessageSendLogId = id,
                            MessageId = messageId,
                            DestAddress = phoneNo,
                            CreatedOn = DateTime.Now
                        };
                        _sendSmsStatusRepository.Add(sss);
                        _sendSmsStatusRepository.SaveChanges();
                    }
                    else
                    {
                        o.IsCancel = true;
                        o.SmsSendTime = currDateTime;
                        o.ErrorMessage = resultText;
                        await _messageSendLogRepository.SaveChangesAsync();
                        _logger.LogInformation($"{LOG_MSG_PREFIX}失敗，錯誤訊息:{resultText}");

                        if (!string.IsNullOrEmpty(resultCode))
                        {
                            List<string> list = new List<string> { "00260", "00290", "00210" };
                            if (list.Contains(resultCode))
                            {
                                string admins = SimplConstants.ADMIN_EMAIL;
                                var adminSplit = admins.Split(',');
                                List<MessageSendLog> mList = new List<MessageSendLog>();
                                foreach (string adminEmail in adminSplit)
                                {
                                    var reportAdminMessageLog = new MessageSendLog
                                    {
                                        Type = 2,
                                        Email = adminEmail,
                                        PhoneNumber = null,
                                        UserId = null,
                                        IsPush = false,
                                        IsSms = false,
                                        IsEmail = true,
                                        IsRightNow = true,
                                        ScheduledDate = DateTime.Now,
                                        CreatedOn = DateTime.Now,
                                        AppNoticeUrl = string.Empty,
                                        ClickUrl = string.Empty,
                                        Title = $"[{SimplConstants.EC_SYSTEM_NAME}]通知管理端-遠傳MPush錯誤代碼{resultCode}",
                                        Content = $"{dict["message"]}",
                                    };
                                    mList.Add(reportAdminMessageLog);
                                }
                                _messageSendLogRepository.AddRange(mList);
                                await _messageSendLogRepository.SaveChangesAsync();
                            }
                        }
                    }
                    _logger.LogInformation("{LOG_MSG_PREFIX}{rs}，Id：{id}，Res：{res}。", LOG_MSG_PREFIX, (success ? "成功" : "失敗"), id, resultText);
                }
                catch(Exception ex)
                {
                    _logger.LogError(ex, "{LOG_MSG_PREFIX}異常，Id：{id}。", LOG_MSG_PREFIX, id);
                }
            }
        }

        public Dictionary<string, object> MPushResultCode(string resultCode)
        {
            _logger.LogInformation($"MPushResultCode：{resultCode}");
            Dictionary<string, string> dict = new Dictionary<string, string>() {
                 { "00030","SysId not Found."},
                 { "00060","Invalid SrcAddress."},
                 { "00070","Invalid DestAddress."},
                 { "00080","Invalid Base64 String."},
                 { "00210","SrcAddress doesn’t belong to the account."},
                 { "00240","Service unavailable."},
                 { "00260","Not enough quota to send request."},
                 { "00290","Your account is no longer active."},
                 { "00410","Invalid login account."},
                 { "00750","Service is not ready."},
                 { "00760","Request timeout."},
                 { "00770","Too many connections."},
            };
            return new Dictionary<string, object>() {
                { "success", (!string.IsNullOrEmpty(resultCode) && dict.ContainsKey(resultCode)) },
                { "kmsgid", resultCode },
                { "message", (dict.ContainsKey(resultCode) ? dict[resultCode] : string.Empty) }
            };
        }

        public async Task QuerySmsMPushByMsl()
        {
            string execDesc = "查詢簡訊發送DR";
            try
            {
                _logger.LogInformation($"{execDesc}開始");

                string url = SimplConstants.MPUSH_QUERYDR_URL;
                List<SendSmsStatus> sssList = await _sendSmsStatusRepository.Query().Where(x => string.IsNullOrEmpty(x.DeliveryStatus)).OrderBy(x => x.Id).Take(500).ToListAsync();
                sssList.ForEach(x => x.DeliveryStatus = "query");
                _sendSmsStatusRepository.SaveChanges();

                using HttpClient client = new HttpClient();
                foreach(var sss in sssList)
                {
                    //_logger.LogInformation($"手機號碼：{sss.DestAddress},作業編號:{sss.MessageId ?? ""}");
                    string reqXml = new XDocument(
                        new XElement("SmsQueryDrReq",
                        new XElement("SysId", SimplConstants.MPUSH_SYSID),
                        new XElement("MessageId", sss.MessageId),
                        new XElement("DestAddress", sss.DestAddress)
                        )
                    ).ToString();

                    var content = new StringContent("xml=" + HttpUtility.UrlEncode(reqXml), Encoding.UTF8, "application/x-www-form-urlencoded");
                    HttpResponseMessage response = await client.PostAsync(url, content);
                    if (response != null)
                    {
                        string respXml = await response.Content.ReadAsStringAsync();
                        //_logger.LogInformation($"response:{respXml}");
                        XDocument xmlDoc = XDocument.Parse(respXml);

                        string resultCode = xmlDoc.Root.Element("ResultCode")?.Value;
                        string resultText = xmlDoc.Root.Element("ResultText")?.Value;
                        if (response.IsSuccessStatusCode && !string.IsNullOrEmpty(resultCode))
                        {
                            sss.ResultCode = resultCode;
                            sss.ResultText = resultText;
                            if (resultCode.Equals("00000"))
                            {
                                var receipts = xmlDoc.Descendants("Receipt")
                                .Select(r => new
                                {
                                    MessageId = (string)r.Element("MessageId"),
                                    DestAddress = (string)r.Element("DestAddress"),
                                    DeliveryStatus = (string)r.Element("DeliveryStatus"),
                                    SubmitDate = (string)r.Element("SubmitDate"),
                                    DoneDate = (string)r.Element("DoneDate"),
                                    RetrieveDate = (string)r.Element("RetrieveDate"),
                                    Seq = (string)r.Element("Seq"),
                                    ErrorCode = (string)r.Element("ErrorCode")
                                }).ToList();

                                if (receipts.Count > 0)
                                {
                                    int count = 1;
                                    foreach (var rec in receipts)
                                    {
                                        if (count == 1)
                                        {
                                            sss.DeliveryStatus = rec.DeliveryStatus;
                                            sss.SubmitDate = rec.SubmitDate != null ? DateTime.ParseExact("20" + rec.SubmitDate, "yyyyMMddHHmmss", null) : (DateTime?)null;
                                            sss.DoneDate = rec.DoneDate != null ? DateTime.ParseExact("20" + rec.DoneDate, "yyyyMMddHHmmss", null) : (DateTime?)null;
                                            sss.RetrieveDate = rec.RetrieveDate != null ? DateTime.ParseExact("20" + rec.RetrieveDate, "yyyyMMddHHmmss", null) : (DateTime?)null;
                                            sss.Seq = rec.Seq;
                                            sss.ErrorCode = rec.ErrorCode;
                                            sss.LatestUpdatedOn = DateTime.Now;
                                        }
                                        else
                                        {
                                            var newSss = new SendSmsStatus
                                            {
                                                MessageSendLogId = sss.MessageSendLogId,
                                                MessageId = sss.MessageId,
                                                DestAddress = sss.DestAddress,
                                                ResultCode = resultCode,
                                                ResultText = resultText,
                                                DeliveryStatus = rec.DeliveryStatus,
                                                SubmitDate = rec.SubmitDate != null ? DateTime.ParseExact("20" + rec.SubmitDate, "yyyyMMddHHmmss", null) : (DateTime?)null,
                                                DoneDate = rec.DoneDate != null ? DateTime.ParseExact("20" + rec.DoneDate, "yyyyMMddHHmmss", null) : (DateTime?)null,
                                                RetrieveDate = rec.RetrieveDate != null ? DateTime.ParseExact("20" + rec.RetrieveDate, "yyyyMMddHHmmss", null) : (DateTime?)null,
                                                Seq = rec.Seq,
                                                ErrorCode = rec.ErrorCode,
                                                CreatedOn = DateTime.Now,
                                                LatestUpdatedOn = DateTime.Now
                                            };
                                            _sendSmsStatusRepository.Add(newSss);
                                        }
                                        count++;
                                    }
                                }
                            }
                            else if (resultCode.Equals("00400"))
                            {
                                sss.DeliveryStatus = null;
                            }
                        }
                    }
                    else
                    {
                        _logger.LogInformation($"未收到回應。");
                    }
                }
                _sendSmsStatusRepository.SaveChanges();
                _logger.LogInformation($"{execDesc}結束");
            }
            catch (Exception ex)
            {
                _logger.LogError($"{execDesc}發生錯誤,{ex.Message}");
            }
        }

        public async Task ReQuerySmsMPushByMsl()
        {
            string execDesc = "重新查詢簡訊發送DR";
            try
            {
                _logger.LogInformation($"{execDesc}開始");

                string url = SimplConstants.MPUSH_QUERYDR_URL;
                List<string> reStatus = new List<string> { "submitted", "enroute", "accepted", "query" };
                List<SendSmsStatus> sssList = await _sendSmsStatusRepository.Query().Where(x => reStatus.Contains(x.DeliveryStatus)).OrderByDescending(x => x.Id).Take(500).ToListAsync();
                _logger.LogInformation($"{execDesc}數量:{sssList.Count}");
                sssList.ForEach(x => x.DeliveryStatus = "requery");
                _sendSmsStatusRepository.SaveChanges();

                using HttpClient client = new HttpClient();
                foreach (var sss in sssList)
                {
                    //_logger.LogInformation($"手機號碼：{sss.DestAddress},作業編號:{sss.MessageId ?? ""}");
                    string reqXml = new XDocument(
                        new XElement("SmsQueryDrReq",
                        new XElement("SysId", SimplConstants.MPUSH_SYSID),
                        new XElement("MessageId", sss.MessageId),
                        new XElement("DestAddress", sss.DestAddress)
                        )
                    ).ToString();

                    var content = new StringContent("xml=" + HttpUtility.UrlEncode(reqXml), Encoding.UTF8, "application/x-www-form-urlencoded");
                    HttpResponseMessage response = await client.PostAsync(url, content);
                    if (response != null)
                    {
                        string respXml = await response.Content.ReadAsStringAsync();
                        //_logger.LogInformation($"response:{respXml}");
                        XDocument xmlDoc = XDocument.Parse(respXml);

                        string resultCode = xmlDoc.Root.Element("ResultCode")?.Value;
                        string resultText = xmlDoc.Root.Element("ResultText")?.Value;
                        if (response.IsSuccessStatusCode && !string.IsNullOrEmpty(resultCode))
                        {
                            sss.ResultCode = resultCode;
                            sss.ResultText = resultText;
                            if (resultCode.Equals("00000"))
                            {
                                var receipts = xmlDoc.Descendants("Receipt")
                                .Select(r => new
                                {
                                    MessageId = (string)r.Element("MessageId"),
                                    DestAddress = (string)r.Element("DestAddress"),
                                    DeliveryStatus = (string)r.Element("DeliveryStatus"),
                                    SubmitDate = (string)r.Element("SubmitDate"),
                                    DoneDate = (string)r.Element("DoneDate"),
                                    RetrieveDate = (string)r.Element("RetrieveDate"),
                                    Seq = (string)r.Element("Seq"),
                                    ErrorCode = (string)r.Element("ErrorCode")
                                }).ToList();

                                if (receipts.Count > 0)
                                {
                                    int count = 1;
                                    foreach (var rec in receipts)
                                    {
                                        if (count == 1)
                                        {
                                            sss.DeliveryStatus = rec.DeliveryStatus;
                                            sss.SubmitDate = rec.SubmitDate != null ? DateTime.ParseExact("20" + rec.SubmitDate, "yyyyMMddHHmmss", null) : (DateTime?)null;
                                            sss.DoneDate = rec.DoneDate != null ? DateTime.ParseExact("20" + rec.DoneDate, "yyyyMMddHHmmss", null) : (DateTime?)null;
                                            sss.RetrieveDate = rec.RetrieveDate != null ? DateTime.ParseExact("20" + rec.RetrieveDate, "yyyyMMddHHmmss", null) : (DateTime?)null;
                                            sss.Seq = rec.Seq;
                                            sss.ErrorCode = rec.ErrorCode;
                                            sss.LatestUpdatedOn = DateTime.Now;
                                        }
                                        else
                                        {
                                            var newSss = new SendSmsStatus
                                            {
                                                MessageSendLogId = sss.MessageSendLogId,
                                                MessageId = sss.MessageId,
                                                DestAddress = sss.DestAddress,
                                                ResultCode = resultCode,
                                                ResultText = resultText,
                                                DeliveryStatus = rec.DeliveryStatus,
                                                SubmitDate = rec.SubmitDate != null ? DateTime.ParseExact("20" + rec.SubmitDate, "yyyyMMddHHmmss", null) : (DateTime?)null,
                                                DoneDate = rec.DoneDate != null ? DateTime.ParseExact("20" + rec.DoneDate, "yyyyMMddHHmmss", null) : (DateTime?)null,
                                                RetrieveDate = rec.RetrieveDate != null ? DateTime.ParseExact("20" + rec.RetrieveDate, "yyyyMMddHHmmss", null) : (DateTime?)null,
                                                Seq = rec.Seq,
                                                ErrorCode = rec.ErrorCode,
                                                CreatedOn = DateTime.Now,
                                                LatestUpdatedOn = DateTime.Now
                                            };
                                            _sendSmsStatusRepository.Add(newSss);
                                        }
                                        count++;
                                    }
                                }
                            }
                            else if (resultCode.Equals("00400"))
                            {
                                sss.DeliveryStatus = null;
                            }
                        }
                    }
                    else
                    {
                        _logger.LogInformation($"未收到回應。");
                    }
                }
                _sendSmsStatusRepository.SaveChanges();
                _logger.LogInformation($"{execDesc}結束");
            }
            catch (Exception ex)
            {
                _logger.LogError($"{execDesc}發生錯誤,{ex.Message}");
            }
        }

        #region FET MPush 相關(沒使用，先註解)
        //public async Task<int> SendSmsMPush(User u, string phoneNumber, string verificationCode, string checkCode)
        //{
        //    string execDesc = "發送簡訊驗證碼";
        //    _logger.LogInformation($"{execDesc}開始");
        //    _logger.LogInformation($"{execDesc}CP,手機號碼：{phoneNumber}");
        //    string message = "你的驗證碼：" + verificationCode + "\r\n驗證碼有效時間為10分鐘，逾時請重新取得驗證碼。";
        //    if (!string.IsNullOrWhiteSpace(checkCode))
        //    {
        //        message += "\r\nSMS：" + checkCode;
        //    }
        //    _logger.LogInformation($"{execDesc}CP,簡訊內容：{message}");

        //    string base64Message = Convert.ToBase64String(Encoding.UTF8.GetBytes(message));

        //    _logger.LogInformation($"{execDesc}CP,簡訊內容：{base64Message}");


        //    string reqXml = new XDocument(
        //            new XElement("SmsSubmitReq",
        //            new XElement("SysId", SimplConstants.MPUSH_SYSID),
        //            new XElement("SrcAddress", SimplConstants.MPUSH_SOURCE_ADDRESS),
        //            new XElement("DestAddress", phoneNumber),
        //            new XElement("SmsBody", base64Message),
        //            new XElement("LongSmsFlag", "true")
        //        )
        //    ).ToString();

        //    using HttpClient client = new HttpClient();
        //    var content = new StringContent("xml=" + HttpUtility.UrlEncode(reqXml), Encoding.UTF8, "application/x-www-form-urlencoded");
        //    HttpResponseMessage response = await client.PostAsync(SimplConstants.MPUSH_SERVICE_URL, content);
        //    if (response != null)
        //    {
        //        _logger.LogInformation($"response:{response}");
        //        string respXml = await response.Content.ReadAsStringAsync();
        //        XDocument xmlDoc = XDocument.Parse(respXml);
        //        // 取得 ResultCode 和 ResultText
        //        string resultCode = xmlDoc.Root.Element("ResultCode")?.Value;
        //        string resultText = xmlDoc.Root.Element("ResultText")?.Value;
        //        string messageId = xmlDoc.Root.Element("MessageId")?.Value;
        //        _logger.LogInformation($"Send SMS via FET ResultCode: {resultCode}, ResultText: {resultText}, MessageId: {messageId ?? ""}");
        //        if (resultCode.Equals("00000"))
        //        {

        //            _logger.LogInformation($"{execDesc}成功");

        //            var messageLog = new MessageSendLog
        //            {
        //                Type = 2,
        //                Email = u.Email,
        //                PhoneNumber = phoneNumber,
        //                UserId = u.Id,
        //                IsPush = false,
        //                IsSms = true,
        //                IsEmail = false,
        //                IsRightNow = true,
        //                ScheduledDate = DateTime.Now,
        //                CreatedOn = DateTime.Now,
        //                SmsSendTime = DateTime.Now,
        //                AppNoticeUrl = string.Empty,
        //                ClickUrl = string.Empty,
        //                Title = $"[{SimplConstants.EC_SYSTEM_NAME}]發送驗證碼",
        //                Content = message,
        //            };
        //            _messageSendLogRepository.Add(messageLog);
        //            _messageSendLogRepository.SaveChanges();

        //            SendSmsStatus sss = new SendSmsStatus
        //            {
        //                MessageSendLogId = messageLog.Id,
        //                MessageId = messageId,
        //                DestAddress = phoneNumber,
        //                CreatedOn = DateTime.Now
        //            };
        //            _sendSmsStatusRepository.Add(sss);
        //            _sendSmsStatusRepository.SaveChanges();

        //            return 0;
        //        }
        //        else
        //        {
        //            _logger.LogInformation($"{execDesc}失敗，錯誤訊息:{resultText}");

        //            return 1;
        //        }
        //    }
        //    else
        //    {
        //        _logger.LogInformation($"未收到回應。");
        //        return 2;
        //    }
        //}


        //public async Task querySmsMPush(SendSmsStatus sss)
        //{
        //    string execDesc = "查詢簡訊發送";
        //    try
        //    {
        //        string url = SimplConstants.MPUSH_QUERYDR_URL;
        //        _logger.LogInformation($"{execDesc}開始,手機號碼：{sss.DestAddress},作業編號:{sss.MessageId ?? ""}");

        //        string reqXml = new XDocument(
        //                new XElement("SmsQueryDrReq",
        //                new XElement("SysId", SimplConstants.MPUSH_SYSID),
        //                new XElement("MessageId", sss.MessageId),
        //                new XElement("DestAddress", sss.DestAddress)
        //            )
        //        ).ToString();

        //        using HttpClient client = new HttpClient();
        //        var content = new StringContent("xml=" + HttpUtility.UrlEncode(reqXml), Encoding.UTF8, "application/x-www-form-urlencoded");
        //        HttpResponseMessage response = await client.PostAsync(url, content);
        //        if (response != null)
        //        {
        //            string respXml = await response.Content.ReadAsStringAsync();
        //            _logger.LogInformation($"response:{respXml}");
        //            XDocument xmlDoc = XDocument.Parse(respXml);

        //            string resultCode = xmlDoc.Root.Element("ResultCode")?.Value;
        //            string resultText = xmlDoc.Root.Element("ResultText")?.Value;

        //            sss.ResultCode = resultCode;
        //            sss.ResultText = resultText;

        //            if (resultCode.Equals("00000"))
        //            {
        //                var receipts = xmlDoc.Descendants("Receipt")
        //                .Select(r => new
        //                {
        //                    MessageId = (string)r.Element("MessageId"),
        //                    DestAddress = (string)r.Element("DestAddress"),
        //                    DeliveryStatus = (string)r.Element("DeliveryStatus"),
        //                    SubmitDate = (string)r.Element("SubmitDate"),
        //                    DoneDate = (string)r.Element("DoneDate"),
        //                    RetrieveDate = (string)r.Element("RetrieveDate"),
        //                    Seq = (string)r.Element("Seq"),
        //                    ErrorCode = (string)r.Element("ErrorCode")
        //                }).ToList();

        //                if (receipts.Count > 0)
        //                {
        //                    int count = 1;
        //                    foreach (var rec in receipts)
        //                    {
        //                        if (count == 1)
        //                        {
        //                            sss.DeliveryStatus = rec.DeliveryStatus;
        //                            sss.SubmitDate = rec.SubmitDate != null ? DateTime.ParseExact("20" + rec.SubmitDate, "yyyyMMddHHmmss", null) : (DateTime?)null;
        //                            sss.DoneDate = rec.DoneDate != null ? DateTime.ParseExact("20" + rec.DoneDate, "yyyyMMddHHmmss", null) : (DateTime?)null;
        //                            sss.RetrieveDate = rec.RetrieveDate != null ? DateTime.ParseExact("20" + rec.RetrieveDate, "yyyyMMddHHmmss", null) : (DateTime?)null;
        //                            sss.Seq = rec.Seq;
        //                            sss.ErrorCode = rec.ErrorCode;
        //                            sss.LatestUpdatedOn = DateTime.Now;
        //                        }
        //                        else
        //                        {
        //                            var newSss = new SendSmsStatus
        //                            {
        //                                MessageSendLogId = sss.MessageSendLogId,
        //                                MessageId = sss.MessageId,
        //                                DestAddress = sss.DestAddress,
        //                                ResultCode = resultCode,
        //                                ResultText = resultText,
        //                                DeliveryStatus = rec.DeliveryStatus,
        //                                SubmitDate = rec.SubmitDate != null ? DateTime.ParseExact("20" + rec.SubmitDate, "yyyyMMddHHmmss", null) : (DateTime?)null,
        //                                DoneDate = rec.DoneDate != null ? DateTime.ParseExact("20" + rec.DoneDate, "yyyyMMddHHmmss", null) : (DateTime?)null,
        //                                RetrieveDate = rec.RetrieveDate != null ? DateTime.ParseExact("20" + rec.RetrieveDate, "yyyyMMddHHmmss", null) : (DateTime?)null,
        //                                Seq = rec.Seq,
        //                                ErrorCode = rec.ErrorCode,
        //                                CreatedOn = DateTime.Now,
        //                                LatestUpdatedOn = DateTime.Now
        //                            };
        //                            _sendSmsStatusRepository.Add(newSss);
        //                        }
        //                        count++;
        //                    }
        //                }
        //            }
        //        }
        //        else
        //        {
        //            _logger.LogInformation($"未收到回應。");
        //        }

        //        _sendSmsStatusRepository.SaveChanges();
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError($"{execDesc}發生錯誤,{ex.Message}");
        //    }
        //}

        //public async Task RetrieveDR()
        //{
        //    string execDesc = "查詢簡訊發送DR";
        //    try
        //    {
        //        string url = "http://61.20.35.180:6500/drsiweb/smsretrievedr";
        //        _logger.LogInformation($"{execDesc}開始");

        //        string reqXml = new XDocument(
        //                new XElement("SmsRetrieveDrReq",
        //                new XElement("SysId", SimplConstants.MPUSH_SYSID)
        //            )
        //        ).ToString();

        //        using HttpClient client = new HttpClient();
        //        var content = new StringContent("xml=" + HttpUtility.UrlEncode(reqXml), Encoding.UTF8, "application/x-www-form-urlencoded");
        //        HttpResponseMessage response = await client.PostAsync(url, content);
        //        if (response.IsSuccessStatusCode)
        //        {
        //            string respXml = await response.Content.ReadAsStringAsync();
        //            XDocument xmlDoc = XDocument.Parse(respXml);
        //            _logger.LogInformation($"respXml:{respXml}");

        //            string resultCode = xmlDoc.Root.Element("ResultCode")?.Value;
        //            string resultText = xmlDoc.Root.Element("ResultText")?.Value;
        //            _logger.LogInformation($"ResultCode:{resultCode},ResultText:{resultText}");

        //            if (!string.IsNullOrEmpty(resultCode) && resultCode.Equals("00000"))
        //            {
        //                var receipts = xmlDoc.Descendants("Receipt")
        //                .Select(r => new
        //                {
        //                    MessageId = (string)r.Element("MessageId"),
        //                    DestAddress = (string)r.Element("DestAddress"),
        //                    DeliveryStatus = (string)r.Element("DeliveryStatus"),
        //                    SubmitDate = (string)r.Element("SubmitDate"),
        //                    DoneDate = (string)r.Element("DoneDate"),
        //                    RetrieveDate = (string)r.Element("RetrieveDate"),
        //                    Seq = (string)r.Element("Seq"),
        //                    ErrorCode = (string)r.Element("ErrorCode")
        //                }).ToList();

        //                var messageIdList = receipts.Select(x => x.MessageId).ToList();
        //                var sssList = _sendSmsStatusRepository.Query().Where(x => messageIdList.Contains(x.MessageId)).ToList();

        //                if (receipts.Count > 0)
        //                {
        //                    foreach (var rec in receipts)
        //                    {
        //                        var sss = sssList.Where(x => x.MessageId == rec.MessageId && x.DestAddress == rec.DestAddress).FirstOrDefault();
        //                        if (sss != null)
        //                        {
        //                            sss.DeliveryStatus = rec.DeliveryStatus;
        //                            sss.SubmitDate = rec.SubmitDate != null ? DateTime.ParseExact("20" + rec.SubmitDate, "yyyyMMddHHmmss", null) : (DateTime?)null;
        //                            sss.DoneDate = rec.DoneDate != null ? DateTime.ParseExact("20" + rec.DoneDate, "yyyyMMddHHmmss", null) : (DateTime?)null;
        //                            sss.RetrieveDate = rec.RetrieveDate != null ? DateTime.ParseExact("20" + rec.RetrieveDate, "yyyyMMddHHmmss", null) : (DateTime?)null;
        //                            sss.Seq = rec.Seq;
        //                            sss.ErrorCode = rec.ErrorCode;
        //                            sss.LatestUpdatedOn = DateTime.Now;
        //                        }
        //                    }
        //                }
        //            }
        //            else
        //            {
        //                _logger.LogInformation($"{execDesc},未取得簡訊發送DR");
        //            }
        //        }
        //        else
        //        {
        //            _logger.LogInformation($"發出簡訊請求失敗。");
        //        }

        //        _sendSmsStatusRepository.SaveChanges();
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError($"{execDesc}發生錯誤,{ex.Message}");
        //    }
        //}

        //public async Task RetrieveMo()
        //{
        //    string execDesc = "查詢簡訊發送DR";
        //    try
        //    {
        //        string url = "http://61.20.35.180:6500/drsiweb/smsretrievemo";
        //        _logger.LogInformation($"{execDesc}開始");

        //        string reqXml = new XDocument(
        //                new XElement("SmsRetrieveMoReq",
        //                new XElement("SysId", SimplConstants.MPUSH_SYSID)
        //            )
        //        ).ToString();

        //        using HttpClient client = new HttpClient();
        //        var content = new StringContent("xml=" + HttpUtility.UrlEncode(reqXml), Encoding.UTF8, "application/x-www-form-urlencoded");
        //        HttpResponseMessage response = await client.PostAsync(url, content);
        //        if (response != null)
        //        {
        //            string respXml = await response.Content.ReadAsStringAsync();
        //            XDocument xmlDoc = XDocument.Parse(respXml);
        //            _logger.LogInformation($"respXml:{respXml}");

        //            string resultCode = xmlDoc.Root.Element("ResultCode")?.Value;
        //            string resultText = xmlDoc.Root.Element("ResultText")?.Value;
        //            _logger.LogInformation($"ResultCode:{resultCode},ResultText:{resultText}");

        //            if (resultCode.Equals("00000"))
        //            {
        //                var receipts = xmlDoc.Descendants("SmsMessage")
        //                .Select(r => new
        //                {
        //                    MessageId = (string)r.Element("MessageId"),
        //                    DestAddress = (string)r.Element("DestAddress"),
        //                    RetrieveDate = (string)r.Element("RetrieveDate"),
        //                }).ToList();

        //                var messageIdList = receipts.Select(x => x.MessageId).ToList();
        //                var sssList = _sendSmsStatusRepository.Query().Where(x => messageIdList.Contains(x.MessageId)).ToList();

        //                if (receipts.Count > 0)
        //                {
        //                    foreach (var rec in receipts)
        //                    {
        //                        var sss = sssList.Where(x => x.MessageId == rec.MessageId && x.DestAddress == rec.DestAddress).FirstOrDefault();
        //                        if(sss != null)
        //                        {
        //                            //sss.DeliveryStatus = rec.DeliveryStatus;
        //                            //sss.SubmitDate = rec.SubmitDate != null ? DateTime.ParseExact("20" + rec.SubmitDate, "yyyyMMddHHmmss", null) : (DateTime?)null;
        //                            //sss.DoneDate = rec.DoneDate != null ? DateTime.ParseExact("20" + rec.DoneDate, "yyyyMMddHHmmss", null) : (DateTime?)null;
        //                            sss.RetrieveDate = rec.RetrieveDate != null ? DateTime.ParseExact("20" + rec.RetrieveDate, "yyyyMMddHHmmss", null) : (DateTime?)null;
        //                            //sss.Seq = rec.Seq;
        //                            //sss.ErrorCode = rec.ErrorCode;
        //                            sss.LatestUpdatedOn = DateTime.Now;
        //                        }
        //                    }
        //                }
        //            }
        //            else
        //            {
        //                _logger.LogInformation($"{execDesc},未取得簡訊發送DR");
        //            }
        //        }
        //        else
        //        {
        //            _logger.LogInformation($"未收到回應。");
        //        }

        //        _sendSmsStatusRepository.SaveChanges();
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError($"{execDesc}發生錯誤,{ex.Message}");
        //    }
        //}

        #endregion FET MPush 相關(沒使用，先註解)
    }
}
