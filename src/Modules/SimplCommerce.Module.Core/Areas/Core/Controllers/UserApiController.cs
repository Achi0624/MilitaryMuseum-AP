using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using NPOI.SS.Formula.Functions;
using NPOI.SS.UserModel;
using NPOI.SS.Util;
using NPOI.XSSF.UserModel;
using SimplCommerce.Infrastructure.Data;
using SimplCommerce.Infrastructure.Extensions;
using SimplCommerce.Infrastructure.Web.SmartTable;
using SimplCommerce.Module.Catalog.Models;
using SimplCommerce.Module.Core.Areas.Core.ViewModels;
using SimplCommerce.Module.Core.Areas.Core.ViewModels.Account;
using SimplCommerce.Module.Core.Areas.Core.ViewModels.Manage;
using SimplCommerce.Module.Core.Extensions;
using SimplCommerce.Module.Core.Models;
using SimplCommerce.Module.Core.Services;
using SimplCommerce.Module.Member.Models;

namespace SimplCommerce.Module.Core.Areas.Core.Controllers
{
    [Area("Core")]
    [Route("api/users")]
    public class UserApiController : Controller
    {
        private readonly IApiLogService _apiLogServiceRepository;
        private readonly IApplicationUserManagerService _applicationUserManagerService;
        private readonly ILogger _logger;
        private readonly IWorkContext _workContext;
        private readonly IRepository<User> _userRepository;
        private readonly IRepository<UserFamily> _userFamilyRepository;
        private readonly IRepository<MilitaryPoints_AdjustmentRecord> _militaryPointsAdjustmentRecordRepository;
        private readonly IRepository<Bonus_AdjustmentRecord> _bonus_AdjustmentRecordRepository;
        private readonly IRepository<Voucher_AdjustmentRecord> _voucherAdjustmentRecordRepository;
        private readonly IRepository<UserAddress> _userAddressRepository;
        private readonly IRepository<Role> _roleRepository;
        private readonly IRepository<UserHashHistory> _userHashHistoryRepository;
        private readonly UserManager<User> _userManager;
        private readonly IRepository<UserProductAllowed> _userProductAllowedRepository;
        private readonly IRepository<ProductAllowedSaleType> _productAllowedSaleTypeRepository;
        private readonly IUserService _userService;
        private readonly IRepository<UserRemark> _userRemarkRepository;
        private readonly IRepository<SystemValue> _systemValueRepository;

        public UserApiController(ILoggerFactory loggerFactory,
            IApiLogService apiLogServiceRepository,
            IApplicationUserManagerService applicationUserManagerService,
            IWorkContext workContext,
            IRepository<User> userRepository,
            IRepository<MilitaryPoints_AdjustmentRecord> militaryPointsAdjustmentRecordRepository,
            IRepository<UserAddress> userAddressRepository,
            UserManager<User> userManager,
            IRepository<UserFamily> userFamilyRepository,
            IRepository<Bonus_AdjustmentRecord> bonus_AdjustmentRecordRepository,
            IRepository<Role> roleRepository,
            IRepository<UserHashHistory> userHashHistoryRepository,
            IRepository<UserProductAllowed> userProductAllowedRepository,
            IRepository<ProductAllowedSaleType> productAllowedSaleTypeRepository,
            IRepository<Voucher_AdjustmentRecord> voucherAdjustmentRecordRepository,
            IUserService userService,
            IRepository<UserRemark> userRemarkRepository,
            IRepository<SystemValue> systemValueRepository
            )
        {
            _logger = loggerFactory.CreateLogger<UserApiController>();
            _apiLogServiceRepository = apiLogServiceRepository;
            _applicationUserManagerService = applicationUserManagerService;
            _workContext = workContext;
            _userRepository = userRepository;
            _militaryPointsAdjustmentRecordRepository = militaryPointsAdjustmentRecordRepository;
            _userAddressRepository = userAddressRepository;
            _userManager = userManager;
            _userFamilyRepository = userFamilyRepository;
            _bonus_AdjustmentRecordRepository = bonus_AdjustmentRecordRepository;
            _roleRepository = roleRepository;
            _userHashHistoryRepository = userHashHistoryRepository;
            _userProductAllowedRepository = userProductAllowedRepository;
            _productAllowedSaleTypeRepository = productAllowedSaleTypeRepository;
            _userService = userService;
            _voucherAdjustmentRecordRepository = voucherAdjustmentRecordRepository;
            _userRemarkRepository = userRemarkRepository;
            _systemValueRepository = systemValueRepository;
        }
        public class userView
        {
            public string militaryNumber { get; set; }
            public string username { get; set; }
            public string nickname { get; set; }
            public string phoneNumber { get; set; }
            public string memberType { get; set; }
            public string sex { get; set; }
            public string thisYearPoints { get; set; }
            public string availableMilitaryPoints { get; set; }
            public string commissioningSeniority { get; set; }
            public string registrationTime { get; set; }
        }

        public class UserQueryParam
        {
            public string PersonalCode { get; set; }

            public string PhoneNumber { get; set; }

            public string IdNumber { get; set; }

            public string Username { get; set; }

            public string Email { get; set; }

            public int Identity { get; set; }

            public int Identity2 { get; set; }

            public int CommissioningSeniority { get; set; }

            public int IsRegistration { get; set; }

            public int IsInstructor { get; set; }

            public int IsVip { get; set; }

            public int Sex { get; set; }

            public int CurrentPage { get; set; }

            public int ItemsPerPage { get; set; }
        }

        /// <summary>
        /// 取得會員類型清單
        /// </summary>
        /// <returns></returns>
        [HttpGet("member-type-list")]
        public async Task<IActionResult> GetMemberTypeList()
        {
            try
            {
                var memberTypeDict = _systemValueRepository.Query().Where(x => x.Type == SimplConstants.MEMBERTYPE)
                    .ToDictionary(
                        x => int.TryParse(x.Value, out int type) ? type : 0,
                        x => x.Name
                    );

                return Ok(memberTypeDict.ToList());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"{MethodBase.GetCurrentMethod()} 獲取會員類型，發生錯誤");
                throw;
            }
        }

        /// <summary>
        /// 取得帳號身分類型清單
        /// </summary>
        /// <returns></returns>
        [HttpGet("account-type-list")]
        public async Task<IActionResult> GetAccountTypeList()
        {
            try
            {
                var accountTypeList = new List<object>
                {
                    new
                    {
                        key = -1, value = "全部", isDefault = false
                    },
                    new
                    {
                        key = AccountType.PROD_ACCOUNT, value = "正式帳號", isDefault = true // user id >= 26878 是正式帳號
                    },
                    new
                    {
                        key = AccountType.TEST_ACCOUNT, value = "測試帳號", isDefault = false // user id < 26878 是測試帳號
                    }
                };

                return Ok(accountTypeList.ToList());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"{MethodBase.GetCurrentMethod()} 獲取帳號身份類型，發生錯誤");
                throw;
            }
        }

        /// <summary>
        /// 取得任官年資清單
        /// </summary>
        /// <returns></returns>
        [HttpGet("commissioning-seniority-list")]
        public async Task<IActionResult> GetCommissioningSeniorityList()
        {
            try
            {
                var commissioningSeniorityList = new List<object>
                {
                    new
                    {
                        key = -1, value = "全部", isDefault = true
                    },
                    new
                    {
                        key = CommissioningSeniority.NONE, value = "非現役軍人", isDefault = false
                    },
                    new
                    {
                        key = CommissioningSeniority.LESS_THAN_ONE_YEAR, value = "小於1年", isDefault = false
                    },
                    new
                    {
                        key = CommissioningSeniority.ONE_YEAR, value = "1年", isDefault = false
                    },
                    new
                    {
                        key = CommissioningSeniority.TWO_YEARS, value = "2年", isDefault = false
                    },
                    new
                    {
                        key = CommissioningSeniority.GREATER_OR_EQUAL_3_YEARS, value = "3年或以上", isDefault = false
                    }
                };

                return Ok(commissioningSeniorityList.ToList());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"{MethodBase.GetCurrentMethod()} 獲取任官年資，發生錯誤");
                throw;
            }
        }

        [HttpPost("query")]
        public async Task<IActionResult> Query([FromBody] UserQueryParam param)
        {
            try
            {
                var query = _userRepository.Query();

                if (!string.IsNullOrEmpty(param.PersonalCode))
                {
                    // 模糊搜尋
                    query = query.Where(x => x.MilitaryNumber.Contains(param.PersonalCode));
                }

                if (!string.IsNullOrEmpty(param.IdNumber))
                {
                    // 模糊搜尋
                    query = query.Where(x => x.IdNumber.Contains(param.IdNumber));
                }

                if (!string.IsNullOrEmpty(param.Username))
                {
                    // 模糊搜尋
                    query = query.Where(x => x.UserName.Contains(param.Username));
                }

                if (!string.IsNullOrEmpty(param.Email))
                {
                    // 模糊搜尋
                    query = query.Where(x => x.Email.Contains(param.Email));
                }

                if (!string.IsNullOrEmpty(param.PhoneNumber))
                {
                    query = query.Where(x => x.PhoneNumber == param.PhoneNumber);
                }

                if (param.Identity > 0)
                {
                    query = query.Where(x => x.MemberType == param.Identity);
                }

                if (param.Identity2 > 0)
                {
                    // 正式帳號
                    if (param.Identity2 == AccountType.PROD_ACCOUNT)
                    {
                        query = query.Where(x => x.Id >= AccountType.SPLIT_POINT);
                    }
                    // 測試帳號
                    else if (param.Identity2 == AccountType.TEST_ACCOUNT)
                    {
                        query = query.Where(x => x.Id < AccountType.SPLIT_POINT);
                    }
                }

                // 任官年資，日期優先順序為，士兵日 > 士官日 > 軍官日 > 任官日
                var nowDate = DateTime.Now.Date;
                if (param.CommissioningSeniority > 0)
                {
                    // 尚未任官
                    if (param.CommissioningSeniority == CommissioningSeniority.NONE)
                    {
                        query = query.Where(x => x.IsCommissioning.HasValue == false || x.IsCommissioning.Value == false);
                    }
                    // 小於一年
                    else if (param.CommissioningSeniority == CommissioningSeniority.LESS_THAN_ONE_YEAR)
                    {
                        query = query.Where(x => x.IsCommissioning.HasValue && x.IsCommissioning.Value == true
                                                && (nowDate.AddYears(-1) < (x.SoldierDate ?? x.SergeantDate ?? x.OfficerDate ?? x.CommissioningDate).Value));
                    }
                    // 一年
                    else if (param.CommissioningSeniority == CommissioningSeniority.ONE_YEAR)
                    {
                        query = query.Where(x => x.IsCommissioning.HasValue && x.IsCommissioning.Value == true
                                                && (nowDate.AddYears(-1) >= (x.SoldierDate ?? x.SergeantDate ?? x.OfficerDate ?? x.CommissioningDate).Value)
                                                && (nowDate.AddYears(-2) < (x.SoldierDate ?? x.SergeantDate ?? x.OfficerDate ?? x.CommissioningDate).Value));
                    }
                    // 兩年
                    else if (param.CommissioningSeniority == CommissioningSeniority.TWO_YEARS)
                    {
                        query = query.Where(x => x.IsCommissioning.HasValue && x.IsCommissioning.Value == true
                                                && (nowDate.AddYears(-2) >= (x.SoldierDate ?? x.SergeantDate ?? x.OfficerDate ?? x.CommissioningDate).Value)
                                                && (nowDate.AddYears(-3) < (x.SoldierDate ?? x.SergeantDate ?? x.OfficerDate ?? x.CommissioningDate).Value));
                    }
                    // 三年或以上
                    else if (param.CommissioningSeniority == CommissioningSeniority.GREATER_OR_EQUAL_3_YEARS)
                    {
                        query = query.Where(x => x.IsCommissioning.HasValue && x.IsCommissioning.Value == true
                                                && (nowDate.AddYears(-3) >= (x.SoldierDate ?? x.SergeantDate ?? x.OfficerDate ?? x.CommissioningDate).Value));
                    }
                }

                if (param.IsRegistration == 1 || param.IsRegistration == 2)
                {
                    bool registration = false;
                    if (param.IsRegistration == 1)
                    {
                        registration = true;
                    }
                    query = query.Where(x => x.RegistrationTime.HasValue == registration);
                }

                if (param.IsInstructor == 1 || param.IsInstructor == 2)
                {
                    bool Instructor = false;
                    if (param.IsInstructor == 1)
                    {
                        Instructor = true;
                    }
                    query = query.Where(x => x.IsInstructor == Instructor);
                }

                if (param.IsVip == 1 || param.IsVip == 2)
                {
                    bool vip = false;
                    if (param.IsVip == 1)
                    {
                        vip = true;
                    }
                    query = query.Where(x => x.IsVip == vip);
                }

                if (param.Sex == 1 || param.Sex== 2)
                {
                    query = query.Where(x => x.Sex == param.Sex);
                }

                var pageSize = param.ItemsPerPage; // 每頁顯示的記錄數

                // 計算總記錄數
                var totalRecords = query.Count();

                // 計算總頁數
                var totalPages = (int)Math.Ceiling((double)totalRecords / pageSize);

                // 計算要跳過的記錄數量
                var recordsToSkip = (param.CurrentPage - 1) * pageSize;

                // 執行分頁查詢
                var pageData = query.Skip(recordsToSkip).Take(pageSize).ToList();

                var userIds = pageData.Select(x => x.Id).ToList();
                var userRemarks = _userRemarkRepository.Query()
                    .Where(r => userIds.Contains(r.UserId))
                    .OrderBy(r => r.CreatedOn)
                    .Select(r => new { r.UserId, r.Content })
                    .ToList();

                var userRemarkDictionary = userRemarks
                    .GroupBy(r => r.UserId)
                    .ToDictionary(
                        g => g.Key,
                        g => (string.IsNullOrEmpty(string.Join(" ", g.Select(r => r.Content)))) ? null : string.Join(" ", g.Select(r => r.Content))
                    );

                var mapping = pageData.Select((x, index) => new
                {
                    seqNumber = recordsToSkip + (index + 1),
                    id = x.Id,
                    militaryNumber = x.MilitaryNumber,
                    username = x.UserName,
                    nickname = x.Nickname,
                    phoneNumber = x.PhoneNumber,
                    memberType = x.MemberType,
                    sex = x.Sex,
                    availableMilitaryPoints = x.AvailableMilitaryPoints,
                    registrationTime = x.RegistrationTime,
                    commissioningSeniority = GetCommissioningSeniorityType(x),
                    thisYearPoints = GetThisYearPoints(x.Id),
                    deviceToken = userRemarkDictionary.ContainsKey(x.Id) ? userRemarkDictionary[x.Id] : null, 
                    x.IsVip
                }).ToList();



                var res = new
                {
                    List = mapping,
                    TotalPages = totalPages,
                    TotalRecords = totalRecords,
                    CurrentPage = param.CurrentPage
                };

                return Json(res);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"{MethodBase.GetCurrentMethod()} 發生錯誤");
                throw;
            }
        }

        /// <summary>
        /// 後台-會員管理-資料匯出
        /// </summary>
        /// <param name="apiToken"></param>
        /// <returns></returns>
        [HttpPost("bg/user/exportUsers")]
        public IActionResult BgExportUsers([FromBody] UserQueryParam param)
        {
            try
            {
                var query = _userRepository.Query();

                #region 查詢條件
                if (!string.IsNullOrEmpty(param.PersonalCode))
                {
                    // 模糊搜尋
                    query = query.Where(x => x.MilitaryNumber.Contains(param.PersonalCode));
                }

                if (!string.IsNullOrEmpty(param.IdNumber))
                {
                    // 模糊搜尋
                    query = query.Where(x => x.IdNumber.Contains(param.IdNumber));
                }

                if (!string.IsNullOrEmpty(param.Username))
                {
                    // 模糊搜尋
                    query = query.Where(x => x.UserName.Contains(param.Username));
                }

                if (!string.IsNullOrEmpty(param.Email))
                {
                    // 模糊搜尋
                    query = query.Where(x => x.Email.Contains(param.Email));
                }

                if (!string.IsNullOrEmpty(param.PhoneNumber))
                {
                    query = query.Where(x => x.PhoneNumber == param.PhoneNumber);
                }

                if (param.Identity > 0)
                {
                    query = query.Where(x => x.MemberType == param.Identity);
                }

                if (param.Identity2 > 0)
                {
                    // 正式帳號
                    if (param.Identity2 == AccountType.PROD_ACCOUNT)
                    {
                        query = query.Where(x => x.Id >= AccountType.SPLIT_POINT);
                    }
                    // 測試帳號
                    else if (param.Identity2 == AccountType.TEST_ACCOUNT)
                    {
                        query = query.Where(x => x.Id < AccountType.SPLIT_POINT);
                    }
                }

                // 任官年資，日期優先順序為，士兵日 > 士官日 > 軍官日 > 任官日
                var nowDate = DateTime.Now.Date;
                if (param.CommissioningSeniority > 0)
                {
                    // 尚未任官
                    if (param.CommissioningSeniority == CommissioningSeniority.NONE)
                    {
                        query = query.Where(x => x.IsCommissioning.HasValue == false || x.IsCommissioning.Value == false);
                    }
                    // 小於一年
                    else if (param.CommissioningSeniority == CommissioningSeniority.LESS_THAN_ONE_YEAR)
                    {
                        query = query.Where(x => x.IsCommissioning.HasValue && x.IsCommissioning.Value == true
                                                && (nowDate.AddYears(-1) < (x.SoldierDate ?? x.SergeantDate ?? x.OfficerDate ?? x.CommissioningDate).Value));
                    }
                    // 一年
                    else if (param.CommissioningSeniority == CommissioningSeniority.ONE_YEAR)
                    {
                        query = query.Where(x => x.IsCommissioning.HasValue && x.IsCommissioning.Value == true
                                                && (nowDate.AddYears(-1) >= (x.SoldierDate ?? x.SergeantDate ?? x.OfficerDate ?? x.CommissioningDate).Value)
                                                && (nowDate.AddYears(-2) < (x.SoldierDate ?? x.SergeantDate ?? x.OfficerDate ?? x.CommissioningDate).Value));
                    }
                    // 兩年
                    else if (param.CommissioningSeniority == CommissioningSeniority.TWO_YEARS)
                    {
                        query = query.Where(x => x.IsCommissioning.HasValue && x.IsCommissioning.Value == true
                                                && (nowDate.AddYears(-2) >= (x.SoldierDate ?? x.SergeantDate ?? x.OfficerDate ?? x.CommissioningDate).Value)
                                                && (nowDate.AddYears(-3) < (x.SoldierDate ?? x.SergeantDate ?? x.OfficerDate ?? x.CommissioningDate).Value));
                    }
                    // 三年或以上
                    else if (param.CommissioningSeniority == CommissioningSeniority.GREATER_OR_EQUAL_3_YEARS)
                    {
                        query = query.Where(x => x.IsCommissioning.HasValue && x.IsCommissioning.Value == true
                                                && (nowDate.AddYears(-3) >= (x.SoldierDate ?? x.SergeantDate ?? x.OfficerDate ?? x.CommissioningDate).Value));
                    }
                }

                if (param.IsRegistration == 1 || param.IsRegistration == 2)
                {
                    bool registration = false;
                    if (param.IsRegistration == 1)
                    {
                        registration = true;
                    }
                    query = query.Where(x => x.RegistrationTime.HasValue == registration);
                }

                if (param.IsInstructor == 1 || param.IsInstructor == 2)
                {
                    bool Instructor = false;
                    if (param.IsInstructor == 1)
                    {
                        Instructor = true;
                    }
                    query = query.Where(x => x.IsInstructor == Instructor);
                }

                if (param.IsVip == 1 || param.IsVip == 2)
                {
                    bool vip = false;
                    if (param.IsVip == 1)
                    {
                        vip = true;
                    }
                    query = query.Where(x => x.IsVip == vip);
                }

                if (param.Sex == 1 || param.Sex == 2)
                {
                    query = query.Where(x => x.Sex == param.Sex);
                }

                var tempQuery = query.Select(x => new
                    {
                        x.Id,
                        x.MilitaryNumber,
                        x.UserName,
                        x.Nickname,
                        x.IdNumber,
                        x.Birthday,
                        x.PhoneNumber,
                        x.Email,
                        x.MemberType,
                        x.Sex,
                        x.CommonMobileCarrier,
                        x.IsCommissioning,
                        x.EnlistmentDate,
                        x.CommissioningDate,
                        x.SoldierDate,
                        x.SergeantDate,
                        x.OfficerDate,
                        x.DischargeTime,
                        x.RegistrationTime,
                        x.DeactivationTime,
                        x.AvailableMilitaryPoints,
                        x.CreatedOn,
                        x.LatestUpdatedOn,
                        //x.DeviceToken,
                        x.IsInstructor
                })
                .AsNoTracking();
                #endregion

                var userIds = tempQuery.Select(x => x.Id).ToList();

                #region 查詢地址、點數、備註
                // **一次查詢所有地址，避免 N+1 查詢**
                const int batchSize = 1000;
                var totalUsers = userIds.Count;
                var addressDict = new Dictionary<long, string>();

                var thisYear = DateTime.Now.Year;
                var adjustmentSourceTypeList = new[] { "10", "11", "12", "15", "16" };
                var pointsDict = new Dictionary<long, int>();

                var deviceTokenDict = new Dictionary<long, string>();

                // 批量查詢，避免 IN(...) 過大導致 SQL Server 過載
                for (int i = 0; i < totalUsers; i += batchSize)
                {
                    var batchUserIds = userIds.Skip(i).Take(batchSize).ToList();

                    // 地址
                    var batchAddresses = _userAddressRepository.Query()
                        .Where(x => batchUserIds.Contains(x.UserId) && x.AddressType == AddressType.Billing)
                        .Select(x => new { x.UserId, x.Address.City, x.Address.District, x.Address.AddressLine1, x.Address.AddressLine2 })
                        .AsEnumerable()
                        .ToDictionary(x => x.UserId, x => $"{x.City}{x.District}{x.AddressLine1}{x.AddressLine2}");

                    foreach (var kvp in batchAddresses)
                    {
                        addressDict[kvp.Key] = kvp.Value;
                    }

                    // 點數
                    var batchPoints = _militaryPointsAdjustmentRecordRepository.Query()
                            .Where(x => batchUserIds.Contains(Convert.ToInt64(x.CustomerNo))
                                        && x.PointsYear == thisYear
                                        && adjustmentSourceTypeList.Contains(x.AdjustmentSource))
                            .Select(x => new { x.CustomerNo, x.AdjustmentSource, x.AdjustmentPoints, x.IsAdd })
                            .AsEnumerable()
                            .GroupBy(x => Convert.ToInt64(x.CustomerNo))
                            .ToDictionary(
                                group => group.Key,
                                group => group.Sum(x => x.AdjustmentSource == "10" ? (x.IsAdd ? x.AdjustmentPoints : -x.AdjustmentPoints) :
                                                        x.AdjustmentSource == "11" ? -(x.IsAdd ? x.AdjustmentPoints : -x.AdjustmentPoints) :
                                                        (x.IsAdd ? x.AdjustmentPoints : -x.AdjustmentPoints))
                            );

                    foreach (var kvp in batchPoints)
                    {
                        pointsDict[kvp.Key] = kvp.Value;
                    }

                    // 備註
                    var batchDeviceToken = _userRemarkRepository.Query()
                            .Where(x => batchUserIds.Contains(x.UserId))
                            .Select(x => new { x.UserId, x.Content, x.CreatedOn })
                            .AsEnumerable()
                            .GroupBy(x => x.UserId)
                            .ToDictionary(
                                group => group.Key,
                                group => string.Join(" ", group.OrderBy(x => x.CreatedOn).Select(x => x.Content))
                            );

                    foreach (var kvp in batchDeviceToken)
                    {
                        deviceTokenDict[kvp.Key] = kvp.Value;
                    }
                }
                #endregion

                var Users = tempQuery.ToList();

                #region Excel匯出
                if (Users != null && Users.Count > 0)
                {
                    _logger.LogInformation("後台會員管理資料匯出開始");
                    //建立Excel
                    IWorkbook workbook = new XSSFWorkbook();
                    ISheet userSheet = workbook.CreateSheet("後台-會員管理-資料匯出");

                    // Font
                    IFont font = workbook.CreateFont();
                    font.FontHeightInPoints = 14;
                    font.FontName = "標楷體";
                    // FontBold
                    IFont fontBold = workbook.CreateFont();
                    fontBold.IsBold = false;
                    fontBold.FontHeightInPoints = 14;
                    fontBold.FontName = "標楷體";
                    // Border
                    ICellStyle styleBorder = workbook.CreateCellStyle();
                    styleBorder.BorderTop = BorderStyle.Thin;
                    styleBorder.BorderRight = BorderStyle.Thin;
                    styleBorder.BorderBottom = BorderStyle.Thin;
                    styleBorder.BorderLeft = BorderStyle.Thin;
                    // Style
                    ICellStyle style = workbook.CreateCellStyle();
                    style.CloneStyleFrom(styleBorder);
                    style.SetFont(font);
                    style.VerticalAlignment = VerticalAlignment.Center;
                    // StyleTitle
                    ICellStyle styleTitle = workbook.CreateCellStyle();
                    styleTitle.CloneStyleFrom(style);
                    styleTitle.SetFont(fontBold);
                    styleTitle.Alignment = HorizontalAlignment.Center;
                    // StyleCenter
                    ICellStyle styleCenter = workbook.CreateCellStyle();
                    styleCenter.CloneStyleFrom(style);
                    styleCenter.Alignment = HorizontalAlignment.Center;
                    //時間格式
                    ICellStyle styleDate = workbook.CreateCellStyle();
                    styleDate.CloneStyleFrom(styleBorder);
                    styleDate.SetFont(font);
                    styleDate.DataFormat = workbook.CreateDataFormat().GetFormat("yyyy/MM/dd");
                    styleCenter.Alignment = HorizontalAlignment.Center;

                    IRow userRow;
                    ICell userCell;
                    int userRowIndex = default;
                    userRow = userSheet.CreateRow(userRowIndex++);
                    foreach (KeyValuePair<int, string> dict in new Dictionary<int, string> { { 0, "項次" }, { 1, "個人代碼" }, { 2, "姓名" }, { 3, "暱稱" }, { 4, "身分證字號" },{ 5, "生日" },{ 6, "手機號碼" },{ 7, "電子信箱" }, { 8, "身分" }, { 9, "性別" },
                    { 10, "地址" },{11, "手機載具" },{ 12, "是否任官" },{ 13, "入伍日" },{ 14, "任官日" },{ 15, "士兵生效日" },{ 16, "士官生效日" },{ 17, "軍官生效日" },{ 18, "退伍日" }, { 19, "註冊時間" },{ 20, "註銷時間" }, { 21, "任官年資" },{ 22, "今年核配點數" }
                        , { 23, "剩餘核配點數" } , { 24, "建立時間" }, { 25, "最後修改時間" }, { 26, "備註" }})
                    {
                        int key = dict.Key;
                        userCell = userRow.CreateCell(dict.Key);
                        userCell.SetCellValue(dict.Value);
                        userCell.CellStyle = styleTitle;
                        var filter = userRow.Sheet as XSSFSheet;
                        filter.SetAutoFilter(new CellRangeAddress(0, 0, 0, userRow.LastCellNum - 1));
                    }
                    int[] width = { 10, 15, 15, 15, 20,
                                        20, 20, 35, 15, 25,
                                        15, 15, 15, 20, 20,
                                        20, 20, 20, 20, 25,
                                        25, 20, 15, 15, 25,
                                        25, 30 };
                    for (int c = 0; c <= 26; c++)
                    {
                        userSheet.SetColumnWidth(c, width[c] * 256);
                    }

                    var memberTypeDict = _systemValueRepository.Query().Where(x => x.Type == SimplConstants.MEMBERTYPE)
                        .ToDictionary(
                            x => int.TryParse(x.Value, out int type) ? type : 0,
                            x => x.Name
                        );

                    Dictionary<int, string> userListDict;
                    foreach (var user in Users)
                    {
                        userListDict = new() {
                            { 0, userRowIndex.ToString() ?? string.Empty},
                            { 1, user.MilitaryNumber ?? string.Empty },
                            { 2, user.UserName ?? string.Empty},
                            { 3, user.Nickname ?? string.Empty},
                            { 4, user.IdNumber ?? string.Empty},
                            { 5, user.Birthday.HasValue ? user.Birthday.Value.Date.ToString("yyyy/MM/dd"):string.Empty},
                            { 6, user.PhoneNumber ?? string.Empty},
                            { 7, user.Email ?? string.Empty},
                            { 8, memberTypeDict.ContainsKey(user.MemberType.HasValue ? user.MemberType.Value : 0) ? memberTypeDict[user.MemberType.Value] : "" },
                            { 9, user.Sex == 2? "女性":"男性"},
                            { 10, addressDict.ContainsKey(user.Id) ? addressDict[user.Id] : ""},
                            { 11, user.CommonMobileCarrier ?? string.Empty},
                            { 12, !user.IsCommissioning.HasValue ?  string.Empty : user.IsCommissioning.Value ?"是":"否"},
                            { 13, user.EnlistmentDate.HasValue ? user.EnlistmentDate.Value.Date.ToString("yyyy/MM/dd"):string.Empty},
                            { 14, user.CommissioningDate.HasValue ? user.CommissioningDate.Value.Date.ToString("yyyy/MM/dd"):string.Empty},
                            { 15, user.SoldierDate.HasValue ? user.SoldierDate.Value.Date.ToString("yyyy/MM/dd"):string.Empty},
                            { 16, user.SergeantDate.HasValue ? user.SergeantDate.Value.Date.ToString("yyyy/MM/dd"):string.Empty},
                            { 17, user.OfficerDate.HasValue ? user.OfficerDate.Value.Date.ToString("yyyy/MM/dd"):string.Empty},
                            { 18, user.DischargeTime.HasValue ? user.DischargeTime.Value.Date.ToString("yyyy/MM/dd"):string.Empty},
                            { 19, user.RegistrationTime.HasValue ? user.RegistrationTime.ToString().Replace("T"," "):string.Empty},
                            { 20, user.DeactivationTime.HasValue ? user.DeactivationTime.ToString().Replace("T"," "):string.Empty},
                            { 21, GetCommissioningSeniorityType(user.IsCommissioning, user.IsInstructor, user.SoldierDate, user.SergeantDate, user.OfficerDate, user.CommissioningDate) == 1 ? "尚未任官" : 
                                    GetCommissioningSeniorityType(user.IsCommissioning, user.IsInstructor, user.SoldierDate, user.SergeantDate, user.OfficerDate, user.CommissioningDate) == 2 ? "小於一年" : 
                                        GetCommissioningSeniorityType(user.IsCommissioning, user.IsInstructor, user.SoldierDate, user.SergeantDate, user.OfficerDate, user.CommissioningDate) == 3 ? "一年" :
                                            GetCommissioningSeniorityType(user.IsCommissioning, user.IsInstructor, user.SoldierDate, user.SergeantDate, user.OfficerDate, user.CommissioningDate) == 4 ? "兩年":"大於等於三年"},
                            { 22, pointsDict.TryGetValue(user.Id, out var points) ? points.ToString() : string.Empty},
                            { 23, user.AvailableMilitaryPoints.ToString() ?? string.Empty},
                            { 24, user.CreatedOn.ToString().Replace("T"," ")},
                            { 25, user.LatestUpdatedOn.ToString().Replace("T"," ")},
                            { 26, deviceTokenDict.TryGetValue(user.Id, out var deviceToken) ? deviceToken : string.Empty},
                        };
                        userRow = userSheet.CreateRow(userRowIndex++);
                        foreach (KeyValuePair<int, string> dict in userListDict)
                        {
                            int key = dict.Key;
                            userCell = userRow.CreateCell(key);
                            userCell.SetCellValue(dict.Value);
                            userCell.CellStyle = (style);
                        }

                    }

                    var excelDatas = new MemoryStream();
                    workbook.Write(excelDatas);
                    _logger.LogInformation("後台會員管理資料匯出結束");
                    return File(excelDatas.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "後臺會員資料匯出.xlsx");
                }
                else
                {
                    _logger.LogWarning("要匯出的檔案為空");
                    return null;
                }
                #endregion
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "後台-會員管理-資料匯出發生錯誤");
                return BadRequest();
            }

        }

        /// <summary>
        /// 取得今年該會員ID的點數
        /// </summary>
        /// <param name="userId">會員ID</param>
        /// <returns></returns>
        private long GetThisYearPoints(long userId)
        {
            var thisYear = DateTime.Now.Year;
            var adjustmentSourceTypeList = new string[] { "10", "11", "12", "15", "16" };
            var totalResult = _militaryPointsAdjustmentRecordRepository.Query()
                .Where(x => Convert.ToInt64(x.CustomerNo) == userId && x.PointsYear == thisYear && adjustmentSourceTypeList.Contains(x.AdjustmentSource))
                .GroupBy(x => x.AdjustmentSource)
                .Select(g => new
                {
                    Type = g.Key,
                    SumPoints = g.Sum(x => (x.IsAdd ? 1 : -1) * x.AdjustmentPoints)
                })
                .ToDictionary(x => x.Type, x => x.SumPoints);

            // 計算 (10 - 11 + 12 + 15 + 16)
            var total = (totalResult.GetValueOrDefault("10", 0) - totalResult.GetValueOrDefault("11", 0) +
                         totalResult.GetValueOrDefault("12", 0) + totalResult.GetValueOrDefault("15", 0) +
                         totalResult.GetValueOrDefault("16", 0));

            return total;
        }

        private static int PointCalculation(MilitaryPoints_AdjustmentRecord x)
        {
            var thePoints = x.AdjustmentPoints;
            if (!x.IsAdd)
            {
                thePoints *= -1;
            }

            return thePoints;
        }

        /// <summary>
        /// 取得該會員的任官年資代號
        /// </summary>
        /// <param name="x"></param>
        /// <returns></returns>
        private static int GetCommissioningSeniorityType(User x)
        {
            var nowDate = DateTime.Now.Date;

            if (x.IsCommissioning.HasValue && x.IsCommissioning.Value && !x.IsInstructor)
            {
                if (nowDate.AddYears(-1) < (x.SoldierDate ?? x.SergeantDate ?? x.OfficerDate ?? x.CommissioningDate).Value)
                {
                    return CommissioningSeniority.LESS_THAN_ONE_YEAR;
                }
                else if ((nowDate.AddYears(-1) >= (x.SoldierDate ?? x.SergeantDate ?? x.OfficerDate ?? x.CommissioningDate).Value)
                            && (nowDate.AddYears(-2) < (x.SoldierDate ?? x.SergeantDate ?? x.OfficerDate ?? x.CommissioningDate).Value))
                {
                    return CommissioningSeniority.ONE_YEAR;
                }
                else if ((nowDate.AddYears(-2) >= (x.SoldierDate ?? x.SergeantDate ?? x.OfficerDate ?? x.CommissioningDate).Value)
                            && (nowDate.AddYears(-3) < (x.SoldierDate ?? x.SergeantDate ?? x.OfficerDate ?? x.CommissioningDate).Value))
                {
                    return CommissioningSeniority.TWO_YEARS;
                }
                else if (nowDate.AddYears(-3) >= (x.SoldierDate ?? x.SergeantDate ?? x.OfficerDate ?? x.CommissioningDate).Value)
                {
                    return CommissioningSeniority.GREATER_OR_EQUAL_3_YEARS;
                }
            }

            return CommissioningSeniority.NONE;
        }

        /// <summary>
        /// 取得該會員的任官年資代號
        /// </summary>
        /// <param name="IsCommissioning"></param>
        /// <param name="IsInstructor"></param>
        /// <param name="SoldierDate"></param>
        /// <param name="SergeantDate"></param>
        /// <param name="OfficerDate"></param>
        /// <param name="CommissioningDate"></param>
        /// <returns></returns>
        private static int GetCommissioningSeniorityType(bool? IsCommissioning, bool IsInstructor, DateTime? SoldierDate, DateTime? SergeantDate, DateTime? OfficerDate, DateTime? CommissioningDate)
        {
            var nowDate = DateTime.Now.Date;

            if (IsCommissioning.HasValue && IsCommissioning.Value && !IsInstructor)
            {
                if (nowDate.AddYears(-1) < (SoldierDate ?? SergeantDate ?? OfficerDate ?? CommissioningDate).Value)
                {
                    return CommissioningSeniority.LESS_THAN_ONE_YEAR;
                }
                else if ((nowDate.AddYears(-1) >= (SoldierDate ?? SergeantDate ?? OfficerDate ?? CommissioningDate).Value)
                            && (nowDate.AddYears(-2) < (SoldierDate ?? SergeantDate ?? OfficerDate ?? CommissioningDate).Value))
                {
                    return CommissioningSeniority.ONE_YEAR;
                }
                else if ((nowDate.AddYears(-2) >= (SoldierDate ?? SergeantDate ?? OfficerDate ?? CommissioningDate).Value)
                            && (nowDate.AddYears(-3) < (SoldierDate ?? SergeantDate ?? OfficerDate ?? CommissioningDate).Value))
                {
                    return CommissioningSeniority.TWO_YEARS;
                }
                else if (nowDate.AddYears(-3) >= (SoldierDate ?? SergeantDate ?? OfficerDate ?? CommissioningDate).Value)
                {
                    return CommissioningSeniority.GREATER_OR_EQUAL_3_YEARS;
                }
            }

            return CommissioningSeniority.NONE;
        }

        [HttpGet("quick-search")]
        public async Task<IActionResult> QuickSearch(UserSearchOption searchOption)
        {
            var query = _userRepository.Query().Where(x => !x.IsDeleted);
            if (!string.IsNullOrWhiteSpace(searchOption.Name))
            {
                query = query.Where(x => x.FullName.Contains(searchOption.Name));
            }

            if (!string.IsNullOrWhiteSpace(searchOption.Email))
            {
                query = query.Where(x => x.Email.Contains(searchOption.Email));
            }

            var users = await query.Take(5).Select(x => new
            {
                x.Id,
                x.FullName,
                x.Email,
                x.PhoneNumber
            }).ToListAsync();

            return Ok(users);
        }

        [HttpPost("grid")]
        public IActionResult List([FromBody] SmartTableParam param)
        {
            var query = _userRepository.Query()
                .Include(x => x.Roles)
                    .ThenInclude(x => x.Role)
                .Include(x => x.CustomerGroups)
                    .ThenInclude(x => x.CustomerGroup)
                .Where(x => !x.IsDeleted);

            if (param.Search.PredicateObject != null)
            {
                dynamic search = param.Search.PredicateObject;

                if (search.Email != null)
                {
                    string email = search.Email;
                    query = query.Where(x => x.Email.Contains(email));
                }

                if (search.FullName != null)
                {
                    string fullName = search.FullName;
                    query = query.Where(x => x.FullName.Contains(fullName));
                }

                if (search.RoleId != null)
                {
                    long roleId = search.RoleId;
                    query = query.Where(x => x.Roles.Any(r => r.RoleId == roleId));
                }

                if (search.CustomerGroupId != null)
                {
                    long customerGroupId = search.CustomerGroupId;
                    query = query.Where(x => x.CustomerGroups.Any(g => g.CustomerGroupId == customerGroupId));
                }

                if (search.CreatedOn != null)
                {
                    if (search.CreatedOn.before != null)
                    {
                        DateTimeOffset before = search.CreatedOn.before;
                        query = query.Where(x => x.CreatedOn <= before);
                    }

                    if (search.CreatedOn.after != null)
                    {
                        DateTimeOffset after = search.CreatedOn.after;
                        query = query.Where(x => x.CreatedOn >= after);
                    }
                }
            }

            var users = query.ToSmartTableResultNoProjection(
                param,
                user => new
                {
                    user.Id,
                    user.Email,
                    user.FullName,
                    user.CreatedOn,
                    Roles = user.Roles.Select(x => x.Role.Name),
                    CustomerGroups = user.CustomerGroups.Select(x => x.CustomerGroup.Name)
                });

            return Json(users);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(long id)
        {
            var user = await _userRepository.Query()
                .Include(x => x.Roles)
                .Include(x => x.CustomerGroups)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (user == null)
            {
                return NotFound();
            }

            var model = new UserForm
            {
                Id = user.Id,
                FullName = user.FullName,
                Email = user.Email,
                PhoneNumber = user.PhoneNumber,
                VendorId = user.VendorId,
                RoleIds = user.Roles.Select(x => x.RoleId).ToList(),
                CustomerGroupIds = user.CustomerGroups.Select(x => x.CustomerGroupId).ToList()
            };

            return Json(model);
        }

        [HttpGet("detail/{id}")]
        public async Task<IActionResult> UserDetail(long id)
        {
            try
            {
                var user = _userRepository.Query().Where(x => x.Id == id);
                //如果memberType=3要撈介紹人
                var introducerName = "";
                long introducerId = 0;
                if (user != null && user.FirstOrDefault().MemberType == MemberTypeConstants.TYPE_MILITARY_DEPENDENTS)
                {
                    var userFamily = _userFamilyRepository.Query().Where(x => x.FamilyUserId == id).FirstOrDefault();
                    var introducerUser = _userRepository.Query().Where(x => x.Id == userFamily.MilitaryUserId).FirstOrDefault();
                    introducerId = userFamily.MilitaryUserId;
                    introducerName = introducerUser.UserName;
                }


                var userDetail = user.ToList().Select(x =>
                {
                    var result = new
                    {
                        userName = x.UserName,
                        militaryNumber = x.MilitaryNumber,
                        nickname = x.Nickname,
                        phoneNumber = x.PhoneNumber,
                        email = x.Email,
                        memberType = x.MemberType,
                        sex = x.Sex,
                        serviceUnit = x.ServiceUnit,
                        availableMilitaryPoints = x.AvailableMilitaryPoints,
                        availableBonus = x.AvailableBonus ?? 0,
                        availableVoucher = x.AvailableVoucher ?? 0,
                        registrationTime = x.RegistrationTime,
                        dischargeTime = x.DischargeTime,
                        commissioningSeniority = GetCommissioningSeniorityType(x),
                        commissioningDate = x.CommissioningDate,
                        enlistmentDate = x.EnlistmentDate,
                        x.SoldierDate,
                        x.SergeantDate,
                        x.OfficerDate,
                        thisYearPoints = GetThisYearPoints(x.Id),
                        isCommissioning = x.IsCommissioning,
                        deactivationTime = x.DeactivationTime,
                        deviceToken = x.DeviceToken,
                        x.IdNumber,
                        x.Birthday,
                        x.CommonMobileCarrier,
                        createOn = x.CreatedOn,
                        latestUpdatedOn = x.LatestUpdatedOn,
                        IntroducerName = introducerName,
                        IntroducerId = introducerId,
                        x.IsVip,
                        x.IsInstructor,
                        x.IsPaused
                    };

                    return result;
                });

                // 會員地址
                var address = string.Empty;
                var userAddressQuery = _userAddressRepository.Query();
                var userAddress = userAddressQuery.Include(x => x.Address)
                    .Where(x => x.UserId == id && x.AddressType == AddressType.Billing);
                var addressResult = userAddress.FirstOrDefault()?.Address;

                if (addressResult is not null)
                {
                    address = $"{addressResult?.City}{addressResult?.District}{addressResult?.AddressLine1}{addressResult?.AddressLine2}";
                }

                var result = JObject.Parse(userDetail.First().ToJsonString(camelCase: true));
                result["address"] = address;

                return Json(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"{MethodBase.GetCurrentMethod()} 取得會員詳細資訊，發生錯誤");
                throw;
            }
        }

        [HttpPost("bonus/detail")]
        public async Task<IActionResult> GetUserBonusDetail([FromBody] QueryUserBonusList form)
        {
            string message = "";
            bool success = false;
            Dictionary<string, object> res = new Dictionary<string, object>();
            var bonusList = await _bonus_AdjustmentRecordRepository.Query().Where(x => x.UserId == form.UserId).OrderByDescending(x => x.AdjustmentTime).ToListAsync(); ;
            if (bonusList.Count > 0)
            {
                var pageSize = form.ItemsPerPage; // 每頁顯示的記錄數
                var totalRecords = bonusList.Count();// 計算總記錄數
                var totalPages = (int)Math.Ceiling((double)totalRecords / pageSize);// 計算總頁數
                var recordsToSkip = (form.Page - 1) * pageSize;// 計算要跳過的記錄數量
                var pagedData = bonusList.Skip(recordsToSkip).Take(pageSize).ToList();// 執行分頁查詢

                var mapping = pagedData.Select((x, index) => new
                {
                    seqNumber = recordsToSkip + (index + 1),
                    x.AdjustmentTime,
                    x.AdjustmentMemo,
                    x.OrderNo,
                    x.IsAdd,
                    x.AdjustmentBonus,
                    x.OriginalBonus,
                    x.ResultBonus
                });

                message = "查詢紅利紀錄成功";
                success = true;
                res.Add("list", mapping);
                res.Add("totalPages", totalPages);
                res.Add("totalRecords", totalRecords);
                res.Add("currentPage", form.Page);
                res.Add("message", message);
                res.Add("success", success);
                _logger.LogInformation("查詢紅利紀錄成功");
            }
            else
            {
                message = "查無紅利紀錄";
                success = true;
                res.Add("message", message);
                res.Add("success", success);
                _logger.LogWarning("查無紅利紀錄");
                return Json(res);
            }

            return Json(res);
        }

        [HttpPost("voucher/detail")]
        public async Task<IActionResult> GetUserVoucherDetail([FromBody] QueryUserBonusList form)
        {
            string message = "";
            bool success = false;
            Dictionary<string, object> res = new Dictionary<string, object>();
            var voucherList = await _voucherAdjustmentRecordRepository.Query().Where(x => x.UserId == form.UserId).OrderByDescending(x => x.AdjustmentTime).ToListAsync(); ;
            if (voucherList.Count > 0)
            {
                var pageSize = form.ItemsPerPage; // 每頁顯示的記錄數
                var totalRecords = voucherList.Count();// 計算總記錄數
                var totalPages = (int)Math.Ceiling((double)totalRecords / pageSize);// 計算總頁數
                var recordsToSkip = (form.Page - 1) * pageSize;// 計算要跳過的記錄數量
                var pagedData = voucherList.Skip(recordsToSkip).Take(pageSize).ToList();// 執行分頁查詢

                var mapping = pagedData.Select((x, index) => new
                {
                    seqNumber = recordsToSkip + (index + 1),
                    x.AdjustmentTime,
                    x.AdjustmentMemo,
                    x.OrderNo,
                    x.IsAdd,
                    x.AdjustmentVoucher,
                    x.OriginalVoucher,
                    x.ResultVoucher
                });

                message = "查詢購物金紀錄成功";
                success = true;
                res.Add("list", mapping);
                res.Add("totalPages", totalPages);
                res.Add("totalRecords", totalRecords);
                res.Add("currentPage", form.Page);
                res.Add("message", message);
                res.Add("success", success);
                _logger.LogInformation("查詢購物金紀錄成功");
            }
            else
            {
                message = "查無購物金紀錄";
                success = true;
                res.Add("message", message);
                res.Add("success", success);
                _logger.LogWarning("查無購物金紀錄");
                return Json(res);
            }

            return Json(res);
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] UserForm model)
        {
            if (ModelState.IsValid)
            {
                var user = new User
                {
                    UserName = model.Email,
                    Email = model.Email,
                    FullName = model.FullName,
                    PhoneNumber = model.PhoneNumber,
                    VendorId = model.VendorId
                };

                foreach (var roleId in model.RoleIds)
                {
                    var userRole = new UserRole
                    {
                        RoleId = roleId
                    };

                    user.Roles.Add(userRole);
                    userRole.User = user;
                }

                foreach (var customergroupId in model.CustomerGroupIds)
                {
                    var userCustomerGroup = new CustomerGroupUser
                    {
                        CustomerGroupId = customergroupId
                    };
                }

                var result = await _userManager.CreateAsync(user, model.Password);
                if (result.Succeeded)
                {
                    return CreatedAtAction(nameof(Get), new { id = user.Id }, null);
                }

                AddErrors(result);
            }

            return BadRequest(ModelState);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Put(long id, [FromBody] UserForm model)
        {
            if (ModelState.IsValid)
            {
                var user = await _userRepository.Query()
                    .Include(x => x.Roles)
                    .Include(x => x.CustomerGroups)
                    .FirstOrDefaultAsync(x => x.Id == id);

                if (user == null)
                {
                    return NotFound();
                }

                user.Email = model.Email;
                user.UserName = model.Email;
                user.FullName = model.FullName;
                user.PhoneNumber = model.PhoneNumber;
                user.VendorId = model.VendorId;
                AddOrDeleteRoles(model, user);
                AddOrDeleteCustomerGroups(model, user);

                var result = await _userManager.UpdateAsync(user);

                if (result.Succeeded)
                {
                    return Accepted();
                }

                AddErrors(result);
            }

            return BadRequest(ModelState);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(long id)
        {
            var user = await _userRepository.Query().FirstOrDefaultAsync(x => x.Id == id);
            if (user == null)
            {
                return NotFound();
            }

            user.IsDeleted = true;
            user.LockoutEnabled = true;
            user.LockoutEnd = DateTime.Now.AddYears(200);
            await _userRepository.SaveChangesAsync();
            return NoContent();
        }

        private void AddOrDeleteRoles(UserForm model, User user)
        {
            foreach (var roleId in model.RoleIds)
            {
                if (user.Roles.Any(x => x.RoleId == roleId))
                {
                    continue;
                }

                var userRole = new UserRole
                {
                    RoleId = roleId,
                    User = user
                };
                user.Roles.Add(userRole);
            }

            var deletedUserRoles =
                user.Roles.Where(userRole => !model.RoleIds.Contains(userRole.RoleId))
                    .ToList();

            foreach (var deletedUserRole in deletedUserRoles)
            {
                deletedUserRole.User = null;
                user.Roles.Remove(deletedUserRole);
            }
        }

        private void AddOrDeleteCustomerGroups(UserForm model, User user)
        {
            foreach (var customergroupId in model.CustomerGroupIds)
            {
                if (user.CustomerGroups.Any(x => x.CustomerGroupId == customergroupId))
                {
                    continue;
                }

                var userCustomerGroup = new CustomerGroupUser
                {
                    CustomerGroupId = customergroupId,
                    User = user
                };
                user.CustomerGroups.Add(userCustomerGroup);
            }

            var deletedUserCustomerGroups =
                user.CustomerGroups.Where(userCustomerGroup => !model.CustomerGroupIds.Contains(userCustomerGroup.CustomerGroupId))
                    .ToList();

            foreach (var deletedUserCustomerGroup in deletedUserCustomerGroups)
            {
                deletedUserCustomerGroup.User = null;
                user.CustomerGroups.Remove(deletedUserCustomerGroup);
            }
        }

        private void AddErrors(IdentityResult result)
        {
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }
        }

        /// <summary>
        /// 後臺功能-新增後臺帳號
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost("bg/register")]
        public async Task<IActionResult> Register([FromBody] RegisterUserModel model)
        {
            if (ModelState.IsValid)
            {
                string exeDesc = "新增後臺帳號";
                _logger.LogInformation($"{exeDesc}開始，參數:{JsonConvert.SerializeObject(model, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");

                //系統操作紀錄所需變數
                var currentUser = await _workContext.GetCurrentUser(); //取得使用者的資料
                string userIp = _workContext.GetUserIp(); //取得使用者的IP
                DateTime now = DateTime.Now;
                var operationData = new Dictionary<string, object>
                {
                    { "UserName", model.Name },
                    { "Email", model.Email }
                };

                //系統操作紀錄
                SystemOperationLog sol = new SystemOperationLog
                {
                    SystemType = 2,
                    UserId = currentUser.Id,
                    OperationType = OperationType.ADD,
                    FunctionId = FunctionConstants.ACCOUNTLIST,
                    OperationTable = DataBaseConstants.CORE_USER + "," + DataBaseConstants.CORE_USER_ROLE + "," + DataBaseConstants.CORE_USERHASHHISTORY,
                    OperationData = JsonConvert.SerializeObject(operationData, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore }),
                    OperationDataCount = 1,
                    UserIp = userIp,
                    OperationTime = now
                };

                string message = "";
                bool success = false;
                Dictionary<string, object> res = new Dictionary<string, object>();
                var user = new User { UserName = model.Email, Email = model.Email, FullName = model.Name };
                var result = await _userManager.CreateAsync(user, model.Password);
                if (result.Succeeded)
                {                    
                    //修改後台使用者的userType=3
                    var userInfo = _userRepository.Query()
                        .Include(x => x.Roles)
                        .Where(x => x.Email == model.Email && x.UserName == model.Email && x.FullName == model.Name)
                        .FirstOrDefault();
                    if (userInfo != null)
                    {
                        userInfo.UserType = 3;

                        var role = await _roleRepository.Query().FirstOrDefaultAsync(x => x.Name == model.RoleName);
                        UserRole userRole = new UserRole
                        {
                            UserId = userInfo.Id,
                            RoleId = role.Id
                        };
                        user.Roles.Add(userRole);

                        _userHashHistoryRepository.Add(new UserHashHistory
                        {
                            UserId = userInfo.Id,
                            PasswordHash = userInfo.PasswordHash,
                            ExpiredDate = now.AddDays(90),
                            CreatedOn = now,
                            IsUsed = true
                        });

                        _userRepository.SaveChanges();
                    }

                    //系統操作紀錄 儲存
                    _apiLogServiceRepository.AddOperationLog(sol);

                    message = "註冊成功";
                    success = true;
                    res.Add("message", message);
                    res.Add("success", success);
                    _logger.LogInformation(3, "User created a new account with password.");

                }
                else
                {
                    message = "註冊失敗";
                    success = false;
                    res.Add("message", message);
                    res.Add("success", success);
                    _logger.LogWarning("註冊失敗");
                }

                return Json(res);
            }

            // If we got this far, something failed, redisplay form
            return View(model);
        }

        /// <summary>
        /// 後臺功能-查詢後臺帳號列表
        /// </summary>
        /// <param name="form"></param>
        /// <returns></returns>
        [HttpPost("bg/GetAccountList")]
        public async Task<IActionResult> GetAccountList([FromBody] QueryAccountForm form)
        {
            string exeDesc = "後臺會員查詢";
            _logger.LogInformation($"{exeDesc} 開始, 參數：{JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");

            string message = "";
            bool success = false;
            try
            {
                var userList = await _userRepository.Query()
                .Include(x => x.Roles)
                .Select(u => new
                {
                    u.Id,
                    u.UserName,
                    u.IsDeleted,
                    u.FullName,
                    u.Email,
                    u.CreatedOn,
                    u.LatestUpdatedOn,
                    roleId = u.Roles.Select(x => x.RoleId).FirstOrDefault()
                })
                .ToListAsync();

                var roleList = await _roleRepository.Query().ToListAsync();

                var query = from u in userList
                            join r in roleList on u.roleId equals r.Id into roleJoin
                            from role in roleJoin.DefaultIfEmpty()
                            select new
                            {
                                u.Id,
                                u.FullName,
                                u.UserName,
                                u.IsDeleted,
                                u.Email,
                                u.CreatedOn,
                                u.LatestUpdatedOn,
                                Role = role?.Name,
                                RoleId = role?.Id
                            };
                query = query.Where(x =>
                    (String.IsNullOrEmpty(form.Keyword) || x.FullName.ToLower().Contains(form.Keyword.ToLower()))
                    && (!form.IsDelete.HasValue || x.IsDeleted == form.IsDelete.Value)
                    && (!String.IsNullOrEmpty(x.Role) && x.Role != "guest")
                    && (String.IsNullOrEmpty(form.Role) || x.Role == form.Role)
                );

                int totalRecords = query.Count();
                int totalPages = (int)Math.Ceiling((double)totalRecords / form.PageSize);
                var data = query.Skip((form.Page - 1) * form.PageSize).Take(form.PageSize).ToList();

                message = "查詢成功";
                success = true;

                Dictionary<string, object> res = new Dictionary<string, object>
                {
                    { "List", data },
                    { "TotalPages", totalPages },
                    { "TotalRecords", totalRecords},
                    { "Page", form.Page},
                    { "Index", Enumerable.Range((form.Page - 1) * form.PageSize + 1, data.Count).ToList()},
                    { "message", message },
                    { "success", success }
                };

                _logger.LogInformation($"{exeDesc} 結束");
                return Json(res);
            }
            catch (Exception ex)
            {
                message = "查詢失敗";
                success = false;
                Dictionary<string, object> res = new Dictionary<string, object>();
                res.Add("List", null);
                res.Add("message", message);
                res.Add("success", success);

                _logger.LogError(ex, $"{exeDesc} 發生錯誤");
                return Json(res);
            }
        }

        /// <summary>
        /// 後臺功能-編輯後臺帳號
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost("bg/EditAccount")]
        public async Task<IActionResult> EditAccount([FromBody] EditAccountForm model)
        {
            if (ModelState.IsValid)
            {
                string exeDesc = "編輯後臺帳號";
                _logger.LogInformation($"{exeDesc} 開始，參數:{JsonConvert.SerializeObject(model, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");

                //系統操作紀錄所需變數
                var currentUser = await _workContext.GetCurrentUser(); //取得使用者的資料
                string userIp = _workContext.GetUserIp(); //取得使用者的IP
                DateTime now = DateTime.Now;
                var beforeData = new Dictionary<string, object>();
                var afterData = new Dictionary<string, object>();
                var operationData = new Dictionary<string, object>
                {
                    { "UserId", model.UserId },
                };

                //系統操作紀錄
                SystemOperationLog sol = new SystemOperationLog
                {
                    SystemType = 2,
                    UserId = currentUser.Id,
                    OperationType = OperationType.MODIFY,
                    FunctionId = FunctionConstants.ACCOUNTLIST,
                    OperationTable = DataBaseConstants.CORE_USER + "," + DataBaseConstants.CORE_USER_ROLE,
                    OperationData = JsonConvert.SerializeObject(operationData, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore }),
                    OperationDataCount = 1,
                    UserIp = userIp,
                    OperationTime = now
                };

                string message = "";
                bool success = false;
                Dictionary<string, object> res = new Dictionary<string, object>();
                bool isChange = false;
                var user = await _userRepository.Query()
                    .Include(x => x.Roles)
                    .Where(x => x.Id == model.UserId)
                    .FirstOrDefaultAsync();


                if (user != null)
                {
                    if (user.FullName != model.FullName)
                    {
                        beforeData.Add("FullName", user.FullName);
                        user.FullName = model.FullName;
                        afterData.Add("FullName", user.FullName);
                        isChange = true;
                    }

                    if (model.IsDelete.HasValue && user.IsDeleted != model.IsDelete)
                    {
                        beforeData.Add("IsDelete", user.IsDeleted);
                        user.IsDeleted = model.IsDelete.Value;
                        afterData.Add("IsDelete", user.IsDeleted);
                        isChange = true;
                    }

                    var userRole = user.Roles.FirstOrDefault();
                    if (userRole != null && model.RoleId != userRole.RoleId)
                    {
                        beforeData.Add("RoleId", userRole.RoleId);

                        user.Roles.Remove(userRole);
                        await _userRepository.SaveChangesAsync();

                        userRole = new UserRole
                        {
                            UserId = user.Id,
                            RoleId = model.RoleId,
                        };

                        user.Roles.Add(userRole);
                        await _userRepository.SaveChangesAsync();

                        afterData.Add("RoleId", userRole.RoleId);
                        isChange = true;
                    }

                    if (isChange)
                    {
                        user.LatestUpdatedOn = now;
                        _userRepository.SaveChanges();


                        sol.OperationBeforeContent = JsonConvert.SerializeObject(beforeData, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                        sol.OperationAfterContent = JsonConvert.SerializeObject(afterData, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                        //系統操作紀錄 儲存
                        _apiLogServiceRepository.AddOperationLog(sol);

                        message = "更新成功";
                        success = true;
                        res.Add("message", message);
                        res.Add("success", success);
                        _logger.LogInformation($"{exeDesc} 結束，更新成功");
                    }
                    else
                    {
                        message = "無資料變動";
                        success = false;
                        res.Add("message", message);
                        res.Add("success", success);
                        _logger.LogInformation($"{exeDesc} 結束，{message}");
                    }
                }
                else
                {
                    message = "更新失敗";
                    success = false;
                    res.Add("message", message);
                    res.Add("success", success);
                    _logger.LogWarning($"{exeDesc} 結束，{message}");
                }

                return Json(res);
            }

            // If we got this far, something failed, redisplay form
            return View(model);
        }

        /// <summary>
        /// 後臺功能-變更密碼
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost("bg/ChangePassword")]
        public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest();
            }

            string message = "";
            bool success = false;
            Dictionary<string, object> res = new Dictionary<string, object>();

            List<string> errMegs = checkHashRole(model.NewPassword);
            if (errMegs.Count > 0)
            {
                message = string.Join(", ", errMegs);
                success = false;

                res.Add("message", message);
                res.Add("succeeded", success);
                return Json(res);
            }

            var user = await GetCurrentUserAsync();
            if (user != null)
            {
                var result = await _applicationUserManagerService.ChangePasswordAsync(user, model.OldPassword, model.NewPassword, 2);
                if (result.Succeeded)
                {
                    success = true;
                    message = "密碼變更成功";

                    res.Add("message", message);
                    res.Add("succeeded", success);

                    //await _signInManager.SignInAsync(user, isPersistent: false);
                    _logger.LogInformation(3, "User changed their password successfully.");
                    return Json(res);
                }
                AddErrors(result);
                return Json(result);
            }

            success = false;
            message = "查無帳戶資料";

            res.Add("message", message);
            res.Add("succeeded", success);
            return Json(res);
        }

        /// <summary>
        /// 後臺-會員中心-紅利點數異動
        /// </summary>
        /// <param name="form"></param>
        /// <returns></returns>
        [HttpPost("bg/SaveBonusAdjustment")]
        public async Task<IActionResult> BonusArtificialMovement([FromBody] UserBonusAdjustmentForm form)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest();
            }

            string message = "紅利點數異動完成";
            bool success = true;
            Dictionary<string, object> res = new Dictionary<string, object>();
            DateTime currentDate = DateTime.Now;

            //系統操作紀錄所需變數
            var currentUser = await _workContext.GetCurrentUser(); //取得使用者的資料
            string userIp = _workContext.GetUserIp(); //取得使用者的IP
            DateTime now = DateTime.Now;
            var beforeData = new Dictionary<string, object>();
            var afterData = new Dictionary<string, object>();
            var operationData = new Dictionary<string, object>();
            string[] tableContent = { DataBaseConstants.CORE_USER, DataBaseConstants.BONUS_ADJUSTMENTRECORD };

            if (form.AdjustmentBonus == 0)
            {
                message = "異動點數為0";
                success = false;

                res.Add("message", message);
                res.Add("succeeded", success);
                return Json(res);
            }

            User user = await _userRepository.Query().FirstOrDefaultAsync(x => x.Id == form.UserId);
            if (user == null)
            {
                message = "查無帳號資料";
                success = false;

                res.Add("message", message);
                res.Add("succeeded", success);
                return Json(res);
            }

            operationData.Add("UserId", user.Id);
            operationData.Add("MilitaryNumber", user.MilitaryNumber);

            var originBonus = user.AvailableBonus != null ? user.AvailableBonus : 0;
            if (form.AdjustmentType == 1)
            {
                //發點數
                Bonus_AdjustmentRecord Grant = new Bonus_AdjustmentRecord()
                {
                    UserId = (int)user.Id,
                    BonusYear = currentDate.Year,
                    AdjustmentTime = currentDate,
                    AdjustmentSource = SimplConstants.BONUS_TYPE_BACKGROUND,
                    AdjustmentBonus = form.AdjustmentBonus,
                    OriginalBonus = originBonus,
                    ResultBonus = originBonus + form.AdjustmentBonus,
                    AdjustmentMemo = SimplConstants.BONUS_TYPE_BACKGROUND_DESC,
                    IsAdd = true,
                    LatestUpdatedOn = currentDate,
                    LatestUpdatedById = currentUser.Id,
                };
                _bonus_AdjustmentRecordRepository.Add(Grant);

                beforeData.Add("AvailableBonus", user.AvailableBonus);
                user.AvailableBonus = Grant.ResultBonus;
                afterData.Add("AvailableBonus", user.AvailableBonus);
                await _userRepository.SaveChangesAsync();
            }
            else if (form.AdjustmentType == 2)
            {
                //收點數
                if (originBonus < form.AdjustmentBonus)
                {
                    message = "回收紅利點數不可大於剩餘紅利點數";
                    success = false;

                    res.Add("message", message);
                    res.Add("succeeded", success);
                    return Json(res);
                }

                Bonus_AdjustmentRecord Reclaim = new Bonus_AdjustmentRecord()
                {
                    UserId = (int)user.Id,
                    BonusYear = currentDate.Year,
                    AdjustmentTime = currentDate,
                    AdjustmentSource = SimplConstants.BONUS_TYPE_BACKGROUND,
                    AdjustmentBonus = form.AdjustmentBonus,
                    OriginalBonus = originBonus,
                    ResultBonus = originBonus - form.AdjustmentBonus,
                    AdjustmentMemo = SimplConstants.BONUS_TYPE_BACKGROUND_DESC,
                    IsAdd = false,
                    LatestUpdatedOn = currentDate,
                    LatestUpdatedById = currentUser.Id,
                };
                _bonus_AdjustmentRecordRepository.Add(Reclaim);

                beforeData.Add("AvailableBonus", user.AvailableBonus);
                user.AvailableBonus = Reclaim.ResultBonus;
                afterData.Add("AvailableBonus", user.AvailableBonus);
                await _userRepository.SaveChangesAsync();
            }
            else
            {
                message = "請選擇異動類別";
                success = false;

                res.Add("message", message);
                res.Add("succeeded", success);
                return Json(res);
            }

            //系統操作紀錄
            SystemOperationLog sol = new SystemOperationLog
            {
                SystemType = 2,
                UserId = currentUser.Id,
                OperationType = OperationType.MODIFY,
                FunctionId = FunctionConstants.ACCOUNTLIST,
                OperationTable = string.Join(", ", tableContent),
                OperationData = JsonConvert.SerializeObject(operationData, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore }),
                OperationDataCount = 2,
                OperationBeforeContent = JsonConvert.SerializeObject(beforeData, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore }),
                OperationAfterContent = JsonConvert.SerializeObject(afterData, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore }),
                UserIp = userIp,
                OperationTime = now
            };

            //儲存
            _apiLogServiceRepository.AddOperationLog(sol);

            res.Add("message", message);
            res.Add("succeeded", success);
            return Json(res);
        }

        /// <summary>
        /// 後臺-會員中心-購物金異動
        /// </summary>
        /// <param name="form"></param>
        /// <returns></returns>
        [HttpPost("bg/SaveVoucherAdjustment")]
        public async Task<IActionResult> VoucherArtificialMovement([FromBody] UserBonusAdjustmentForm form)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest();
            }

            string message = "購物金異動完成";
            bool success = true;
            Dictionary<string, object> res = new Dictionary<string, object>();
            DateTime currentDate = DateTime.Now;

            //系統操作紀錄所需變數
            var currentUser = await _workContext.GetCurrentUser(); //取得使用者的資料
            string userIp = _workContext.GetUserIp(); //取得使用者的IP
            DateTime now = DateTime.Now;
            var beforeData = new Dictionary<string, object>();
            var afterData = new Dictionary<string, object>();
            var operationData = new Dictionary<string, object>();
            string[] tableContent = { DataBaseConstants.CORE_USER, DataBaseConstants.VOUCHER_ADJUSTMENTRECORD };

            if (form.AdjustmentBonus == 0)
            {
                message = "異動點數為0";
                success = false;

                res.Add("message", message);
                res.Add("succeeded", success);
                return Json(res);
            }

            User user = await _userRepository.Query().FirstOrDefaultAsync(x => x.Id == form.UserId);
            if (user == null)
            {
                message = "查無帳號資料";
                success = false;

                res.Add("message", message);
                res.Add("succeeded", success);
                return Json(res);
            }

            operationData.Add("UserId", user.Id);
            operationData.Add("MilitaryNumber", user.MilitaryNumber);

            var originVoucher = user.AvailableVoucher != null ? user.AvailableVoucher : 0;
            if (form.AdjustmentType == 1)
            {
                //發點數
                Voucher_AdjustmentRecord Grant = new Voucher_AdjustmentRecord()
                {
                    UserId = (int)user.Id,
                    AdjustmentTime = currentDate,
                    AdjustmentSource = SimplConstants.VOUCHER_TYPE_GIVE,
                    AdjustmentVoucher = form.AdjustmentBonus,
                    OriginalVoucher = originVoucher,
                    ResultVoucher = originVoucher + form.AdjustmentBonus,
                    AdjustmentMemo = SimplConstants.VOUCHER_TYPE_GIVE_DESC,
                    IsAdd = true,
                    LatestUpdatedOn = currentDate,
                    LatestUpdatedById = currentUser.Id,
                };
                _voucherAdjustmentRecordRepository.Add(Grant);

                beforeData.Add("AvailableVoucher", user.AvailableVoucher);
                user.AvailableVoucher = Grant.ResultVoucher;
                afterData.Add("AvailableVoucher", user.AvailableVoucher);
                await _userRepository.SaveChangesAsync();
            }
            else if (form.AdjustmentType == 2)
            {
                //收點數
                if (originVoucher < form.AdjustmentBonus)
                {
                    message = "回收購物金不可大於剩餘購物金";
                    success = false;

                    res.Add("message", message);
                    res.Add("succeeded", success);
                    return Json(res);
                }

                Voucher_AdjustmentRecord Reclaim = new Voucher_AdjustmentRecord()
                {
                    UserId = (int)user.Id,
                    AdjustmentTime = currentDate,
                    AdjustmentSource = SimplConstants.VOUCHER_TYPE_BACKGROUND,
                    AdjustmentVoucher = form.AdjustmentBonus,
                    OriginalVoucher = originVoucher,
                    ResultVoucher = originVoucher - form.AdjustmentBonus,
                    AdjustmentMemo = SimplConstants.VOUCHER_TYPE_BACKGROUND_DESC,
                    IsAdd = false,
                    LatestUpdatedOn = currentDate,
                    LatestUpdatedById = currentUser.Id,
                };
                _voucherAdjustmentRecordRepository.Add(Reclaim);

                beforeData.Add("AvailableVoucher", user.AvailableVoucher);
                user.AvailableVoucher = Reclaim.ResultVoucher;
                afterData.Add("AvailableVoucher", user.AvailableVoucher);
                await _userRepository.SaveChangesAsync();
            }
            else
            {
                message = "請選擇異動類別";
                success = false;

                res.Add("message", message);
                res.Add("succeeded", success);
                return Json(res);
            }

            //系統操作紀錄
            SystemOperationLog sol = new SystemOperationLog
            {
                SystemType = 2,
                UserId = currentUser.Id,
                OperationType = OperationType.MODIFY,
                FunctionId = FunctionConstants.USER_LIST,
                OperationTable = string.Join(", ", tableContent),
                OperationData = JsonConvert.SerializeObject(operationData, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore }),
                OperationDataCount = 2,
                OperationBeforeContent = JsonConvert.SerializeObject(beforeData, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore }),
                OperationAfterContent = JsonConvert.SerializeObject(afterData, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore }),
                UserIp = userIp,
                OperationTime = now
            };

            //儲存
            _apiLogServiceRepository.AddOperationLog(sol);

            res.Add("message", message);
            res.Add("succeeded", success);
            return Json(res);
        }


        /// <summary>
        /// 後臺使用者密碼延期90天
        /// </summary>
        /// <param name="form"></param>
        /// <returns></returns>
        [HttpPost("extendPasswordExpiry")]
        public async Task<IActionResult> ExtendPasswordExpiry()
        {
            string execDesc = "後臺使用者密碼延期90天";
            _logger.LogInformation($"{execDesc}開始");
            try
            {
                bool success = false;
                string message = "密碼期效延長發生錯誤";
                var res = new Dictionary<string, object>();
                var user = await GetCurrentUserAsync();

                if (user.UserType == 0)
                {
                    message = "未登入帳號";

                    res.Add("success", success);
                    res.Add("message", message);
                    _logger.LogInformation($"{execDesc}，結束");
                    return Json(res);
                }

                var hashHistory = await _userHashHistoryRepository.Query().Where(x => x.UserId == user.Id && x.IsUsed).FirstOrDefaultAsync();
                if (hashHistory != null)
                {
                    hashHistory.ExpiredDate = hashHistory.ExpiredDate.AddDays(90);
                    await _userHashHistoryRepository.SaveChangesAsync();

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
                _logger.LogError(ex, $"{execDesc}發生錯誤");
                return BadRequest();
            }
        }

        /// <summary>
        /// 後臺-會員中心-變更會員手機號碼
        /// </summary>
        /// <param name="form"></param>
        /// <returns></returns>
        [HttpPost("bg/ChangePhoneNumber")]
        public async Task<IActionResult> ChangePhoneNumber([FromBody] ChangePhoneNumberForm form)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest();
            }

            string message = "變更會員手機號碼完成";
            bool success = true;
            Dictionary<string, object> res = new Dictionary<string, object>();
            DateTime currentDate = DateTime.Now;

            //系統操作紀錄所需變數
            var currentUser = await _workContext.GetCurrentUser(); //取得使用者的資料
            string userIp = _workContext.GetUserIp(); //取得使用者的IP
            DateTime now = DateTime.Now;
            var beforeData = new Dictionary<string, object>();
            var afterData = new Dictionary<string, object>();
            var operationData = new Dictionary<string, object>();

            if (String.IsNullOrEmpty(form.PhoneNumber))
            {
                message = "請輸入新手機號碼";
                success = false;

                res.Add("message", message);
                res.Add("succeeded", success);
                return Json(res);
            }

            User user = await _userRepository.Query().FirstOrDefaultAsync(x => x.Id == form.UserId);
            if (user == null)
            {
                message = "查無帳號資料";
                success = false;

                res.Add("message", message);
                res.Add("succeeded", success);
                return Json(res);
            }

            operationData.Add("UserId", user.Id);
            operationData.Add("MilitaryNumber", user.MilitaryNumber);

            if (user.PhoneNumber.Equals(form.PhoneNumber))
            {
                message = "新手機號碼與舊手機號碼相同";
                success = false;

                res.Add("message", message);
                res.Add("succeeded", success);
                return Json(res);
            }

            User tempUser = await _userRepository.Query().FirstOrDefaultAsync(x => x.PhoneNumber == form.PhoneNumber);
            if (tempUser != null)
            {
                message = "手機號碼已被使用";
                success = false;

                res.Add("message", message);
                res.Add("succeeded", success);
                return Json(res);
            }

            beforeData.Add("PhoneNumber", user.PhoneNumber);
            user.PhoneNumber = form.PhoneNumber;
            afterData.Add("PhoneNumber", user.PhoneNumber);

            await _userRepository.SaveChangesAsync();

            //系統操作紀錄
            SystemOperationLog sol = new SystemOperationLog
            {
                SystemType = 2,
                UserId = currentUser.Id,
                OperationType = OperationType.MODIFY,
                FunctionId = FunctionConstants.ACCOUNTLIST,
                OperationTable = DataBaseConstants.CORE_USER,
                OperationData = JsonConvert.SerializeObject(operationData, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore }),
                OperationDataCount = 1,
                OperationBeforeContent = JsonConvert.SerializeObject(beforeData, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore }),
                OperationAfterContent = JsonConvert.SerializeObject(afterData, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore }),
                UserIp = userIp,
                OperationTime = now
            };

            //儲存
            _apiLogServiceRepository.AddOperationLog(sol);

            res.Add("message", message);
            res.Add("succeeded", success);
            return Json(res);
        }

        /// <summary>
        /// 後臺-後臺帳號列表-重設後臺帳號的密碼
        /// </summary>
        /// <param name="form"></param>
        /// <returns></returns>
        [HttpPost("bg/ResetPassword")]
        public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordForm form)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest();
            }

            string message = "重設後臺帳號的密碼完成";
            bool success = true;
            Dictionary<string, object> res = new Dictionary<string, object>();
            DateTime currentDate = DateTime.Now;

            //系統操作紀錄所需變數
            var currentUser = await _workContext.GetCurrentUser(); //取得使用者的資料
            string userIp = _workContext.GetUserIp(); //取得使用者的IP
            DateTime now = DateTime.Now;
            var beforeData = new Dictionary<string, object>();
            var afterData = new Dictionary<string, object>();
            var operationData = new Dictionary<string, object>();

            if (String.IsNullOrEmpty(form.NewPassword))
            {
                message = "請輸入新密碼";
                success = false;

                res.Add("message", message);
                res.Add("succeeded", success);
                return Json(res);
            }

            List<string> errMegs = checkHashRole(form.NewPassword);
            if (errMegs.Count > 0)
            {
                message = string.Join(", ", errMegs);
                success = false;

                res.Add("message", message);
                res.Add("succeeded", success);
                return Json(res);
            }

            User user = await _userRepository.Query().Include(x => x.UserHashHistories).FirstOrDefaultAsync(x => x.Id == form.UserId);
            if (user == null)
            {
                message = "查無帳號資料";
                success = false;

                res.Add("message", message);
                res.Add("succeeded", success);
                return Json(res);
            }

            operationData.Add("UserId", user.Id);
            operationData.Add("FullName", user.FullName);
            operationData.Add("UserName", user.UserName);

            beforeData.Add("PasswordHash", user.PasswordHash);
            var result = await _applicationUserManagerService.ResetPasswordHashAsync(user, form.NewPassword);
            afterData.Add("PasswordHash", user.PasswordHash);

            if (!result.Succeeded)
            {
                AddErrors(result);
                return Json(result);
            }

            //系統操作紀錄
            SystemOperationLog sol = new SystemOperationLog
            {
                SystemType = 2,
                UserId = currentUser.Id,
                OperationType = OperationType.MODIFY,
                FunctionId = FunctionConstants.ACCOUNTLIST,
                OperationTable = DataBaseConstants.CORE_USER,
                OperationData = JsonConvert.SerializeObject(operationData, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore }),
                OperationDataCount = 1,
                OperationBeforeContent = JsonConvert.SerializeObject(beforeData, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore }),
                OperationAfterContent = JsonConvert.SerializeObject(afterData, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore }),
                UserIp = userIp,
                OperationTime = now
            };

            //儲存
            _apiLogServiceRepository.AddOperationLog(sol);

            res.Add("message", message);
            res.Add("succeeded", success);
            return Json(res);
        }

        /// <summary>
        /// 密碼原則檢查
        /// </summary>
        public static List<string> checkHashRole(string hash)
        {
            /// <summary>大小寫與數字</summary>
            bool HASH_BOTH_CASE_NUMBERS = true;
            /// <summary>需要符號</summary>
            bool HASH_NEED_SYMBOL = true;
            /// <summary>密碼最小長度</summary>
            int MIN_PASSWORD_LENGTH = 12;

            List<string> messages = new List<string>();

            if (hash.Length < MIN_PASSWORD_LENGTH)
            {
                messages.Add("密碼長度需超過12個字\n");
            }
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

        private async Task<User> GetCurrentUserAsync()
        {
            var userId = _userManager.GetUserId(HttpContext.User);
            var user = await _userRepository.Query()
                .Include(u => u.UserHashHistories)
                .FirstOrDefaultAsync(u => u.Id.ToString() == userId);
            return user;
            //return _userManager.GetUserAsync(HttpContext.User);
        }

        /// <summary>
        ///  會員商品允售類別
        /// </summary>
        /// <returns></returns>
        [HttpGet("bg/userProductAllowed")]
        public IActionResult GetUserProductAllowed()
        {
            try
            {
                Dictionary<string, object> res = new Dictionary<string, object>();
                string message = "";
                bool success = false;
                var userProductAllowedList = _userProductAllowedRepository.Query().Select(x => new
                {
                    x.MemberType,
                    x.AllowedSaleType
                }).OrderBy(x => x.MemberType).ThenBy(x => x.AllowedSaleType).ToList();
                var productAllowedSaleType = _productAllowedSaleTypeRepository.Query();
                var list = from upa in userProductAllowedList
                           join past in productAllowedSaleType on upa.AllowedSaleType equals past.AllowedSaleType into upastJoin
                           from upast in upastJoin.DefaultIfEmpty()
                           select new
                           {
                               upa.MemberType,
                               upa.AllowedSaleType,
                               upast.Name,
                               AllowedSaleTypeNameString = $"{upa.AllowedSaleType}-{upast.Name}"
                           };

                if (list.Any())
                {
                    message = "查詢成功";
                    success = true;
                    res.Add("data", list);
                }
                else
                {
                    message = "查無會員商品允售類別清單";
                }
                res.Add("message", message);
                res.Add("success", success);

                return Json(res);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "查詢會員商品允售類別清單，發生錯誤");
                return BadRequest();
            }
        }

        /// <summary>
        /// 更新會員允售類別
        /// </summary>
        /// <param name="form"></param>
        /// <returns></returns>
        [HttpPost("bg/updateUserProductAllowed")]
        public async Task<IActionResult> UpdateUserProductAllowed([FromBody] UpateUserProductAllowed form)
        {
            string exeDesc = "編輯會員允售類別";
            _logger.LogInformation($"{exeDesc} 開始, 參數：{JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");

            string message = "";
            bool success = false;
            Dictionary<string, object> res = new Dictionary<string, object>();
            try
            {
                if (form.AllowedSaleTypes.Count == 0)
                {
                    message = "請至少勾選一個允售類別";
                    success = false;

                    res.Add("message", message);
                    res.Add("succeeded", success);
                    return Json(res);
                }
                List<int> ori = _userProductAllowedRepository.Query().Where(x => x.MemberType == form.Membertype).Select(x => x.AllowedSaleType).ToList();
                List<int> update = form.AllowedSaleTypes;
                bool same= ori.Count == update.Count && !ori.Except(update).Any() && !update.Except(ori).Any();
                if (same)
                {
                    message = "會員商品允售類別相同";
                    success = false;

                    res.Add("message", message);
                    res.Add("succeeded", success);
                    return Json(res);
                }
                _logger.LogInformation($"{exeDesc} call service");

                success = await _userService.UpdateUserProductAllowed(form);
                if (success)
                {
                    message = "編輯成功";
                }
                else
                {
                    message = "編輯失敗";
                }

                res.Add("message", message);
                res.Add("success", success);
                _logger.LogInformation($"{exeDesc} 結束");
                return Json(res);
            }
            catch (Exception ex)
            {
                message = "編輯失敗";
                success = false;
                res.Add("message", message);
                res.Add("success", success);

                _logger.LogError(ex, $"{exeDesc} 發生錯誤");
                return Json(res);
            }
        }

        /// <summary>
        /// user限購資料
        /// </summary>
        /// <param name="form"></param>
        /// <returns></returns>
        [HttpPost("purchaseQuantity/detail")]
        public async Task<IActionResult> GetUserPurchaseQuantityDetail([FromBody] QueryUserPurchaseQuantityList form)
        {
            string execDesc = "查會員限購紀錄";
            _logger.LogInformation($"{execDesc}開始,參數: {JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
            try
            {
                _logger.LogInformation($"{execDesc}- call service");
                var result = await _userService.UserPurchaseQuantityDetail(form);
                return Json(result);
            }
            catch(Exception ex)
            {
                _logger.LogError(ex, $"{execDesc}-發生錯誤");
                return new JsonResult(new
                {
                    success = false,
                    message = $"{execDesc}-發生錯誤"
                });
            }
        }

        /// <summary>
        /// SN查購買訂單
        /// </summary>
        /// <param name="form"></param>
        /// <returns></returns>
        [HttpPost("sn/orderList")]
        public async Task<IActionResult> GetUserOrderListBySN([FromBody] GetUserOrderBySN form)
        {
            string execDesc = "查SN購買訂單";
            _logger.LogInformation($"{execDesc}開始,參數: {JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
            try
            {
                _logger.LogInformation($"{execDesc} - call service");
                var result = await _userService.GetOrderListBySN(form);
                return Json(result);
                
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"{execDesc}發生錯誤");
                return new JsonResult(new
                {
                    success = false,
                    message = $"{execDesc}-發生錯誤"
                });
            }
        }

        /// <summary>
        /// 使用者備註查詢
        /// </summary>
        /// <param name="form"></param>
        /// <returns></returns>
        [HttpPost("remark/query")]
        public async Task<IActionResult> RemarkQuery([FromBody] QueryRemarkRequest form)
        {
            string execDesc = "使用者備註查詢";
            _logger.LogInformation($"{execDesc}開始,參數: {JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
            try
            {
                _logger.LogInformation($"{execDesc} - call service");
                var result = await _userService.RemarkQuery(form);
                _logger.LogInformation($"{execDesc}結束");
                return Json(result);

            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"{execDesc}發生錯誤");
                return new JsonResult(new
                {
                    success = false,
                    message = $"{execDesc}-發生錯誤"
                });
            }
        }

        /// <summary>
        /// 使用者備註轉換，把Core_User的DeviceToken轉換去Core_UserRemark
        /// </summary>
        /// <param name="form"></param>
        /// <returns></returns>
        [HttpPost("remark/convert")]
        public async Task<IActionResult> RemarkConvert()
        {
            if (!IsAuth()) { return Forbid(); }

            string execDesc = "使用者備註轉換";
            _logger.LogInformation($"{execDesc}開始");
            try
            {
                _logger.LogInformation($"{execDesc} - call service");
                var result = await _userService.RemarkConvert();
                _logger.LogInformation($"{execDesc}結束");
                return Json(result);

            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"{execDesc}發生錯誤");
                return new JsonResult(new
                {
                    success = false,
                    message = $"{execDesc}-發生錯誤"
                });
            }
        }

        private bool IsAuth()
        {
            _logger.LogDebug("remoteIpAddress: {remoteIpAddress}", HttpContext.Connection.RemoteIpAddress);
            return new List<string> { "::1", "localhost", "127.0.0.1" }.Contains(HttpContext.Connection.RemoteIpAddress?.ToString() ?? string.Empty);
        }

        /// <summary>
        /// 使用者專案異動紀錄查詢
        /// </summary>
        /// <param name="form"></param>
        /// <returns></returns>
        [HttpPost("specialAdj/query")]
        public async Task<IActionResult> SpecialAdjQuery([FromBody] QuerySpecialAdjustmentRequest form)
        {
            string execDesc = "使用者專案異動紀錄查詢";
            _logger.LogInformation($"{execDesc}開始,參數: {JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
            try
            {
                _logger.LogInformation($"{execDesc} - call service");
                var result = await _userService.SpecialAdjustmentQuery(form);
                _logger.LogInformation($"{execDesc}結束");
                return Json(result);

            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"{execDesc}發生錯誤");
                return new JsonResult(new
                {
                    success = false,
                    message = $"{execDesc}-發生錯誤"
                });
            }
        }
    }
}
