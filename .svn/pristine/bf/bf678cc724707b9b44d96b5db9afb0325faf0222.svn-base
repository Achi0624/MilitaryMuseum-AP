using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using FirebaseAdmin.Messaging;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SimplCommerce.Infrastructure.Data;
using SimplCommerce.Module.Core.Areas.Core.ViewModels.Account;
using SimplCommerce.Module.Core.Models;
using SimplCommerce.Module.Core.Services;
using SimplCommerce.Module.Member.Areas.Member.ViewModels;
using SimplCommerce.Module.Member.Models;
using SimplCommerce.Module.Member.Services;
using SimplCommerce.Module.Member.Util;
using SimplCommerce.Module.Orders.Models;
using static SimplCommerce.Module.Member.Areas.Member.ViewModels.MilitaryPointsForm;

namespace SimplCommerce.Module.Member.Areas.Member.Controllers
{
    [Area("Member")]
    [Route("api/public/member")]
    public class MemberApiPublicController : Controller
    {
        private readonly ICaptchaService _captchaService;
        private readonly IMemberService _memberService;
        private readonly IEmailSender _iEmailSender;
        private readonly IRepository<User> _userRepository;
        private readonly IRepository<UserAddress> _userAddressRepository;
        private readonly IRepository<UserClothingSize> _userClothingSizeRepository;
        private readonly IRepository<UserExClothingSize> _userExClothingSizeRepository;
        private readonly IRepository<MilitaryPoints_AdjustmentRecord> _adjustmentRecordRepository;
        private readonly IRepository<Bonus_AdjustmentRecord> _bonusAdjustmentRecordRepository;
        private readonly UserManager<User> _userManager;
        private readonly ILogger _logger;
        private readonly IRepository<PhysicalChannel.Models.PhysicalChannel> _physicalChannelRepository;
        private readonly IRepository<SystemValue> _systemValueRepository;
        private readonly IRepository<MessageSendLog> _messageSendLogRepository;
        private readonly IRepository<ApiToken> _apiTokenRepository;
        private readonly IRepository<CityArea> _cityAreaRepository;
        private readonly IRepository<Notice> _noticeRepository;
        private readonly IRepository<Address> _addressRepository;
        private readonly IRepository<UserHashHistory> _userHashHistoryRepository;
        private readonly IMessageSendLogService _messageSendLogService;
        private readonly IFirebaseMessagingService _firebaseMessagingService;
        private readonly IRepository<Voucher_AdjustmentRecord> _voucherAdjustmentRecordrepository;

        public MemberApiPublicController(
            ICaptchaService captchaService,
            IMemberService memberService,
            IEmailSender iEmailSender,
            IRepository<User> userRepository,
            IRepository<UserAddress> userAddressRepository,
            IRepository<UserClothingSize> userClothingSizeRepository,
            IRepository<UserExClothingSize> userExClothingSizeRepository,
            IRepository<MilitaryPoints_AdjustmentRecord> adjustmentRecordRepository,
            IRepository<Bonus_AdjustmentRecord> bonusAdjustmentRecordRepository,
            UserManager<User> userManager,
            ILoggerFactory loggerFactory,
            IRepository<PhysicalChannel.Models.PhysicalChannel> physicalChannelRepository,
            IRepository<SystemValue> systemValueRepository,
            IRepository<MessageSendLog> messageSendLogRepository,
            IRepository<ApiToken> apiTokenRepository,
            IRepository<CityArea> cityAreaRepository,
            IRepository<Notice> noticeRepository,
            IRepository<Address> addressRepository,
            IRepository<UserHashHistory> userHashHistoryRepository,
            IFirebaseMessagingService firebaseMessagingService,
            IMessageSendLogService messageSendLogService,
            IRepository<Voucher_AdjustmentRecord> voucherAdjustmentRecordrepository)
        {
            _captchaService = captchaService;
            _memberService = memberService;
            _iEmailSender = iEmailSender;
            _userRepository = userRepository;
            _userAddressRepository = userAddressRepository;
            _userClothingSizeRepository = userClothingSizeRepository;
            _userExClothingSizeRepository = userExClothingSizeRepository;
            _adjustmentRecordRepository = adjustmentRecordRepository;
            _bonusAdjustmentRecordRepository = bonusAdjustmentRecordRepository;
            _userManager = userManager;
            _logger = loggerFactory.CreateLogger<MemberApiPublicController>();
            _physicalChannelRepository = physicalChannelRepository;
            _systemValueRepository = systemValueRepository;
            _apiTokenRepository = apiTokenRepository;
            _cityAreaRepository = cityAreaRepository;
            _noticeRepository = noticeRepository;
            _messageSendLogRepository = messageSendLogRepository;
            _addressRepository = addressRepository;
            _firebaseMessagingService = firebaseMessagingService;
            _messageSendLogService = messageSendLogService;
            _userHashHistoryRepository = userHashHistoryRepository;
            _voucherAdjustmentRecordrepository = voucherAdjustmentRecordrepository;

            //移除只允許英數的檢查
            _userManager.UserValidators.Clear();
            _addressRepository = addressRepository;
        }

        /// <summary>
        /// 登入
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost("apiLogin")]
        public async Task<IActionResult> ApiLogin([FromBody] LoginViewModel model)
        {
            try
            {
                bool success = true;
                string message = "";
                var res = new Dictionary<string, object>();
                if (!string.IsNullOrEmpty(model.Account) && !string.IsNullOrEmpty(model.Hash))
                {
                    try
                    {
                        var u = await _userRepository.Query().Where(x => (x.PhoneNumber == model.Account || x.MilitaryNumber == model.Account || x.Email == model.Account)).FirstOrDefaultAsync();
                        if (u != null)
                        {
                            if (u.DeactivationTime != null)
                            {
                                success = false;
                                message = "不好意思，該帳號已被停用無法進行登入，如有問題請聯繫客服處理，謝謝。";
                            }
                            else if (u.RegistrationTime.HasValue == false)
                            {
                                success = false;
                                message = "不好意思，您尚未註冊成功，須先完成註冊後才能登入，謝謝。";
                            }
                            else
                            {
                                var s = _userManager.CheckPasswordAsync(u, model.Hash);
                                if (s.Result)
                                {
                                    string ipAddr = Request.HttpContext.Connection.RemoteIpAddress.ToString();
                                    string deviceInfo = Request.Headers["User-Agent"].ToString();
                                    byte[] aesKey = RandomNumberGenerator.GetBytes(256 / 8);
                                    Aes256Gcm.Raw raw = new Aes256Gcm.Raw(aesKey);
                                    var token = await _memberService.GetToken(u, ipAddr, deviceInfo, Base64.ToBase64String(aesKey));
                                    var json = new
                                    {
                                        account = model.Account,
                                        hash = model.Hash
                                    };

                                    res.Add("apiToken", token.Token);
                                    res.Add("encrypt", Aes256Gcm.String.EncryptToBase64UrlString(raw, JsonSerializer.Serialize(json)));
                                }
                                else
                                {
                                    success = false;
                                    message = "登入失敗，帳號或密碼錯誤。";
                                }
                            }
                        }
                        else
                        {
                            success = false;
                            message = "登入失敗，帳號或密碼錯誤。";
                        }
                    }
                    catch (Exception e)
                    {
                        success = false;
                        message = "Exception : " + e.Message;
                    }
                }
                else
                {
                    success = false;
                    message = "請輸入帳號或密碼。";
                }
                res.Add("success", success);
                res.Add("message", message);
                return Json(res);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "登入發生錯誤");
                return BadRequest();
            }
        }

        /// <summary>
        /// 登入(token)
        /// </summary>
        /// <param name="form"></param>
        /// <returns></returns>
        [HttpPost("apiLoginCheck")]
        public async Task<IActionResult> ApiLoginCkeckLoginCode([FromBody] LoginCheckForm form)
        {
            try
            {
                bool success = true;
                string message = "";
                var res = new Dictionary<string, object>();
                if (!string.IsNullOrEmpty(form.Account) && !string.IsNullOrEmpty(form.Hash))
                {
                    try
                    {
                        var u = await _userRepository.Query().Where(x => (x.PhoneNumber == form.Account || x.MilitaryNumber == form.Account || x.Email == form.Account)).FirstOrDefaultAsync();
                        if (u != null)
                        {
                            if (u.DeactivationTime != null)
                            {
                                success = false;
                                message = "不好意思，該帳號已被停用無法進行登入，如有問題請聯繫客服處理，謝謝。";
                            }
                            else if (u.RegistrationTime.HasValue == false)
                            {
                                success = false;
                                message = "不好意思，您尚未註冊成功，須先完成註冊後才能登入，謝謝。";
                            }
                            else
                            {
                                var s = _userManager.CheckPasswordAsync(u, form.Hash);
                                if (s.Result)
                                {
                                    if (u.LoginCode.Equals(form.Code) && u.LoginExpirationTime >= DateTime.Now)
                                    {
                                        string ipAddr = Request.HttpContext.Connection.RemoteIpAddress.ToString();
                                        string deviceInfo = Request.Headers["User-Agent"].ToString();
                                        byte[] aesKey = RandomNumberGenerator.GetBytes(256 / 8);
                                        Aes256Gcm.Raw raw = new Aes256Gcm.Raw(aesKey);
                                        var token = await _memberService.GetToken(u, ipAddr, deviceInfo, Base64.ToBase64String(aesKey));
                                        var json = new
                                        {
                                            account = form.Account,
                                            hash = form.Hash
                                        };

                                        message = "登入成功";
                                        res.Add("apiToken", token.Token);
                                        res.Add("encrypt", Aes256Gcm.String.EncryptToBase64UrlString(raw, JsonSerializer.Serialize(json)));
                                    }
                                    else
                                    {
                                        success = false;
                                        message = "登入失敗，驗證碼錯誤。";
                                    }
                                }
                                else
                                {
                                    success = false;
                                    message = "登入失敗，帳號或密碼錯誤。";
                                }
                            }
                        }
                        else
                        {
                            success = false;
                            message = "登入失敗，帳號或密碼錯誤。";
                        }
                    }
                    catch (Exception e)
                    {
                        success = false;
                        message = "Exception : " + e.Message;
                    }
                }
                else
                {
                    success = false;
                    message = "請輸入帳號或密碼。";
                    success = false;
                }

                res.Add("success", success);
                res.Add("message", message);
                return Json(res);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "登出發生錯誤");
                return BadRequest();
            }
        }

        /// <summary>
        /// 登出
        /// </summary>
        /// <param name="apiToken"></param>
        /// <returns></returns>
        [HttpPost("apiLogout")]
        public async Task<IActionResult> ApiLogout([FromBody]ApiTokenForm form)
        {
            try
            {
                bool success = true;
                string message = "";
                var res = new Dictionary<string, object>();
                var u = _memberService.GetUser(form.ApiToken);
                if (u != null && u.Success && u.User != null)
                {
                    var token = _apiTokenRepository.Query().Where(x => x.UserId == u.User.Id && x.Token == form.ApiToken).FirstOrDefault();
                    if (token != null)
                    {
                        token.ExpiredDate = null;
                        token.Token = null;
                        token.AesKey = null;

                        await _memberService.UpdateApiToken(token);
                    }
                }
                else
                {
                    message = SimplConstants.NO_USER_MESSAGE;
                    success = false;
                }

                res.Add("success", success);
                res.Add("message", message);
                return Json(res);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "登出發生錯誤");
                return BadRequest();
            }
        }

        /// <summary>
        /// 修改密碼
        /// </summary>
        /// <param name="pa"></param>
        /// <param name="newPa"></param>
        /// <param name="apitoken"></param>
        /// <returns></returns>
        [HttpPost("changeHash")]
        public async Task<IActionResult> ChangePassword([FromBody] ChangePaForm form)
        {
            string execDesc = "修改密碼";
            try
            {
                _logger.LogInformation($"{execDesc}開始，參數：{JsonSerializer.Serialize(form)}");
                bool success = true;
                string message = "";
                var res = new Dictionary<string, object>();
                var u = _memberService.GetUser(form.ApiToken);
                DateTime now = DateTime.Now;
                if (u == null || !u.Success || u.User == null)
                {
                    success = false;
                    message = SimplConstants.NO_USER_MESSAGE;

                    res.Add("success", success);
                    res.Add("message", message);
                    _logger.LogInformation($"{execDesc}結束，res:{Newtonsoft.Json.JsonConvert.SerializeObject(Json(res))}");
                    return Json(res);
                }

                if (string.IsNullOrEmpty(form.pa))
                {
                    message += "請輸入密碼\n";
                }
                if (string.IsNullOrEmpty(form.newPa))
                {
                    message += "請輸入新密碼\n";
                }
                if (!string.IsNullOrEmpty(form.newPa) && (form.newPa.Length > 20 || form.newPa.Length < 12))
                {
                    message += "新密碼長度需大於12字元小於20字元\n";
                }
                List<string> messages = _memberService.checkHashRole(form.newPa);
                foreach (var m in messages)
                {
                    message += m;
                }
                _logger.LogInformation($"{execDesc}確認點，message{message}");
                if (!string.IsNullOrEmpty(message))
                {
                    success = false;

                    res.Add("success", success);
                    res.Add("message", message);
                    _logger.LogInformation($"{execDesc}結束，res:{Newtonsoft.Json.JsonConvert.SerializeObject(Json(res))}");
                    return Json(res);
                }

                res = await _memberService.ChangePassword(u.User, form, 1);

                _logger.LogInformation($"{execDesc}結束，res:{Newtonsoft.Json.JsonConvert.SerializeObject(Json(res))}");
                return Json(res);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "修改密碼發生錯誤");
                return BadRequest();
            }
        }

        /// <summary>
        /// 取得User Aes Key
        /// </summary>
        /// <param name="apitoken"></param>
        /// <returns></returns>
        [HttpPost("getUserAesKey")]
        public Task<IActionResult> GetUserAesKey([FromBody] ApiTokenForm form)
        {
            try
            {
                _logger.LogInformation($"取得User Aes Key開始；參數:{JsonSerializer.Serialize(form)}");
                bool success = true;
                string message = "查詢成功";
                var res = new Dictionary<string, object>();
                var u = _memberService.GetUserAesKey(form.ApiToken);
                if (u.Success)
                {
                    res.Add("aesKey", u.AesKey);
                }
                else
                {
                    success = false;
                    message = u.Message;
                }
                res.Add("success", success);
                res.Add("message", message);
                _logger.LogInformation($"取得User Aes Key結束；參數:{JsonSerializer.Serialize(Json(res))}");
                return Task.FromResult<IActionResult>(Json(res));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "取得Aes Key發生錯誤");
                return Task.FromResult<IActionResult>(BadRequest());
            }
        }

        /// <summary>
        /// 取得User Aes Key
        /// </summary>
        /// <param name="phoneNumber"></param>
        /// <returns></returns>
        [HttpPost("sendResetAuthCode")]
        public Task<IActionResult> SendResetAuthCode([FromBody] PhoneNumberForm form)
        {
            try
            {
                bool success = true;
                string message = "驗證碼已發送，請於10分鐘內完成驗證";
                var res = new Dictionary<string, object>();
                var u = _memberService.SendAuthCodeByPhoneNumber(form.PhoneNumber);
                if (!u.Success)
                {
                    success = false;
                    message = u.Message;
                }
                res.Add("success", success);
                res.Add("message", message);
                return Task.FromResult<IActionResult>(Json(res));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "取得Aes Key發生錯誤");
                return Task.FromResult<IActionResult>(BadRequest());
            }
        }

        /// <summary>
        /// 點數及使用歷程
        /// </summary>
        /// <returns></returns>
        [HttpPost("militarypoints")]
        public async Task<IActionResult> GetMilitaryPoints([FromBody] PointsForm form)
        {
            string execDesc = "查詢點數及使用歷程";
            _logger.LogInformation($"{execDesc}開始;參數： year:{form.Year}, apiToken:{form.ApiToken}");
            int AvailableMilitaryPoints = 0;
            DateTime MilitaryPointsExpirationDate = DateTime.MinValue;
            try
            {
                var u = _memberService.GetUser(form.ApiToken);
                bool success = false;
                string message = "";
                var res = new Dictionary<string, object>();
                string year = form.Year;
                if (u == null || !u.Success || u.User == null)
                {
                    message = SimplConstants.NO_USER_MESSAGE;
                    _logger.LogInformation($"{execDesc}; 查詢失敗，{message}");
                }
                else
                {
                    if (DateTime.TryParseExact(year + "/01/01", "yyyy/MM/dd", null, System.Globalization.DateTimeStyles.None, out DateTime select))
                    {
                        AvailableMilitaryPoints = u.User.AvailableMilitaryPoints ?? 0;

                        string id = u.User.Id.ToString();
                        List<int> yearList = _adjustmentRecordRepository.Query().Where(x => x.CustomerNo == id).Select(x => x.AdjustmentTime.Year).Distinct().ToList();
                        var ar = await _adjustmentRecordRepository.Query().Where(x => x.CustomerNo == id && x.AdjustmentTime.Year == select.Year ).OrderBy(x => x.AdjustmentTime).ToListAsync();
                        var record = new List<PointsRecord>();
                        // 結餘點數
                        int bal = 0;
                        // 軍方核配點數
                        int militaryPoints = 0;
                        // 已使用點數
                        int usedPoints = 0;
                        foreach (var adjust in ar)
                        {
                            if (adjust.AdjustmentSource != SimplConstants.MP_TYPE_YEAR_CLEAN)
                            {
                                if (adjust.IsAdd)
                                {
                                    bal += adjust.AdjustmentPoints;
                                    if ("10".Equals(adjust.AdjustmentSource))
                                    {
                                        militaryPoints += adjust.AdjustmentPoints;
                                    }
                                    else
                                    {
                                        usedPoints += adjust.AdjustmentPoints;
                                    }
                                }
                                else
                                {
                                    bal -= adjust.AdjustmentPoints;
                                    if ("10".Equals(adjust.AdjustmentSource))
                                    {
                                        militaryPoints -= adjust.AdjustmentPoints;
                                    }
                                    else
                                    {
                                        usedPoints -= adjust.AdjustmentPoints;
                                    }
                                }
                                var r = new PointsRecord
                                {
                                    Id = adjust.Id,
                                    AdjustmentTime = adjust.AdjustmentTime,
                                    IsAdd = adjust.IsAdd,
                                    OrderNo = adjust.OrderNo,
                                    AdjustmentMemo = adjust.AdjustmentMemo,
                                    Balance = bal,
                                    Points = adjust.AdjustmentPoints,
                                    AdjustmentSource = adjust.AdjustmentSource
                                };
                                record.Add(r);
                            }
                            else
                            {
                                var r = new PointsRecord
                                {
                                    Id = adjust.Id,
                                    AdjustmentTime = adjust.AdjustmentTime,
                                    IsAdd = adjust.IsAdd,
                                    OrderNo = adjust.OrderNo,
                                    AdjustmentMemo = adjust.AdjustmentMemo,
                                    Balance = 0,
                                    Points = adjust.AdjustmentPoints,
                                    AdjustmentSource = adjust.AdjustmentSource
                                };
                                record.Add(r);
                            }
                            
                        }
                        var mpForm = new MilitaryPointsForm
                        {
                            //MilitaryPoints = militaryPoints,
                            MilitaryPoints = AvailableMilitaryPoints,
                            MilitaryPointsExpirationDate = MilitaryPointsExpirationDate,
                            UsedPoints = usedPoints,
                            RemainingPoints = usedPoints + militaryPoints,
                            Records = record.OrderByDescending(x => x.AdjustmentTime).ThenByDescending(x => x.Id).ToList(),
                            YearList = yearList
                        };
                        success = true;
                        res.Add("form", mpForm);
                        _logger.LogInformation($"{execDesc}; 查詢成功。");
                    }
                    else
                    {
                        success = false;
                        message = "年份格式錯誤";
                        _logger.LogInformation($"{execDesc}; 查詢失敗，{message}");
                    }
                }
                res.Add("success", success);
                res.Add("message", message);
                return Json(res);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "點數及使用歷程發生錯誤");
                return BadRequest();
            }
        }

        /// <summary>
        /// 常用收貨地址列表
        /// </summary>
        /// <param name="apiToken"></param>
        /// <returns></returns>
        [HttpPost("userAddress")]
        public async Task<IActionResult> GetUserAddressList([FromBody] ApiTokenForm form)
        {
            try
            {
                bool success = true;
                string message = "";
                var res = new Dictionary<string, object>();
                var u = _memberService.GetUser(form.ApiToken);
                if (u != null && u.Success && u.User != null)
                {
                    var userAddr = await _userAddressRepository.Query()
                    .Where(x => (x.AddressType == AddressType.Shipping) && (x.UserId == u.User.Id))
                    .Select(x => new UserAddressForm
                    {
                        UserAddressId = x.Id,
                        ContactName = x.Address.ContactName,
                        Phone = x.Address.Phone,
                        AddressLine1 = x.Address.AddressLine1,
                        CountryId = x.Address.CountryId,
                        CountryName = x.Address.Country.Name,
                        AreaId = x.Address.AreaId,
                        CityId = x.Address.CityId
                    }).ToListAsync();

                    foreach (var addr in userAddr)
                    {
                        addr.IsDefaultShippingAddress = addr.UserAddressId == u.User.DefaultShippingAddressId;
                        if (addr.CityId != 0)
                        {
                            var cityValue = _cityAreaRepository.Query().Where(x => x.Id == addr.CityId && x.Type == "C" && x.Status == "enabled").FirstOrDefault();
                            if (cityValue != null)
                            {
                                addr.City = cityValue.Value;
                            }
                        }
                        if (addr.AreaId != 0)
                        {
                            var areaValue = _cityAreaRepository.Query().Where(x => x.Id == addr.AreaId && x.Type == "V" && x.Parent == addr.CityId && x.Status == "enabled").FirstOrDefault();
                            if (areaValue != null)
                            {
                                addr.Area = areaValue.Value;
                            }
                        }
                    }

                    res.Add("userAddr", userAddr);
                }
                else
                {
                    success = false;
                    message = SimplConstants.NO_USER_MESSAGE;
                }

                res.Add("success", success);
                res.Add("message", message);
                return Json(res);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "常用收貨地址列表發生錯誤");
                return BadRequest();
            }
        }

        /// <summary>
        /// 後台-會員明細-常用收貨地址列表
        /// </summary>
        /// <param name="apiToken"></param>
        /// <returns></returns>
        [HttpGet("bg/userAddress")]
        public async Task<IActionResult> BgGetUserAddressList(long UserId)
        {
            try
            {
                bool success = true;
                string message = "";
                var res = new Dictionary<string, object>();
                User u = _userRepository.Query().Where(x => x.Id == UserId).FirstOrDefault();
                if (u != null)
                {
                    var userAddr = await _userAddressRepository.Query()
                    .Where(x => (x.AddressType == AddressType.Shipping) && (x.UserId == u.Id))
                    .Select(x => new UserAddressForm
                    {
                        UserAddressId = x.Id,
                        ContactName = x.Address.ContactName,
                        Phone = x.Address.Phone,
                        AddressLine1 = x.Address.AddressLine1,
                        CountryId = x.Address.CountryId,
                        CountryName = x.Address.Country.Name,
                        AreaId = x.Address.AreaId,
                        CityId = x.Address.CityId
                    }).ToListAsync();

                    foreach (var addr in userAddr)
                    {
                        addr.IsDefaultShippingAddress = addr.UserAddressId == u.DefaultShippingAddressId;
                        if (addr.CityId != 0)
                        {
                            var cityValue = _cityAreaRepository.Query().Where(x => x.Id == addr.CityId && x.Type == "C" && x.Status == "enabled").FirstOrDefault();
                            if (cityValue != null)
                            {
                                addr.City = cityValue.Value;
                            }
                        }
                        if (addr.AreaId != 0)
                        {
                            var areaValue = _cityAreaRepository.Query().Where(x => x.Id == addr.AreaId && x.Type == "V" && x.Parent == addr.CityId && x.Status == "enabled").FirstOrDefault();
                            if (areaValue != null)
                            {
                                addr.Area = areaValue.Value;
                            }
                        }
                    }

                    res.Add("userAddr", userAddr);
                }
                else
                {
                    success = false;
                    message = "查無此人";
                }

                res.Add("success", success);
                res.Add("message", message);
                return Json(res);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "後台用;常用收貨地址列表發生錯誤");
                return BadRequest();
            }
        }

        /// <summary>
        /// 軍眷用地址
        /// </summary>
        /// <param name="apiToken"></param>
        /// <returns></returns>
        [HttpPost("getMilitaryDependentsAddress")]
        public async Task<IActionResult> getMilitaryDependentsAddress([FromBody]ApiTokenForm form)
        {
            try
            {
                bool success = true;
                string message = "";
                var res = new Dictionary<string, object>();
                var u = _memberService.GetUser(form.ApiToken);
                if (u != null && u.Success && u.User != null)
                {
                    var userAddr = await _userAddressRepository.Query()
                    .Where(x => (x.AddressType == AddressType.Billing) && (x.UserId == u.User.Id))
                    .Select(x => new UserAddressForm
                    {
                        UserAddressId = x.Id,
                        ContactName = x.Address.ContactName,
                        Phone = x.Address.Phone,
                        AddressLine1 = x.Address.AddressLine1,
                        CountryId = x.Address.CountryId,
                        CountryName = x.Address.Country.Name,
                        AreaId = x.Address.AreaId,
                        CityId = x.Address.CityId
                    }).ToListAsync();

                    foreach (var addr in userAddr)
                    {
                        addr.IsDefaultShippingAddress = addr.UserAddressId == u.User.DefaultShippingAddressId;
                        if (addr.CityId != 0)
                        {
                            var cityValue = _cityAreaRepository.Query().Where(x => x.Id == addr.CityId && x.Type == "C" && x.Status == "enabled").FirstOrDefault();
                            if (cityValue != null)
                            {
                                addr.City = cityValue.Value;
                            }
                        }
                        if (addr.AreaId != 0)
                        {
                            var areaValue = _cityAreaRepository.Query().Where(x => x.Id == addr.AreaId && x.Type == "V" && x.Parent == addr.CityId && x.Status == "enabled").FirstOrDefault();
                            if (areaValue != null)
                            {
                                addr.Area = areaValue.Value;
                            }
                        }
                    }

                    res.Add("userAddr", userAddr);
                }
                else
                {
                    success = false;
                    message = SimplConstants.NO_USER_MESSAGE;
                }

                res.Add("success", success);
                res.Add("message", message);
                return Json(res);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "常用收貨地址列表發生錯誤");
                return BadRequest();
            }
        }


        /// <summary>
        /// 常用收貨地址新增/儲存
        /// </summary>
        /// <param name="form"></param>
        /// <param name="apiToken"></param>
        /// <returns></returns>
        [HttpPost("userAddress/edit")]
        public IActionResult EditUserAddress([FromBody] EditUserAddressForm form)
        {
            try
            {
                bool success = true;
                string message = "";
                var res = new Dictionary<string, object>();
                var u = _memberService.GetUser(form.ApiToken);
                if (u != null && u.Success && u.User != null)
                {
                    if (string.IsNullOrEmpty(form.ContactName))
                    {
                        message += "請輸入姓名。\n";
                    }
                    if (string.IsNullOrEmpty(form.Phone))
                    {
                        message += "請輸入手機。\n";
                    }
                    if (string.IsNullOrEmpty(form.CityId))
                    {
                        message += "請選擇縣市。\n";
                    }
                    if (string.IsNullOrEmpty(form.AreaId))
                    {
                        message += "請選擇地區。\n";
                    }
                    if (string.IsNullOrEmpty(form.Address))
                    {
                        message += "請輸入地址。\n";
                    }
                    if (!string.IsNullOrEmpty(form.ContactName) && form.ContactName.Length > 100)
                    {
                        message += "姓名長度不可超過450字元。\n";
                    }
                    if (!string.IsNullOrEmpty(form.Phone) && form.Phone.Length > 20)
                    {
                        message += "手機長度不可超過20字元。\n";
                    }
                    if (!string.IsNullOrEmpty(form.Address) && form.Address.Length > 450)
                    {
                        message += "地址長度不可超過450字元。\n";
                    }

                    if (string.IsNullOrEmpty(message))
                    {
                        long cId;
                        long aId;
                        if (long.TryParse(form.CityId, out cId) && long.TryParse(form.AreaId, out aId))
                        {
                            var city = _cityAreaRepository.Query().Where(x => x.Id == cId && x.Type == "C" && x.Status == "enabled").FirstOrDefault();
                            if (city != null)
                            {
                                var area = _cityAreaRepository.Query().Where(x => x.Id == aId && x.Type == "V" && x.Parent == cId && x.Status == "enabled").FirstOrDefault();
                                if (area != null)
                                {
                                    if (string.IsNullOrEmpty(form.UserAddrId))
                                    {
                                        var addr = new Address
                                        {
                                            ContactName = form.ContactName,
                                            Phone = form.Phone,
                                            CountryId = "TW",
                                            StateOrProvinceId = 1,
                                            AddressLine1 = form.Address,
                                            AreaId = aId,
                                            CityId = cId
                                        };

                                        var userAddress = new UserAddress
                                        {
                                            Address = addr,
                                            AddressType = AddressType.Shipping,
                                            UserId = u.User.Id,
                                            LastUsedOn = DateTime.Now
                                        };

                                        _userAddressRepository.Add(userAddress);
                                        _userAddressRepository.SaveChanges();
                                        message = "新增成功。";
                                    }
                                    else
                                    {
                                        long useraddrId;
                                        if (long.TryParse(form.UserAddrId, out useraddrId))
                                        {
                                            var userAddress = _userAddressRepository.Query().Include(x => x.Address).FirstOrDefault(x => x.Id == useraddrId && x.UserId == u.User.Id);

                                            if (userAddress == null)
                                            {
                                                message = "查詢不到常用收貨地址。";
                                            }
                                            if (string.IsNullOrEmpty(message))
                                            {
                                                userAddress.Address.ContactName = form.ContactName;
                                                userAddress.Address.Phone = form.Phone;
                                                userAddress.Address.AddressLine1 = form.Address;
                                                userAddress.Address.AreaId = aId;
                                                userAddress.Address.CityId = cId;
                                                userAddress.LastUsedOn = DateTime.Now;

                                                _userAddressRepository.SaveChanges();
                                                message = "編輯成功。";
                                            }
                                        }
                                        else
                                        {
                                            success = false;
                                            message = "常用收貨地址格式錯誤，請重新選擇。";
                                        }
                                    }
                                }
                                else
                                {
                                    success = false;
                                    message = "查詢不到區域，請重新選擇。";
                                }
                            }
                            else
                            {
                                success = false;
                                message = "查詢不到縣市，請重新選擇。";
                            }
                        }
                        else
                        {
                            success = false;
                            message = "縣市或區域格式錯誤，請重新選擇。";
                        }
                    }
                    else
                    {
                        success = false;
                    }
                }
                else
                {
                    success = false;
                    message = SimplConstants.NO_USER_MESSAGE;
                }
                res.Add("success", success);
                res.Add("message", message);
                return Json(res);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "常用收貨地址新增/儲存發生錯誤");
                return BadRequest();
            }
        }

        /// <summary>
        /// 軍眷用會員中心編輯地址
        /// </summary>
        /// <param name="form"></param>
        /// <param name="apiToken"></param>
        /// <returns></returns>
        [HttpPost("militaryDependents/edit")]
        public IActionResult EditMilitaryDependentsAddress([FromBody] EditUserAddressForm form)
        {
            try
            {
                bool success = true;
                string message = "";
                var res = new Dictionary<string, object>();
                var u = _memberService.GetUser(form.ApiToken);
                if (u != null && u.Success && u.User != null)
                {
                    if (string.IsNullOrEmpty(form.CityId))
                    {
                        message += "請選擇縣市。\n";
                    }
                    if (string.IsNullOrEmpty(form.AreaId))
                    {
                        message += "請選擇地區。\n";
                    }
                    if (string.IsNullOrEmpty(form.Address))
                    {
                        message += "請輸入地址。\n";
                    }
                    if (!string.IsNullOrEmpty(form.Address) && form.Address.Length > 450)
                    {
                        message += "地址長度不可超過450字元。\n";
                    }

                    if (string.IsNullOrEmpty(message))
                    {
                        long cId;
                        long aId;
                        if (long.TryParse(form.CityId, out cId) && long.TryParse(form.AreaId, out aId))
                        {
                            var city = _cityAreaRepository.Query().Where(x => x.Id == cId && x.Type == "C" && x.Status == "enabled").FirstOrDefault();
                            if (city != null)
                            {
                                var area = _cityAreaRepository.Query().Where(x => x.Id == aId && x.Type == "V" && x.Parent == cId && x.Status == "enabled").FirstOrDefault();
                                if (area != null)
                                {
                                    if (string.IsNullOrEmpty(form.UserAddrId))
                                    {
                                        var addr = new Address
                                        {
                                            ContactName = form.ContactName,
                                            Phone = form.Phone,
                                            CountryId = "TW",
                                            StateOrProvinceId = 1,
                                            AddressLine1 = form.Address,
                                            AreaId = aId,
                                            CityId = cId
                                        };

                                        var userAddress = new UserAddress
                                        {
                                            Address = addr,
                                            AddressType = AddressType.Shipping,
                                            UserId = u.User.Id
                                        };

                                        _userAddressRepository.Add(userAddress);
                                        _userAddressRepository.SaveChanges();
                                        message = "新增成功。";
                                    }
                                    else
                                    {
                                        long useraddrId;
                                        if (long.TryParse(form.UserAddrId, out useraddrId))
                                        {
                                            var userAddress = _userAddressRepository.Query().Include(x => x.Address).FirstOrDefault(x => x.Id == useraddrId && x.UserId == u.User.Id && x.AddressType == AddressType.Billing);

                                            if (userAddress == null)
                                            {
                                                message = "查詢不到軍眷會員中心地址。";
                                            }
                                            if (string.IsNullOrEmpty(message))
                                            {

                                                userAddress.Address.AddressLine1 = form.Address;
                                                userAddress.Address.AreaId = aId;
                                                userAddress.Address.CityId = cId;

                                                _userAddressRepository.SaveChanges();
                                                message = "編輯成功。";
                                            }
                                        }
                                        else
                                        {
                                            success = false;
                                            message = "軍眷用會員中心編輯地址格式錯誤，請重新選擇。";
                                        }
                                    }
                                }
                                else
                                {
                                    success = false;
                                    message = "查詢不到區域，請重新選擇。";
                                }
                            }
                            else
                            {
                                success = false;
                                message = "查詢不到縣市，請重新選擇。";
                            }
                        }
                        else
                        {
                            success = false;
                            message = "縣市或區域格式錯誤，請重新選擇。";
                        }
                    }
                    else
                    {
                        success = false;
                    }
                }
                else
                {
                    success = false;
                    message = SimplConstants.NO_USER_MESSAGE;
                }
                res.Add("success", success);
                res.Add("message", message);
                return Json(res);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "軍眷用會員中心編輯地址，發生錯誤");
                return BadRequest();
            }
        }

        /// <summary>
        /// 預設常用收貨地址
        /// </summary>
        /// <param name="userAddressId"></param>
        /// <param name="apiToken"></param>
        /// <returns></returns>
        [HttpPost("userAddress/setAsDefault")]
        public async Task<IActionResult> UserAddressSetAsDefault([FromBody] DefaultUserAddressForm form)
        {
            try
            {
                bool success = true;
                string message = "";
                var res = new Dictionary<string, object>();
                var u = _memberService.GetUser(form.ApiToken);

                if (u != null && u.Success && u.User != null)
                {
                    if (!string.IsNullOrEmpty(form.UserAddressId))
                    {
                        long uId;
                        if (long.TryParse(form.UserAddressId, out uId))
                        {
                            var userAddress = await _userAddressRepository.Query().FirstOrDefaultAsync(x => x.Id == uId && x.UserId == u.User.Id);
                            if (userAddress == null)
                            {
                                success = false;
                                message = "設定失敗。";
                            }
                            else
                            {
                                u.User.DefaultShippingAddressId = userAddress.Id;
                                _userRepository.SaveChanges();
                                message = "設定成功。";
                            }
                        }
                        else
                        {
                            success = false;
                            message = "格式錯誤。";
                        }
                    }
                    else
                    {
                        success = false;
                        message = "設定失敗，請選擇常用收貨地址。";
                    }
                }
                else
                {
                    success = false;
                    message = SimplConstants.NO_USER_MESSAGE;
                }
                res.Add("message", message);
                res.Add("success", success);
                return Json(res);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "預設常用收貨地址發生錯誤");
                return BadRequest();
            }
        }

        /// <summary>
        /// 取得會員資料
        /// </summary>
        /// <param name="apiToken"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetUserData([FromBody] ApiTokenForm form)
        {
            try
            {
                var res = await _memberService.GetUserData(form.ApiToken);
                return Json(res);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, " 取得會員資料發生錯誤");
                return BadRequest();
            }
        }

        /// <summary>
        /// 修改會員資料
        /// </summary>
        /// <param name="form"></param>
        /// <param name="apiToken"></param>
        /// <returns></returns>
        [HttpPost("user/edit")]
        public async Task<IActionResult> EditUserData([FromBody] EditUserDataForm form)
        {
            try
            {
                bool success = true;
                string message = "";
                var res = new Dictionary<string, object>();
                var u = _memberService.GetUser(form.ApiToken);
                if (u != null && u.Success && u.User != null)
                {
                    if (string.IsNullOrEmpty(form.NickName))
                    {
                        message += "請輸入暱稱\n";
                    }
                    if (string.IsNullOrEmpty(form.Email))
                    {
                        message += "請輸入Email\n";
                    }
                    else if (!IsValidEmail(form.Email))
                    {
                        message += "Email格式錯誤\n";
                    }
                    if (string.IsNullOrEmpty(form.PhoneNumber))
                    {
                        message += "請輸入手機號碼\n";
                    }
                    else if (form.PhoneNumber.Length > 20)
                    {
                        message += "手機長度不可超過20字元\n";
                    }
                    if (!string.IsNullOrEmpty(form.Telephone) && form.Telephone.Length > 20)
                    {
                        message += "市內電話不可超過20字元\n";
                    }
                    List<User> checkPhoneEmail = _userRepository.Query().Where(x => (x.PhoneNumber == form.PhoneNumber || x.Email == form.Email) && x.Id != u.User.Id).ToList();
                    bool hasPhone = false, hasEmail = false;
                    foreach (User o in checkPhoneEmail)
                    {
                        if (!hasPhone && !string.IsNullOrEmpty(o.PhoneNumber) && o.PhoneNumber.Equals(form.PhoneNumber))
                        {
                            hasPhone = true;
                            message += "手機號碼已被註冊\n";
                        }
                        if (!hasEmail && !string.IsNullOrEmpty(o.Email) && o.Email.Equals(form.Email))
                        {
                            hasEmail = true;
                            message += "電子信箱已被註冊\n";
                        }
                        if (hasPhone && hasEmail) break;
                    }
                    if (string.IsNullOrEmpty(message))
                    {
                        User user = u.User;
                        user.Nickname = form.NickName;
                        user.Email = form.Email;
                        user.PhoneNumber = form.PhoneNumber;
                        user.Telephone = form.Telephone;
                        user.LatestUpdatedOn = DateTime.Now;
                        user.CommonMobileCarrier = form.MobileCarrier;
                        await _userManager.UpdateAsync(user);
                        message = "編輯成功。";
                    }
                    else
                    {
                        success = false;
                    }
                }
                else
                {
                    message = SimplConstants.NO_USER_MESSAGE;
                    success = false;
                }
                res.Add("message", message);
                res.Add("success", success);
                return Json(res);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, " 修改會員資料發生錯誤");
                return BadRequest();
            }
        }

        /// <summary>
        /// 取得會員QRCode
        /// </summary>
        /// <param name = "apiToken" ></ param >
        /// < returns ></ returns >
        [HttpPost("user/authorizationNo")]
        public async Task<IActionResult> GetAuthorizationNo([FromBody] ApiTokenForm form)
        {
            // 每次呼叫API重新生成一組授權碼跟有效時間
            try
            {
                bool success = true;
                string message = "";
                var res = new Dictionary<string, object>();
                var u = _memberService.GetUser(form.ApiToken);
                if (u != null && u.Success && u.User != null)
                {
                    User user = u.User;
                    Guid g;
                    string newGuid;
                    do
                    {
                        g = Guid.NewGuid();
                        newGuid = g.ToString();
                    } while (_userRepository.Query().Where(x => x.MemberDataAuthorization == newGuid).FirstOrDefault() != null);
                    user.MemberDataAuthorization = newGuid;
                    user.LatestUpdatedOn = DateTime.Now;

                    var values = await _systemValueRepository.Query().Where(value => value.Type == "QRCodeEffectiveMinute").FirstOrDefaultAsync();
                    if (values != null)
                    {
                        string effectiveMinute = values.Value;
                        DateTime expiredTime = DateTime.Now;
                        if (Double.TryParse(effectiveMinute, out double effective))
                        {
                            DateTime ex = expiredTime.AddMinutes(effective);
                            user.MemberDataExpirationTime = ex;
                            user.SecurityStamp = string.IsNullOrEmpty(user.SecurityStamp) ? Core.Services.Util.EncryptionTool.GetRandamUpperKey(32) : user.SecurityStamp;
                            user.ConcurrencyStamp = string.IsNullOrEmpty(user.ConcurrencyStamp) ? Guid.NewGuid().ToString() : user.ConcurrencyStamp;
                            await _userManager.UpdateAsync(user);
                            res.Add("expiredTime", ex);
                            res.Add("AuthNo", newGuid);
                        }
                        else
                        {
                            success = false;
                            message = "取得QRCode授權碼失敗";
                        }
                    }
                    else
                    {
                        success = false;
                        message = "取得QRCode授權碼失敗";
                    }
                }
                else
                {
                    success = false;
                    message = SimplConstants.NO_USER_MESSAGE;
                }
                res.Add("message", message);
                res.Add("success", success);
                return Json(res);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "取得QRCode授權碼發生錯誤");
                return BadRequest();
            }
        }

        /// <summary>
        /// 登入產生驗證碼
        /// </summary>
        /// <param name = "user" ></ param >
        /// < returns ></ returns >
        [HttpPost("loginVerificationCode")]
        public async Task<IActionResult> LoginVerificationCode([FromForm] LoginCreateCodeForm form)
        {
            try
            {
                string execDesc = "登入產生驗證碼";
                var res = new Dictionary<string, object>();
                if (form == null)
                {
                    _logger.LogWarning($"{execDesc}警示：參數為null");
                    res.Add("success", false);
                    res.Add("message", "系統發生錯誤，請稍後再試");
                    return Json(res);
                }
                if (!_captchaService.VerifyCheckCode(form.SessId, CaptchaService.TYPE_LOGIN, form.CheckCode))
                {
                    res.Add("message", "圖形驗證碼輸入錯誤。\n 個人代碼及開通密碼，無法用於登入頁，須先進行註冊後才能登入。");
                    res.Add("success", false);
                    return Json(res);
                }
                var u = _userRepository.Query().Where(x => x.Email == form.Account || x.PhoneNumber == form.Account || x.MilitaryNumber == form.Account).FirstOrDefault();
                if (u != null)
                {
                    if (u.DeactivationTime != null)
                    {
                        res.Add("message", "不好意思，該帳號已被停用無法進行登入，如有問題請聯繫客服處理，謝謝。");
                        res.Add("success", false);
                    }
                    else
                    {
                        var s = _userManager.CheckPasswordAsync(u, form.Hash);
                        if (s.Result)
                        {
                            var result = await _memberService.CreateVerificationCode(form.Account, 1);
                            res.Add("message", result.Message);
                            res.Add("success", result.Success);
                        }
                        else
                        {
                            res.Add("message", "帳號或密碼錯誤。");
                            res.Add("success", false);
                        }
                    }
                }
                else
                {
                    res.Add("message", "查無此帳號。\n 個人代碼及開通密碼，無法用於登入頁，須先進行註冊後才能登入。");
                    res.Add("success", false);
                }

                return Json(res);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "登入產生驗證碼發生錯誤");
                return BadRequest();
            }
        }

        /// <summary>
        /// 檢查登入驗證碼
        /// </summary>
        /// <param name = "user" ></ param >
        /// <param name = "code" ></ param >
        /// < returns ></ returns >
        [HttpPost("checkLoginVerificationCode")]
        public async Task<IActionResult> CheckLoginVerificationCode([FromBody] LoginCheckForm model)
        {
            try
            {
                var res = new Dictionary<string, object>();
                bool success = false;
                string message = "";
                if (string.IsNullOrEmpty(model.Account))
                {
                    message = "請輸入帳號。";
                }
                else
                {
                    if (string.IsNullOrEmpty(message))
                    {
                        var u = await _userRepository.Query().Where(x => (x.PhoneNumber == model.Account || x.MilitaryNumber == model.Account || x.Email == model.Account)).FirstOrDefaultAsync();
                        if (u != null)
                        {
                            if (u.DeactivationTime != null)
                            {
                                message = "不好意思，該帳號已被停用無法進行登入，如有問題請聯繫客服處理，謝謝。";
                            }
                            else
                            {
                                var s = _userManager.CheckPasswordAsync(u, model.Hash);
                                if (s.Result)
                                {
                                    var result = await _memberService.CheckVerificationCode(model.Account, model.Code, 1);
                                    // 不能用，輸入錯誤
                                    // 過期，驗證碼已過期請重新發送
                                    if (result.Success)
                                    {
                                        string ipAddr = Request.HttpContext.Connection.RemoteIpAddress.ToString();
                                        string deviceInfo = Request.Headers["User-Agent"].ToString();
                                        byte[] aesKey = RandomNumberGenerator.GetBytes(256 / 8);
                                        Aes256Gcm.Raw raw = new Aes256Gcm.Raw(aesKey);
                                        var token = await _memberService.GetToken(u, ipAddr, deviceInfo, Base64.ToBase64String(aesKey));
                                        var json = new
                                        {
                                            account = model.Account,
                                            hash = model.Hash
                                        };

                                        message = "登入成功";
                                        success = true;
                                        res.Add("apiToken", token.Token);
                                        res.Add("encrypt", Aes256Gcm.String.EncryptToBase64UrlString(raw, JsonSerializer.Serialize(json)));
                                    }
                                    else
                                    {
                                        message = "登入失敗";
                                    }
                                    message = result.Message;
                                    success = result.Success;
                                }
                                else
                                {
                                    message = "檢查失敗，密碼不正確。";
                                }
                            }
                        }
                        else
                        {
                            message = "檢查失敗，帳號不存在。";
                        }
                    }
                }

                res.Add("message", message);
                res.Add("success", success);
                return Json(res);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "登入檢查驗證碼發生錯誤");
                return BadRequest();
            }
        }

        /// <summary>
        /// 註冊會員-個人代碼密碼驗證
        /// </summary>
        /// <param name = "user" ></ param >
        /// < returns ></ returns >
        [HttpPost("registerCheck")]
        public IActionResult RegisterCheck([FromBody] RegisterCheckForm form)
        {
            try
            {
                var res = new Dictionary<string, object>();
                if (string.IsNullOrEmpty(form.MilitaryNumber))
                {
                    res.Add("message", "請輸入個人代碼。");
                    res.Add("success", false);
                }
                else if (string.IsNullOrEmpty(form.MilitaryActivationPassword))
                {
                    res.Add("message", "請輸入開通密碼。");
                    res.Add("success", false);
                }
                else if (!_captchaService.VerifyCheckCode(form.SessId, CaptchaService.TYPE_REGISTER, form.CheckCode))
                {
                    res.Add("message", "圖形驗證碼輸入錯誤。");
                    res.Add("success", false);
                }
                else
                {
                    form.MilitaryNumber = form.MilitaryNumber.Trim();
                    form.MilitaryActivationPassword = form.MilitaryActivationPassword.Trim();

                    var getUserResult = _memberService.GetUserByMilitaryNumber(form.MilitaryNumber);

                    if (getUserResult.Success)
                    {
                        var result = _memberService.RegisterCheck(form.MilitaryActivationPassword, getUserResult.User);

                        return Json(result);
                    }
                    else
                    {
                        res.Add("message", "個人代碼或開通密碼不正確。");
                        res.Add("success", false);
                    }
                }

                return Json(res);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "登入產生驗證碼發生錯誤");
                return BadRequest();
            }
        }

        /// <summary>
        /// 註冊產生驗證碼
        /// 軍人註冊會員專用
        /// </summary>
        /// <param name = "user" ></ param >
        /// < returns ></ returns >
        [HttpPost("registerVerificationCode")]
        public async Task<IActionResult> RegisterVerificationCode(RegisterCreateCodeForm form)
        {
            _logger.LogInformation($"RegisterVerificationCode 軍人註冊產生驗證碼，開始，參數：{JsonSerializer.Serialize(form)}");
            bool success = false;
            string message = "";
            try
            {
                var res = new Dictionary<string, object>();

                if (string.IsNullOrEmpty(form.MilitaryNumber))
                {
                    message = "請輸入個人代碼。";
                }
                else
                {
                    var u = _userRepository.Query().Where(x => x.MilitaryNumber == form.MilitaryNumber).FirstOrDefault();
                    if (u != null)
                    {
                        if (string.IsNullOrEmpty(form.PhoneNumber))
                        {
                            message = "請輸入手機號碼。";
                        }
                        else
                        {
                            var checkPhone = _userRepository.Query().Where(x => x.PhoneNumber == form.PhoneNumber && x.MilitaryNumber != form.MilitaryNumber).FirstOrDefault();
                            if (checkPhone != null)
                            {
                                message = "手機號碼已被註冊";
                            }
                            else
                            {
                                var result = await _memberService.CreateRegisterVerificationCode(form.MilitaryNumber, form.PhoneNumber, 3);
                                message = result.Message;
                                success = result.Success;
                                if (result.Success)
                                {
                                    res.Add("checkCode", result.CheckCode);
                                }
                            }
                        }
                    }
                    else
                    {
                        message = "此個人代碼不存在。";
                    }
                }
                res.Add("message", message);
                res.Add("success", success);
                _logger.LogInformation("RegisterVerificationCode 軍人註冊產生驗證碼，結束");
                return Json(res);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "RegisterVerificationCode 軍人註冊產生驗證碼發生錯誤");
                return BadRequest();
            }
        }

        /// <summary>
        /// 註冊產生驗證碼
        /// 軍眷註冊會員專用，發送Email的驗證碼
        /// </summary>
        /// <param name = "user" ></ param >
        /// < returns ></ returns >
        [HttpPost("registerVerificationCodeByEmail")]
        public async Task<IActionResult> RegisterVerificationCodeByEmail(RegisterCreateCodeByEmailForm form)
        {
            _logger.LogInformation($"RegisterVerificationCodeByEmail 軍眷註冊會員時，發送Email的驗證碼，開始。參數：{JsonSerializer.Serialize(form)}");
            bool success = false;
            string message = "";
            try
            {
                var res = new Dictionary<string, object>();

                if (string.IsNullOrEmpty(form.MilitaryNumber))
                {
                    message = "請輸入個人代碼。";
                }
                else
                {
                    var u = _userRepository.Query().Where(x => x.MilitaryNumber == form.MilitaryNumber).FirstOrDefault();
                    if (u != null)
                    {
                        if (string.IsNullOrEmpty(form.Email))
                        {
                            message = "請輸入電子信箱。";
                        }
                        else
                        {
                            var checkPhone = _userRepository.Query().Where(x => x.PhoneNumber == form.Email && x.MilitaryNumber != form.MilitaryNumber).FirstOrDefault();
                            if (checkPhone != null)
                            {
                                message = "電子信箱已被註冊";
                            }
                            else
                            {
                                var result = await _memberService.CreateRegisterVerificationCodeByEmail(form.MilitaryNumber, 5);
                                message = result.Message;
                                success = result.Success;
                            }
                        }
                    }
                    else
                    {
                        message = "此個人代碼不存在。";
                    }
                }
                res.Add("message", message);
                res.Add("success", success);
                _logger.LogInformation($"RegisterVerificationCodeByEmail 軍眷註冊會員時，發送Email的驗證碼，結束。");
                return Json(res);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "RegisterVerificationCodeByEmail 軍眷註冊產生驗證碼發生錯誤");
                return BadRequest();
            }
        }

        /// <summary>
        /// 軍眷更換信箱產生驗證碼
        /// 軍眷更換信箱專用，發送Email的驗證碼
        /// </summary>
        /// <param name = "user" ></ param >
        /// < returns ></ returns >
        [HttpPost("militaryfamilyChangeEmailVerificationCodeByEmail")]
        public async Task<IActionResult> MilitaryfamilyChangeEmailVerificationCodeByEmail(RegisterCreateCodeByEmailForm form)
        {
            _logger.LogInformation($"militaryfamilyChangeEmailVerificationCodeByEmail 軍眷更換信箱，發送Email的驗證碼，開始。參數：{JsonSerializer.Serialize(form)}");
            bool success = false;
            string message = "";
            try
            {
                var res = new Dictionary<string, object>();

                if (string.IsNullOrEmpty(form.MilitaryNumber))
                {
                    message = "請輸入個人代碼。";
                }
                else
                {
                    var u = _userRepository.Query().Where(x => x.MilitaryNumber == form.MilitaryNumber).FirstOrDefault();
                    if (u != null)
                    {
                        if (string.IsNullOrEmpty(form.Email))
                        {
                            message = "請輸入電子信箱。";
                        }
                        else
                        {
                            var checkPhone = _userRepository.Query().Where(x => x.Email == form.Email && x.MilitaryNumber != form.MilitaryNumber).FirstOrDefault();
                            if (checkPhone != null)
                            {
                                message = "電子信箱已被註冊";
                            }
                            else
                            {
                                var result = await _memberService.MilitaryfamilyChangeEmailVerificationCodeByEmail(form.MilitaryNumber, 7,form);
                                message = result.Message;
                                success = result.Success;
                            }
                        }
                    }
                    else
                    {
                        message = "此個人代碼不存在。";
                    }
                }
                res.Add("message", message);
                res.Add("success", success);
                _logger.LogInformation($"militaryfamilyChangeEmailVerificationCodeByEmail 軍眷更換信箱，發送Email的驗證碼，結束。");
                return Json(res);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "militaryfamilyChangeEmailVerificationCodeByEmail 軍眷更換信箱，發生錯誤");
                return BadRequest();
            }
        }

        /// <summary>
        /// 註冊產生驗證碼
        /// 軍眷註冊會員專用，發送手機號碼的驗證碼
        /// </summary>
        /// <param name = "user" ></ param >
        /// < returns ></ returns >
        [HttpPost("registerVerificationCodeByPhoneNumber")]
        public async Task<IActionResult> RegisterVerificationCodeByPhoneNumber(RegisterCreateCodeForm form)
        {
            _logger.LogInformation($"registerVerificationCodeByPhoneNumber軍眷註冊會員時，發送簡訊的驗證碼，開始。參數：{JsonSerializer.Serialize(form)}");
            bool success = false;
            string message = "";
            try
            {
                var res = new Dictionary<string, object>();

                if (string.IsNullOrEmpty(form.MilitaryNumber))
                {
                    message = "請輸入個人代碼。";
                }
                else
                {
                    var u = _userRepository.Query().Where(x => x.MilitaryNumber == form.MilitaryNumber).FirstOrDefault();
                    if (u != null)
                    {
                        if (string.IsNullOrEmpty(form.PhoneNumber))
                        {
                            message = "請輸入手機號碼。";
                        }
                        else
                        {
                            var checkPhone = _userRepository.Query().Where(x => x.PhoneNumber == form.PhoneNumber && x.MilitaryNumber != form.MilitaryNumber).FirstOrDefault();
                            if (checkPhone != null)
                            {
                                message = "手機號碼已被註冊";
                            }
                            else
                            {
                                var result = await _memberService.CreateRegisterVerificationCodeByPhoneNumber(form.MilitaryNumber, 6);
                                message = result.Message;
                                success = result.Success;
                                if (result.Success)
                                {
                                    res.Add("checkCode", result.CheckCode);
                                }
                            }
                        }
                    }
                    else
                    {
                        message = "此個人代碼不存在。";
                    }
                }
                res.Add("message", message);
                res.Add("success", success);
                _logger.LogInformation($"registerVerificationCodeByPhoneNumber 軍眷註冊會員時，發送簡訊的驗證碼，結束。");
                return Json(res);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "registerVerificationCodeByPhoneNumber 軍眷註冊產生驗證碼發生錯誤");
                return BadRequest();
            }
        }

        /// <summary>
        /// 註冊會員
        /// 軍人註冊專用
        /// </summary>
        /// <param name="pa"></param>
        /// <param name="newPa"></param>
        /// <param name="apitoken"></param>
        /// <returns></returns>
        [HttpPost("registerUser")]
        public async Task<IActionResult> RegisterUser([FromBody] RegisterUserForm form)
        {
            _logger.LogInformation($"RegisterUser軍人註冊會員，開始。參數：{JsonSerializer.Serialize(form)}");
            string execDesc = "註冊使用者資料";
            try
            {
                bool success = true;
                string message = "";
                var res = new Dictionary<string, object>();
                DateTime now = DateTime.Now;
                if (string.IsNullOrEmpty(form.MilitaryNumber))
                {
                    message = "沒有個人代碼。";
                }
                else
                {
                    form.MilitaryNumber = form.MilitaryNumber.Trim();
                    //var u = _userRepository.Query().Where(x => x.MilitaryNumber == form.MilitaryNumber).FirstOrDefault();
                    var user = _memberService.GetByMilitaryNumber(form.MilitaryNumber);
                    if (user != null)
                    {
                        if (string.IsNullOrEmpty(form.UserName))
                        {
                            message += "請輸入暱稱\n";
                        }
                        else
                        {
                            form.UserName = form.UserName.Trim();
                        }
                        if (string.IsNullOrEmpty(form.Password))
                        {
                            message += "請輸入登入密碼\n";
                        }
                        if (string.IsNullOrEmpty(form.CheckPassword))
                        {
                            message += "請輸入確認密碼\n";
                        }
                        if (!string.IsNullOrEmpty(form.Password) && form.Password.Length < 12)
                        {
                            message += "登入密碼長度需大於12字元\n";
                        }
                        List<string> messages = _memberService.checkHashRole(form.Password);
                        foreach (var m in messages)
                        {
                            message += m;
                        }
                        if (!form.Password.Equals(form.CheckPassword))
                        {
                            message += "確認密碼與密碼不相符\n";
                        }
                        if (string.IsNullOrEmpty(form.Email))
                        {
                            message += "請輸入電子信箱\n";
                        }
                        else
                        {
                            form.Email = form.Email.Trim();
                        }
                        if (string.IsNullOrEmpty(form.PhoneNumber))
                        {
                            message += "請輸入手機號碼\n";
                        }
                        else
                        {
                            form.PhoneNumber = form.PhoneNumber.Trim();
                        }

                        if (string.IsNullOrEmpty(message))
                        {
                            var result = await _memberService.RegisterAsync(form);
                            if (result.Succeeded)
                            {
                                try
                                {
                                    _logger.LogInformation($"{execDesc}，更新點數確認點，參數：{JsonSerializer.Serialize(form)}");
                                    result = await _memberService.MilitaryPoints(form.MilitaryNumber, user);
                                    _logger.LogInformation($"{execDesc}，更新點數確認點，回傳：{JsonSerializer.Serialize(result)}");
                                    string resultMsg = $"{execDesc}，更新點數" + (result.Succeeded ? "成功" : "失敗");

                                    if ((now.Year == 2024 && now.Month == 3 && (form.Birthday.Month == 1 || form.Birthday.Month == 2)) || form.Birthday.Month == DateTime.Now.Month)
                                    {
                                        _logger.LogInformation($"{execDesc}，更新紅利點數確認點，參數：{JsonSerializer.Serialize(form)}");
                                        result = await _memberService.RegisterBirthdayBonus(form.MilitaryNumber, form.Birthday, form.Email, form.PhoneNumber);
                                        _logger.LogInformation($"{execDesc}，更新紅利點數確認點，回傳：{JsonSerializer.Serialize(result)}");
                                    }
                                }
                                catch (Exception e)
                                {
                                    _logger.LogError(e, $"{execDesc}，更新點數發生例外");
                                }

                                message = "註冊成功。";
                                res.Add("result", result);

                                if (user.DeactivationTime != null)
                                {
                                    //發信給客服
                                    var systemValue = await _systemValueRepository.Query().Where(x => x.Type.Equals(SimplConstants.SERVICE_EMAIL)).FirstOrDefaultAsync();
                                    if (systemValue != null)
                                    {
                                        //DateTime now = DateTime.Now;
                                        string time = now.Year.ToString() + "-" + string.Format("{0:00}", now.Month) + "-" + string.Format("{0:00}", now.Day) + " " + string.Format("{0:00}", now.Hour) + ":" + string.Format("{0:00}", now.Minute) + ":" + string.Format("{0:00}", now.Second);
                                        StringBuilder mailBody = new StringBuilder();
                                        mailBody.AppendFormat("<p>使用者 {0} 於 {1} 註冊成功。</p>", user.MilitaryNumber, time);

                                        await _iEmailSender.SendEmailAsync(systemValue.Value, "帳號註冊通知", mailBody.ToString(), true);
                                    }
                                }
                            }
                            else
                            {
                                success = false;
                                message = "註冊失敗。";
                            }
                        }
                        else
                        {
                            success = false;
                        }
                    }
                    else
                    {
                        success = false;
                        message = "此個人代碼不存在。";
                    }
                }

                res.Add("success", success);
                res.Add("message", message);
                _logger.LogInformation($"RegisterUser軍人註冊會員，結束，Res:{JsonSerializer.Serialize(res)}");
                
                return Json(res);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "RegisterUser軍人註冊會員發生錯誤");
                return BadRequest();
            }
        }

        /// <summary>
        /// 註冊會員
        /// 軍眷註冊專用
        /// </summary>
        /// <param name="pa"></param>
        /// <param name="newPa"></param>
        /// <param name="apitoken"></param>
        /// <returns></returns>
        [HttpPost("registerDependentsUser")]
        public async Task<IActionResult> RegisterDependentsUser([FromBody] RegisterDependentsUserForm form)
        {
            _logger.LogInformation($"RegisterDependentsUser 軍眷註冊會員，開始，參數：{JsonSerializer.Serialize(form)}");
            string execDesc = "註冊使用者資料";
            try
            {
                bool success = true;
                string message = "";
                var res = new Dictionary<string, object>();
                DateTime now = DateTime.Now;
                if (string.IsNullOrEmpty(form.MilitaryNumber))
                {
                    message = "沒有個人代碼。";
                }
                else
                {
                    form.MilitaryNumber = form.MilitaryNumber.Trim();
                    var u = _userRepository.Query().Where(x => x.MilitaryNumber == form.MilitaryNumber).FirstOrDefault();
                    if (u != null)
                    {
                        if (string.IsNullOrEmpty(form.UserName))
                        {
                            message += "請輸入姓名\n";
                        }
                        else
                        {
                            form.UserName = form.UserName.Trim();
                        }
                        if (string.IsNullOrEmpty(form.Password))
                        {
                            message += "請輸入登入密碼\n";
                        }
                        if (string.IsNullOrEmpty(form.CheckPassword))
                        {
                            message += "請輸入確認密碼\n";
                        }
                        if (!string.IsNullOrEmpty(form.Password) && form.Password.Length < 12)
                        {
                            message += "登入密碼長度需大於12字元\n";
                        }
                        List<string> messages = _memberService.checkHashRole(form.Password);
                        foreach (var m in messages)
                        {
                            message += m;
                        }
                        if (!form.Password.Equals(form.CheckPassword))
                        {
                            message += "確認密碼與密碼不相符\n";
                        }
                        if (form.Sex == null)
                        {
                            message += "請選擇性別\n";
                        }
                        if (form.CityId == null)
                        {
                            message += "請選擇縣市\n";
                        }
                        if (form.AreaId == null)
                        {
                            message += "請選擇鄉鎮市區\n";
                        }
                        if (string.IsNullOrEmpty(form.Address))
                        {
                            message += "請輸入完整地址\n";
                        }

                        if (string.IsNullOrEmpty(message))
                        {
                            var result = await _memberService.DependentsRegisterAsync(form);
                            if (result.Succeeded)
                            {
                                try
                                {
                                    if ((now.Year == 2024 && now.Month == 3 && (form.Birthday.Month == 1 || form.Birthday.Month == 2)) || form.Birthday.Month == DateTime.Now.Month)
                                    {
                                        _logger.LogInformation($"{execDesc}，更新紅利點數確認點，參數：{JsonSerializer.Serialize(form)}");
                                        result = await _memberService.RegisterBirthdayBonus(form.MilitaryNumber, form.Birthday, form.Email, form.PhoneNumber);
                                        _logger.LogInformation($"{execDesc}，更新紅利點數確認點，回傳：{JsonSerializer.Serialize(result)}");
                                    }
                                }
                                catch (Exception ex)
                                {
                                    _logger.LogError(ex, $"{execDesc}，更新紅利點數發生例外");
                                }
                                message = "註冊成功。";
                                res.Add("result", result);

                                if (u.DeactivationTime != null)
                                {
                                    //發信給客服
                                    var systemValue = await _systemValueRepository.Query().Where(x => x.Type.Equals(SimplConstants.SERVICE_EMAIL)).FirstOrDefaultAsync();
                                    if (systemValue != null)
                                    {
                                        
                                        string time = now.Year.ToString() + "-" + string.Format("{0:00}", now.Month) + "-" + string.Format("{0:00}", now.Day) + " " + string.Format("{0:00}", now.Hour) + ":" + string.Format("{0:00}", now.Minute) + ":" + string.Format("{0:00}", now.Second);
                                        StringBuilder mailBody = new StringBuilder();
                                        mailBody.AppendFormat("<p>使用者 {0} 於 {1} 註冊成功。</p>", u.MilitaryNumber, time);

                                        await _iEmailSender.SendEmailAsync(systemValue.Value, "帳號註冊通知", mailBody.ToString(), true);
                                    }
                                }
                            }
                            else
                            {
                                success = false;
                                message = "註冊失敗。";
                            }
                        }
                        else
                        {
                            success = false;
                        }
                    }
                    else
                    {
                        success = false;
                        message = "此個人代碼不存在。";
                    }
                }

                res.Add("success", success);
                res.Add("message", message);
                _logger.LogInformation($"RegisterDependentsUser 軍眷註冊會員，結束，Res:{JsonSerializer.Serialize(res)}");
                return Json(res);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "RegisterDependentsUser 軍眷註冊會員發生錯誤");
                return BadRequest();
            }
        }

        /// <summary>
        /// 忘記密碼產生驗證碼(手機號碼)
        /// </summary>
        /// <param name = "user" ></ param >
        /// < returns ></ returns >
        [HttpGet("forgetPasswordVerificationCode")]
        public async Task<IActionResult> ForgetPasswordVerificationCode(string phoneNumber)
        {
            string execDesc = "忘記密碼產生驗證碼(手機號碼)(Controller)";
            _logger.LogInformation($"{execDesc}開始；參數:{phoneNumber}");
            try
            {
                var res = new Dictionary<string, object>();
                var result = await _memberService.ForgetPasswordVerificationCodeByPhoneNumber(phoneNumber, 2);

                res.Add("message", result.Message);
                res.Add("success", result.Success);
                if (result.Success)
                {
                    res.Add("checkCode", result.CheckCode);
                }
                _logger.LogInformation($"{execDesc}結束");
                return Json(res);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"{execDesc}發生錯誤");
                return BadRequest();
            }
        }

        /// <summary>
        /// 忘記密碼產生驗證碼(電子信箱)
        /// </summary>
        /// <param name = "user" ></ param >
        /// < returns ></ returns >
        [HttpGet("forgetPasswordVerificationCodeByEmail")]
        public async Task<IActionResult> ForgetPasswordVerificationCodeByEmail(string email)
        {
            string execDesc = "忘記密碼產生驗證碼(電子信箱)(Controller)";
            _logger.LogInformation($"{execDesc}開始；參數:{email}");
            try
            {
                var res = new Dictionary<string, object>();
                var result = await _memberService.ForgetPasswordVerificationCodeByEmail(email, 2);

                res.Add("message", result.Message);
                res.Add("success", result.Success);
                if (result.Success)
                {
                    res.Add("checkCode", result.CheckCode);
                }
                _logger.LogInformation($"{execDesc}結束");
                return Json(res);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"{execDesc}發生錯誤");
                return BadRequest();
            }
        }

        /// <summary>
        /// 忘記密碼-修改密碼
        /// </summary>
        /// <param name="pa"></param>
        /// <param name="newPa"></param>
        /// <param name="apitoken"></param>
        /// <returns></returns>
        [HttpPost("changeForgetHash")]
        public async Task<IActionResult> ChangeForgetPassword([FromBody] ChangeForgetPasswordForm form)
        {
            try
            {
                bool success = true;
                string message = "";
                var res = new Dictionary<string, object>();
                if (string.IsNullOrEmpty(form.user))
                {
                    message = "請輸入手機號碼/電子信箱。";
                }
                else
                {
                    var u = _userRepository.Query().Where(x => x.PhoneNumber == form.user || x.Email == form.user).FirstOrDefault();
                    if (u != null)
                    {
                        if (u.DeactivationTime != null)
                        {
                            message = "不好意思，該帳號已被停用無法使用「忘記密碼」的功能，如有問題請聯繫客服處理，謝謝。";
                        }
                        else
                        {
                            if (string.IsNullOrEmpty(form.pa))
                            {
                                message += "請輸入密碼\n";
                            }
                            if (string.IsNullOrEmpty(form.checkPa))
                            {
                                message += "請輸入確認密碼\n";
                            }
                            if (!string.IsNullOrEmpty(form.pa) && (form.pa.Length > 20 || form.pa.Length < 12))
                            {
                                message += "密碼長度需大於12字元小於20字元\n";
                            }
                            List<string> messages = _memberService.checkHashRole(form.pa);
                            foreach (var m in messages)
                            {
                                message += m;
                            }
                            if (!form.pa.Equals(form.checkPa))
                            {
                                message += "確認密碼與密碼不相符\n";
                            }
                            if (string.IsNullOrEmpty(message))
                            {
                                // 更換新密碼
                                var result = await _memberService.ResetPasswordAsync(form.user, form.pa);
                                if (result.Succeeded)
                                {
                                    message = "密碼已更新。";
                                    res.Add("result", result);
                                }
                                else
                                {
                                    success = false;
                                    message = string.Join("; ", result.Errors.Select(e => e.Description));
                                }
                            }
                            else
                            {
                                success = false;
                            }
                        }
                    }
                    else
                    {
                        success = false;
                        message = "此手機號碼的帳號不存在。";
                    }
                }

                res.Add("success", success);
                res.Add("message", message);
                return Json(res);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "修改密碼發生錯誤");
                return BadRequest();
            }
        }

        /// <summary>
        /// 檢查驗證碼
        /// </summary>
        /// <param name = "user" ></ param >
        /// <param name = "code" ></ param >
        /// < returns ></ returns >
        [HttpGet("checkVerificationCode")]
        public async Task<IActionResult> CheckVerificationCode(string user, string code, int type)
        {
            try
            {
                var res = new Dictionary<string, object>();
                bool success = false;
                string message = "";
                if (string.IsNullOrEmpty(user))
                {
                    message += "檢查失敗。\n";
                }
                if (string.IsNullOrEmpty(code))
                {
                    message += "請輸入驗證碼。\n";
                }
                if (string.IsNullOrEmpty(message))
                {
                    var result = await _memberService.CheckVerificationCode(user, code, type);
                    message = result.Message;
                    success = result.Success;
                }

                res.Add("message", message);
                res.Add("success", success);
                return Json(res);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "檢查驗證碼發生錯誤");
                return BadRequest();
            }
        }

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
        /// 取得會員身形資料
        /// </summary>
        /// <param name="apiToken"></param>
        /// <returns></returns>
        [HttpPost("user/clothingSize")]
        public async Task<IActionResult> GetUserClothingSizeData([FromBody]ApiTokenForm form)
        {
            try
            {
                bool success = true;
                string message = "";
                var res = new Dictionary<string, object>();
                var u = _memberService.GetUser(form.ApiToken);
                if (u != null && u.Success && u.User != null)
                {
                    message = "查詢成功";
                    var userClothingSize = await _userClothingSizeRepository.Query().Where(x => x.UserId == u.User.Id).FirstOrDefaultAsync();
                    if (userClothingSize != null)
                    {
                        res.Add("userClothingSize", userClothingSize);
                    }
                    else
                    {
                        res.Add("userClothingSize", null);
                    }
                    var userExClothingSizeList = _userExClothingSizeRepository.Query().Where(x => x.UserId == u.User.Id).ToList();
                    if (userExClothingSizeList != null)
                    {
                        res.Add("userExClothingSize", userExClothingSizeList);
                    }
                    else
                    {
                        res.Add("userExClothingSize", null);
                    }
                }
                else
                {
                    message = SimplConstants.NO_USER_MESSAGE;
                    success = false;
                }
                res.Add("message", message);
                res.Add("success", success);
                return Json(res);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, " 取得會員資料發生錯誤");
                return BadRequest();
            }
        }

        /// <summary>
        /// 後臺用 會員管理-會員明細-身形資料
        /// </summary>
        /// <param name="apiToken"></param>
        /// <returns></returns>
        [HttpGet("bg/user/clothingSize")]
        public async Task<IActionResult> BgGetUserClothingSizeData(long userId)
        {
            try
            {
                bool success = true;
                string message = "";
                var res = new Dictionary<string, object>();
                //var u = _memberService.GetUser(apiToken);
                var u = _userRepository.Query().Where(x => x.Id ==  userId).FirstOrDefault();
                if (u != null)
                {
                    message = "查詢成功";
                    var userClothingSize = await _userClothingSizeRepository.Query().Where(x => x.UserId == u.Id).FirstOrDefaultAsync();
                    if (userClothingSize != null)
                    {
                        res.Add("userClothingSize", userClothingSize);
                    }
                    else
                    {
                        res.Add("userClothingSize", null);
                    }
                    var userExClothingSizeList = _userExClothingSizeRepository.Query().Where(x => x.UserId == u.Id).ToList();
                    if (userExClothingSizeList != null)
                    {
                        res.Add("userExClothingSize", userExClothingSizeList);
                    }
                    else
                    {
                        res.Add("userExClothingSize", null);
                    }
                }
                else
                {
                    message = "查無此人";
                    success = false;
                }
                res.Add("message", message);
                res.Add("success", success);
                return Json(res);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "後台 取得會員量身資料發生錯誤");
                return BadRequest();
            }
        }


        /// <summary>
        /// 新增與修改會員身形資料
        /// </summary>
        /// <param name="form"></param>
        /// <returns></returns>
        [HttpPost("user/clothingSize/edit")]
        public async Task<IActionResult> EditUserClothingSizeData([FromBody] EditUserClothingSizeDataForm form)
        {
            try
            {
                bool success = true;
                string message = "";
                var res = new Dictionary<string, object>();
                var u = _memberService.GetUser(form.ApiToken);
                if (u != null && u.Success && u.User != null)
                {
                    if (form.Height == 0.0m)
                    {
                        message += "請輸入身高\n";
                    }
                    if (form.Weight == 0.0m)
                    {
                        message += "請輸入體重\n";
                    }

                    if (string.IsNullOrEmpty(form.Shoe))
                    {
                        message += "請輸入鞋號\n";
                    }
                    if (form.Head == 0.0m)
                    {
                        message += "請輸入頭圍\n";
                    }
                    if (form.Neck == 0.0m)
                    {
                        message += "請輸入脖圍\n";
                    }
                    if (form.Sleeve == 0.0m)
                    {
                        message += "請輸入袖長\n";
                    }
                    if (form.Waist == 0.0m)
                    {
                        message += "請輸入腰圍\n";
                    }
                    if (form.Hip == 0.0m)
                    {
                        message += "請輸入臀圍\n";
                    }
                    if (form.Thigh == 0.0m)
                    {
                        message += "請輸入腿圍\n";
                    }
                    if (form.Inseam == 0.0m)
                    {
                        message += "請輸入褲長\n";
                    }
                    if (string.IsNullOrEmpty(message))
                    {
                        var userClothingSize = _userClothingSizeRepository.Query()
                            .Where(x => x.UserId == u.User.Id)
                            .FirstOrDefault();
                        if (userClothingSize == null)
                        {
                            //沒有身型資料，新增
                            var clothingSize = new UserClothingSize
                            {
                                UserId = u.User.Id,
                                LatestUpdatedById = u.User.Id, //待修正
                                LatestUpdateOn = DateTime.Now,
                                LatestUpdatedByStoreNo = null,
                                LatestUpdatedByStoreOn = null,
                                Height = form.Height,
                                Weight = form.Weight,
                                Shoe = form.Shoe,
                                Head = form.Head,
                                Neck = form.Neck,
                                Sleeve = form.Sleeve,
                                Waist = form.Waist,
                                Hip = form.Hip,
                                Thigh = form.Thigh,
                                Inseam = form.Inseam
                            };
                            _userClothingSizeRepository.Add(clothingSize);
                            _userClothingSizeRepository.SaveChanges();
                            message = "新增成功";
                        }
                        else if (userClothingSize != null)
                        {
                            //有身型資料，更新
                            userClothingSize.Height = form.Height;
                            userClothingSize.Weight = form.Weight;
                            userClothingSize.Shoe = form.Shoe;
                            userClothingSize.Head = form.Head;
                            userClothingSize.Neck = form.Neck;
                            userClothingSize.Sleeve = form.Sleeve;
                            userClothingSize.Waist = form.Waist;
                            userClothingSize.Hip = form.Hip;
                            userClothingSize.Thigh = form.Thigh;
                            userClothingSize.Inseam = form.Inseam;
                            userClothingSize.LatestUpdatedById = u.User.Id;
                            userClothingSize.LatestUpdateOn = DateTime.Now;
                            userClothingSize.LatestUpdatedByStoreNo = null;
                            userClothingSize.LatestUpdatedByStoreOn = null;

                            _userClothingSizeRepository.SaveChanges();
                            message = "編輯成功";
                        }
                    }
                    else
                    {
                        success = false;
                    }
                }
                else
                {
                    message = SimplConstants.NO_USER_MESSAGE;
                    success = false;
                }
                res.Add("message", message);
                res.Add("success", success);
                return Json(res);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, " 取得身形資料發生錯誤");
                return BadRequest();
            }
        }

        /// <summary>
        /// 取得會員代領人資料
        /// </summary>
        /// <param name="form"></param>
        /// <returns></returns>
        [HttpPost("user/agent/get")]
        public async Task<IActionResult> getUserAgent([FromBody] GetUserAgentDataForm form)
        {
            try
            {
                var res = new Dictionary<string, object>();
                GetUserAgentRepo getUserAgentRepo = await _memberService.GetUserAgent(form);

                res.Add("message", getUserAgentRepo.message);
                res.Add("success", getUserAgentRepo.success);
                res.Add("UserAgent", getUserAgentRepo.userAgentDetail);

                return Json(res);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "取得會員代領人資料發生錯誤");
                return BadRequest();
            }
        }

        /// <summary>
        /// 後臺用 取得會員代領人資料
        /// </summary>
        /// <param name="form"></param>
        /// <returns></returns>
        [HttpPost("bg/user/agent/get")]
        public async Task<IActionResult> bgGetUserAgent([FromBody] BgGetUserAgentDataForm form)
        {
            try
            {
                var res = new Dictionary<string, object>();
                if (form == null || form.UserId == 0)
                {
                    res.Add("success", false);
                    res.Add("message", "查詢不到會員資訊");
                    return Json(res);
                }
                GetUserAgentRepo getUserAgentRepo = await _memberService.BgGetUserAgent(form);

                res.Add("message", getUserAgentRepo.message);
                res.Add("success", getUserAgentRepo.success);
                res.Add("UserAgent", getUserAgentRepo.userAgentDetail);
                return Json(res);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "後台;取得會員代領人資料發生錯誤");
                return BadRequest();
            }
        }

        /// <summary>
        /// 查詢代領人資料
        /// </summary>
        /// <param name="form"></param>
        /// <returns></returns>
        [HttpPost("user/agent/Query")]
        public async Task<IActionResult> QueryUserAgent([FromBody] QueryUserAgentDataForm form)
        {
            try
            {
                var res = new Dictionary<string, object>();
                QueryAgentReport queryRes = await _memberService.QueryUserAgent(form);

                res.Add("message", queryRes.message);
                res.Add("success", queryRes.success);
                res.Add("UserAgent", queryRes.queryAgentDetail);

                return Json(res);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "查詢會員代領人資料發生錯誤");
                return BadRequest();
            }
        }

        /// <summary>
        /// 後台會員明細-代領人設定-待回覆訊息
        /// </summary>
        /// <param name="form"></param>
        /// <returns></returns>
        [HttpPost("bg/user/agent/Query")]
        public async Task<IActionResult> BgQueryUserAgent([FromBody] BgQueryUserAgentDataForm form)
        {
            try
            {
                var res = new Dictionary<string, object>();
                var apiToken = _apiTokenRepository.Query().Where(x => x.UserId == form.UserId).FirstOrDefault();
                if(apiToken != null)
                {
                    QueryUserAgentDataForm data = new QueryUserAgentDataForm
                    {
                        ApiToken = apiToken.Token,
                        IsDelete = form.IsDelete,
                        Status = form.Status
                    };
                    QueryAgentReport queryRes = await _memberService.QueryUserAgent(data);

                    res.Add("message", queryRes.message);
                    res.Add("success", queryRes.success);
                    res.Add("UserAgent", queryRes.queryAgentDetail);
                }
                return Json(res);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "後台;會員明細-代領人設定-待回覆訊息發生錯誤");
                return BadRequest();
            }
        }


        /// <summary>
        /// 新增會員代領人資料
        /// </summary>
        /// <param name="form"></param>
        /// <returns></returns>
        [HttpPost("user/agent/add")]
        public async Task<IActionResult> AddUserAgent([FromBody] AddUserAgentDataForm form)
        {
            try
            {
                var res = new Dictionary<string, object>();
                UserAgentRepo userAgentRepo = await _memberService.AddUserAgent(form);

                res.Add("message", userAgentRepo.message);
                res.Add("success", userAgentRepo.success);
                return Json(res);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "新增會員代領人資料發生錯誤");
                return BadRequest();
            }
        }

        /// <summary>
        /// 手機號碼新增會員代領人資料
        /// </summary>
        /// <param name="form"></param>
        /// <returns></returns>
        [HttpPost("user/agent/addPhone")]
        public async Task<IActionResult> AddUserAgentPhone([FromBody] AddUserAgentPhoneDataForm form)
        {
            try
            {
                var res = new Dictionary<string, object>();
                UserAgentRepo userAgentRepo = await _memberService.AddUserAgentPhone(form);

                res.Add("message", userAgentRepo.message);
                res.Add("success", userAgentRepo.success);
                return Json(res);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "新增會員代領人資料發生錯誤");
                return BadRequest();
            }
        }

        /// <summary>
        /// 停用會員代領人資料
        /// </summary>
        /// <param name="form"></param>
        /// <returns></returns>
        [HttpPost("user/agent/delete")]
        public async Task<IActionResult> DeleteUserAgent([FromBody] DeleteUserAgentDataForm form)
        {
            try
            {
                var res = new Dictionary<string, object>();
                UserAgentRepo userAgentRepo = await _memberService.DeleteUserAgent(form);

                res.Add("message", userAgentRepo.message);
                res.Add("success", userAgentRepo.success);
                return Json(res);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "停用會員代領人資料發生錯誤");
                return BadRequest();
            }
        }

        /// <summary>
        /// 回覆會員代領人
        /// </summary>
        /// <param name="form"></param>
        /// <returns></returns>
        [HttpPost("user/agent/Reply")]
        public async Task<IActionResult> AgentReply([FromBody] AgentReplyDataForm form)
        {
            try
            {
                var res = new Dictionary<string, object>();
                UserAgentRepo userAgentRepo = await _memberService.AgentReply(form);

                res.Add("message", userAgentRepo.message);
                res.Add("success", userAgentRepo.success);
                return Json(res);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, " 回覆會員代領人資料發生錯誤");
                return BadRequest();
            }
        }

        /// <summary>
        /// 取得縣市地區選項
        /// </summary>
        /// <param name = "user" ></ param >
        /// < returns ></ returns >
        [HttpGet("getCityArea")]
        public async Task<IActionResult> GetCityArea()
        {
            try
            {
                var res = new Dictionary<string, object>();
                List<CityArea> cityList = _cityAreaRepository.Query().ToList();
                List<CityArea> city = new List<CityArea>();
                List<CityArea> area = new List<CityArea>();
                foreach (CityArea cityArea in cityList)
                {
                    if (cityArea.Type.Equals("C"))
                    {
                        city.Add(cityArea);
                    }
                    else
                    {
                        area.Add(cityArea);
                    }
                }
                res.Add("city", city);
                res.Add("area", area);
                res.Add("message", "取得縣市地區選項成功");
                res.Add("success", true);
                return Json(res);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "取得縣市地區選項發生錯誤");
                return BadRequest();
            }
        }

        /// <summary>
        /// 取得會員服務條款
        /// </summary>
        /// <returns></returns>
        [HttpGet("membership")]
        public async Task<IActionResult> GetMemberShip()
        {
            try
            {
                var res = new Dictionary<string, object>();
                bool success = false;
                string message = "";
                var u = await _noticeRepository.Query().Where(x => x.Type == "membership" && x.IsPublished).FirstOrDefaultAsync();
                if (u != null)
                {
                    string content = u.Content;
                    res.Add("content", content);
                    success = true;
                }
                else
                {
                    message = "會員服務條款是空";
                }
                res.Add("message", message);
                res.Add("success", success);
                return Json(res);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "取得會員服務條款錯誤");
                return BadRequest();
            }
        }

        /// <summary>
        /// 取得資安聲明
        /// </summary>
        /// <returns></returns>
        [HttpGet("security")]
        public async Task<IActionResult> GetImformationSecurity()
        {
            try
            {
                var res = new Dictionary<string, object>();
                bool success = false;
                string message = "";
                var u = await _noticeRepository.Query().Where(x => x.Type == "security" && x.IsPublished).FirstOrDefaultAsync();
                if (u != null)
                {
                    string content = u.Content;
                    res.Add("content", content);
                    success = true;
                }
                else
                {
                    message = "資安聲明條款是空";
                }
                res.Add("message", message);
                res.Add("success", success);
                return Json(res);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "取得資安聲明條款錯誤");
                return BadRequest();
            }
        }

        /// <summary>
        /// 取得隱私權保護政策
        /// </summary>
        /// <returns></returns>
        [HttpGet("privacy")]
        public async Task<IActionResult> Getprivacy()
        {
            try
            {
                var res = new Dictionary<string, object>();
                bool success = false;
                string message = "";
                var u = await _noticeRepository.Query().Where(x => x.Type == "privacy" && x.IsPublished).FirstOrDefaultAsync();
                if (u != null)
                {
                    string content = u.Content;
                    res.Add("content", content);
                    success = true;
                }
                else
                {
                    message = "隱私權保護政策是空";
                }
                res.Add("message", message);
                res.Add("success", success);
                return Json(res);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "取得隱私權保護政策條款錯誤");
                return BadRequest();
            }
        }

        /// <summary>
        /// 取得退換貨說明
        /// </summary>
        /// <returns></returns>
        [HttpGet("returnOrExchange")]
        public async Task<IActionResult> GetreturnOrExchange()
        {
            try
            {
                var res = new Dictionary<string, object>();
                bool success = false;
                string message = "";
                var u = await _noticeRepository.Query().Where(x => x.Type == "returnOrExchange" && x.IsPublished).FirstOrDefaultAsync();
                if (u != null)
                {
                    string content = u.Content;
                    res.Add("content", content);
                    success = true;
                }
                else
                {
                    message = "退換貨說明是空";
                }
                res.Add("message", message);
                res.Add("success", success);
                return Json(res);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "取得退換貨說明錯誤");
                return BadRequest();
            }
        }

        /// <summary>
        /// 取得註冊完成文案
        /// </summary>
        /// <returns></returns>
        [HttpGet("getRegistrationComplete")]
        public async Task<IActionResult> GetRegisterOver()
        {
            try
            {
                var res = new Dictionary<string, object>();
                bool success = false;
                string message = "";
                var u = await _noticeRepository.Query().Where(x => x.Type == "registrationComplete" && x.IsPublished).FirstOrDefaultAsync();
                if (u != null)
                {
                    string content = u.Content;
                    res.Add("content", content);
                    success = true;
                }
                else
                {
                    message = "取得註冊完成文案是空";
                }
                res.Add("message", message);
                res.Add("success", success);
                return Json(res);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "取得取得註冊完成文案錯誤");
                return BadRequest();
            }
        }

        /// <summary>
        /// 取得Notice內容列表
        /// </summary>
        /// <returns></returns>
        [HttpGet("getNoticeList")]
        public async Task<IActionResult> GetNoticeList()
        {
            try
            {
                var res = new Dictionary<string, object>();
                bool success = false;
                string message = "";
                List<Notice> noticeList = await _noticeRepository.Query().ToListAsync();
                if (noticeList != null)
                {
                    res.Add("NoticeList", noticeList);
                    success = true;
                }
                else
                {
                    message = "取得Notice是空";
                }
                res.Add("message", message);
                res.Add("success", success);
                return Json(res);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "取得Notice內容列表錯誤");
                return BadRequest();
            }
        }

        /// <summary>
        /// 取得Notice內容
        /// </summary>
        /// <returns></returns>
        [HttpGet("getNotice")]
        public async Task<IActionResult> GetNotice(string type)
        {
            try
            {
                var res = new Dictionary<string, object>();
                bool success = false;
                string message = "";
                var u = await _noticeRepository.Query().Where(x => x.Type == type && x.IsPublished).FirstOrDefaultAsync();
                if (u != null)
                {
                    string content = u.Content;
                    res.Add("content", content);
                    success = true;
                }
                else
                {
                    message = "取得Notice內容失敗";
                }
                res.Add("message", message);
                res.Add("success", success);
                return Json(res);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "取得Notice內容錯誤");
                return BadRequest();
            }
        }

        /// <summary>
        ///  檢查token
        /// </summary>
        /// <param name="apiToken"></param>
        /// <returns></returns>
        [HttpGet("checkApiToken")]
        public Task<IActionResult> CheckApiToken(string apiToken)
        {
            try
            {
                var res = new Dictionary<string, object>();
                bool success = false;
                string message = "";
                var u = _memberService.GetUser(apiToken);
                if (u != null && u.Success && u.User != null)
                {
                    success = true;
                }
                else
                {
                    message = SimplConstants.NO_USER_MESSAGE;
                }
                res.Add("message", message);
                res.Add("success", success);
                return Task.FromResult<IActionResult>(Json(res));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "檢查ApiToken發生錯誤");
                return Task.FromResult<IActionResult>(BadRequest());
            }
        }

        /// <summary>
        /// 取得訊息推播列表
        /// </summary>
        /// <returns></returns>
        [HttpPost("notificationPushList")]
        public async Task<IActionResult> GetnotificationPushList([FromBody] NotificationPushListForm form)
        {
            try
            {
                bool success = true;
                string message = "";
                var res = new Dictionary<string, object>();
                DateTime currDateTime = DateTime.Now;

                var u = _memberService.GetUser(form.apiToken);
                if (u != null && u.Success && u.User != null)
                {
                    List<PushListForm> PushList = new List<PushListForm>();
                    // 0 = false, 1 = true,
                    var NotificationPushList = await _messageSendLogRepository.Query()
                        .Where(x => x.UserId == u.User.Id 
                            && x.IsCancel != true 
                            && x.IsPush
                            && x.PushSendTime.HasValue)
                        .OrderByDescending(x => x.PushSendTime)
                        .ToListAsync();
                    if (NotificationPushList.Count() == 0)
                    {
                        success = true;
                        res.Add("pushList", PushList);
                        message = "呼叫成功。";
                        // message = "呼叫失敗。";
                    }
                    else
                    {
                        foreach (MessageSendLog item in NotificationPushList)
                        {
                            PushListForm pList = new PushListForm();
                            pList.NotifId = item.Id;
                            pList.Type = item.Type;
                            switch (pList.Type)
                            {
                                case 1:
                                    pList.TypeName = "活動";
                                    break;

                                case 2:
                                    pList.TypeName = "個人";
                                    break;

                                case 3:
                                    pList.TypeName = "訂單";
                                    break;

                                default:
                                    pList.TypeName = "";
                                    break;
                            }
                            pList.Title = item.Title;
                            pList.Content = item.Content;
                            DateTime? sendTime = item.ScheduledDate.HasValue ? item.ScheduledDate.Value : (item.PushSendTime.HasValue ? (item.PushSendTime.Value.Year == 2000 ? item.CreatedOn : item.PushSendTime) : item.CreatedOn);
                            if (sendTime == null)
                            {
                                pList.SendTime = "";
                            }
                            else
                            {
                                pList.SendTime = $"{(sendTime.Value.Year - 1911):D3}/{sendTime.Value.Month:D2}/{sendTime.Value.Day:D2} {sendTime.Value.Hour:D2}:{sendTime.Value.Minute:D2}:{sendTime.Value.Second:D2}";
                            }
                            pList.IsRead = item.IsRead;
                            pList.ReadTime = item.ReadTime;
                            pList.AppNoticeUrl = item.AppNoticeUrl;
                            pList.ClickUrl = item.ClickUrl;
                            PushList.Add(pList);
                        }
                        res.Add("pushList", PushList);
                        message = "呼叫成功。";
                    }
                    res.Add("message", message);
                    res.Add("success", success);

                    return Json(res);
                }
                else
                {
                    res.Add("message", SimplConstants.NO_USER_MESSAGE);
                    res.Add("success", false);

                    return Json(res);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "取得訊息推播列表發生錯誤");
                return BadRequest();
            }
        }

        /// <summary>
        /// 已讀訊息
        /// </summary>
        /// <returns></returns>
        [HttpPost("notificationIsReaded")]
        public async Task<IActionResult> NotificationIsReaded([FromBody] NotificationForm form)
        {
            _logger.LogInformation($"notificationIsReaded 已讀訊息 開始, 參數：{JsonSerializer.Serialize(form)}");
            try
            {
                bool success = true;
                string message = "";
                int nonReadCount = 0;
                var res = new Dictionary<string, object>();

                var u = _memberService.GetUser(form.ApiToken);
                if (u == null || !u.Success || u.User == null)
                {
                    success = false;
                    message = SimplConstants.NO_USER_MESSAGE;

                    res.Add("message", message);
                    res.Add("success", success);
                    _logger.LogWarning("NotificationIsReaded 已讀訊息 ApiToken 錯誤");
                    return Json(res);
                }

                var notification = _messageSendLogRepository.Query().Where(x => x.Id == form.Id && x.UserId == u.User.Id).FirstOrDefault();
                if (notification == null)
                {
                    success = false;
                    message = "訊息不存在。";
                }
                else
                {
                    if (notification.IsRead != true)
                    {
                        notification.IsRead = true;
                        notification.ReadTime = DateTime.Now;
                        await _messageSendLogRepository.SaveChangesAsync();
                    }

                    nonReadCount = _messageSendLogService.QueryNonReadCount(u.User.Id);

                    success = true;
                    message = "已讀訊息更新成功。";
                }

                res.Add("nonReadCount", nonReadCount);
                res.Add("message", message);
                res.Add("success", success);
                _logger.LogInformation("notificationIsReaded 已讀訊息 結束");
                return Json(res);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "已讀訊息更新發生錯誤");
                return BadRequest();
            }
        }

        /// <summary>
        /// 刪除常用收貨地址
        /// </summary>
        /// <param name="userAddressId"></param>
        /// <param name="apiToken"></param>
        /// <returns></returns>
        [HttpPost("userAddress/delete")]
        public async Task<IActionResult> DeleteUserAddress([FromBody] DefaultUserAddressForm form)
        {
            try
            {
                bool success = true;
                string message = "";
                var res = new Dictionary<string, object>();
                var u = _memberService.GetUser(form.ApiToken);

                if (u != null && u.Success && u.User != null)
                {
                    if (!string.IsNullOrEmpty(form.UserAddressId))
                    {
                        long uId;
                        if (long.TryParse(form.UserAddressId, out uId))
                        {
                            var userAddress = await _userAddressRepository.Query().FirstOrDefaultAsync(x => x.Id == uId && x.UserId == u.User.Id);

                            if (userAddress == null)
                            {
                                success = false;
                                message = "查詢不到常用收貨地址";
                            }
                            else
                            {
                                var addr = _addressRepository.Query().Where(x => x.Id == userAddress.AddressId).FirstOrDefault();
                                if (u.User.DefaultShippingAddressId == uId)
                                {
                                    u.User.DefaultShippingAddressId = null;
                                    _userRepository.SaveChanges();
                                }
                                // 刪除user跟addr關聯表格資料
                                _userAddressRepository.Remove(userAddress);
                                _userAddressRepository.SaveChanges();
                                if (addr != null)
                                {
                                    // 刪除addr資料
                                    _addressRepository.Remove(addr);
                                    _addressRepository.SaveChanges();
                                }

                                message = "刪除成功。";
                            }
                        }
                        else
                        {
                            success = false;
                            message = "格式錯誤。";
                        }
                    }
                    else
                    {
                        success = false;
                        message = "請選擇常用收貨地址。";
                    }
                }
                else
                {
                    success = false;
                    message = SimplConstants.NO_USER_MESSAGE;
                }
                res.Add("message", message);
                res.Add("success", success);
                return Json(res);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "刪除常用收貨地址發生錯誤");
                return BadRequest();
            }
        }

        /// <summary>
        /// 取得暱稱
        /// </summary>
        /// <returns></returns>
        [HttpPost("getNickname")]
        public async Task<IActionResult> GetNickname([FromBody] UserIdForm form)
        {
            try
            {
                bool success = true;
                string message = "";
                var res = new Dictionary<string, object>();
                if (string.IsNullOrEmpty(form.UserId))
                {
                    message = "請輸入使用者ID";
                    success = false;
                }
                else
                {
                    long uId;
                    if (long.TryParse(form.UserId, out uId))
                    {
                        var user = await _userRepository.Query().Where(x => x.Id == uId).FirstOrDefaultAsync();
                        if (user == null)
                        {
                            success = false;
                            message = "查詢不到使用者。";
                        }
                        else
                        {
                            var nickname = user.Nickname;
                            message = "查詢成功。";
                            res.Add("nickname", nickname);
                        }
                    }
                    else
                    {
                        success = false;
                        message = "格式錯誤。";
                    }
                }

                res.Add("message", message);
                res.Add("success", success);

                return Json(res);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "取得暱稱發生錯誤");
                return BadRequest();
            }
        }

        [HttpPost("registerDeviceToken")]
        public async Task<IActionResult> RegisterDeviceToken([FromBody] RegisterUserDeviceToken form)
        {
            var execDesc = "註冊使用者DeviceToken";

            try
            {
                _logger.LogInformation($"{execDesc}開始；參數:{JsonSerializer.Serialize(form)}");
                var success = true;
                var message = $"{execDesc}成功";
                var res = new Dictionary<string, object>();
                var userInfo = _memberService.GetUser(form?.ApiToken);
                if (userInfo != null && userInfo.Success && userInfo.User != null)
                {
                    var isSuccess = await _memberService.RegisterDeviceTokenAsync(userInfo.User, form.DeviceType, form.DeviceToken);

                    if (!isSuccess)
                    {
                        success = false;
                        message = $"{execDesc}失敗";
                    }
                }
                else
                {
                    success = false;
                    message = SimplConstants.NO_USER_MESSAGE;
                }
                res.Add("success", success);
                res.Add("message", message);

                _logger.LogInformation($"{execDesc}結束；參數:{JsonSerializer.Serialize(Json(res))}");
                return await Task.FromResult<IActionResult>(Json(res));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"{execDesc}發生錯誤");
                return await Task.FromResult<IActionResult>(BadRequest());
            }
        }

        /// <summary>
        /// 刪除帳號
        /// </summary>
        /// <param name = "user" ></ param >
        /// <param name = "code" ></ param >
        /// < returns ></ returns >
        [HttpPost("removeAccount")]
        public async Task<IActionResult> RemoveAccount([FromBody] removeCheckForm form)
        {
            try
            {
                var res = new Dictionary<string, object>();
                bool success = false;
                string message = "";
                if (string.IsNullOrEmpty(form.Account))
                {
                    message = "請輸入帳號。";
                }
                else
                {
                    if (string.IsNullOrEmpty(message))
                    {
                        var u = await _userRepository.Query().Where(x => (x.PhoneNumber == form.Account || x.MilitaryNumber == form.Account || x.Email == form.Account)).FirstOrDefaultAsync();
                        if (u != null)
                        {
                            var s = _userManager.CheckPasswordAsync(u, form.Hash);
                            if (s.Result)
                            {
                                var result = await _memberService.CheckVerificationCode(form.Account, form.Code, 4);
                                // 不能用，輸入錯誤
                                // 過期，驗證碼已過期請重新發送
                                if (result.Success)
                                {
                                    DateTime now = DateTime.Now;
                                    u.DeactivationTime = now;
                                    u.RegistrationTime = null;
                                    u.IsManualDeactivation = false;
                                    await _userRepository.SaveChangesAsync();
                                    _logger.LogInformation($"{u.MilitaryNumber} 帳號已停用");

                                    var token = _apiTokenRepository.Query().Where(x => x.UserId == u.Id).FirstOrDefault();
                                    if (token != null)
                                    {
                                        token.ExpiredDate = now.AddMinutes(-10);

                                        await _memberService.UpdateApiToken(token);
                                    }

                                    //發信給客服
                                    var systemValue = await _systemValueRepository.Query().Where(x => x.Type.Equals(SimplConstants.SERVICE_EMAIL)).FirstOrDefaultAsync();
                                    if (systemValue != null)
                                    {
                                        string time = now.Year.ToString() + "-" + string.Format("{0:00}", now.Month) + "-" + string.Format("{0:00}", now.Day) + " " + string.Format("{0:00}", now.Hour) + ":" + string.Format("{0:00}", now.Minute) + ":" + string.Format("{0:00}", now.Second);
                                        StringBuilder mailBody = new StringBuilder();
                                        mailBody.AppendFormat("<p>使用者 {0} 於 {1} 被停用。</p>", u.MilitaryNumber, time);
                                        mailBody.AppendFormat("<p>如果使用者需要重新啟用帳號，需要重新註冊。</p>");
                                        await _iEmailSender.SendEmailAsync(systemValue.Value, "帳號停用通知", mailBody.ToString(), true);
                                    }

                                    message = "刪除帳號成功。";
                                    success = true;
                                }
                                else
                                {
                                    message = "刪除帳號失敗。";
                                }
                                message = result.Message;
                            }
                            else
                            {
                                message = "檢查失敗，密碼不正確。";
                            }
                        }
                        else
                        {
                            message = "檢查失敗，帳號不存在。";
                        }
                    }
                }

                res.Add("message", message);
                res.Add("success", success);
                return Json(res);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "刪除帳號發生錯誤");
                return BadRequest();
            }
        }

        /// <summary>
        /// 刪除帳號產生驗證碼
        /// </summary>
        /// <param name = "user" ></ param >
        /// < returns ></ returns >
        [HttpPost("removeVerificationCode")]
        public async Task<IActionResult> RemoveVerificationCode([FromForm] LoginCreateCodeForm form)
        {
            string execDesc = "刪除帳號產生驗證碼";
            _logger.LogInformation($"{execDesc}開始，參數: {JsonSerializer.Serialize(form)}");
            try
            {
                var res = new Dictionary<string, object>();
                if (!_captchaService.VerifyCheckCode(form.SessId, CaptchaService.TYPE_REMOVE_ACCOUNT, form.CheckCode))
                {
                    res.Add("message", "圖形驗證碼輸入錯誤。");
                    res.Add("success", false);
                    return Json(res);
                }
                var u = _userRepository.Query().Where(x => x.Email == form.Account || x.PhoneNumber == form.Account || x.MilitaryNumber == form.Account).FirstOrDefault();
                if (u != null)
                {
                    if (u.DeactivationTime != null)
                    {
                        res.Add("message", "不好意思，該帳號已被停用無法使用此功能，如有需要請聯繫客服，謝謝。");
                        res.Add("success", false);
                    }
                    else
                    {
                        var s = _userManager.CheckPasswordAsync(u, form.Hash);
                        if (s.Result)
                        {
                            var result = await _memberService.CreateVerificationCode(form.Account, 4);
                            res.Add("message", result.Message);
                            res.Add("success", result.Success);
                        }
                        else
                        {
                            res.Add("message", "帳號或密碼錯誤。");
                            res.Add("success", false);
                        }
                    }
                }
                else
                {
                    res.Add("message", "查無此帳號。");
                    res.Add("success", false);
                }

                return Json(res);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "刪除帳號產生驗證碼發生錯誤");
                return BadRequest();
            }
        }

        /// <summary>
        /// 寄送客服案件訊息
        /// </summary>
        /// <param name="ApiToken"></param>
        /// <returns></returns>
        //[HttpPost("caseNotice")]
        //public IActionResult CaseNotice([FromBody] CaseNoticeForm form)
        //{
        //    try
        //    {
        //        bool success = false;
        //        string message = "";
        //        var res = new Dictionary<string, object>();

        //        if (string.IsNullOrEmpty(form.CsNo))
        //        {
        //            message = "案件編號為null。";
        //            success = false;
        //            res.Add("success", success);
        //            res.Add("message", message);
        //            return Json(res);
        //        }
        //        if (form.Class == 0)
        //        {
        //            message = "通知分類不能為空。";
        //            success = false;
        //            res.Add("success", success);
        //            res.Add("message", message);
        //            return Json(res);
        //        }
        //        if (!form.IsPush)
        //        {
        //            message = "是否推播不能為空。";
        //            success = false;
        //            res.Add("success", success);
        //            res.Add("message", message);
        //            return Json(res);
        //        }
        //        if (!form.IsSms)
        //        {
        //            message = "是否寄送簡訊不能為空。";
        //            success = false;
        //            res.Add("success", success);
        //            res.Add("message", message);
        //            return Json(res);
        //        }
        //        if (!form.IsEmail)
        //        {
        //            message = "是否寄送Email不能為空。";
        //            success = false;
        //            res.Add("success", success);
        //            res.Add("message", message);
        //            return Json(res);
        //        }
        //        if (!form.IsRightNow)
        //        {
        //            message = "是否立即發送不能為空。";
        //            success = false;
        //            res.Add("success", success);
        //            res.Add("message", message);
        //            return Json(res);
        //        }
        //        bool result = _memberService.CaseNotice(form);
        //        if (result == true)
        //        {
        //            message = "寄送訊息成功。";
        //            success = true;
        //            res.Add("success", success);
        //            res.Add("message", message);
        //        }
        //        else
        //        {
        //            message = "案件不存在，無法寄送訊息。";
        //            success = false;
        //            res.Add("success", success);
        //            res.Add("message", message);
        //        }

        //        return Json(res);
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex, "寄送訊息失敗");
        //        return BadRequest();
        //    }
        //}

        /// <summary>
        /// 寄送代領人資訊
        /// 設定人 TO 代領人
        /// </summary>
        /// <param name="apiToken"></param>
        /// <returns></returns>
        [HttpPost("agentReq")]
        public IActionResult AgentReq([FromBody] AgentForm form)
        {
            try
            {
                bool success = false;
                string message = "";
                var res = new Dictionary<string, object>();
                if (string.IsNullOrEmpty(form.ApiToken))
                {
                    message = "找不到使用者。";
                    res.Add("success", success);
                    res.Add("message", message);
                    return Json(res);
                }
                var u = _memberService.GetUser(form.ApiToken);
                if (u == null || !u.Success || u.User == null)
                {
                    message = SimplConstants.NO_USER_MESSAGE;
                    res.Add("success", success);
                    res.Add("message", message);
                    return Json(res);
                }

                if (form.NickNameId == 0)
                {
                    message = "暱稱Id不能為空值。";
                    success = false;
                    res.Add("success", success);
                    res.Add("message", message);
                    return Json(res);
                }
                if (form.Class == 0)
                {
                    message = "通知分類不能為空。";
                    success = false;
                    res.Add("success", success);
                    res.Add("message", message);
                    return Json(res);
                }
                if (!form.IsPush)
                {
                    message = "是否推播不能為空。";
                    success = false;
                    res.Add("success", success);
                    res.Add("message", message);
                    return Json(res);
                }
                if (!form.IsSms)
                {
                    message = "是否寄送簡訊不能為空。";
                    success = false;
                    res.Add("success", success);
                    res.Add("message", message);
                    return Json(res);
                }
                if (!form.IsEmail)
                {
                    message = "是否寄送Email不能為空。";
                    success = false;
                    res.Add("success", success);
                    res.Add("message", message);
                    return Json(res);
                }
                if (!form.IsRightNow)
                {
                    message = "是否立即發送不能為空。";
                    success = false;
                    res.Add("success", success);
                    res.Add("message", message);
                    return Json(res);
                }
                bool result = _memberService.AgentNoticeReq(form, u.User);
                if (result == true)
                {
                    message = "寄送訊息成功。";
                    success = true;
                    res.Add("success", success);
                    res.Add("message", message);
                }
                else
                {
                    message = "案件不存在，無法寄送訊息。";
                    success = false;
                    res.Add("success", success);
                    res.Add("message", message);
                }

                return Json(res);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "寄送訊息失敗");
                return BadRequest();
            }
        }

        /// <summary>
        /// 寄送代領人回覆資訊
        /// 代領人 TO 設定人
        /// </summary>
        /// <param name="apiToken"></param>
        /// <returns></returns>
        [HttpPost("agentResp")]
        public IActionResult AgentResp([FromBody] CustomForm form)
        {
            try
            {
                bool success = false;
                string message = "";
                var res = new Dictionary<string, object>();
                if (string.IsNullOrEmpty(form.ApiToken))
                {
                    message = "找不到使用者。";
                    res.Add("success", success);
                    res.Add("message", message);
                    return Json(res);
                }
                var u = _memberService.GetUser(form.ApiToken);
                if (u == null || !u.Success || u.User == null)
                {
                    message = SimplConstants.NO_USER_MESSAGE;
                    res.Add("success", success);
                    res.Add("message", message);
                    return Json(res);
                }

                if (form.NickNameId == 0)
                {
                    message = "訂購人暱稱Id不能為空值。";
                    success = false;
                    res.Add("success", success);
                    res.Add("message", message);
                    return Json(res);
                }
                if (form.Class == 0)
                {
                    message = "通知分類不能為空。";
                    success = false;
                    res.Add("success", success);
                    res.Add("message", message);
                    return Json(res);
                }
                if (!form.IsPush)
                {
                    message = "是否推播不能為空。";
                    success = false;
                    res.Add("success", success);
                    res.Add("message", message);
                    return Json(res);
                }
                if (!form.IsSms)
                {
                    message = "是否寄送簡訊不能為空。";
                    success = false;
                    res.Add("success", success);
                    res.Add("message", message);
                    return Json(res);
                }
                if (!form.IsEmail)
                {
                    message = "是否寄送Email不能為空。";
                    success = false;
                    res.Add("success", success);
                    res.Add("message", message);
                    return Json(res);
                }
                if (!form.IsRightNow)
                {
                    message = "是否立即發送不能為空。";
                    success = false;
                    res.Add("success", success);
                    res.Add("message", message);
                    return Json(res);
                }
                bool result = _memberService.AgentNoticeResp(form, u.User);
                if (result == true)
                {
                    message = "寄送訊息成功。";
                    success = true;
                    res.Add("success", success);
                    res.Add("message", message);
                }
                else
                {
                    message = "案件不存在，無法寄送訊息。";
                    success = false;
                    res.Add("success", success);
                    res.Add("message", message);
                }

                return Json(res);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "寄送訊息失敗");
                return BadRequest();
            }
        }

        [HttpPost("push")]
        public async Task<IActionResult> Push([FromBody] PushMessagingForm form)
        {
            var message = string.Empty;
            var success = false;
            var res = new Dictionary<string, object>();

            if (string.IsNullOrEmpty(form?.ApiToken))
            {
                message = "找不到使用者。";
                res.Add("success", success);
                res.Add("message", message);
                return Json(res);
            }

            /*var u = _memberService.GetUser(form?.ApiToken);

            if (u.User == null)
            {
                message = "找不到使用者。";
                res.Add("success", success);
                res.Add("message", message);
                return Json(res);
            }*/

            if (string.IsNullOrEmpty(form?.DeviceToken))
            {
                message = "找不到使用者的裝置Token。";
                res.Add("success", success);
                res.Add("message", message);
                return Json(res);
            }

            try
            {
                // 設定接收訊息的對象的 FCM token
                var receiverToken = form.DeviceToken;
                var title = "標題測試";
                var body = "內容測試";
                var response = await _firebaseMessagingService.SendMessageAsync(receiverToken, title, body);

                return await Task.FromResult<IActionResult>(Ok());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Firebase 推播發生錯誤");

                return await Task.FromResult<IActionResult>(BadRequest());
            }
        }

        [HttpPost("allNotificationCount")]
        public async Task<IActionResult> AllNotificationCount([FromBody] ApiTokenForm form)
        {
            var message = string.Empty;
            var success = false;
            var res = new Dictionary<string, object>();

            if (string.IsNullOrEmpty(form?.ApiToken))
            {
                message = "找不到使用者。";
                res.Add("success", success);
                res.Add("message", message);
                res.Add("notificationCount", 0);
                return Json(res);
            }

            var u = _memberService.GetUser(form?.ApiToken);

            if (u == null || !u.Success || u.User == null)
            {
                message = SimplConstants.NO_USER_MESSAGE;
                res.Add("success", success);
                res.Add("message", message);
                res.Add("notificationCount", 0);
                return Json(res);
            }

            try
            {
                var NotificationPushList = await _messageSendLogRepository.Query().Where(x => x.UserId == u.User.Id && x.IsCancel != true && x.IsPush == true && x.PushSendTime.HasValue).OrderByDescending(x => x.CreatedOn).ToListAsync();
                int notificationCount = 0;
                foreach (MessageSendLog item in NotificationPushList)
                {
                    if (item.IsRead != true)
                    {
                        notificationCount = notificationCount + 1;
                    }
                }
                message = "取得通知總數成功。";
                res.Add("success", success);
                res.Add("message", message);
                res.Add("notificationCount", notificationCount);

                return Json(res);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "取得通知總數發生錯誤");
                message = "取得通知總數發生錯誤。";
                res.Add("success", success);
                res.Add("message", message);
                res.Add("notificationCount", 0);

                return Json(res);
            }
        }

        /// <summary>
        /// 提前更新會員Email
        /// 軍人註冊會員專用
        /// </summary>
        /// <returns></returns>
        [HttpPost("updateEmail")]
        public async Task<IActionResult> UpdateEmail([FromBody] UpdateEmailForm form)
        {
            try
            {
                bool success = true;
                string message = "";
                var res = new Dictionary<string, object>();
                if (string.IsNullOrEmpty(form.MilitaryNumber))
                {
                    message = "沒有個人代碼。";
                }
                else
                {
                    form.MilitaryNumber = form.MilitaryNumber.Trim();
                    var u = await _userRepository.Query().Where(x => x.MilitaryNumber == form.MilitaryNumber).FirstOrDefaultAsync();
                    if (u != null)
                    {
                        if (string.IsNullOrEmpty(form.Email))
                        {
                            message += "請輸入電子信箱\n";
                        }
                        else
                        {
                            form.Email = form.Email.ToLower().Trim();
                        }

                        if (string.IsNullOrEmpty(form.PhoneNumber))
                        {
                            message += "請輸入手機號碼\n";
                        }
                        else
                        {
                            form.PhoneNumber = form.PhoneNumber.Trim();
                        }

                        List<User> checkPhoneEmail = _userRepository.Query().Where(x => (x.PhoneNumber == form.PhoneNumber || x.Email == form.Email) &&　x.MilitaryNumber != form.MilitaryNumber).ToList();
                        bool hasPhone = false, hasEmail = false;
                        foreach (User o in checkPhoneEmail)
                        {
                            if (!hasPhone && !string.IsNullOrEmpty(o.PhoneNumber) && o.PhoneNumber.Equals(form.PhoneNumber))
                            {
                                hasPhone = true;
                                message += "手機號碼已被註冊\n";
                            }
                            if (!hasEmail && !string.IsNullOrEmpty(o.Email) && o.Email.ToLower().Equals(form.Email))
                            {
                                hasEmail = true;
                                message += "電子信箱已被註冊\n";
                            }
                            if (hasPhone && hasEmail) break;
                        }

                        if (string.IsNullOrEmpty(message))
                        {
                            u.Email = form.Email;
                            u.PhoneNumber = form.PhoneNumber;
                            await _userRepository.SaveChangesAsync();
                        }
                        else
                        {
                            success = false;
                        }
                    }
                    else
                    {
                        success = false;
                        message = "此個人代碼不存在。";
                    }
                }

                res.Add("success", success);
                res.Add("message", message);
                return Json(res);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "更新會員Email發生錯誤");
                return BadRequest();
            }
        }

        /// <summary>
        /// 提前更新會員Email
        /// 軍眷註冊會員專用
        /// </summary>
        /// <returns></returns>
        [HttpPost("dependentsUpdateEmail")]
        public async Task<IActionResult> DependentsUpdateEmail([FromBody] UpdateEmailForm form)
        {
            try
            {
                _logger.LogInformation($"軍眷註冊會員，提前更新會員Email，開始。參數：{JsonSerializer.Serialize(form)}");
                bool success = true;
                string message = "";
                var res = new Dictionary<string, object>();
                if (string.IsNullOrEmpty(form.MilitaryNumber))
                {
                    message = "沒有個人代碼。";
                }
                else
                {
                    form.MilitaryNumber = form.MilitaryNumber.Trim();
                    var u = await _userRepository.Query().Where(x => x.MilitaryNumber == form.MilitaryNumber).FirstOrDefaultAsync();
                    if (u != null)
                    {
                        if (string.IsNullOrEmpty(form.Email))
                        {
                            message += "請輸入電子信箱\n";
                        }
                        else
                        {
                            form.Email = form.Email.ToLower().Trim();
                        }

                        List<User> checkPhoneEmail = _userRepository.Query().Where(x => x.Email == form.Email && x.MilitaryNumber != form.MilitaryNumber).ToList();
                        bool hasEmail = false;
                        foreach (User o in checkPhoneEmail)
                        {
                            if (!hasEmail && !string.IsNullOrEmpty(o.Email) && o.Email.ToLower().Equals(form.Email))
                            {
                                hasEmail = true;
                                message += "電子信箱已被註冊\n";
                            }
                            if (hasEmail) break;
                        }

                        if (string.IsNullOrEmpty(message))
                        {
                            u.Email = form.Email;
                            await _userRepository.SaveChangesAsync();
                            message = "電子信箱更新成功";
                        }
                        else
                        {
                            success = false;
                        }
                    }
                    else
                    {
                        success = false;
                        message = "此個人代碼不存在。";
                    }
                }

                res.Add("success", success);
                res.Add("message", message);
                _logger.LogInformation("軍眷註冊會員，提前更新會員Email，結束。");
                return Json(res);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "更新會員Email發生錯誤");
                return BadRequest();
            }
        }

        /// <summary>
        /// 提前更新會員PhoneNumber
        /// 軍眷註冊會員專用
        /// </summary>
        /// <returns></returns>
        [HttpPost("dependentsUpdatePhoneNumber")]
        public async Task<IActionResult> DependentsUpdatePhoneNumber([FromBody] UpdateEmailForm form)
        {
            try
            {
                _logger.LogInformation($"軍眷註冊會員，提前更新會員PhoneNumber，開始。參數：{JsonSerializer.Serialize(form)}");
                bool success = true;
                string message = "";
                var res = new Dictionary<string, object>();
                if (string.IsNullOrEmpty(form.MilitaryNumber))
                {
                    message = "沒有個人代碼。";
                }
                else
                {
                    form.MilitaryNumber = form.MilitaryNumber.Trim();
                    var u = await _userRepository.Query().Where(x => x.MilitaryNumber == form.MilitaryNumber).FirstOrDefaultAsync();
                    if (u != null)
                    {
                        if (string.IsNullOrEmpty(form.PhoneNumber))
                        {
                            message += "請輸入手機號碼\n";
                        }
                        else
                        {
                            form.PhoneNumber = form.PhoneNumber.Trim();
                        }

                        List<User> checkPhoneEmail = _userRepository.Query().Where(x => x.PhoneNumber == form.PhoneNumber && x.MilitaryNumber != form.MilitaryNumber).ToList();
                        bool hasPhone = false;
                        foreach (User o in checkPhoneEmail)
                        {
                            if (!hasPhone && !string.IsNullOrEmpty(o.PhoneNumber) && o.PhoneNumber.Equals(form.PhoneNumber))
                            {
                                hasPhone = true;
                                message += "手機號碼已被註冊\n";
                            }
                            if (hasPhone) break;
                        }

                        if (string.IsNullOrEmpty(message))
                        {
                            u.PhoneNumber = form.PhoneNumber;
                            await _userRepository.SaveChangesAsync();
                        }
                        else
                        {
                            success = false;
                        }
                    }
                    else
                    {
                        success = false;
                        message = "此個人代碼不存在。";
                    }
                }

                res.Add("success", success);
                res.Add("message", message);
                _logger.LogInformation("軍眷註冊會員，提前更新會員PhoneNumber，結束。");
                return Json(res);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "更新會員Email發生錯誤");
                return BadRequest();
            }
        }

        /// <summary>
        /// 取得會員眷屬資料
        /// </summary>
        /// <param name="form"></param>
        /// <returns></returns>
        [HttpPost("user/family/get")]
        public async Task<IActionResult> getUserFamily([FromBody] GetUserFamilyDataForm form)
        {
            try
            {
                var res = await _memberService.GetUserFamily(form);

                return Json(res);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "取得會員眷屬資料發生錯誤");
                return BadRequest();
            }
        }

        /// <summary>
        /// 取得會員眷屬資料 後臺用
        /// </summary>
        /// <param name="form"></param>
        /// <returns></returns>
        [HttpPost("bg/user/family/get")]
        public async Task<IActionResult> bgGetUserFamily([FromBody] BgGetUserFamilyDataForm form)
        {
            try
            {
                var res = new Dictionary<string, object>();
                if (form == null || form.UserId == 0)
                {
                    res.Add("success", false);
                    res.Add("message", "查詢不到會員資訊");
                    return Json(res);
                }
                res = await _memberService.BgGetUserFamily(form);
                return Json(res);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "取得會員眷屬資料發生錯誤");
                return BadRequest();
            }
        }

        /// <summary>
        /// 刪除眷屬資料
        /// </summary>
        /// <param name="form"></param>
        /// <returns></returns>
        [HttpPost("user/family/delete")]
        public async Task<IActionResult> DeleteUserFamily([FromBody] DeleteUserFamilyDataForm form)
        {
            try
            {
                var res = await _memberService.DeleteUserFamily(form);

                return Json(res);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "刪除眷屬資料發生錯誤");
                return BadRequest();
            }
        }

        /// <summary>
        /// 解除眷屬
        /// </summary>
        /// <param name="form"></param>
        /// <returns></returns>
        [HttpPost("user/family/release")]
        public async Task<IActionResult> ReleaseUserFamily([FromBody] DeleteUserFamilyDataForm form)
        {
            try
            {
                var res = await _memberService.ReleaseUserFamily(form);

                return Json(res);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "解除眷屬發生錯誤");
                return BadRequest();
            }
        }

        /// <summary>
        /// 新增眷屬資料
        /// </summary>
        /// <param name="form"></param>
        /// <returns></returns>
        [HttpPost("user/family/create")]
        public async Task<IActionResult> AddUserFamily([FromBody] AddUserFamilyDataForm form)
        {
            try
            {
                var res = await _memberService.AddUserFamily(form);

                return Json(res);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "新增眷屬資料發生錯誤");
                return BadRequest();
            }
        }

        /// <summary>
        /// 編輯眷屬資料
        /// </summary>
        /// <param name="form"></param>
        /// <returns></returns>
        [HttpPost("user/family/edit")]
        public async Task<IActionResult> EditUserFamily([FromBody] EditUserFamilyDataForm form)
        {
            try
            {
                var res = await _memberService.EditUserFamily(form);

                return Json(res);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "編輯眷屬資料發生錯誤");
                return BadRequest();
            }
        }

        /// <summary>
        /// 重新發送電子郵件
        /// </summary>
        /// <param name="form"></param>
        /// <returns></returns>
        [HttpPost("user/family/resendEmail")]
        public async Task<IActionResult> ResendFamilyEmail([FromBody] ResendFamilyForm form)
        {
            try
            {
                var res = await _memberService.ResendFamilyEmail(form);

                return Json(res);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "重新發送電子郵件發生錯誤");
                return BadRequest();
            }
        }

        /// <summary>
        /// 重新發送簡訊
        /// </summary>
        /// <param name="form"></param>
        /// <returns></returns>
        [HttpPost("user/family/resendSms")]
        public async Task<IActionResult> ResendFamilySms([FromBody] ResendFamilyForm form)
        {
            try
            {
                var res = await _memberService.ResendFamilySms(form);

                return Json(res);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "重新發送簡訊發生錯誤");
                return BadRequest();
            }
        }

        /// <summary>
        /// 讀取眷屬設定的系統變數
        /// </summary>
        /// <param name="form"></param>
        /// <returns></returns>
        [HttpPost("getDependentSettings")]
        public IActionResult getDependentSettings()
        {
            string execDesc = "讀取眷屬設定的系統變數";
            try
            {
                bool success = false;
                string message = "";
                var res = new Dictionary<string, object>();
                _logger.LogInformation($"{execDesc}開始;無參數");
                var result = _systemValueRepository.Query().Where(x => x.Type == SimplConstants.DEPEND_SETTING).FirstOrDefault();
                if (result != null)
                {
                    success = true;
                    message = "成功";
                    _logger.LogInformation($"{execDesc}，查詢成功;");
                    res.Add("data", result);
                }
                res.Add("success", success);
                res.Add("message", message);
                _logger.LogInformation($"{execDesc}，結束");
                return Json(res);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "讀取眷屬設定的系統變數");
                return BadRequest();
            }
        }

        /// <summary>
        /// 紅利點數及使用歷程
        /// </summary>
        /// <returns></returns>
        [HttpPost("bonus")]
        public async Task<IActionResult> GetBonus([FromBody] PointsForm form)
        {
            string execDesc = "查詢紅利點數及使用歷程";
            _logger.LogInformation($"{execDesc}開始;參數： year:{ form.Year}, apiToken:{ form.ApiToken }");
            int AvailableBonus = 0;
            try
            {
                var u = _memberService.GetUser(form.ApiToken);
                bool success = false;
                string message = "";
                var res = new Dictionary<string, object>();
                string year = form.Year;
                if (u == null || !u.Success || u.User == null)
                {
                    message = SimplConstants.NO_USER_MESSAGE; ;
                    _logger.LogInformation($"{execDesc}，查詢失敗，{message};");
                }
                else
                {
                    if (DateTime.TryParseExact(year + "/01/01", "yyyy/MM/dd", null, System.Globalization.DateTimeStyles.None, out DateTime select))
                    {
                        //會員主檔的紅利點數
                        AvailableBonus = u.User.AvailableBonus ?? 0;

                        List<int> yearList = _bonusAdjustmentRecordRepository.Query().Where(x => x.UserId == u.User.Id).Select(x => x.AdjustmentTime.Year).Distinct().ToList();
                        var ar = await _bonusAdjustmentRecordRepository.Query().Where(x => x.UserId == u.User.Id && x.AdjustmentTime.Year == select.Year).OrderBy(x => x.AdjustmentTime).ToListAsync();
                        var record = new List<PointsRecord>();
                        // 結餘紅利點數
                        int bal = 0;

                        foreach (var adjust in ar)
                        {
                            if (adjust.IsAdd)
                            {
                                bal += adjust.AdjustmentBonus;
                            }
                            else
                            {
                                bal -= adjust.AdjustmentBonus;
                            }
                            var r = new PointsRecord
                            {
                                AdjustmentTime = adjust.AdjustmentTime,
                                IsAdd = adjust.IsAdd,
                                OrderNo = adjust.OrderNo,
                                AdjustmentMemo = adjust.AdjustmentMemo,
                                Balance = bal,
                                Points = adjust.AdjustmentBonus,
                                AdjustmentSource = adjust.AdjustmentSource
                            };
                            record.Add(r);
                        }
                        var bonusForm = new BonusForm
                        {
                            Bonus = AvailableBonus,
                            Records = record.OrderByDescending(x => x.AdjustmentTime).ToList(),
                            YearList = yearList
                        };
                        success = true;
                        res.Add("form", bonusForm);
                        _logger.LogInformation($"{execDesc}，查詢成功;");
                    }
                    else
                    {
                        success = false;
                        message = "年份格式錯誤";
                        _logger.LogInformation($"{execDesc}，查詢失敗，{message};");
                    }
                }
                res.Add("success", success);
                res.Add("message", message);
                return Json(res);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "紅利點數及使用歷程發生錯誤");
                return BadRequest();
            }
        }

        /// <summary>
        /// 購物金及使用歷程
        /// </summary>
        /// <param name="form"></param>
        /// <returns></returns>
        [HttpPost("voucher")]
        public async Task<IActionResult> GetVoucher([FromBody] ApiTokenForm form)
        {
            string execDesc = "查詢購物金及使用歷程";
            _logger.LogInformation($"{execDesc}開始;參數：apiToken:{form.ApiToken}");
            int AvailableVoucher = 0;
            try
            {
                var u = _memberService.GetUser(form.ApiToken);
                bool success = false;
                string message = "";
                var res = new Dictionary<string, object>();
                if (u == null || !u.Success || u.User == null)
                {
                    message = SimplConstants.NO_USER_MESSAGE;
                    _logger.LogInformation($"{execDesc}，查詢失敗，{message};");
                }
                else
                {
                    //會員主檔的購物金
                    AvailableVoucher = u.User.AvailableVoucher ?? 0;
                    var ar = await _voucherAdjustmentRecordrepository.Query().Where(x => x.UserId == u.User.Id).OrderBy(x => x.AdjustmentTime).ToListAsync();
                    var record = new List<PointsRecord>();
                    // 結餘購物金
                    int bal = 0;

                    foreach (var adjust in ar)
                    {
                        if (adjust.IsAdd)
                        {
                            bal += adjust.AdjustmentVoucher;
                        }
                        else
                        {
                            bal -= adjust.AdjustmentVoucher;
                        }
                        var r = new PointsRecord
                        {
                            AdjustmentTime = adjust.AdjustmentTime,
                            IsAdd = adjust.IsAdd,
                            OrderNo = adjust.OrderNo,
                            AdjustmentMemo = adjust.AdjustmentMemo,
                            Balance = bal,
                            Points = adjust.AdjustmentVoucher,
                            AdjustmentSource = adjust.AdjustmentSource
                        };
                        record.Add(r);
                    }
                    VoucherForm voucherForm = new VoucherForm
                    {
                        Voucher = AvailableVoucher,
                        Records = record.OrderByDescending(x => x.AdjustmentTime).ToList(),
                    };
                    success = true;
                    res.Add("form", voucherForm);
                    _logger.LogInformation($"{execDesc}，查詢成功;");
                }
                res.Add("success", success);
                res.Add("message", message);
                return Json(res);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "購物金及使用歷程發生錯誤");
                return BadRequest();
            }
        }

        /// <summary>
        /// 檢查使用者密碼是否過期
        /// </summary>
        /// <param name="form"></param>
        /// <returns></returns>
        [HttpPost("checkPasswordExpiry")]
        public async Task<IActionResult> CheckPasswordExpiry([FromBody] ApiTokenForm form)
        {
            string execDesc = "檢查使用者密碼是否過期";
            try
            {
                bool success = false;
                string message = "";
                var res = new Dictionary<string, object>();
                _logger.LogInformation($"{execDesc}開始; ApiToken: {form.ApiToken}");

                if (String.IsNullOrEmpty(form.ApiToken))
                {
                    message = "未登入帳號";

                    res.Add("success", success);
                    res.Add("message", message);
                    _logger.LogInformation($"{execDesc}，結束");
                    return Json(res);
                }

                if (await _memberService.CheckPasswordExpiryAsync(form.ApiToken))
                {
                    success = true;
                    message = "密碼已過期";
                }

                res.Add("success", success);
                res.Add("message", message);
                _logger.LogInformation($"{execDesc}，結束");
                return Json(res);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "檢查使用者密碼是否過期");
                return BadRequest();
            }
        }

        /// <summary>
        /// APP會員密碼延期180天
        /// </summary>
        /// <param name="form"></param>
        /// <returns></returns>
        [HttpPost("extendPasswordExpiry")]
        public async Task<IActionResult> ExtendPasswordExpiry([FromBody] ApiTokenForm form)
        {
            string execDesc = "APP會員密碼延期180天";
            try
            {
                bool success = false;
                string message = "";
                var res = new Dictionary<string, object>();
                _logger.LogInformation($"{execDesc}開始; ApiToken: {form.ApiToken}");

                if (String.IsNullOrEmpty(form.ApiToken))
                {
                    message = "未登入帳號";

                    res.Add("success", success);
                    res.Add("message", message);
                    _logger.LogInformation($"{execDesc}，結束");
                    return Json(res);
                }

                var result = await _memberService.ExtendPasswordAsync(form.ApiToken, 1);
                if (result.Succeeded)
                {
                    success = true;
                    message = "密碼期效延長";
                }

                res.Add("success", success);
                res.Add("message", message);
                _logger.LogInformation($"{execDesc}，結束");
                return Json(res);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "APP會員密碼延期180天");
                return BadRequest();
            }
        }
    }
}
