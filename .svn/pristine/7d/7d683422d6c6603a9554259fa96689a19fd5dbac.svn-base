using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.CodeAnalysis;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using NPOI.SS.Formula.Functions;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using SimplCommerce.Infrastructure;
using SimplCommerce.Infrastructure.Data;
using SimplCommerce.Module.Catalog.Models;
using SimplCommerce.Module.Core.Data;
using SimplCommerce.Module.Core.Extensions;
using SimplCommerce.Module.Core.Models;
using SimplCommerce.Module.Core.Services;
using SimplCommerce.Module.Core.Services.Util;
using SimplCommerce.Module.Member.Areas.Member.ViewModels;
using SimplCommerce.Module.Member.Models;

namespace SimplCommerce.Module.Member.Services
{
    public class ImportMemberService : IImportMemberService
    {
        private readonly ILogger _logger;
        private readonly IRepository<User> _userRepository;
        private readonly IRepository<MilitaryPoints_AdjustmentRecord> _MilitaryPointsAdjustmentRecordRepository;
        private readonly IRepository<ProductAttribute> _productAttributeRepository;
        private readonly IRepository<MessageSendLog> _messageSendLogRepository;
        private readonly IRepository<UserImport> _userImportRepo;
        private readonly IRepository<UserImportDetail> _userImportDetailRepo;
        private readonly IRepository<UserSubData> _userSubDataRepository;
        private readonly IRepository<SendMessageConfig> _sendMessageConfigRepository;
        private readonly IRepository<Bonus_AdjustmentRecord> _BonusAdjustmentRecordRepository;
        private readonly IRepository<SystemValue> _systemValueRepository;
        private readonly UserManager<User> _userManager;
        private readonly IApplicationUserManagerService _applicationUserManagerService;
        private readonly IMediaService _mediaService;
        private readonly IApiLogService _apiLogServiceRepository;
        private readonly IWorkContext _workContext;
        private readonly SimplDbContext _dbcontext;
        private readonly IRepository<UserRemark> _userRemarkRepository;
        private readonly IRepository<MilitaryPoints_SpecialAdjustment> _militaryPointsSpecialAdjustmentRepository;
        private readonly IMilitaryPointsService _militaryPointsService; 
        private readonly IRepository<UserPointsSummary> _userPointsSummaryRepository;
        private readonly IUserPointsSummaryService _userPointsSummaryService;


        private DbContext _context { get; }

        public ImportMemberService(IConfiguration configuration,
            ILoggerFactory loggerFactory,
            IRepository<User> userRepository,
            IRepository<MessageSendLog> messageSendLog,
            IRepository<MilitaryPoints_AdjustmentRecord> MilitaryPointsAdjustmentRecordRepository,
            IRepository<UserImport> userImportRepo,
            IRepository<UserImportDetail> userImportDetailRepo,
            IRepository<UserSubData> userSubDataRepository,
            IRepository<SendMessageConfig> sendMessageConfigRepository,
            IRepository<Bonus_AdjustmentRecord> BonusAdjustmentRecordRepository,
            IRepository<SystemValue> systemValueRepository,
            IMediaService mediaService,
            IApiLogService apiLogServiceRepository,
            IWorkContext workContext,
            UserManager<User> userManager,
            IApplicationUserManagerService applicationUserManagerService,
            IRepository<UserRemark> userRemarkRepository,
            IRepository<MilitaryPoints_SpecialAdjustment> militaryPointsSpecialAdjustmentRepository,
            IMilitaryPointsService militaryPointsService,
            IRepository<UserPointsSummary> userPointsSummaryRepository,
            IUserPointsSummaryService userPointsSummaryService,
            SimplDbContext context)
        {
            _logger = loggerFactory.CreateLogger<ImportMemberService>();
            _userRepository = userRepository;
            _MilitaryPointsAdjustmentRecordRepository = MilitaryPointsAdjustmentRecordRepository;
            _messageSendLogRepository = messageSendLog;
            _userImportRepo = userImportRepo;
            _userImportDetailRepo = userImportDetailRepo;
            _mediaService = mediaService;
            _userSubDataRepository = userSubDataRepository;
            _sendMessageConfigRepository = sendMessageConfigRepository;
            _BonusAdjustmentRecordRepository = BonusAdjustmentRecordRepository;
            _systemValueRepository = systemValueRepository;
            _apiLogServiceRepository = apiLogServiceRepository;
            _workContext = workContext;
            _context = context;
            _dbcontext = context;
            _userManager = userManager;
            _applicationUserManagerService = applicationUserManagerService;
            _userRemarkRepository = userRemarkRepository;
            _militaryPointsSpecialAdjustmentRepository = militaryPointsSpecialAdjustmentRepository;
            _militaryPointsService = militaryPointsService;
            _userPointsSummaryRepository = userPointsSummaryRepository;
            _userPointsSummaryService = userPointsSummaryService;
        }

        /// <summary>
        /// 取得匯入檔案紀錄
        /// </summary>
        public UserImport GetUserImport(long id)
        {
            return _userImportRepo.Query().Where(r => r.Id == id).FirstOrDefault();
        }

        #region 匯入新增使用者
        /// <summary>
        /// 匯入新增使用者檔案
        /// </summary>
        public async Task<Result<Dictionary<string, long>>> ImportExcelAsync(IFormFile file)
        {
            string execDesc = "匯入新增會員資料";
            _logger.LogInformation($"{execDesc}開始");

            if (file == null) { return Result.Fail<Dictionary<string, long>>("請選擇檔案"); }

            DateTime currDateTime = DateTime.Now;
            IWorkbook workbook;
            ISheet sheet;
            long entityUserImportId = default;
            List<int> dateTimeKey = new() { 6, 7, 8, 9, 10, 11 };
            List<int> intKey = new() { 4 };
            List<int> effectiveMemerTypeList = new() { MemberTypeConstants.TYPE_ACTIVE_DUTY_MILITARY, MemberTypeConstants.TYPE_CADET, MemberTypeConstants.TYPE_INSTRUCTOR, MemberTypeConstants.TYPE_CONTRACTOR };
            List<int> needDischargeTimeMemberTypeList = new() { MemberTypeConstants.TYPE_INSTRUCTOR };
            List<int> isMilitaryMemberType = new() { MemberTypeConstants.TYPE_ACTIVE_DUTY_MILITARY, MemberTypeConstants.TYPE_VETERAN, MemberTypeConstants.TYPE_CADET, MemberTypeConstants.TYPE_CADET_WITHDRAWN, MemberTypeConstants.TYPE_INSTRUCTOR, MemberTypeConstants.TYPE_INSTRUCTOR_END };
            List<int> doNotCommissioningMemberTypeList = new() { MemberTypeConstants.TYPE_VETERAN, MemberTypeConstants.TYPE_CADET_WITHDRAWN, MemberTypeConstants.TYPE_MILITARY_DEPENDENTS, MemberTypeConstants.TYPE_INSTRUCTOR_END, MemberTypeConstants.TYPE_CONTRACTOR };

            try
            {
                workbook = await ExcelUtil.LoadAsync(file);
                sheet = workbook.GetSheetAt(0);
                if (sheet == null) { return Result.Fail<Dictionary<string, long>>("檔案內容格式錯誤"); }

                // Write file
                string rawFileName = file.FileName;
                string fileName = (Path.GetFileNameWithoutExtension(rawFileName) + "_" + currDateTime.ToString("yyyyMMddHHmmssfff") + Path.GetExtension(rawFileName));
                await _mediaService.SaveMediaAsync(file.OpenReadStream(), fileName, file.ContentType, "member-import");
                // Insert UserImport
                UserImport ui = new() { RawFileName = rawFileName, FileName = fileName };
                _userImportRepo.Add(ui);
                await _userImportRepo.SaveChangesAsync();
                entityUserImportId = ui.Id;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"{execDesc}失敗，檔案格式錯誤");
                return Result.Fail<Dictionary<string, long>>($"{execDesc}失敗，檔案格式錯誤");
            }

            List<UserImportDetail> userImportDetailList = new();
            try
            {
                _logger.LogInformation($"{execDesc}確認點，分析資料開始時間:{DateTime.Now}");
                #region 資料分析
                Regex re = new Regex(@"^[A-Za-z0-9]+$");
                DateTime currNextDate = currDateTime.Date.AddDays(1);
                Dictionary<int, string> columnDict = new() {
                    { 0, "項次" }, { 1, "單位代號" }, { 2, "官兵個人代碼" }, { 3, "預設密碼" }, { 4, "會員身分別" }, { 5, "任本職日期" }, { 6, "入伍日期" },
                    { 7, "退伍日期" }, { 8, "任官日期" }, { 9, "志願役士兵生效日" }, { 10, "志願役士官生效日" }, { 11, "志願役軍官生效日" }
                };

                Dictionary<int, string> jsonDict = new() {
                    { 0, "ItemNo" }, { 1, "UnitCode" }, { 2, "MilitaryNumber" }, { 3, "MilitaryActivationPassword" }, { 4, "MemberType" }, { 5, "CommissioningConfirmDate" }, 
                    { 6, "EnlistmentDate" }, { 7, "DischargeTime" }, { 8, "CommissioningDate" }, { 9, "SoldierDate" }, { 10, "SergeantDate" }, { 11, "OfficerDate" }
                };

                IRow rowTitle = sheet.GetRow(0);
                for (int i = 1; i <= sheet.LastRowNum; ++i)
                {
                    Dictionary<string, object> objDict = new();
                    List<string> incorrectDateTimeList = new();
                    List<string> incorrenctIntList = new();
                    IRow row = sheet.GetRow(i);

                    #region Excel row data 轉成 Dictionary
                    for (int j = 0; j < row.LastCellNum; ++j)
                    {
                        if (!columnDict.ContainsKey(j)) { continue; }

                        DateTime? dt = default;
                        int? num = default;
                        ICell cell = row.GetCell(j);
                        string propName = jsonDict[j];
                        switch (cell.CellType)
                        {
                            case CellType.Blank:
                            case CellType.String:
                                string str = cell.StringCellValue.Trim();
                                //_logger.LogInformation($"{execDesc}確認點，str:{str}");
                                if (dateTimeKey.Contains(j))
                                {
                                    if (!string.IsNullOrEmpty(str) && !string.Equals("0", str))
                                    {
                                        dt = str.ParseTwDateTime("yMMdd");
                                        if (!dt.HasValue)
                                        {
                                            incorrectDateTimeList.Add(rowTitle.GetCell(j).StringCellValue);
                                        }
                                    }
                                    objDict.Add(propName, dt);
                                    
                                }
                                else if (intKey.Contains(j))
                                {
                                    if (!string.IsNullOrEmpty(str) && int.TryParse(str, out int parsedInt))
                                    {
                                        num = parsedInt;
                                    }
                                    else if (!string.IsNullOrEmpty(str))
                                    {
                                        incorrenctIntList.Add(rowTitle.GetCell(j).StringCellValue);
                                    }
                                    objDict.Add(propName, num);
                                }
                                else
                                {
                                    objDict.Add(propName, str);
                                }
                                break;

                            case CellType.Numeric:
                                double numeric = cell.NumericCellValue;
                                //_logger.LogInformation($"{execDesc}確認點，num:{num}");
                                if (!dateTimeKey.Contains(j))
                                {
                                    objDict.Add(propName, (string.Equals("ItemNo", propName) || string.Equals("MilitaryActivationPassword", propName)) ? numeric.ToString("F0") : numeric);
                                }
                                else
                                {
                                    if (DateUtil.IsCellDateFormatted(cell))
                                    {
                                        dt = cell.DateCellValue;
                                    }
                                    else if (numeric != 0)
                                    {
                                        dt = numeric.ToString().ParseTwDateTime("yMMdd");
                                        if (!dt.HasValue)
                                        {
                                            incorrectDateTimeList.Add(rowTitle.GetCell(j).StringCellValue);
                                        }
                                    }
                                    objDict.Add(propName, dt);
                                }
                                break;
                        }
                    }
                    #endregion
                    //_logger.LogInformation($"{execDesc}確認點，data:{JsonConvert.SerializeObject(objDict, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");

                    // Dictionary 轉成物件
                    UserImportDetail objImportDetail = JsonConvert.DeserializeObject<UserImportDetail>(JsonConvert.SerializeObject(objDict, Formatting.None));
                    List<string> errMsg = new List<string>();
                    User entityUser = new User();
                    #region 分析資料
                    // 分析官兵個人代碼
                    int? memberType = objImportDetail.MemberType;
                    string militaryNumber = objImportDetail.MilitaryNumber;
                    if (string.IsNullOrEmpty(militaryNumber))
                    {
                        errMsg.Add("官兵個人代碼必須有值");
                    }
                    else if (!re.IsMatch(militaryNumber))
                    {
                        errMsg.Add("官兵個人代碼必須為純英數");
                    }
                    else if (userImportDetailList.Where(r => string.Equals(r.MilitaryNumber, militaryNumber)).Any())
                    {
                        errMsg.Add("官兵個人代碼於檔案內已重複，此筆資料暫不異動，需人工處理");
                    }
                    else
                    {
                        entityUser = GetByMilitaryNumber(militaryNumber);
                        if (entityUser == null)
                        {
                            entityUser = new User();
                        }
                        else
                        {
                            errMsg.Add("官兵個人代碼已存在於系統中");
                        }
                    }

                    // 分析預設密碼
                    string militaryActivationPassword = objImportDetail.MilitaryActivationPassword;
                    if (string.IsNullOrEmpty(militaryActivationPassword))
                    {
                        errMsg.Add("預設密碼必須有值");
                    }
                    else if (!re.IsMatch(militaryActivationPassword))
                    {
                        errMsg.Add("預設密碼必須為純英數");
                    }
                    else if (!string.IsNullOrEmpty(entityUser.MilitaryActivationPassword) && !string.Equals(entityUser.MilitaryActivationPassword, militaryActivationPassword, StringComparison.OrdinalIgnoreCase))
                    {
                        errMsg.Add("預設密碼與上次不同");
                    }

                    //分析會員身分別
                    if (!memberType.HasValue)
                    {
                        errMsg.Add("會員身分別必須有值");
                    }
                    else if (memberType.HasValue && !effectiveMemerTypeList.Contains(memberType.Value))
                    {
                        errMsg.Add($"會員身分別僅能輸入:「{MemberTypeConstants.ACTIVE_DUTY_MILITARY}」、「{MemberTypeConstants.CADET}」、「{MemberTypeConstants.INSTRUCTOR}」、「{MemberTypeConstants.CONTRACTOR}」");
                    }
                    else if (memberType.HasValue && isMilitaryMemberType.Contains(memberType.Value))
                    {
                        // 分析日期是否有空
                        if (incorrectDateTimeList.Any())
                        {
                            errMsg.Add(string.Join("、", incorrectDateTimeList.ToArray()) + "等日期欄位格式錯誤");
                        }

                        // 分析入伍日期
                        DateTime? enlistmentDate = objImportDetail.EnlistmentDate;
                        if (!enlistmentDate.HasValue)
                        {
                            errMsg.Add("入伍日期必須有值");
                        }
                        else if (entityUser.EnlistmentDate.HasValue && DateTime.Compare(entityUser.EnlistmentDate.Value, enlistmentDate.Value) != 0)
                        {
                            errMsg.Add("入伍日期與上次不同");
                        }

                        // 分析任官日期
                        DateTime? commissioningDate = objImportDetail.CommissioningDate;
                        if (!commissioningDate.HasValue)
                        {
                            errMsg.Add("任官日期必須有值");
                        }
                        else if (entityUser.CommissioningDate.HasValue && DateTime.Compare(entityUser.CommissioningDate.Value, commissioningDate.Value) != 0)
                        {
                            errMsg.Add("任官日期與上次不同");
                        }

                        // 分析退伍日期，判斷退伍或退學
                        DateTime? dischargeTime = objImportDetail.DischargeTime;
                        bool isDischarged = (dischargeTime.HasValue && DateTime.Compare(dischargeTime.Value, currNextDate) < 1);
                        if (objImportDetail.MemberType == MemberTypeConstants.TYPE_ACTIVE_DUTY_MILITARY)
                        {
                            objImportDetail.MemberType = isDischarged
                                ? MemberTypeConstants.TYPE_VETERAN
                                : MemberTypeConstants.TYPE_ACTIVE_DUTY_MILITARY;

                        } 
                        else if (objImportDetail.MemberType == MemberTypeConstants.TYPE_CADET)
                        {
                            objImportDetail.MemberType = isDischarged
                               ? MemberTypeConstants.TYPE_CADET_WITHDRAWN
                               : MemberTypeConstants.TYPE_CADET;
                        }

                        memberType = objImportDetail.MemberType;
                        bool isEnlistmentEqualCommissioning = enlistmentDate.Value == commissioningDate.Value;
                        //objImportDetail.IsCommissioning = doNotCommissioningMemberTypeList.Contains(memberType.Value) ? false : !isEnlistmentEqualCommissioning;
                        objImportDetail.CommissioningConfirmDate = commissioningDate;
                        // 判斷入伍日期是否相等任官日期
                        if (enlistmentDate.HasValue && commissioningDate.HasValue)
                        {
                            //bool isEnlistmentEqualCommissioning = enlistmentDate.Value == commissioningDate.Value;
                            objImportDetail.IsCommissioning = doNotCommissioningMemberTypeList.Contains(memberType.Value) ? false : !isEnlistmentEqualCommissioning;
                            if (isEnlistmentEqualCommissioning)
                            {
                                errMsg.Add("匯入資料的入伍日與任官日相同，此筆資料無法異動");
                            }
                            else
                            {
                                objImportDetail.CommissioningConfirmDate = commissioningDate;
                            }
                        }
                        else
                        {
                            objImportDetail.IsCommissioning = false;
                        }

                        // 分析數值是否有空
                        if (incorrenctIntList.Any())
                        {
                            errMsg.Add(string.Join("、", incorrenctIntList.ToArray()) + "等數值欄位格式錯誤");
                        }

                        if (memberType.HasValue && needDischargeTimeMemberTypeList.Contains(memberType.Value) && !dischargeTime.HasValue)
                        {
                            errMsg.Add("會員身分別為「教育部教官」時，退伍日期必須有值");
                        }

                        if (memberType.HasValue && needDischargeTimeMemberTypeList.Contains(memberType.Value) && isDischarged)
                        {
                            errMsg.Add("會員身分別為「教育部教官」時，退伍日期必須大於現在日期");
                        }
                    }
                    #endregion

                    // 判斷是否有錯誤訊息，若有則標記手動處理
                    if (errMsg.Any())
                    {
                        objImportDetail.Comment = string.Join("；", errMsg.ToArray());
                        objImportDetail.IsManual = true;
                    }
                    objImportDetail.DataStatus = SimplConstants.EDIT_TYPE_ADD;
                    userImportDetailList.Add(objImportDetail);
                }
                #endregion Anysis
                _logger.LogInformation($"{execDesc}確認點，分析資料結束時間:{DateTime.Now}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"{execDesc}失敗，資料解析異常，請確認匯入檔案是否與範例檔案格式相同");
                return Result.Fail<Dictionary<string, long>>($"{execDesc}失敗，資料解析異常，請確認匯入檔案是否與範例檔案格式相同");
            }

            try
            {
                _logger.LogInformation($"{execDesc}確認點，資料寫入DB開始時間:{DateTime.Now}");
                #region 資料寫入DB
                using var transaction = _context.Database.BeginTransaction();
                Dictionary<string, long> data = new()
                {
                    { SimplConstants.IMPORT_TOTAL_COUNT, userImportDetailList.Count },
                    { SimplConstants.IMPORT_MANUAL_COUNT, userImportDetailList.Where(r => r.IsManual).Count() },
                    { SimplConstants.IMPORT_FAIL_COUNT, userImportDetailList.Where(r => !string.IsNullOrEmpty(r.Comment)).Count() },
                    { SimplConstants.IMPORT_REPEAT_COUNT, 0 },
                    { SimplConstants.IMPORT_ADD_COUNT, 0 },
                };
                //_logger.LogInformation($"{execDesc}確認點，data:{JsonConvert.SerializeObject(data, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
                bool execute = false;
                List<User> addUserList = new List<User>();
                foreach (UserImportDetail o in userImportDetailList)
                {
                    if (userImportDetailList.Where(r => string.Equals(r.MilitaryNumber, o.MilitaryNumber)).Count() > 1)
                    {
                        o.IsManual = true;
                        if (o.Comment == null || !o.Comment.Contains("官兵個人代碼於檔案內已重複"))
                        {
                            o.Comment += $"{(string.IsNullOrEmpty(o.Comment) ? "" : "；")}官兵個人代碼於檔案內已重複，此筆資料暫不異動，需人工處理";
                        }
                    }

                    //_logger.LogInformation($"{execDesc}確認點，UserImportDetail:{JsonConvert.SerializeObject(o, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
                    // 寫入暫存Table
                    o.UserImportId = entityUserImportId;
                    _userImportDetailRepo.Add(o);
                    await _userImportDetailRepo.SaveChangesAsync();
                    if (o.IsManual) { continue; }

                    // 更新暫存Table
                    if (!execute)
                    {
                        UserImport entityUserImport = GetUserImport(entityUserImportId);
                        if (entityUserImport != null)
                        {
                            entityUserImport.ExecutedOn = DateTime.Now;
                            await _userImportRepo.SaveChangesAsync();
                            execute = true;
                        }
                    }

                    // InsertOrUpdate User
                    User u = GetByMilitaryNumber(o.MilitaryNumber);
                    if (u == null)
                    {
                        Guid guid = Guid.NewGuid();
                        string guidStr = guid.ToString();
                        var newUser = new User
                        {
                            UserName = guidStr,
                            EmailConfirmed = false,
                            SecurityStamp = EncryptionTool.GetRandamUpperKey(32),
                            ConcurrencyStamp = Guid.NewGuid().ToString(),
                            PhoneNumberConfirmed = false,
                            TwoFactorEnabled = false,
                            LockoutEnabled = false,
                            AccessFailedCount = 0,
                            UserGuid = guid,
                            FullName = "Guest",
                            IsDeleted = false,
                            CreatedOn = currDateTime,
                            LatestUpdatedOn = currDateTime,
                            UserType = 2,
                            MemberType = o.MemberType,
                            MilitaryNumber = o.MilitaryNumber,
                            MilitaryActivationPassword = o.MilitaryActivationPassword,
                            Sex = int.Parse(o.MilitaryNumber.Substring(1, 1)),
                            Unit = "",
                            Rank = "",
                            AvailableMilitaryPoints = 0,
                            CommissioningDate = isMilitaryMemberType.Contains(o.MemberType.Value) ? o.CommissioningDate : null,
                            IsCommissioning = o.IsCommissioning,
                            CommissioningConfirmDate = isMilitaryMemberType.Contains(o.MemberType.Value) ? o.CommissioningDate : null,
                            IsExecuteReturn = true,
                            CommissioningOccupationDate = null,
                            ServiceUnit = "陸軍",
                            ServiceType = o.MemberType == MemberTypeConstants.TYPE_CONTRACTOR ? "聘雇" : "陸軍",
                            EnlistmentDate = isMilitaryMemberType.Contains(o.MemberType.Value) ? o.EnlistmentDate : null,
                            DischargeTime = isMilitaryMemberType.Contains(o.MemberType.Value) ? o.DischargeTime : null,
                            SoldierDate = isMilitaryMemberType.Contains(o.MemberType.Value) ? o.SoldierDate : null,
                            SergeantDate = isMilitaryMemberType.Contains(o.MemberType.Value) ? o.SergeantDate : null,
                            OfficerDate = isMilitaryMemberType.Contains(o.MemberType.Value) ? o.OfficerDate : null,
                            PayUnit = "",
                            MemoName = "",
                            MemoId = "",
                            UnitName = "",
                            ActualCommissioningDate = null,
                            ArmyNumber = "",
                            StatusList = "",
                            IsDeactivate = "",
                            IsInstructor = o.MemberType == MemberTypeConstants.TYPE_INSTRUCTOR,
                        };
                        addUserList.Add(newUser);
                        data[SimplConstants.IMPORT_ADD_COUNT] = (Convert.ToInt32(data[SimplConstants.IMPORT_ADD_COUNT]) + 1);
                    }
                    else
                    {
                        data[SimplConstants.IMPORT_REPEAT_COUNT] = (Convert.ToInt32(data[SimplConstants.IMPORT_REPEAT_COUNT]) + 1);
                    }
                }

                data.Add(SimplConstants.IMPORT_ID, entityUserImportId);

                if (addUserList.Count() > 0)
                {
                    _userRepository.AddRange(addUserList);
                }
                await _userRepository.SaveChangesAsync();

                var currentUser = await _workContext.GetCurrentUser(); //取得使用者的資料
                string userIp = _workContext.GetUserIp(); //取得使用者的IP

                foreach (var o in addUserList)
                {
                    User u = GetByMilitaryNumber(o.MilitaryNumber);

                    // 更新User Role
                    var userRole = new UserRole
                    {
                        RoleId = 3,
                        User = u
                    };
                    u.Roles.Add(userRole);

                    // 新增UserSubData
                    UserSubData userSubData = new UserSubData
                    {
                        UserId = u.Id,
                        Sex = u.Sex,
                        MemberType = u.MemberType,
                        MilitaryNumber = u.MilitaryNumber
                    };
                    _userSubDataRepository.Add(userSubData);
                    await _userSubDataRepository.SaveChangesAsync();

                    //系統操作紀錄 - Core_User
                    SystemOperationLog solUser = new SystemOperationLog
                    {
                        SystemType = 2,
                        UserId = currentUser.Id,
                        OperationType = OperationType.ADD,
                        FunctionId = FunctionConstants.USER_LIST,
                        OperationTable = DataBaseConstants.CORE_USER,
                        OperationData = JsonConvert.SerializeObject(u, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore }),
                        OperationDataCount = 1,
                        OperationBeforeContent = "",
                        OperationAfterContent = "",
                        UserIp = userIp,
                        OperationTime = DateTime.Now
                    };

                    //系統操作紀錄 - Core_UserRole
                    SystemOperationLog solUserRole = new SystemOperationLog
                    {
                        SystemType = 2,
                        UserId = currentUser.Id,
                        OperationType = OperationType.ADD,
                        FunctionId = FunctionConstants.USER_LIST,
                        OperationTable = DataBaseConstants.CORE_USER_ROLE,
                        OperationData = JsonConvert.SerializeObject(userRole, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore }),
                        OperationDataCount = 1,
                        OperationBeforeContent = "",
                        OperationAfterContent = "",
                        UserIp = userIp,
                        OperationTime = DateTime.Now
                    };

                    //系統操作紀錄 - Core_UserSubData
                    SystemOperationLog solUserSubData = new SystemOperationLog
                    {
                        SystemType = 2,
                        UserId = currentUser.Id,
                        OperationType = OperationType.ADD,
                        FunctionId = FunctionConstants.USER_LIST,
                        OperationTable = DataBaseConstants.CORE_USER_SUB_DATA,
                        OperationData = JsonConvert.SerializeObject(userSubData, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore }),
                        OperationDataCount = 1,
                        OperationBeforeContent = "",
                        OperationAfterContent = "",
                        UserIp = userIp,
                        OperationTime = DateTime.Now
                    };

                    _apiLogServiceRepository.AddOperationLog(solUser);
                    _apiLogServiceRepository.AddOperationLog(solUserRole);
                    _apiLogServiceRepository.AddOperationLog(solUserSubData);
                }

                await _userRepository.SaveChangesAsync();

                transaction.Commit();
                #endregion

                _logger.LogInformation($"{execDesc}結束，資料寫入DB結束時間:{DateTime.Now}，結果:{JsonConvert.SerializeObject(data, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
                return Result.Ok(data);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"{execDesc}失敗，發生異常");
                return Result.Fail<Dictionary<string, long>>($"{execDesc}失敗，發生異常");
            }
        }

        /// <summary>
        /// 產生匯入新增使用者結果檔案
        /// </summary>
        public IWorkbook GetImportExcelResult(long userImportId)
        {
            IWorkbook workbook = new XSSFWorkbook();
            ISheet sheet = workbook.CreateSheet("帳號清冊");

            #region Style
            // Font
            IFont font = workbook.CreateFont();
            font.FontHeightInPoints = 14;
            font.FontName = "標楷體";
            // FontBold
            IFont fontBold = workbook.CreateFont();
            fontBold.IsBold = true;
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
            #endregion Style

            IRow row;
            ICell cell;
            int rowIndex = default;

            #region Title
            row = sheet.CreateRow(rowIndex++);
            var titleDict = new Dictionary<int, string> {
                { 0, "項次" }, { 1, "單位代號" }, { 2, "官兵個人代碼" }, { 3, "預設密碼" }, { 4, "會員身分別" }, { 5, "任本職日期" }, { 6, "入伍日期" }, 
                { 7, "退伍日期" }, { 8, "任官日期" }, { 9, "志願役士兵生效日" }, { 10, "志願役士官生效日" }, { 11, "志願役軍官生效日" }, { 12, "需人工作業" }, 
                { 13, "備註" }
            };
            foreach (KeyValuePair<int, string> dict in titleDict)
            {
                cell = row.CreateCell(dict.Key);
                cell.SetCellValue(dict.Value);
                cell.CellStyle = styleTitle;
            }

            #endregion Title

            #region Data

            Dictionary<int, string> propValueDict;
            List<int> styleCenterKeyList = new() { 0, 4, 5, 6, 7, 8, 9, 10, 11, 12 };
            // 身分
            var memberTypeDict = _systemValueRepository.Query().Where(x => x.Type == SimplConstants.MEMBERTYPE)
                .ToDictionary(
                    x => int.TryParse(x.Value, out int type) ? type : 0,
                    x => x.Name
                );

            foreach (UserImportDetail o in _userImportDetailRepo.Query().Where(r => r.UserImportId == userImportId).ToList())
            {
                string comment;

                if (!String.IsNullOrEmpty(o.Comment))
                {
                    comment = o.Comment;
                }
                else if (o.MemberType != MemberTypeConstants.TYPE_CADET)
                {
                    comment = "新增成功";
                }
                else
                {
                    var grade = o.IsCommissioning.HasValue && o.IsCommissioning.Value ? $"，年級為 {DateTime.Now.Year - o.CommissioningDate.Value.Year} 年級" : "";
                    comment = $"新增成功{grade}";
                }

                propValueDict = new() {
                    { 0, (o.ItemNo ?? string.Empty) },
                    { 1, (o.Unit ?? string.Empty) },
                    { 2, (o.MilitaryNumber ?? string.Empty) },
                    { 3, (o.MilitaryActivationPassword ?? string.Empty) },
                    { 4, o.MemberType.HasValue ? memberTypeDict.GetValueOrDefault(o.MemberType.Value) : string.Empty },
                    { 5, (o.CommissioningOccupationDate.FormatTwDate(string.Empty, true)) },
                    { 6, (o.EnlistmentDate.FormatTwDate(string.Empty, true)) },
                    { 7, (o.DischargeTime.FormatTwDate(string.Empty, true)) },
                    { 8, (o.CommissioningDate.FormatTwDate(string.Empty, true)) },
                    { 9, (o.SoldierDate.FormatTwDate(string.Empty, true)) },
                    { 10, (o.SergeantDate.FormatTwDate(string.Empty, true)) },
                    { 11, (o.OfficerDate.FormatTwDate(string.Empty, true)) },
                    { 12, (o.IsManual ? "V" : string.Empty) },
                    { 13, comment}
                };
                row = sheet.CreateRow(rowIndex++);
                foreach (KeyValuePair<int, string> dict in propValueDict)
                {
                    int key = dict.Key;
                    cell = row.CreateCell(key);
                    cell.SetCellValue(dict.Value);
                    cell.CellStyle = (styleCenterKeyList.Contains(key) ? styleCenter : style);
                }
            }
            #endregion Data

            return workbook;
        }
        #endregion

        #region 匯入異動使用者
        /// <summary>
        /// 匯入異動使用者檔案
        /// </summary>
        public async Task<Result<Dictionary<string, long>>> ImportEditExcelAsync(IFormFile file)
        {
            string execDesc = "匯入異動會員資料";
            _logger.LogInformation($"{execDesc}開始");

            if (file == null) { return Result.Fail<Dictionary<string, long>>("請選擇檔案"); }

            DateTime currDateTime = DateTime.Now;
            DateTime judgeTime = DateTime.Today;
            IWorkbook workbook;
            ISheet sheet;
            long entityUserImportId = default;
            try
            {
                workbook = await ExcelUtil.LoadAsync(file);
                sheet = workbook.GetSheetAt(0);
                if (sheet == null) { return Result.Fail<Dictionary<string, long>>("檔案內容格式錯誤"); }

                // Write file
                string rawFileName = file.FileName;
                string fileName = (Path.GetFileNameWithoutExtension(rawFileName) + "_" + currDateTime.ToString("yyyyMMddHHmmssfff") + Path.GetExtension(rawFileName));
                await _mediaService.SaveMediaAsync(file.OpenReadStream(), fileName, file.ContentType, "member-import");
                // Insert UserImport
                UserImport ui = new() { RawFileName = rawFileName, FileName = fileName };
                _userImportRepo.Add(ui);
                await _userImportRepo.SaveChangesAsync();
                entityUserImportId = ui.Id;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"{execDesc}失敗，檔案格式錯誤");
                return Result.Fail<Dictionary<string, long>>($"{execDesc}失敗，檔案格式錯誤");
            }

            List<UserImportDetail> userImportDetailList = new();
            try
            {
                List<int> dateTimeKey = new() { 3, 4, 5, 6, 7, 8 };
                List<int> intKey = new() { 2 };
                _logger.LogInformation($"{execDesc}確認點，分析資料開始時間:{DateTime.Now}");
                #region 資料分析
                Regex re = new Regex(@"^[A-Za-z0-9]+$");
                DateTime currNextDate = currDateTime.Date.AddDays(1);
                int col = 0;
                Dictionary<int, string> columnDict = new() {
                    { col, "項次" }, { ++col, "官兵個人代碼" }, { ++col, "會員身分別" }, { ++col, "入伍日期" }, { ++col, "任官日期" }, { ++col, "志願役士兵生效日" }, { ++col, "志願役士官生效日" }, { ++col, "志願役軍官生效日" }, { ++col, "退伍日期" },{ ++col, "異動狀態" }, { ++col, "備註" }
                };
                col = 0;
                Dictionary<int, string> jsonDict = new() {
                    { col, "ItemNo" }, { ++col, "MilitaryNumber" }, { ++col, "MemberType" }, { ++col, "EnlistmentDate" }, { ++col, "CommissioningDate" }, { ++col, "SoldierDate" }, { ++col, "SergeantDate" }, { ++col, "OfficerDate" }, { ++col, "DischargeTime" }, { ++col, "DataStatus" }, { ++col, "Note" }
                };


                IRow rowTitle = sheet.GetRow(0);
                for (int i = 1; i <= sheet.LastRowNum; ++i)
                {
                    Dictionary<string, object> objDict = new();
                    List<string> incorrectDateTimeList = new();
                    List<string> incorrectIntList = new();
                    IRow row = sheet.GetRow(i);

                    #region Excel row data 轉成 Dictionary
                    for (int j = 0; j < row.LastCellNum; ++j)
                    {
                        if (!columnDict.ContainsKey(j)) { continue; }

                        DateTime? dt = default;
                        int? num = default;
                        ICell cell = row.GetCell(j);
                        string propName = jsonDict[j];
                        switch (cell.CellType)
                        {
                            case CellType.Blank:
                            case CellType.String:
                                string str = cell.StringCellValue.Trim();
                                //_logger.LogInformation($"{execDesc}確認點，str:{str}");
                                if (dateTimeKey.Contains(j))
                                {
                                    if (!string.IsNullOrEmpty(str) && !string.Equals("0", str))
                                    {
                                        dt = str.ParseTwDateTime("yMMdd");
                                        if (!dt.HasValue)
                                        {
                                            incorrectDateTimeList.Add(rowTitle.GetCell(j).StringCellValue);
                                        }
                                    }
                                    objDict.Add(propName, dt);

                                }
                                else if (intKey.Contains(j))
                                {
                                    if (!string.IsNullOrEmpty(str) && int.TryParse(str, out int parsedInt))
                                    {
                                        num = parsedInt;
                                    }
                                    else if (!string.IsNullOrEmpty(str))
                                    {
                                        incorrectIntList.Add(rowTitle.GetCell(j).StringCellValue);
                                    }
                                    objDict.Add(propName, num);
                                }
                                else
                                {
                                    objDict.Add(propName, str);
                                }
                                break;

                            case CellType.Numeric:
                                double numeric = cell.NumericCellValue;
                                //_logger.LogInformation($"{execDesc}確認點，num:{num}");
                                if (!dateTimeKey.Contains(j))
                                {
                                    objDict.Add(propName, (string.Equals("ItemNo", propName)|| string.Equals("MemberType", propName)) ? numeric.ToString("F0") : numeric);
                                }
                                else
                                {
                                    if (DateUtil.IsCellDateFormatted(cell))
                                    {
                                        dt = cell.DateCellValue;
                                    }
                                    else if (numeric != 0)
                                    {
                                        dt = numeric.ToString().ParseTwDateTime("yMMdd");
                                        if (!dt.HasValue)
                                        {
                                            incorrectDateTimeList.Add(rowTitle.GetCell(j).StringCellValue);
                                        }
                                    }
                                    objDict.Add(propName, dt);
                                }
                                break;
                        }
                    }
                    #endregion
                    //_logger.LogInformation($"{execDesc}確認點，data:{JsonConvert.SerializeObject(objDict, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");

                    // Dictionary 轉成物件
                    UserImportDetail objImportDetail = JsonConvert.DeserializeObject<UserImportDetail>(JsonConvert.SerializeObject(objDict, Formatting.None));
                    List<string> errMsg = new List<string>();
                    User entityUser = GetByMilitaryNumber(objImportDetail.MilitaryNumber);
                    // 分析官兵個人代碼
                    if (string.IsNullOrEmpty(objImportDetail.MilitaryNumber))
                    {
                        errMsg.Add("官兵個人代碼必須有值");
                    }
                    else if (!re.IsMatch(objImportDetail.MilitaryNumber))
                    {
                        errMsg.Add("官兵個人代碼必須為純英數");
                    }
                    else if (userImportDetailList.Where(r => string.Equals(r.MilitaryNumber, objImportDetail.MilitaryNumber)).Any())
                    {
                        errMsg.Add("官兵個人代碼於檔案內已重複，此筆資料暫不異動，需人工處理");
                    }
                    else
                    {
                        if (entityUser == null)
                        {
                            errMsg.Add("官兵個人代碼不存在於系統中，無法異動資料");
                        }
                        else if (entityUser.RegistrationTime != null && entityUser.DeactivationTime != null)
                        {
                            errMsg.Add("官兵已註銷帳號，需手動異動資料");
                        }
                    }

                    // 分析身分別
                    if (!objImportDetail.MemberType.HasValue)
                    {
                        errMsg.Add("會員身分別必須有值");
                    }
                    else if (objImportDetail.MemberType.Value != entityUser.MemberType)
                    {
                        errMsg.Add("會員身分別與現有身分別不同");
                    }
                    

                    // 分析異動資料狀態
                    if (string.IsNullOrEmpty(objImportDetail.DataStatus.Trim())
                        || !(objImportDetail.DataStatus.Equals(SimplConstants.EDIT_TYPE_PAUSE, StringComparison.OrdinalIgnoreCase)
                            || objImportDetail.DataStatus.Equals(SimplConstants.EDIT_TYPE_RETURN, StringComparison.OrdinalIgnoreCase)
                            || objImportDetail.DataStatus.Equals(SimplConstants.EDIT_TYPE_EDIT, StringComparison.OrdinalIgnoreCase)
                            || objImportDetail.DataStatus.Equals(SimplConstants.EDIT_TYPE_CANCEL_RETIRE, StringComparison.OrdinalIgnoreCase)
                            ))
                    {
                        errMsg.Add($"異動狀態欄位填寫不正確，請輸入正確對應值(暫停點數:{SimplConstants.EDIT_TYPE_PAUSE}、歸還點數:{SimplConstants.EDIT_TYPE_RETURN}或異動:{SimplConstants.EDIT_TYPE_EDIT}或取消退伍:{SimplConstants.EDIT_TYPE_CANCEL_RETIRE})");
                    }

                    // 若資料須異動，要判斷日期是否有值
                    if (objImportDetail.DataStatus != null && objImportDetail.DataStatus.Equals(SimplConstants.EDIT_TYPE_EDIT, StringComparison.OrdinalIgnoreCase))
                    {
                        // 分析日期是否有空
                        if (incorrectDateTimeList.Any())
                        {
                            errMsg.Add(string.Join("、", incorrectDateTimeList.ToArray()) + "等日期欄位格式錯誤");
                        }

                        // 分析入伍日期
                        if (!objImportDetail.EnlistmentDate.HasValue)
                        {
                            errMsg.Add("入伍日期必須有值");
                        }

                        // 分析任官日期
                        if (!objImportDetail.CommissioningDate.HasValue)
                        {
                            errMsg.Add("任官日期必須有值");
                        }

                        // 判斷入伍日期是否相等任官日期
                        if (objImportDetail.EnlistmentDate.HasValue && objImportDetail.CommissioningDate.HasValue)
                        {
                            bool isEnlistmentEqualCommissioning = objImportDetail.EnlistmentDate.Value == objImportDetail.CommissioningDate.Value;
                            objImportDetail.IsCommissioning = !isEnlistmentEqualCommissioning;
                            if (isEnlistmentEqualCommissioning)
                            {
                                errMsg.Add("匯入資料的入伍日與任官日相同，不能異動點數，此筆資料無法異動");
                            }
                            else
                            {
                                objImportDetail.CommissioningConfirmDate = objImportDetail.CommissioningDate;
                            }
                        }

                        // 教育部教官退伍日期必填
                        if(objImportDetail.MemberType.Value == MemberTypeConstants.TYPE_INSTRUCTOR)
                        {
                            // 分析退伍日期
                            if (!objImportDetail.DischargeTime.HasValue)
                            {
                                errMsg.Add("退伍日期必須有值");
                            }
                        }
                    }

                    if (objImportDetail.DataStatus != null && objImportDetail.DataStatus.Equals(SimplConstants.EDIT_TYPE_CANCEL_RETIRE, StringComparison.OrdinalIgnoreCase))
                    {
                        // 分析日期是否有空
                        if (incorrectDateTimeList.Any())
                        {
                            errMsg.Add(string.Join("、", incorrectDateTimeList.ToArray()) + "等日期欄位格式錯誤");
                        }
                        if(objImportDetail.MemberType.Value == MemberTypeConstants.TYPE_CADET_WITHDRAWN)
                        {
                            // 分析入伍日期
                            if (!objImportDetail.EnlistmentDate.HasValue)
                            {
                                errMsg.Add("入伍日期必須有值");
                            }

                            // 分析任官日期
                            if (!objImportDetail.CommissioningDate.HasValue)
                            {
                                errMsg.Add("任官日期必須有值");
                            }
                            // 退伍日期
                            if (objImportDetail.DischargeTime.HasValue)
                            {
                                errMsg.Add("退伍日期不能有值");
                            }

                            // 判斷入伍日期是否相等任官日期
                            if (objImportDetail.EnlistmentDate.HasValue && objImportDetail.CommissioningDate.HasValue)
                            {
                                bool isEnlistmentEqualCommissioning = objImportDetail.EnlistmentDate.Value == objImportDetail.CommissioningDate.Value;
                                objImportDetail.IsCommissioning = !isEnlistmentEqualCommissioning;
                                if (isEnlistmentEqualCommissioning)
                                {
                                    errMsg.Add("匯入資料的入伍日與任官日相同，不能異動點數，此筆資料無法異動");
                                }
                                else
                                {
                                    objImportDetail.CommissioningConfirmDate = objImportDetail.CommissioningDate;
                                }
                            }
                        }
                        else if (objImportDetail.MemberType.Value == MemberTypeConstants.TYPE_INSTRUCTOR_END)
                        {
                            // 分析退伍日期
                            if (!objImportDetail.DischargeTime.HasValue)
                            {
                                errMsg.Add("退伍日期必須有值");
                            }
                            if (objImportDetail.DischargeTime.HasValue && objImportDetail.DischargeTime.Value.Year != currDateTime.Year)
                            {
                                errMsg.Add("退伍日期必須為今年");
                            }
                            if (objImportDetail.MemberType.Value == MemberTypeConstants.TYPE_INSTRUCTOR_END && objImportDetail.DischargeTime.Value.Date < currDateTime.Date)
                            {
                                errMsg.Add("退伍日期必須為等於或晚於今天");
                            }
                        }
                    }
                    
                    // 判斷是否有錯誤訊息，若有責標記手動處理
                    if (errMsg.Any())
                    {
                        objImportDetail.Comment = string.Join("；", errMsg.ToArray());
                        objImportDetail.IsManual = true;
                    }
                    userImportDetailList.Add(objImportDetail);
                }
                #endregion Anysis
                _logger.LogInformation($"{execDesc}確認點，分析資料結束時間:{DateTime.Now}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"{execDesc}失敗，資料解析異常，請確認匯入檔案是否與範例檔案格式相同");
                return Result.Fail<Dictionary<string, long>>($"{execDesc}失敗，資料解析異常，請確認匯入檔案是否與範例檔案格式相同");
            }

            try
            {
                _logger.LogInformation($"{execDesc}確認點，資料寫入DB開始時間:{DateTime.Now}");
                #region 資料寫入DB
                using var transaction = _context.Database.BeginTransaction();
                Dictionary<string, long> data = new()
                {
                    { SimplConstants.IMPORT_TOTAL_COUNT, userImportDetailList.Count },
                    { SimplConstants.IMPORT_MANUAL_COUNT, userImportDetailList.Where(r => r.IsManual).Count() },
                    { SimplConstants.IMPORT_FAIL_COUNT, userImportDetailList.Where(r => !string.IsNullOrEmpty(r.Comment)).Count() },
                    { SimplConstants.IMPORT_REPEAT_COUNT, 0 },
                    { SimplConstants.IMPORT_ADD_COUNT, 0 },
                };
                List<int> pauseAndReturnMemberType = new List<int> { MemberTypeConstants.TYPE_CADET, MemberTypeConstants.TYPE_ACTIVE_DUTY_MILITARY, MemberTypeConstants.TYPE_INSTRUCTOR };
                List<int> cancelRetireMemberType = new List<int> { MemberTypeConstants.TYPE_VETERAN, MemberTypeConstants.TYPE_CADET_WITHDRAWN, MemberTypeConstants.TYPE_INSTRUCTOR_END};
                //_logger.LogInformation($"{execDesc}確認點，data:{JsonConvert.SerializeObject(data, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
                bool execute = false;
                DateTime now = DateTime.Now;
                int rocYear = now.Year - 1911;

                // 系統操作紀錄所需變數
                var currentUser = await _workContext.GetCurrentUser(); //取得使用者的資料
                string userIp = _workContext.GetUserIp(); //取得使用者的IP

                // 系統操作紀錄暫存列表
                List<SystemOperationLog> logList = new List<SystemOperationLog>();
                List<MilitaryNoticeForm> militaryNoticeList = new List<MilitaryNoticeForm>();      //通知列表
                DateTime scheduledDate = DateTime.Now;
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
                var memberTypeDict = _systemValueRepository.Query().Where(x => x.Type == SimplConstants.MEMBERTYPE)
                .ToDictionary(
                    x => int.TryParse(x.Value, out int type) ? type : 0,
                    x => x.Name
                );
                foreach (UserImportDetail o in userImportDetailList)
                {
                    //_logger.LogInformation($"{execDesc}確認點，UserImportDetail:{JsonConvert.SerializeObject(o, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
                    if (userImportDetailList.Where(r => string.Equals(r.MilitaryNumber, o.MilitaryNumber)).Count() > 1)
                    {
                        o.IsManual = true;
                        if (o.Comment == null || !o.Comment.Contains("官兵個人代碼於檔案內已重複"))
                        {
                            o.Comment += $"{(string.IsNullOrEmpty(o.Comment) ? "" : "；")}官兵個人代碼於檔案內已重複，此筆資料暫不異動，需人工處理";
                        }
                    }
                    o.UserImportId = entityUserImportId;
                    if (o.IsManual) { continue; }

                    // 更新暫存Table
                    if (!execute)
                    {
                        UserImport entityUserImport = GetUserImport(entityUserImportId);
                        if (entityUserImport != null)
                        {
                            entityUserImport.ExecutedOn = DateTime.Now;
                            await _userImportRepo.SaveChangesAsync();
                            execute = true;
                        }
                    }

                    // InsertOrUpdate User
                    User u = GetByMilitaryNumber(o.MilitaryNumber);
                    if (u != null)
                    {
                        List<MilitaryPoints_AdjustmentRecord> mparList = new List<MilitaryPoints_AdjustmentRecord>();
                        UserSubData userSub = _userSubDataRepository.Query().FirstOrDefault(x => x.MilitaryNumber == u.MilitaryNumber);
                        UserPointsSummary ups = _userPointsSummaryService.GetByValid(u.Id, currDateTime);
                        string editNote = $"{rocYear}/{now.ToString("MM/dd")}:";
                        User oriU = u;
                        #region 系統操作紀錄參數
                        var operationData = new Dictionary<string, object>();
                        var beforeData = new Dictionary<string, object>();
                        var afterData = new Dictionary<string, object>();
                        operationData.Add("MilitaryNumber", oriU.MilitaryNumber);
                        beforeData.Add("MemberType", oriU.MemberType.HasValue ? oriU.MemberType.Value : 0);
                        beforeData.Add("IsCommissioning", oriU.IsCommissioning);
                        beforeData.Add("AvailableMilitaryPoints", oriU.AvailableMilitaryPoints);
                        beforeData.Add("IsPaused", oriU.IsPaused);
                        beforeData.Add("EnlistmentDate", oriU.EnlistmentDate);
                        beforeData.Add("CommissioningDate", oriU.CommissioningDate);
                        beforeData.Add("SoldierDate", oriU.SoldierDate);
                        beforeData.Add("SergeantDate", oriU.SergeantDate);
                        beforeData.Add("OfficerDate", oriU.OfficerDate);
                        beforeData.Add("DischargeTime", oriU.DischargeTime);
                        #endregion
                        if (o.DataStatus.Equals(SimplConstants.EDIT_TYPE_PAUSE, StringComparison.OrdinalIgnoreCase))
                        {
                            #region 要求暫停點數
                            // 帳號判斷[是否發點]欄位值是否為true
                            if (u.IsCommissioning != null && u.IsCommissioning.Equals(true))
                            {
                                string pauseNote = $"{rocYear}/{now.ToString("MM/dd")}:是否發點由true改為false,";
                                if (!u.IsPaused)
                                {
                                    pauseNote += $"是否暫停點數由{(u.IsPaused ? "true" : "false")}改為true,";

                                    int originalPoint = (int)u.AvailableMilitaryPoints;
                                    int resultPoints = 0;
                                    UpdatetMilitaryPoints(ref u, SimplConstants.EDIT_TYPE_PAUSE, 0, ref originalPoint, ref resultPoints);

                                    // 帳號是否已註冊
                                    if (u.RegistrationTime != null)
                                    {
                                        // 帳號是否已註銷
                                        if (u.DeactivationTime == null)
                                        {
                                            #region 點數異動紀錄、系統操作紀錄、點數摘要
                                            MilitaryPoints_AdjustmentRecord mar = AddAdjustmentRecord(u.Id, now.Year, false, originalPoint, SimplConstants.MP_TYPE_PAUSE_TO_ZERO, SimplConstants.MP_TYPE_PAUSE_TO_ZERO_DESC, currentUser.Id, now, originalPoint, resultPoints);
                                            mparList.Add(mar);
                                             SystemOperationLog solMPRecord = new SystemOperationLog
                                            {
                                                SystemType = 2,
                                                UserId = currentUser.Id,
                                                OperationType = OperationType.ADD,
                                                FunctionId = FunctionConstants.USER_LIST,
                                                OperationTable = DataBaseConstants.MILITARY_POINTS_ADJUSTMENT_RECORD,
                                                OperationData = JsonConvert.SerializeObject(mar, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore }),
                                                OperationDataCount = 1,
                                                OperationBeforeContent = "",
                                                OperationAfterContent = "",
                                                UserIp = userIp,
                                                OperationTime = DateTime.Now
                                            };
                                            logList.Add(solMPRecord);
                                            // 更新點數摘要
                                            if(ups == null)
                                            {
                                                _MilitaryPointsAdjustmentRecordRepository.SaveChanges();
                                                ups = await _userPointsSummaryService.UpdateUserPointSummary(ups, currDateTime, u, resultPoints, currentUser.Id, new DateTime(currDateTime.Year, 12, 31, 23, 59, 59));
                                                _userPointsSummaryRepository.Add(ups);
                                            }
                                            else
                                            {
                                                while (!_userPointsSummaryService.CheckVersion(ups))
                                                {
                                                    ups = _userPointsSummaryService.GetByValid(u.Id, currDateTime);
                                                }
                                                ups.LatestUpdatedOn = now;
                                                ups.LatestUpdatedById = currentUser.Id;
                                                ups.ModificationPoints += originalPoint * -1;
                                                ups.AvailablePoints = resultPoints;
                                            }
                                            _userPointsSummaryRepository.SaveChanges();
                                            #endregion

                                            pauseNote += $"凍結剩餘點數:{u.AvailableMilitaryPoints}點,依據[{file.FileName}]檔案要求";
                                            pauseNote += $"(原因:{(!string.IsNullOrEmpty(o.Note.Trim()) ? o.Note : "要求暫停點數")})。更改人編號:{currentUser.Id},姓名:{currentUser.FullName}。";
                                        }
                                        else
                                        {
                                            pauseNote += $"因帳號已註銷,資料須手動另外處理,僅更新是否發點及是否暫停點數欄位,依據[{file.FileName}]檔案要求";
                                            pauseNote += $"(原因:{(!string.IsNullOrEmpty(o.Note.Trim()) ? o.Note : "要求暫停點數")})。更改人編號:{currentUser.Id},姓名:{currentUser.FullName}。";
                                            o.IsManual = true;
                                        }
                                    }
                                    else
                                    {
                                        pauseNote += $"因帳號尚未註冊,未曾發放點數,僅更新是否發點及是否暫停點數欄位,依據[{file.FileName}]檔案要求";
                                        pauseNote += $"(原因:{(!string.IsNullOrEmpty(o.Note.Trim()) ? o.Note : "要求暫停點數")})。更改人編號:{currentUser.Id},姓名:{currentUser.FullName}。";
                                    }
                                    u.IsPaused = true;
                                }
                                else
                                {
                                    pauseNote += $"是否暫停點數已被註記為true";
                                }
                                u.IsCommissioning = false;
                                o.Comment = pauseNote;

                                UserRemark remark = SetUserRemark(u.Id, pauseNote, SimplConstants.EDIT_TYPE_PAUSE_DESC, currentUser.Id, now);
                                _userRemarkRepository.Add(remark);

                                //系統操作紀錄 - CoreUser
                                SystemOperationLog solUser = new SystemOperationLog
                                {
                                    SystemType = 2,
                                    UserId = currentUser.Id,
                                    OperationType = OperationType.MODIFY,
                                    FunctionId = FunctionConstants.USER_LIST,
                                    OperationTable = DataBaseConstants.CORE_USER,
                                    OperationData = "",
                                    OperationDataCount = 1,
                                    OperationBeforeContent = JsonConvert.SerializeObject(oriU, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore }),
                                    OperationAfterContent = JsonConvert.SerializeObject(u, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore }),
                                    UserIp = userIp,
                                    OperationTime = DateTime.Now
                                };
                                logList.Add(solUser);
                            }
                            else
                            {
                                string pauseNote = $"{rocYear}/{now.ToString("MM/dd")}:是否發點曾被註記為false,";
                                if (!u.IsPaused)
                                {
                                    pauseNote += $"是否暫停點數由{(u.IsPaused ? "true" : "false")}改為true。更改人編號:{currentUser.Id},姓名:{currentUser.FullName}。";
                                    u.IsPaused = true;

                                    UserRemark remark = SetUserRemark(u.Id, pauseNote, SimplConstants.EDIT_TYPE_PAUSE_DESC, currentUser.Id, now);
                                    _userRemarkRepository.Add(remark);
                                    //系統操作紀錄 - CoreUser
                                    SystemOperationLog solUser = new SystemOperationLog
                                    {
                                        SystemType = 2,
                                        UserId = currentUser.Id,
                                        OperationType = OperationType.MODIFY,
                                        FunctionId = FunctionConstants.USER_LIST,
                                        OperationTable = DataBaseConstants.CORE_USER,
                                        OperationData = "",
                                        OperationDataCount = 1,
                                        OperationBeforeContent = JsonConvert.SerializeObject(oriU, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore }),
                                        OperationAfterContent = JsonConvert.SerializeObject(u, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore }),
                                        UserIp = userIp,
                                        OperationTime = DateTime.Now
                                    };
                                    logList.Add(solUser);
                                }
                                else
                                {
                                    pauseNote += $"是否暫停點數已被註記為true。更改人編號:{currentUser.Id},姓名:{currentUser.FullName}。";
                                }
                                o.Comment = pauseNote;
                            }
                            #endregion
                        }
                        else if (o.DataStatus.Equals(SimplConstants.EDIT_TYPE_RETURN, StringComparison.OrdinalIgnoreCase))
                        {
                            #region 要求歸還點數
                            // 判斷是否為現役軍人
                            if (pauseAndReturnMemberType.Contains(u.MemberType.Value))
                            {
                                // 帳號是否已註冊
                                if (u.RegistrationTime != null)
                                {
                                    // 帳號是否已註銷
                                    if (u.DeactivationTime == null)
                                    {
                                        // 判斷點數是否已暫停
                                        if (u.IsCommissioning == false)
                                        {
                                            // 判斷入伍日與任官日是否不相同
                                            if (u.EnlistmentDate != null && u.CommissioningDate != null && !u.EnlistmentDate.Equals(u.CommissioningDate))
                                            {
                                                // 歸還點數 => 更新註記、點數、新增點數異動紀錄
                                                string returnNote = $"{rocYear}/{now.ToString("MM/dd")}:是否發點由false改為true,";

                                                if (u.IsPaused)
                                                {
                                                    returnNote += $"是否專案暫停由true改為false,";
                                                }
                                                // 查詢非14(復官點數歸還)與17(專案暫停點數)點數異動紀錄
                                                List<MilitaryPoints_AdjustmentRecord> marList = _MilitaryPointsAdjustmentRecordRepository.Query()
                                                    .Where(item => item.CustomerNo.Equals(u.Id.ToString()) && !item.AdjustmentSource.Equals(SimplConstants.MP_TYPE_REINSTATED_GIVE.ToString()) && !item.AdjustmentSource.Equals(SimplConstants.MP_TYPE_PAUSE_TO_ZERO.ToString()))
                                                    .ToList();
                                                int originalPoint = (int)u.AvailableMilitaryPoints;
                                                int returnPoint = originalPoint;
                                                int resultPoints = default;
                                                int thisYearReturnPoints = 0;
                                                #region 返還各年度點數
                                                if (marList != null && marList.Count() != 0)
                                                {
                                                    // 用點數的年度計算
                                                    var pointsByYear = marList
                                                        .GroupBy(m => m.PointsYear)
                                                        .Select(group => new
                                                        {
                                                            Year = group.Key,
                                                            TotalPoints = group.Sum(m => m.AdjustmentPoints * (m.IsAdd ? 1 : -1))
                                                        })
                                                        .ToList();

                                                    foreach (var pby in pointsByYear)
                                                    {
                                                        returnPoint = pby.TotalPoints;
                                                        resultPoints = default;
                                                        if (pby.Year != currDateTime.Year)
                                                        {
                                                            // 非今年度點數異動 先歸還再收回
                                                            _logger.LogInformation($"{execDesc}確認點，{pby.Year}年返還點數:{returnPoint}");

                                                            if (returnPoint > 0)
                                                            {
                                                                resultPoints = originalPoint + returnPoint;
                                                                // 歸還點數，新增異動紀錄 => 更新註記歸還點數、新增異動紀錄，回傳註記
                                                                MilitaryPoints_AdjustmentRecord mar = AddAdjustmentRecord(u.Id, pby.Year, true, originalPoint, SimplConstants.MP_TYPE_REINSTATED_GIVE, SimplConstants.MP_TYPE_REINSTATED_GIVE_DESC, currentUser.Id, now, originalPoint, resultPoints);
                                                                MilitaryPoints_AdjustmentRecord marRe = AddAdjustmentRecord(u.Id, pby.Year, false, returnPoint, SimplConstants.MP_TYPE_YEAR_CLEAN, SimplConstants.MP_TYPE_YEAR_CLEAN_DESC, currentUser.Id, now, resultPoints, originalPoint);
                                                                returnNote += $"返還{pby.Year - 1911}年凍結點數:{returnPoint}點。";
                                                            }
                                                            else if (returnPoint < 0)
                                                            {
                                                                returnNote += $"{pby.Year - 1911}年返還點數計算後小於0。";
                                                                o.IsManual = true;
                                                            }
                                                        }
                                                        else
                                                        {
                                                            _logger.LogInformation($"{execDesc}確認點，返還點數:{returnPoint}");
                                                            
                                                            if (returnPoint >= 0)
                                                            {
                                                                thisYearReturnPoints = returnPoint;

                                                                UpdatetMilitaryPoints(ref u, SimplConstants.EDIT_TYPE_RETURN, returnPoint, ref originalPoint, ref resultPoints);

                                                                // 歸還點數，新增異動紀錄 => 更新註記歸還點數、新增異動紀錄，回傳註記
                                                                MilitaryPoints_AdjustmentRecord mar = AddAdjustmentRecord(u.Id, now.Year, true, returnPoint, SimplConstants.MP_TYPE_REINSTATED_GIVE, SimplConstants.MP_TYPE_REINSTATED_GIVE_DESC, currentUser.Id, now, originalPoint, resultPoints);
                                                                mparList.Add(mar);

                                                                returnNote += $"返還{pby.Year - 1911}年凍結點數:{returnPoint}點。";
                                                            }
                                                            else
                                                            {
                                                                // 點數計算後小於0 => 更新註記且無法歸還點數，回傳註記，需手動處理
                                                                returnNote += $"{pby.Year - 1911}年返還點數計算後小於0。";
                                                                o.IsManual = true;
                                                            }
                                                        }
                                                    }
                                                }
                                                string sourceNote = $"依據[{file.FileName}]檔案要求(原因:{(!string.IsNullOrEmpty(o.Note.Trim()) ? o.Note : "要求歸還點數")})";
                                                #endregion 返還各年度點數

                                                #region 今年度重新計算user發放點數是否正確
                                                (int diffPoint, int verifySeniorityYear) = CalculateUserMilitaryPoints(u, now, memberTypePointsDict);
                                                // 實際發放點數異動
                                                if (diffPoint > 0)
                                                {
                                                    UpdatetMilitaryPoints(ref u, SimplConstants.EDIT_TYPE_RETURN, diffPoint, ref originalPoint, ref resultPoints);
                                                    // 補發點數
                                                    MilitaryPoints_AdjustmentRecord marAdj = AddAdjustmentRecord(u.Id, now.Year, true, diffPoint, SimplConstants.MP_TYPE_MEET_SENIORITY, SimplConstants.MP_TYPE_MEET_CASE_GIVE, currentUser.Id, now, originalPoint, resultPoints);
                                                    mparList.Add(marAdj);

                                                    #region 系統操作紀錄 - MilitaryPoints_AdjustmentRecord
                                                    SystemOperationLog solMPAdj = new SystemOperationLog
                                                    {
                                                        SystemType = 2,
                                                        UserId = currentUser.Id,
                                                        OperationType = OperationType.ADD,
                                                        FunctionId = FunctionConstants.USER_LIST,
                                                        OperationTable = DataBaseConstants.MILITARY_POINTS_ADJUSTMENT_RECORD,
                                                        OperationData = JsonConvert.SerializeObject(marAdj, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore }),
                                                        OperationDataCount = 1,
                                                        OperationBeforeContent = "",
                                                        OperationAfterContent = "",
                                                        UserIp = userIp,
                                                        OperationTime = DateTime.Now
                                                    };
                                                    logList.Add(solMPAdj);
                                                    #endregion
                                                    if (u.MemberType.Value == MemberTypeConstants.TYPE_CADET) 
                                                    {
                                                        sourceNote += $",依任官日計算為{verifySeniorityYear}年級,補發:{diffPoint})。更改人編號:{currentUser.Id},姓名:{currentUser.FullName}。";
                                                    }
                                                    else
                                                    {
                                                        sourceNote += $",依{(u.SoldierDate != null ? "士兵任官日" : (u.SergeantDate != null ? "士官任官日" : (u.OfficerDate != null ? "軍官任官日" : "任官日")))}計算年資";
                                                        sourceNote += $",年資滿{verifySeniorityYear}年,補發:{diffPoint})。更改人編號:{currentUser.Id},姓名:{currentUser.FullName}。";
                                                    }
                                                   
                                                }
                                                else if (diffPoint < 0)
                                                {
                                                    UpdatetMilitaryPoints(ref u, SimplConstants.EDIT_TYPE_EDIT, diffPoint, ref originalPoint, ref resultPoints);

                                                    bool isNegativePoint = (originalPoint + diffPoint) < 0;
                                                    // 收回點數
                                                    MilitaryPoints_AdjustmentRecord marAdj = AddAdjustmentRecord(u.Id, now.Year, false, isNegativePoint ? originalPoint : Math.Abs(diffPoint), SimplConstants.MP_TYPE_SPECIAL_CASE, SimplConstants.MP_TYPE_SPECIAL_CASE_DESC, currentUser.Id, now, originalPoint, resultPoints);
                                                    mparList.Add(marAdj);

                                                    //系統操作紀錄 - MilitaryPoints_AdjustmentRecord
                                                    SystemOperationLog solMPAdj = new SystemOperationLog
                                                    {
                                                        SystemType = 2,
                                                        UserId = currentUser.Id,
                                                        OperationType = OperationType.ADD,
                                                        FunctionId = FunctionConstants.USER_LIST,
                                                        OperationTable = DataBaseConstants.MILITARY_POINTS_ADJUSTMENT_RECORD,
                                                        OperationData = JsonConvert.SerializeObject(marAdj, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore }),
                                                        OperationDataCount = 1,
                                                        OperationBeforeContent = "",
                                                        OperationAfterContent = "",
                                                        UserIp = userIp,
                                                        OperationTime = DateTime.Now
                                                    };
                                                    logList.Add(solMPAdj);
                                                    if (u.MemberType.Value == MemberTypeConstants.TYPE_CADET)
                                                    {
                                                        sourceNote += $",依任官日計算為{verifySeniorityYear}年級,收回:{(isNegativePoint ? originalPoint + $"點,不足{Math.Abs(diffPoint) - originalPoint}點" : Math.Abs(diffPoint) + "點")})。更改人編號:{currentUser.Id},姓名:{currentUser.FullName}。";
                                                    }
                                                    else
                                                    {
                                                        sourceNote += $",依{(u.SoldierDate != null ? "士兵任官日" : (u.SergeantDate != null ? "士官任官日" : (u.OfficerDate != null ? "軍官任官日" : "任官日")))}計算年資";
                                                        sourceNote += $",年資滿{verifySeniorityYear}年,收回:{(isNegativePoint ? originalPoint + $"不足{Math.Abs(diffPoint)-originalPoint}點" : Math.Abs(diffPoint))})。更改人編號:{currentUser.Id},姓名:{currentUser.FullName}。";
                                                    }
                                                    diffPoint = isNegativePoint ? originalPoint * -1 : diffPoint;
                                                }
                                                else
                                                {
                                                    sourceNote += $"。更改人編號:{currentUser.Id},姓名:{currentUser.FullName}。";
                                                }
                                                #endregion 今年度重新計算user發放點數是否正確

                                                #region 查專案異動未作的點數執行
                                                List<MilitaryPoints_SpecialAdjustment> adjList = new List<MilitaryPoints_SpecialAdjustment>();
                                                int specialPoints = _militaryPointsService.CalculateUserSpecialAdjustment(u.Id, now.Year, true, currentUser.Id, ref adjList);
                                                bool isIncrement = specialPoints >= 0;
                                                int absPoints = Math.Abs(specialPoints);
                                                int remainSpecialPoints = 0;
                                                if (adjList.Count > 0)
                                                {
                                                    if (specialPoints == 0)
                                                    {
                                                        _militaryPointsService.UpdateUserSpecialAdjustment(u.Id, remainSpecialPoints, currentUser.Id, adjList);
                                                    }
                                                    else
                                                    {
                                                        if (!isIncrement && resultPoints < absPoints)
                                                        {
                                                            absPoints = resultPoints;
                                                            remainSpecialPoints = specialPoints - absPoints * -1; 
                                                        }
                                                        if (absPoints != 0)
                                                        {
                                                            UpdatetMilitaryPoints(ref u, isIncrement ? SimplConstants.EDIT_TYPE_MP_INC : SimplConstants.EDIT_TYPE_MP_DEC, isIncrement ? absPoints : -absPoints, ref originalPoint, ref resultPoints);
                                                            MilitaryPoints_AdjustmentRecord marAdj = AddAdjustmentRecord(u.Id, now.Year, isIncrement, absPoints, SimplConstants.MP_TYPE_SPECIAL_CASE_NO_RETURN, SimplConstants.MP_TYPE_SPECIAL_CASE_NO_RETURN_DESC, currentUser.Id, now, originalPoint, resultPoints);
                                                            mparList.Add(marAdj);

                                                            SystemOperationLog solMPAdj = new SystemOperationLog
                                                            {
                                                                SystemType = 2,
                                                                UserId = currentUser.Id,
                                                                OperationType = OperationType.ADD,
                                                                FunctionId = FunctionConstants.USER_LIST,
                                                                OperationTable = DataBaseConstants.MILITARY_POINTS_ADJUSTMENT_RECORD,
                                                                OperationData = JsonConvert.SerializeObject(marAdj, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore }),
                                                                OperationDataCount = 1,
                                                                OperationBeforeContent = "",
                                                                OperationAfterContent = "",
                                                                UserIp = userIp,
                                                                OperationTime = DateTime.Now
                                                            };
                                                            logList.Add(solMPAdj);

                                                            _militaryPointsService.UpdateUserSpecialAdjustment(u.Id, remainSpecialPoints, currentUser.Id, adjList);
                                                            returnNote += $"執行{now.Year - 1911}年度專案點數異動,{(isIncrement ? "還點" : "扣點")}{absPoints}點{(remainSpecialPoints == 0 ? "" : $",不足{Math.Abs(remainSpecialPoints)}點")}。";
                                                        }
                                                    }
                                                }

                                                #endregion

                                                #region 歸還點數 > 0 時，通知user 
                                                int totalReturnPoints = thisYearReturnPoints + diffPoint + absPoints * (isIncrement ? 1 : -1);
                                                if (totalReturnPoints > 0)
                                                {
                                                    MilitaryNoticeForm militaryNoticeForm = new MilitaryNoticeForm
                                                    {
                                                        UserId = u.Id,
                                                        points = totalReturnPoints,
                                                        IsEmail = true,
                                                        IsPush = true,
                                                        IsRightNow = true,
                                                        IsSms = false,
                                                        ScheduledDate = scheduledDate,
                                                        Content = $"{(!string.IsNullOrEmpty(o.Note.Trim()) ? o.Note : "要求歸還點數")}，返還點數:{totalReturnPoints}點"
                                                    };
                                                    if (u.DischargeTime.HasValue)
                                                    {
                                                        if (u.DischargeTime.Value.AddDays(-30).Date <= scheduledDate.Date)
                                                        {
                                                            militaryNoticeForm.Class = 1;
                                                            militaryNoticeForm.DischargeTime = u.DischargeTime;
                                                        }
                                                        else
                                                        {
                                                            militaryNoticeForm.Class = 2;
                                                        }
                                                    }
                                                    else
                                                    {
                                                        militaryNoticeForm.Class = 2;
                                                    }
                                                    militaryNoticeList.Add(militaryNoticeForm);
                                                }
                                                if (ups == null)
                                                {
                                                    _MilitaryPointsAdjustmentRecordRepository.SaveChanges();
                                                    ups = await _userPointsSummaryService.UpdateUserPointSummary(ups, currDateTime, u, resultPoints, currentUser.Id, new DateTime(currDateTime.Year, 12, 31, 23, 59, 59));
                                                    _userPointsSummaryRepository.Add(ups);
                                                }
                                                else
                                                {
                                                    while (!_userPointsSummaryService.CheckVersion(ups))
                                                    {
                                                        ups = _userPointsSummaryService.GetByValid(u.Id, currDateTime);
                                                    }
                                                    ups.LatestUpdatedOn = now;
                                                    ups.LatestUpdatedById = currentUser.Id;
                                                    ups.IssuedPoints += diffPoint;
                                                    ups.ModificationPoints += thisYearReturnPoints;
                                                    ups.AvailablePoints = resultPoints;
                                                    ups.SpecialPoints += absPoints * (isIncrement ? 1 : -1);
                                                    
                                                }
                                                _userPointsSummaryRepository.SaveChanges();
                                                #endregion 歸還點數 >= 0 時，通知user
                                                returnNote += sourceNote;
                                                u.IsCommissioning = true;
                                                u.IsPaused = false;
                                                o.Comment = returnNote;
                                                UserRemark remark = SetUserRemark(u.Id, returnNote, SimplConstants.EDIT_TYPE_RETURN_DESC, currentUser.Id, now);
                                                _userRemarkRepository.Add(remark);

                                            }
                                            else
                                            {
                                                // 因為入伍日等於任官日，不歸還點數 => 更新註記且無法歸還點數，回傳註記
                                                string returnNote = $"{rocYear}/{now.ToString("MM/dd")}:無法更新是否發點欄位,";
                                                if (u.IsPaused)
                                                {
                                                    returnNote += $"專案暫停由true改為false,";
                                                    u.IsPaused = false;
                                                }
                                                returnNote += $"依據[{file.FileName}]檔案要求";
                                                returnNote += $"(原因:{(!string.IsNullOrEmpty(o.Note.Trim()) ? o.Note : "要求歸還點數")},但因入伍日與任官日相同,無法異動點數,僅更新專案暫停與註記)。";
                                                returnNote += $"更改人編號:{currentUser.Id},姓名:{currentUser.FullName}。";
                                                //o.IsManual = true;
                                                o.Comment = returnNote;
                                                UserRemark remark = SetUserRemark(u.Id, returnNote, SimplConstants.EDIT_TYPE_RETURN_DESC, currentUser.Id, now);
                                                _userRemarkRepository.Add(remark);
                                            }

                                            //系統操作紀錄 - CoreUser
                                            SystemOperationLog solUser = new SystemOperationLog
                                            {
                                                SystemType = 2,
                                                UserId = currentUser.Id,
                                                OperationType = OperationType.MODIFY,
                                                FunctionId = FunctionConstants.USER_LIST,
                                                OperationTable = DataBaseConstants.CORE_USER,
                                                OperationData = "",
                                                OperationDataCount = 1,
                                                OperationBeforeContent = JsonConvert.SerializeObject(oriU, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore }),
                                                OperationAfterContent = JsonConvert.SerializeObject(u, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore }),
                                                UserIp = userIp,
                                                OperationTime = DateTime.Now
                                            };
                                            logList.Add(solUser);
                                        }
                                        else
                                        {
                                            // 判斷已有歸還點數紀錄，不歸還點數 => 將現有註記回傳，需手動處理
                                            //o.IsManual = true;
                                            o.Comment = $"是否發點曾被註記為true";
                                        }
                                    }
                                    else
                                    {
                                        // 帳號已註銷帳號 => 不處理資料，回傳訊息，需手動處理
                                        o.IsManual = true;
                                        o.Comment = "使用者已註銷帳號，無法歸還，資料不異動";
                                    }
                                }
                                else
                                {
                                    string returnNote = $"{rocYear}/{now.ToString("MM/dd")}:使用者尚未註冊,無法歸還,";
                                    // 帳號未註冊 => 不處理資料，回傳訊息，需手動處理

                                    if (u.EnlistmentDate != null && u.CommissioningDate != null && !u.EnlistmentDate.Equals(u.CommissioningDate))
                                    {
                                        returnNote += "是否發點由false改為true,";
                                        u.IsCommissioning = true;
                                    }
                                    else
                                    {
                                        returnNote += "因入伍日與任官日相同,是否發點不異動,";
                                        o.IsManual = true;
                                    }

                                    if (u.IsPaused)
                                    {
                                        u.IsPaused = false;
                                        returnNote += "專案暫停由true改為false,";
                                    }
                                    returnNote += $"更改人編號:{currentUser.Id},姓名:{currentUser.FullName}。";
                                    o.Comment = returnNote;
                                    UserRemark remark = SetUserRemark(u.Id, returnNote, SimplConstants.EDIT_TYPE_RETURN_DESC, currentUser.Id, now);
                                    _userRemarkRepository.Add(remark);
                                }
                            }
                            else
                            {
                                // 判斷非現役軍人 => 不處理資料，回傳訊息
                                o.IsManual = true;
                                o.Comment = "使用者身分非現役軍人、軍校生、教育部教官，無法歸還，資料不異動";
                            }
                            #endregion
                        }
                        else if (o.DataStatus.Equals(SimplConstants.EDIT_TYPE_EDIT, StringComparison.OrdinalIgnoreCase))
                        {
                            #region 資料異動
                            string editDateStr = "";
                            string sourceNote = $"依據[{file.FileName}]檔案要求(原因:{(!string.IsNullOrEmpty(o.Note.Trim()) ? o.Note : "資料異動需求")}";
                            bool updateEnlistmentDate = default;
                            bool updateCommissioningDate = default;
                            bool updateSoldierDate = default;
                            bool updateSergeantDate = default;
                            bool updateOfficerDate = default;
                            bool updateDischargeTime = default;
                            bool isUpdateMemberType = default;
                            bool isIncrement = default;
                            
                            int updateMembertype = u.MemberType.Value;

                            #region 入伍、任官、士兵任官、士官任官或軍官任官日異動文字
                            // 判斷是否需異動入伍日
                            if (o.EnlistmentDate != null && !o.EnlistmentDate.Equals(u.EnlistmentDate))
                            {
                                updateEnlistmentDate = true;
                                editDateStr += $"{(editDateStr.Length != 0 ? "," : "")}";
                                editDateStr += $"入伍日由{((DateTime)u.EnlistmentDate).Year - 1911}{(DateTime)u.EnlistmentDate:MMdd}更改為{((DateTime)o.EnlistmentDate).Year - 1911}{(DateTime)o.EnlistmentDate:MMdd}";
                            }

                            // 判斷是否需異動任官日
                            if (o.CommissioningDate != null && !o.CommissioningDate.Equals(u.CommissioningDate))
                            {
                                updateCommissioningDate = true;
                                editDateStr += $"{(editDateStr.Length != 0 ? "," : "")}";
                                editDateStr += $"任官日由{((DateTime)u.CommissioningDate).Year - 1911}{(DateTime)u.CommissioningDate:MMdd}更改為{((DateTime)o.CommissioningDate).Year - 1911}{(DateTime)o.CommissioningDate:MMdd}";
                            }

                            // 判斷是否需異動士兵任官日
                            if (!o.SoldierDate.Equals(u.SoldierDate))
                            {
                                updateSoldierDate = true;
                                editDateStr += $"{(editDateStr.Length != 0 ? "," : "")}";
                                editDateStr += $"士兵任官日由{(u.SoldierDate != null ? $"{((DateTime)u.SoldierDate).Year - 1911}{(DateTime)u.SoldierDate:MMdd}" : "null")}";
                                editDateStr += $"更改為{(o.SoldierDate != null ? $"{((DateTime)o.SoldierDate).Year - 1911}{(DateTime)o.SoldierDate:MMdd}" : "null")}";
                            }

                            // 判斷是否需異動士官任官日
                            if (!o.SergeantDate.Equals(u.SergeantDate))
                            {
                                updateSergeantDate = true;
                                editDateStr += $"{(editDateStr.Length != 0 ? "," : "")}";
                                editDateStr += $"士官任官日由{(u.SergeantDate != null ? $"{((DateTime)u.SergeantDate).Year - 1911}{(DateTime)u.SergeantDate:MMdd}" : "null")}";
                                editDateStr += $"更改為{(o.SergeantDate != null ? $"{((DateTime)o.SergeantDate).Year - 1911}{(DateTime)o.SergeantDate:MMdd}" : "null")}";
                            }

                            // 判斷是否需異動軍官任官日
                            if (!o.OfficerDate.Equals(u.OfficerDate))
                            {
                                updateOfficerDate = true;
                                editDateStr += $"{(editDateStr.Length != 0 ? "," : "")}";
                                editDateStr += $"軍官任官日由{(u.OfficerDate != null ? $"{((DateTime)u.OfficerDate).Year - 1911}{(DateTime)u.OfficerDate:MMdd}" : "null")}";
                                editDateStr += $"更改為{(o.OfficerDate != null ? $"{((DateTime)o.OfficerDate).Year - 1911}{(DateTime)o.OfficerDate:MMdd}" : "null")}";
                            }

                            // 判斷是否需異動退伍日期
                            if (!o.DischargeTime.Equals(u.DischargeTime))
                            {
                                updateDischargeTime = true;
                                editDateStr += $"{(editDateStr.Length != 0 ? "," : "")}";
                                editDateStr += $"退伍日由{(u.DischargeTime != null ? $"{((DateTime)u.DischargeTime).Year - 1911}{(DateTime)u.DischargeTime:MMdd}" : "null")}";
                                editDateStr += $"更改為{(o.DischargeTime != null ? $"{((DateTime)o.DischargeTime).Year - 1911}{(DateTime)o.DischargeTime:MMdd}" : "null")}";
                            }
                            #endregion

                            // 判斷是否為現役軍人、軍校生、教育部教官
                            if (pauseAndReturnMemberType.Contains(u.MemberType.Value))
                            {
                                if (string.IsNullOrEmpty(editDateStr))
                                {
                                    o.Comment = $"本次使用者資料未異動";
                                }
                                else
                                {
                                    // 帳號是否已註冊
                                    if (u.RegistrationTime != null)
                                    {
                                        // 帳號是否已註銷
                                        if (u.DeactivationTime == null)
                                        {
                                            int originalPoint = (int)u.AvailableMilitaryPoints;
                                            int modifyPoints = 0, resultPoints = default, returnPoint = default, absPoints = default, diffPoint = default;
                                            bool isModify = default; // 是否有點數異動
                                            if (updateDischargeTime && o.DischargeTime < judgeTime)
                                            {
                                                isUpdateMemberType = true;
                                                if (u.IsPaused)
                                                {
                                                    // 查詢非14(復官點數歸還)與17(專案暫停點數)點數異動紀錄
                                                    List<MilitaryPoints_AdjustmentRecord> marList = _MilitaryPointsAdjustmentRecordRepository.Query()
                                                        .Where(item => item.CustomerNo.Equals(u.Id.ToString()) && !item.AdjustmentSource.Equals(SimplConstants.MP_TYPE_REINSTATED_GIVE.ToString()) && !item.AdjustmentSource.Equals(SimplConstants.MP_TYPE_PAUSE_TO_ZERO.ToString()))
                                                        .ToList();
                                                    #region 返還各年度點數
                                                    if (marList != null && marList.Count() != 0)
                                                    {
                                                        // 用點數的年度計算
                                                        var pointsByYear = marList
                                                            .GroupBy(m => m.PointsYear)
                                                            .Select(group => new
                                                            {
                                                                Year = group.Key,
                                                                TotalPoints = group.Sum(m => m.AdjustmentPoints * (m.IsAdd ? 1 : -1))
                                                            })
                                                            .ToList();

                                                        foreach (var pby in pointsByYear)
                                                        {
                                                            returnPoint = pby.TotalPoints;
                                                            resultPoints = default;
                                                            if (pby.Year != currDateTime.Year)
                                                            {
                                                                // 非今年度點數異動 先歸還再收回
                                                                _logger.LogInformation($"{execDesc}確認點，{pby.Year}年返還點數:{returnPoint}");

                                                                if (returnPoint > 0)
                                                                {
                                                                    resultPoints = originalPoint + returnPoint;
                                                                    // 歸還點數
                                                                    MilitaryPoints_AdjustmentRecord marReinstated = AddAdjustmentRecord(u.Id, pby.Year, true, returnPoint, SimplConstants.MP_TYPE_REINSTATED_GIVE, SimplConstants.MP_TYPE_REINSTATED_GIVE_DESC, currentUser.Id, now, originalPoint, resultPoints);
                                                                    // 收回點數
                                                                    MilitaryPoints_AdjustmentRecord marClean = AddAdjustmentRecord(u.Id, pby.Year, false, returnPoint, SimplConstants.MP_TYPE_YEAR_CLEAN, SimplConstants.MP_TYPE_YEAR_CLEAN_DESC, currentUser.Id, now, resultPoints, originalPoint);
                                                                    
                                                                    editDateStr += $"返還{pby.Year - 1911}年凍結點數:{returnPoint}點。";
                                                                }
                                                                else if (returnPoint < 0)
                                                                {
                                                                    editDateStr += $"{pby.Year - 1911}年返還點數計算後小於0。";
                                                                    o.IsManual = true;
                                                                }
                                                            }
                                                            else
                                                            {
                                                                _logger.LogInformation($"{execDesc}確認點，返還點數:{returnPoint}");

                                                                if (returnPoint >= 0)
                                                                {
                                                                    modifyPoints += returnPoint;
                                                                    UpdatetMilitaryPoints(ref u, SimplConstants.EDIT_TYPE_RETURN, returnPoint, ref originalPoint, ref resultPoints);
                                                                    // 歸還點數
                                                                    MilitaryPoints_AdjustmentRecord marReinstated = AddAdjustmentRecord(u.Id, pby.Year, true, returnPoint, SimplConstants.MP_TYPE_REINSTATED_GIVE, SimplConstants.MP_TYPE_REINSTATED_GIVE_DESC, currentUser.Id, now, originalPoint, resultPoints);
                                                                    mparList.Add(marReinstated );
                                                                    editDateStr += $"返還{pby.Year - 1911}年凍結點數:{returnPoint}點。";
                                                                }
                                                                else
                                                                {
                                                                    // 點數計算後小於0 => 更新註記且無法歸還點數，回傳註記，需手動處理
                                                                    editDateStr += $"{pby.Year - 1911}年返還點數計算後小於0。";
                                                                    o.IsManual = true;
                                                                }
                                                            }
                                                        }
                                                    }
                                                    
                                                    #endregion 返還各年度點數
                                                }
                                                modifyPoints += resultPoints * -1;
                                                // 退伍收回點數
                                                isModify = true;
                                                UpdatetMilitaryPoints(ref u, SimplConstants.EDIT_TYPE_RETIRE, resultPoints, ref originalPoint, ref resultPoints);
                                                modifyPoints -= originalPoint;
                                                // 異動紀錄
                                                MilitaryPoints_AdjustmentRecord marRetire =  AddAdjustmentRecord(u.Id, now.Year, false, originalPoint, SimplConstants.MP_TYPE_RETIRE_FREEZE, SimplConstants.MP_TYPE_RETIRE_FREEZE_DESC, currentUser.Id, now, originalPoint, resultPoints);
                                                mparList.Add(marRetire);
                                                
                                                editNote += $"{editDateStr}{(editDateStr.Equals("") ? "" : "。")}{sourceNote})。更改人編號:{currentUser.Id},姓名:{currentUser.FullName}。";
                                                o.Comment = editNote;
                                            }
                                            else
                                            {
                                                if (u.IsPaused)
                                                {
                                                    editNote += $"{editDateStr}{(editDateStr.Equals("") ? "" : "。")}";
                                                    editNote += $"依據[{file.FileName}]檔案要求(原因:{(!string.IsNullOrEmpty(o.Note.Trim()) ? o.Note : "資料異動需求")}";
                                                    editNote += $",但因使用者已專案暫停,僅異動資料)。更改人編號:{currentUser.Id},姓名:{currentUser.FullName}。";
                                                    o.Comment = editNote;
                                                }
                                                else
                                                {
                                                    #region 今年度重新計算user發放點數是否正確
                                                    
                                                    User importUser = new User { Id = u.Id, MemberType = u.MemberType, EnlistmentDate = o.EnlistmentDate, CommissioningDate = o.CommissioningDate, SoldierDate = o.SoldierDate, SergeantDate = o.SergeantDate, OfficerDate = o.OfficerDate, MilitaryNumber = u.MilitaryNumber };
                                                    (diffPoint, int verifySeniorityYear) = CalculateUserMilitaryPoints(importUser, now, memberTypePointsDict);
                                                    // 實際發放點數異動
                                                    if (diffPoint > 0)
                                                    {
                                                        isModify = true;
                                                        UpdatetMilitaryPoints(ref u, SimplConstants.EDIT_TYPE_EDIT, diffPoint, ref originalPoint, ref resultPoints);
                                                        // 補發點數
                                                        MilitaryPoints_AdjustmentRecord marAdj = AddAdjustmentRecord(u.Id, now.Year, true, diffPoint, SimplConstants.MP_TYPE_MEET_SENIORITY, SimplConstants.MP_TYPE_MEET_CASE_GIVE, currentUser.Id, now, originalPoint, resultPoints);
                                                        mparList.Add(marAdj);

                                                        #region 系統操作紀錄 - MilitaryPoints_AdjustmentRecord
                                                        SystemOperationLog solMPAdj = new SystemOperationLog
                                                        {
                                                            SystemType = 2,
                                                            UserId = currentUser.Id,
                                                            OperationType = OperationType.ADD,
                                                            FunctionId = FunctionConstants.USER_LIST,
                                                            OperationTable = DataBaseConstants.MILITARY_POINTS_ADJUSTMENT_RECORD,
                                                            OperationData = JsonConvert.SerializeObject(marAdj, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore }),
                                                            OperationDataCount = 1,
                                                            OperationBeforeContent = "",
                                                            OperationAfterContent = "",
                                                            UserIp = userIp,
                                                            OperationTime = DateTime.Now
                                                        };
                                                        logList.Add(solMPAdj);
                                                        #endregion
                                                        if (u.MemberType.Value == MemberTypeConstants.TYPE_CADET)
                                                        {
                                                            sourceNote += $",依任官日計算為{verifySeniorityYear}年級,補發:{diffPoint})。更改人編號:{currentUser.Id},姓名:{currentUser.FullName}。";
                                                        }
                                                        else
                                                        {
                                                            sourceNote += $",依{(u.SoldierDate != null ? "士兵任官日" : (u.SergeantDate != null ? "士官任官日" : (u.OfficerDate != null ? "軍官任官日" : "任官日")))}計算年資";
                                                            sourceNote += $",年資滿{verifySeniorityYear}年,補發:{diffPoint})。更改人編號:{currentUser.Id},姓名:{currentUser.FullName}。";
                                                        }

                                                    }
                                                    else if (diffPoint < 0)
                                                    {
                                                        isModify = true;
                                                        UpdatetMilitaryPoints(ref u, SimplConstants.EDIT_TYPE_EDIT, diffPoint, ref originalPoint, ref resultPoints);
                                                        
                                                        bool isNegativePoint = (originalPoint + diffPoint) < 0;
                                                        // 收回點數
                                                        MilitaryPoints_AdjustmentRecord marAdj = AddAdjustmentRecord(u.Id, now.Year, false, isNegativePoint ? originalPoint : Math.Abs(diffPoint), SimplConstants.MP_TYPE_SPECIAL_CASE, SimplConstants.MP_TYPE_SPECIAL_CASE_DESC, currentUser.Id, now, originalPoint, resultPoints);
                                                        mparList.Add(marAdj);

                                                        //系統操作紀錄 - MilitaryPoints_AdjustmentRecord
                                                        SystemOperationLog solMPAdj = new SystemOperationLog
                                                        {
                                                            SystemType = 2,
                                                            UserId = currentUser.Id,
                                                            OperationType = OperationType.ADD,
                                                            FunctionId = FunctionConstants.USER_LIST,
                                                            OperationTable = DataBaseConstants.MILITARY_POINTS_ADJUSTMENT_RECORD,
                                                            OperationData = JsonConvert.SerializeObject(marAdj, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore }),
                                                            OperationDataCount = 1,
                                                            OperationBeforeContent = "",
                                                            OperationAfterContent = "",
                                                            UserIp = userIp,
                                                            OperationTime = DateTime.Now
                                                        };
                                                        logList.Add(solMPAdj);
                                                        if (u.MemberType.Value == MemberTypeConstants.TYPE_CADET)
                                                        {
                                                            sourceNote += $",依任官日計算為{verifySeniorityYear}年級,收回:{(isNegativePoint ? originalPoint + $"點,不足{Math.Abs(diffPoint) - originalPoint}點" : Math.Abs(diffPoint) + "點")})。更改人編號:{currentUser.Id},姓名:{currentUser.FullName}。";
                                                        }
                                                        else
                                                        {
                                                            sourceNote += $",依{(u.SoldierDate != null ? "士兵任官日" : (u.SergeantDate != null ? "士官任官日" : (u.OfficerDate != null ? "軍官任官日" : "任官日")))}計算年資";
                                                            sourceNote += $",年資滿{verifySeniorityYear}年,收回:{(isNegativePoint ? originalPoint + $"不足{Math.Abs(diffPoint) - originalPoint}點" : Math.Abs(diffPoint))})。更改人編號:{currentUser.Id},姓名:{currentUser.FullName}。";
                                                        }
                                                        diffPoint = isNegativePoint ? originalPoint * -1 : diffPoint;
                                                    }
                                                    else
                                                    {
                                                        sourceNote += $"。更改人編號:{currentUser.Id},姓名:{currentUser.FullName}。";
                                                    }
                                                    
                                                    #endregion 今年度重新計算user發放點數是否正確

                                                    #region 查專案異動未作的點數執行
                                                    List<MilitaryPoints_SpecialAdjustment> adjList = new List<MilitaryPoints_SpecialAdjustment>();
                                                    int specialPoints = _militaryPointsService.CalculateUserSpecialAdjustment(u.Id, now.Year, true, currentUser.Id, ref adjList);
                                                    isIncrement = specialPoints >= 0;
                                                    absPoints = Math.Abs(specialPoints);
                                                    int remainSpecialPoints = 0;
                                                    if (adjList.Count > 0)
                                                    {
                                                        if (specialPoints == 0)
                                                        {
                                                            _militaryPointsService.UpdateUserSpecialAdjustment(u.Id, remainSpecialPoints, currentUser.Id, adjList);
                                                        }
                                                        else
                                                        {
                                                            if (!isIncrement && resultPoints < absPoints)
                                                            {
                                                                absPoints = resultPoints;
                                                                remainSpecialPoints = specialPoints - absPoints * -1;
                                                            }
                                                            if (absPoints != 0)
                                                            {
                                                                isModify = true;
                                                                UpdatetMilitaryPoints(ref u, isIncrement ? SimplConstants.EDIT_TYPE_MP_INC : SimplConstants.EDIT_TYPE_MP_DEC, isIncrement ? absPoints : -absPoints, ref originalPoint, ref resultPoints);
                                                                MilitaryPoints_AdjustmentRecord marAdj = AddAdjustmentRecord(u.Id, now.Year, isIncrement, absPoints, SimplConstants.MP_TYPE_SPECIAL_CASE_NO_RETURN, SimplConstants.MP_TYPE_SPECIAL_CASE_NO_RETURN_DESC, currentUser.Id, now, originalPoint, resultPoints);
                                                                mparList.Add(marAdj);

                                                                SystemOperationLog solMPAdj = new SystemOperationLog
                                                                {
                                                                    SystemType = 2,
                                                                    UserId = currentUser.Id,
                                                                    OperationType = OperationType.ADD,
                                                                    FunctionId = FunctionConstants.USER_LIST,
                                                                    OperationTable = DataBaseConstants.MILITARY_POINTS_ADJUSTMENT_RECORD,
                                                                    OperationData = JsonConvert.SerializeObject(marAdj, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore }),
                                                                    OperationDataCount = 1,
                                                                    OperationBeforeContent = "",
                                                                    OperationAfterContent = "",
                                                                    UserIp = userIp,
                                                                    OperationTime = DateTime.Now
                                                                };
                                                                logList.Add(solMPAdj);

                                                                _militaryPointsService.UpdateUserSpecialAdjustment(u.Id, remainSpecialPoints, currentUser.Id, adjList);
                                                                editDateStr += $"執行{now.Year - 1911}年度專案點數異動,{(isIncrement ? "還點" : "扣點")}{absPoints}點{(remainSpecialPoints == 0 ? "" : $",不足{Math.Abs(remainSpecialPoints)}點")}。";
                                                            }
                                                        }
                                                    }
                                                    #endregion

                                                    editNote += $"{editDateStr}{(editDateStr.Equals("") ? "" : "。")}{sourceNote}";
                                                    o.Comment = editNote;
                                                }
                                            }

                                            #region 更新userPointsSummary
                                            if (ups == null)
                                            {
                                                _MilitaryPointsAdjustmentRecordRepository.SaveChanges();
                                                ups = await _userPointsSummaryService.UpdateUserPointSummary(ups, currDateTime, u, resultPoints, currentUser.Id, isUpdateMemberType ? currDateTime : new DateTime(currDateTime.Year, 12, 31, 23, 59, 59));
                                                _userPointsSummaryRepository.Add(ups);
                                            }
                                            else if (ups != null && isModify)
                                            {
                                                while (!_userPointsSummaryService.CheckVersion(ups))
                                                {
                                                    ups = _userPointsSummaryService.GetByValid(u.Id, currDateTime);
                                                }
                                                if (isUpdateMemberType) { ups.ValidTo = now; }
                                                ups.LatestUpdatedOn = now;
                                                ups.LatestUpdatedById = currentUser.Id;
                                                ups.AvailablePoints = resultPoints;
                                                ups.ModificationPoints += modifyPoints;
                                                ups.IssuedPoints += diffPoint;
                                                ups.SpecialPoints += absPoints * (isIncrement ? 1 : -1);
                                            }
                                            _userPointsSummaryRepository.SaveChanges();
                                            #endregion
                                        }
                                        else
                                        {
                                            editNote += $"{editDateStr}{(editDateStr.Equals("") ? "" : "。")}";
                                            editNote += $"依據[{file.FileName}]檔案要求(原因:{(!string.IsNullOrEmpty(o.Note.Trim()) ? o.Note : "資料異動需求")}";
                                            editNote += $",但因使用者帳號已註銷無法補發點數,僅異動資料)。更改人編號:{currentUser.Id},姓名:{currentUser.FullName}。";
                                            o.IsManual = true;
                                            o.Comment = editNote;
                                        }
                                    }
                                    else
                                    {
                                        editNote += $"{editDateStr}{(editDateStr.Equals("") ? "" : "。")}";
                                        editNote += $"依據[{file.FileName}]檔案要求(原因:{(!string.IsNullOrEmpty(o.Note.Trim()) ? o.Note : "資料異動需求")}";
                                        editNote += $",但因使用者尚未註冊無法補發點數,僅異動資料)。更改人編號:{currentUser.Id},姓名:{currentUser.FullName}。";
                                        u.IsCommissioning = true;
                                        o.IsManual = true;
                                        o.Comment = editNote;
                                    }
                                }
                            }
                            else
                            {
                                editNote += $"{editDateStr}{(editDateStr.Equals("") ? "" : "。")}";
                                editNote += $"依據[{file.FileName}]檔案要求(原因:{(!string.IsNullOrEmpty(o.Note.Trim()) ? o.Note : "資料異動需求")}";
                                editNote += $",但因使用者不為現役軍人/軍校生/教育部教官,無法補發點數,僅異動資料)。更改人編號:{currentUser.Id},姓名:{currentUser.FullName}。";
                                o.IsManual = true;
                                o.Comment = editNote;
                            }

                            #region 異動入伍、任官、士兵任官、士官任官或軍官任官日
                            // 判斷是否需異動入伍日
                            if (updateEnlistmentDate) { u.EnlistmentDate = o.EnlistmentDate; }
                            // 判斷是否需異動任官日
                            if (updateCommissioningDate) { u.CommissioningDate = o.CommissioningDate; }
                            // 判斷是否需異動士兵任官日
                            if (updateSoldierDate) { u.SoldierDate = o.SoldierDate; }
                            // 判斷是否需異動士官任官日
                            if (updateSergeantDate) { u.SergeantDate = o.SergeantDate; }
                            // 判斷是否需異動軍官任官日
                            if (updateOfficerDate) { u.OfficerDate = o.OfficerDate; }
                            // 判斷是否需要異動退伍日
                            if (updateDischargeTime) { u.DischargeTime = o.DischargeTime; }
                            // 判斷是否需要身分異動
                            // 變更身分為退伍軍人/軍校生/教育部教官(專案結束)
                            if (isUpdateMemberType) 
                            {
                                switch (u.MemberType.Value)
                                {
                                    case MemberTypeConstants.TYPE_ACTIVE_DUTY_MILITARY:
                                        updateMembertype = MemberTypeConstants.TYPE_VETERAN;
                                        break;
                                    case MemberTypeConstants.TYPE_CADET:
                                        updateMembertype = MemberTypeConstants.TYPE_CADET_WITHDRAWN;
                                        break;
                                    case MemberTypeConstants.TYPE_INSTRUCTOR:
                                        updateMembertype = MemberTypeConstants.TYPE_INSTRUCTOR_END;
                                        break;
                                    default:
                                        updateMembertype = u.MemberType.Value;
                                        break;
                                }
                                u.MemberType = updateMembertype;
                                u.IsCommissioning = false;
                                if (userSub != null)
                                {
                                    userSub.MemberType = updateMembertype;
                                }
                            }
                            if(pauseAndReturnMemberType.Contains(u.MemberType.Value) && !u.IsPaused && u.CommissioningDate != u.EnlistmentDate && !isUpdateMemberType)
                            {
                                u.IsCommissioning = true;
                            }
                            #endregion

                            afterData.Add("IsCommissioning", u.IsCommissioning);
                            afterData.Add("AvailableMilitaryPoints", u.AvailableMilitaryPoints);
                            afterData.Add("EnlistmentDate", u.EnlistmentDate);
                            afterData.Add("CommissioningDate", u.CommissioningDate);
                            afterData.Add("SoldierDate", u.SoldierDate);
                            afterData.Add("SergeantDate", u.SergeantDate);
                            afterData.Add("OfficerDate", u.OfficerDate);
                            afterData.Add("DischargeTime", u.DischargeTime);
                            afterData.Add("MemberType", u.MemberType);
                            // 系統操作紀錄 - CoreUser
                            SystemOperationLog solUser = new SystemOperationLog
                            {
                                SystemType = 2,
                                UserId = currentUser.Id,
                                OperationType = OperationType.MODIFY,
                                FunctionId = FunctionConstants.USER_LIST,
                                OperationTable = DataBaseConstants.CORE_USER,
                                OperationData = JsonConvert.SerializeObject(operationData, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore }),
                                OperationDataCount = 1,
                                OperationBeforeContent = JsonConvert.SerializeObject(beforeData, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore }),
                                OperationAfterContent = JsonConvert.SerializeObject(afterData, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore }),
                                UserIp = userIp,
                                OperationTime = DateTime.Now
                            };
                            logList.Add(solUser);

                            #region 寫入備註
                            UserRemark remark = SetUserRemark(u.Id, editNote, SimplConstants.EDIT_TYPE_EDIT_DESC, currentUser.Id, now);
                            _userRemarkRepository.Add(remark);

                            // 系統操作紀錄
                            SystemOperationLog solremark = new SystemOperationLog
                            {
                                SystemType = 2,
                                UserId = currentUser.Id,
                                OperationType = OperationType.ADD,
                                FunctionId = FunctionConstants.USER_LIST,
                                OperationTable = DataBaseConstants.CORE_USERREMARK,
                                OperationData = JsonConvert.SerializeObject(remark, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore }),
                                OperationDataCount = 1,
                                OperationBeforeContent = "",
                                OperationAfterContent = "",
                                UserIp = userIp,
                                OperationTime = DateTime.Now
                            };
                            logList.Add(solremark);
                            #endregion

                            #endregion
                        }
                        else if (o.DataStatus.Equals(SimplConstants.EDIT_TYPE_CANCEL_RETIRE, StringComparison.OrdinalIgnoreCase))
                        {
                            #region 取消退伍日
                            string editDateStr = "";
                            bool updateDischargeTime = default, isIncrement = default;
                            int returnPoint = default, resultPoints = default, modifyPoints = default, diffPoint = default, absPoints = default;
                            if (u.DischargeTime.HasValue && u.IsInstructor)
                            {
                                updateDischargeTime = true;
                                editDateStr += $"退伍日由{(u.DischargeTime != null ? $"{((DateTime)u.DischargeTime).Year - 1911}{(DateTime)u.DischargeTime:MMdd}" : "null")}";
                                editDateStr += $"更改為{(o.DischargeTime != null ? $"{((DateTime)o.DischargeTime).Year - 1911}{(DateTime)o.DischargeTime:MMdd}" : "null")}";
                            }
                            else
                            {
                                editDateStr += $"退伍日由{(u.DischargeTime != null ? $"{((DateTime)u.DischargeTime).Year - 1911}{(DateTime)u.DischargeTime:MMdd}" : "null")}";
                                editDateStr += $"更改為null。";
                            }

                            if(cancelRetireMemberType.Contains(u.MemberType.Value))
                            {
                                if (string.IsNullOrEmpty(editDateStr))
                                {
                                    o.Comment = $"本次使用者資料未異動";
                                }
                                else
                                {
                                    string returnNote = $"{rocYear}/{now.ToString("MM/dd")}:{editDateStr}";
                                    string sourceNote = "";
                                    bool isEnlistmentEqualCommissioning = false, updateEnlistmentCommissioning = false;
                                    int updateMembertype = default;
                                    User calUser = u;
                                    if (u.MemberType.Value == MemberTypeConstants.TYPE_CADET_WITHDRAWN)
                                    {
                                        updateEnlistmentCommissioning = true;
                                        calUser.CommissioningDate = o.CommissioningDate;
                                        calUser.EnlistmentDate = o.EnlistmentDate;
                                    }

                                    if (u.EnlistmentDate.HasValue && u.CommissioningDate.HasValue)
                                    {
                                        isEnlistmentEqualCommissioning = u.EnlistmentDate.Value == u.CommissioningDate.Value;
                                    }
                                    if (!isEnlistmentEqualCommissioning)
                                    {
                                        returnNote += $"是否發點由false改為true,";
                                    }

                                    // 帳號是否已註冊
                                    if (u.RegistrationTime != null)
                                    {
                                        // 帳號是否已註銷
                                        if (u.DeactivationTime == null)
                                        {
                                            bool isModify = false;
                                            MilitaryPoints_AdjustmentRecord lastMar = _MilitaryPointsAdjustmentRecordRepository.Query()
                                                .Where(item => item.CustomerNo.Equals(u.Id.ToString()) && item.UserPointsSummaryId.HasValue && item.PointsYear == currDateTime.Year)
                                                .OrderByDescending(x => x.Id).FirstOrDefault();
                                            if (lastMar != null)
                                            {
                                                ups = _userPointsSummaryService.GetById(lastMar.UserPointsSummaryId.Value);
                                            }
                                            // 查詢非13(退伍凍結)與18(退伍凍結返還)點數異動紀錄
                                            List<MilitaryPoints_AdjustmentRecord> marList = _MilitaryPointsAdjustmentRecordRepository.Query()
                                                .Where(item => item.CustomerNo.Equals(u.Id.ToString()) && !item.AdjustmentSource.Equals(SimplConstants.MP_TYPE_RETIRE_FREEZE.ToString()) && !item.AdjustmentSource.Equals(SimplConstants.MP_TYPE_RETURN_RETIRE_FREEZE.ToString()))
                                                .ToList();
                                            if (marList != null && marList.Count() != 0)
                                            {
                                                int originalPoint = (int)u.AvailableMilitaryPoints;

                                                // 用點數的年度計算
                                                var pointsByYear = marList
                                                    .GroupBy(m => m.PointsYear)
                                                    .Select(group => new
                                                    {
                                                        Year = group.Key,
                                                        TotalPoints = group.Sum(m => m.AdjustmentPoints * (m.IsAdd ? 1 : -1))
                                                    })
                                                    .ToList();

                                                foreach (var pby in pointsByYear)
                                                {
                                                    returnPoint = pby.TotalPoints;
                                                    resultPoints = default;
                                                    _logger.LogInformation($"{execDesc}確認點，{pby.Year}年度返還點數:{returnPoint}");
                                                    if (pby.Year != currDateTime.Year)
                                                    {
                                                        if (returnPoint > 0)
                                                        {
                                                            resultPoints = originalPoint + returnPoint;
                                                            MilitaryPoints_AdjustmentRecord marRe = AddAdjustmentRecord(u.Id, pby.Year, true, returnPoint, SimplConstants.MP_TYPE_RETURN_RETIRE_FREEZE, SimplConstants.MP_TYPE_RETURN_RETIRE_FREEZE_DESC, currentUser.Id, now, originalPoint, resultPoints);
                                                            MilitaryPoints_AdjustmentRecord mar = AddAdjustmentRecord(u.Id, pby.Year, false, returnPoint, SimplConstants.MP_TYPE_YEAR_CLEAN, SimplConstants.MP_TYPE_YEAR_CLEAN_DESC, currentUser.Id, now, resultPoints, originalPoint);
                                                            returnNote += $"返還{pby.Year - 1911}年凍結點數:{returnPoint}。";
                                                        }
                                                    }
                                                    else
                                                    {
                                                        if (returnPoint >= 0)
                                                        {
                                                            isModify = true;
                                                            UpdatetMilitaryPoints(ref u, SimplConstants.EDIT_TYPE_CANCEL_RETIRE, returnPoint, ref originalPoint, ref resultPoints);
                                                            modifyPoints += returnPoint;
                                                            // 歸還點數，新增異動紀錄 => 更新註記歸還點數、新增異動紀錄，回傳註記
                                                            MilitaryPoints_AdjustmentRecord mar = AddAdjustmentRecord(u.Id, now.Year, true, returnPoint, SimplConstants.MP_TYPE_RETURN_RETIRE_FREEZE, SimplConstants.MP_TYPE_RETURN_RETIRE_FREEZE_DESC, currentUser.Id, now, originalPoint, resultPoints);
                                                            mparList.Add(mar);

                                                            MilitaryNoticeForm militaryNoticeForm = new MilitaryNoticeForm
                                                            {
                                                                UserId = u.Id,
                                                                points = returnPoint,
                                                                IsEmail = true,
                                                                IsPush = true,
                                                                IsRightNow = true,
                                                                IsSms = false,
                                                                ScheduledDate = scheduledDate,
                                                                Class = 2,
                                                                Content = $"{(!string.IsNullOrEmpty(o.Note.Trim()) ? o.Note : "退伍日期異動")}，返還凍結點數:{returnPoint}點"
                                                            };
                                                            militaryNoticeList.Add(militaryNoticeForm);

                                                            #region 點數異動的系統操作紀錄 - MilitaryPoints_AdjustmentRecord
                                                            SystemOperationLog solMPRecord = new SystemOperationLog
                                                            {
                                                                SystemType = 2,
                                                                UserId = currentUser.Id,
                                                                OperationType = OperationType.ADD,
                                                                FunctionId = FunctionConstants.USER_LIST,
                                                                OperationTable = DataBaseConstants.MILITARY_POINTS_ADJUSTMENT_RECORD,
                                                                OperationData = JsonConvert.SerializeObject(mar, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore }),
                                                                OperationDataCount = 1,
                                                                OperationBeforeContent = "",
                                                                OperationAfterContent = "",
                                                                UserIp = userIp,
                                                                OperationTime = DateTime.Now
                                                            };
                                                            logList.Add(solMPRecord);
                                                            #endregion

                                                            returnNote += $"返還{pby.Year - 1911}年凍結點數:{returnPoint})。";
                                                        }
                                                        else
                                                        {
                                                            // 點數計算後小於0 => 更新註記且無法歸還點數，回傳註記，需手動處理
                                                            returnNote += $"{pby.Year - 1911}年返還點數計算後小於0。";
                                                            //u.DeviceToken += returnNote;
                                                            o.IsManual = true;
                                                        }
                                                    }
                                                }
                                                sourceNote += $"依據[{file.FileName}]檔案要求(原因:{(!string.IsNullOrEmpty(o.Note.Trim()) ? o.Note : "退伍日期異動")}";

                                                #region 今年度重新計算user發放點數是否正確
                                                switch (calUser.MemberType.Value)
                                                {
                                                    case MemberTypeConstants.TYPE_VETERAN:
                                                        calUser.MemberType = MemberTypeConstants.TYPE_ACTIVE_DUTY_MILITARY;
                                                        break;
                                                    case MemberTypeConstants.TYPE_CADET_WITHDRAWN:
                                                        calUser.MemberType = MemberTypeConstants.TYPE_CADET;
                                                        break;
                                                    case MemberTypeConstants.TYPE_INSTRUCTOR_END:
                                                        calUser.MemberType = MemberTypeConstants.TYPE_INSTRUCTOR;
                                                        break;
                                                    default:
                                                        calUser.MemberType = u.MemberType.Value;
                                                        break;
                                                }
                                                (diffPoint, int verifySeniorityYear) = CalculateUserMilitaryPoints(calUser, now, memberTypePointsDict);
                                                if (diffPoint > 0)
                                                {
                                                    isModify = true;
                                                    UpdatetMilitaryPoints(ref u, SimplConstants.EDIT_TYPE_EDIT, diffPoint, ref originalPoint, ref resultPoints);
                                                    // 補發點數
                                                    MilitaryPoints_AdjustmentRecord marAdj = AddAdjustmentRecord(u.Id, now.Year, true, diffPoint, SimplConstants.MP_TYPE_MEET_SENIORITY, SimplConstants.MP_TYPE_MEET_CASE_GIVE, currentUser.Id, now, originalPoint, resultPoints);
                                                    mparList.Add(marAdj);

                                                    #region 系統操作紀錄 - MilitaryPoints_AdjustmentRecord
                                                    SystemOperationLog solMPAdj = new SystemOperationLog
                                                    {
                                                        SystemType = 2,
                                                        UserId = currentUser.Id,
                                                        OperationType = OperationType.ADD,
                                                        FunctionId = FunctionConstants.USER_LIST,
                                                        OperationTable = DataBaseConstants.MILITARY_POINTS_ADJUSTMENT_RECORD,
                                                        OperationData = JsonConvert.SerializeObject(marAdj, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore }),
                                                        OperationDataCount = 1,
                                                        OperationBeforeContent = "",
                                                        OperationAfterContent = "",
                                                        UserIp = userIp,
                                                        OperationTime = DateTime.Now
                                                    };
                                                    logList.Add(solMPAdj);
                                                    #endregion
                                                    if (u.MemberType.Value == MemberTypeConstants.TYPE_INSTRUCTOR_END)
                                                    {
                                                        sourceNote += $"補發:{diffPoint}點";
                                                    }
                                                    else if (u.MemberType.Value == MemberTypeConstants.TYPE_CADET_WITHDRAWN)
                                                    {
                                                        sourceNote += $"依任官日計算為{verifySeniorityYear}年級,補發:{diffPoint}點)。";
                                                    }
                                                    else
                                                    {
                                                        sourceNote += $"依{(u.SoldierDate != null ? "士兵任官日" : (u.SergeantDate != null ? "士官任官日" : (u.OfficerDate != null ? "軍官任官日" : "任官日")))}計算年資";
                                                        sourceNote += $",年資滿{verifySeniorityYear}年,補發:{diffPoint}點)。";
                                                    }

                                                }
                                                else if (diffPoint < 0)
                                                {
                                                    isModify = true;
                                                    UpdatetMilitaryPoints(ref u, SimplConstants.EDIT_TYPE_EDIT, diffPoint, ref originalPoint, ref resultPoints);

                                                    bool isNegativePoint = (originalPoint + diffPoint) < 0;
                                                    // 收回點數
                                                    MilitaryPoints_AdjustmentRecord marAdj = AddAdjustmentRecord(u.Id, now.Year, false, isNegativePoint ? originalPoint : Math.Abs(diffPoint), SimplConstants.MP_TYPE_SPECIAL_CASE, SimplConstants.MP_TYPE_SPECIAL_CASE_DESC, currentUser.Id, now, originalPoint, resultPoints);
                                                    mparList.Add(marAdj);

                                                    //系統操作紀錄 - MilitaryPoints_AdjustmentRecord
                                                    SystemOperationLog solMPAdj = new SystemOperationLog
                                                    {
                                                        SystemType = 2,
                                                        UserId = currentUser.Id,
                                                        OperationType = OperationType.ADD,
                                                        FunctionId = FunctionConstants.USER_LIST,
                                                        OperationTable = DataBaseConstants.MILITARY_POINTS_ADJUSTMENT_RECORD,
                                                        OperationData = JsonConvert.SerializeObject(marAdj, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore }),
                                                        OperationDataCount = 1,
                                                        OperationBeforeContent = "",
                                                        OperationAfterContent = "",
                                                        UserIp = userIp,
                                                        OperationTime = DateTime.Now
                                                    };
                                                    logList.Add(solMPAdj);

                                                    if (u.MemberType.Value == MemberTypeConstants.TYPE_INSTRUCTOR_END)
                                                    {
                                                        sourceNote += $"收回:{(isNegativePoint ? originalPoint : Math.Abs(diffPoint))}點";
                                                    }
                                                    else if (u.MemberType.Value == MemberTypeConstants.TYPE_CADET_WITHDRAWN)
                                                    {
                                                        sourceNote += $"依任官日計算為{verifySeniorityYear}年級,收回:{(isNegativePoint ? originalPoint : Math.Abs(diffPoint))}點)。";
                                                    }
                                                    else
                                                    {
                                                        sourceNote += $"依{(u.SoldierDate != null ? "士兵任官日" : (u.SergeantDate != null ? "士官任官日" : (u.OfficerDate != null ? "軍官任官日" : "任官日")))}計算年資";
                                                        sourceNote += $",年資滿{verifySeniorityYear}年,收回:{(isNegativePoint ? originalPoint : Math.Abs(diffPoint))}點)。";
                                                    }
                                                }

                                                #endregion 今年度重新計算user發放點數是否正確

                                                #region 查專案異動未作的點數執行
                                                List<MilitaryPoints_SpecialAdjustment> adjList = new List<MilitaryPoints_SpecialAdjustment>();
                                                int specialPoints = _militaryPointsService.CalculateUserSpecialAdjustment(u.Id, now.Year, true, currentUser.Id, ref adjList);
                                                isIncrement = specialPoints >= 0;
                                                absPoints = Math.Abs(specialPoints);
                                                int remainSpecialPoints = 0;
                                                if (adjList.Count > 0)
                                                {
                                                    if (specialPoints == 0)
                                                    {
                                                        _militaryPointsService.UpdateUserSpecialAdjustment(u.Id, remainSpecialPoints, currentUser.Id, adjList);
                                                    }
                                                    else
                                                    {
                                                        if (!isIncrement && resultPoints < absPoints)
                                                        {
                                                            absPoints = resultPoints;
                                                            remainSpecialPoints = specialPoints - absPoints * -1;
                                                        }
                                                        if (absPoints != 0)
                                                        {
                                                            isModify = true;
                                                            UpdatetMilitaryPoints(ref u, isIncrement ? SimplConstants.EDIT_TYPE_MP_INC : SimplConstants.EDIT_TYPE_MP_DEC, isIncrement ? absPoints : -absPoints, ref originalPoint, ref resultPoints);
                                                            MilitaryPoints_AdjustmentRecord marAdj = AddAdjustmentRecord(u.Id, now.Year, isIncrement, absPoints, SimplConstants.MP_TYPE_SPECIAL_CASE_NO_RETURN, SimplConstants.MP_TYPE_SPECIAL_CASE_NO_RETURN_DESC, currentUser.Id, now, originalPoint, resultPoints);
                                                            mparList.Add(marAdj);

                                                            SystemOperationLog solMPAdj = new SystemOperationLog
                                                            {
                                                                SystemType = 2,
                                                                UserId = currentUser.Id,
                                                                OperationType = OperationType.ADD,
                                                                FunctionId = FunctionConstants.USER_LIST,
                                                                OperationTable = DataBaseConstants.MILITARY_POINTS_ADJUSTMENT_RECORD,
                                                                OperationData = JsonConvert.SerializeObject(marAdj, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore }),
                                                                OperationDataCount = 1,
                                                                OperationBeforeContent = "",
                                                                OperationAfterContent = "",
                                                                UserIp = userIp,
                                                                OperationTime = DateTime.Now
                                                            };
                                                            logList.Add(solMPAdj);

                                                            _militaryPointsService.UpdateUserSpecialAdjustment(u.Id, remainSpecialPoints, currentUser.Id, adjList);
                                                            editDateStr += $"執行{now.Year - 1911}年度專案點數異動,{(isIncrement ? "還點" : "扣點")}{absPoints}點{(remainSpecialPoints == 0 ? "" : $",不足{Math.Abs(remainSpecialPoints)}點")}。";
                                                        }
                                                    }
                                                }
                                                #endregion


                                                returnNote += $"{sourceNote}";

                                                switch (u.MemberType.Value)
                                                {
                                                    case MemberTypeConstants.TYPE_VETERAN:
                                                        updateMembertype = MemberTypeConstants.TYPE_ACTIVE_DUTY_MILITARY;
                                                        break;
                                                    case MemberTypeConstants.TYPE_CADET_WITHDRAWN:
                                                        updateMembertype = MemberTypeConstants.TYPE_CADET;
                                                        break;
                                                    case MemberTypeConstants.TYPE_INSTRUCTOR_END:
                                                        updateMembertype = MemberTypeConstants.TYPE_INSTRUCTOR;
                                                        break;
                                                    default:
                                                        updateMembertype = u.MemberType.Value;
                                                        break;
                                                }
                                                u.IsDischargeDeductExecuted = null;
                                                u.MemberType = updateMembertype;
                                                u.IsCommissioning = !isEnlistmentEqualCommissioning;
                                                if (updateEnlistmentCommissioning)
                                                {
                                                    u.CommissioningDate = o.CommissioningDate;
                                                    u.EnlistmentDate = o.EnlistmentDate;
                                                }
                                                u.LatestUpdatedOn = DateTime.Now;
                                                if (userSub != null)
                                                {
                                                    userSub.MemberType = updateMembertype;
                                                }
                                                #region 更新userPointsSummary
                                                if (ups == null)
                                                {
                                                    _MilitaryPointsAdjustmentRecordRepository.SaveChanges();
                                                    ups = await _userPointsSummaryService.UpdateUserPointSummary(ups, currDateTime, u, resultPoints, currentUser.Id, new DateTime(currDateTime.Year, 12, 31, 23, 59, 59));
                                                    _userPointsSummaryRepository.Add(ups);
                                                }
                                                else if(ups != null && isModify)
                                                {
                                                    while (!_userPointsSummaryService.CheckVersion(ups))
                                                    {
                                                        ups = _userPointsSummaryService.GetById(ups.Id);
                                                    }
                                                    ups.ValidTo = new DateTime(currDateTime.Year, 12, 31, 23, 59, 59);
                                                    ups.LatestUpdatedOn = now;
                                                    ups.LatestUpdatedById = currentUser.Id;
                                                    ups.AvailablePoints = resultPoints;
                                                    ups.ModificationPoints += modifyPoints;
                                                    ups.IssuedPoints += diffPoint;
                                                    ups.SpecialPoints += absPoints * (isIncrement ? 1 : -1);
                                                }
                                                _userPointsSummaryRepository.SaveChanges();
                                                #endregion
                                            }
                                            else
                                            {
                                                // 查無發放點數紀錄 => 更新註記且無法歸還點數，回傳註記，需手動處理
                                                returnNote += $"{editDateStr}依據[{file.FileName}]檔案要求(原因:{(!string.IsNullOrEmpty(o.Note.Trim()) ? o.Note : "退伍日期異動")}";
                                                returnNote += $",但因帳號無發點紀錄,無點數返還";
                                            }
                                            returnNote += $")。更改人編號:{currentUser.Id},姓名:{currentUser.FullName}。";
                                            o.Comment = returnNote;

                                            #region 寫入備註紀錄
                                            UserRemark remark = SetUserRemark(u.Id, returnNote, SimplConstants.EDIT_TYPE_RETIRE_DESC, currentUser.Id, now);
                                            _userRemarkRepository.Add(remark);

                                            // 系統操作紀錄
                                            SystemOperationLog solremark1 = new SystemOperationLog
                                            {
                                                SystemType = 2,
                                                UserId = currentUser.Id,
                                                OperationType = OperationType.ADD,
                                                FunctionId = FunctionConstants.USER_LIST,
                                                OperationTable = DataBaseConstants.CORE_USERREMARK,
                                                OperationData = JsonConvert.SerializeObject(remark, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore }),
                                                OperationDataCount = 1,
                                                OperationBeforeContent = "",
                                                OperationAfterContent = "",
                                                UserIp = userIp,
                                                OperationTime = DateTime.Now
                                            };
                                            logList.Add(solremark1);
                                            #endregion
                                        }
                                        else
                                        {
                                            // 帳號已註銷，僅異動退伍日期
                                            editNote += $"{editDateStr}依據[{file.FileName}]檔案要求(原因:{(!string.IsNullOrEmpty(o.Note.Trim()) ? o.Note : "退伍日期異動")}";
                                            editNote += $",但因使用者帳號已註銷,僅更新為現役軍人)。更改人編號:{currentUser.Id},姓名:{currentUser.FullName}。";
                                            //u.DeviceToken += editNote;
                                            u.MemberType = 1;
                                            u.IsDischargeDeductExecuted = null;
                                            u.LatestUpdatedOn = DateTime.Now;
                                            o.Comment = editNote;
                                            if (userSub != null)
                                            {
                                                userSub.MemberType = 1;
                                            }

                                            #region 寫入備註紀錄
                                            UserRemark remark = SetUserRemark(u.Id, editNote, SimplConstants.EDIT_TYPE_RETIRE_DESC, currentUser.Id, now);
                                            _userRemarkRepository.Add(remark);

                                            // 系統操作紀錄
                                            SystemOperationLog solremark1 = new SystemOperationLog
                                            {
                                                SystemType = 2,
                                                UserId = currentUser.Id,
                                                OperationType = OperationType.ADD,
                                                FunctionId = FunctionConstants.USER_LIST,
                                                OperationTable = DataBaseConstants.CORE_USERREMARK,
                                                OperationData = JsonConvert.SerializeObject(remark, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore }),
                                                OperationDataCount = 1,
                                                OperationBeforeContent = "",
                                                OperationAfterContent = "",
                                                UserIp = userIp,
                                                OperationTime = DateTime.Now
                                            };
                                            logList.Add(solremark1);
                                            #endregion

                                        }
                                    }
                                    else
                                    {
                                        // 未註冊退伍人員取消退伍日期需將會員身分改為現役軍人
                                        switch (u.MemberType.Value)
                                        {
                                            case MemberTypeConstants.TYPE_VETERAN:
                                                updateMembertype = MemberTypeConstants.TYPE_ACTIVE_DUTY_MILITARY;
                                                break;
                                            case MemberTypeConstants.TYPE_CADET_WITHDRAWN:
                                                updateMembertype = MemberTypeConstants.TYPE_CADET;
                                                break;
                                            case MemberTypeConstants.TYPE_INSTRUCTOR_END:
                                                updateMembertype = MemberTypeConstants.TYPE_INSTRUCTOR;
                                                break;
                                            default:
                                                updateMembertype = u.MemberType.Value;
                                                break;
                                        }
                                        editNote += $"{editDateStr}依據[{file.FileName}]檔案要求(原因:{(!string.IsNullOrEmpty(o.Note.Trim()) ? o.Note : "退伍日期異動")}";
                                        editNote += $",因使用者尚未註冊,僅更新為{(memberTypeDict.ContainsKey(updateMembertype) ? memberTypeDict[updateMembertype] : "")})。更改人編號:{currentUser.Id},姓名:{currentUser.FullName}。";
                                        u.IsDischargeDeductExecuted = null;
                                        u.MemberType = updateMembertype;
                                        u.IsCommissioning = !isEnlistmentEqualCommissioning;
                                        u.LatestUpdatedOn = DateTime.Now;
                                        o.Comment = editNote;
                                        if (userSub != null)
                                        {
                                            userSub.MemberType = updateMembertype;
                                        }
                                        #region 寫入備註紀錄
                                        UserRemark remark = SetUserRemark(u.Id, editNote, SimplConstants.EDIT_TYPE_RETIRE_DESC, currentUser.Id, now);
                                        _userRemarkRepository.Add(remark);

                                        // 系統操作紀錄
                                        SystemOperationLog solremark1 = new SystemOperationLog
                                        {
                                            SystemType = 2,
                                            UserId = currentUser.Id,
                                            OperationType = OperationType.ADD,
                                            FunctionId = FunctionConstants.USER_LIST,
                                            OperationTable = DataBaseConstants.CORE_USERREMARK,
                                            OperationData = JsonConvert.SerializeObject(remark, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore }),
                                            OperationDataCount = 1,
                                            OperationBeforeContent = "",
                                            OperationAfterContent = "",
                                            UserIp = userIp,
                                            OperationTime = DateTime.Now
                                        };
                                        logList.Add(solremark1);
                                        #endregion
                                    }
                                    if (updateDischargeTime)
                                    {
                                        u.DischargeTime = null;
                                    }
                                    if (updateDischargeTime && u.IsInstructor)
                                    {
                                        u.DischargeTime = o.DischargeTime;
                                    }
                                    else
                                    {
                                        u.DischargeTime = null;
                                    }
                                }

                            }
                            else
                            {
                                o.IsManual = true;
                                o.Comment = $"使用者非退伍軍人/軍校生(退學)/教育部教官(專案結束)";
                            }


                            #endregion 取消退伍日
                        }

                        // 更新異動點數紀錄的upsId
                        if(ups != null && mparList.Count > 0)
                        {
                            mparList.ForEach(x => x.UserPointsSummaryId = ups.Id);
                        }
                    }
                }

                data.Add(SimplConstants.IMPORT_ID, entityUserImportId);
                _userImportDetailRepo.AddRange(userImportDetailList);
                await _userImportDetailRepo.SaveChangesAsync();
                await _MilitaryPointsAdjustmentRecordRepository.SaveChangesAsync();
                await _userRepository.SaveChangesAsync();
                _logger.LogInformation($"{execDesc}確認點，預計發送通知共 {militaryNoticeList.Count()}筆");
                MilitaryNotice(militaryNoticeList);
                _logger.LogInformation($"{execDesc}確認點，寫入發送通知共 {militaryNoticeList.Count()}筆");

                _logger.LogInformation($"{execDesc}確認點，結果:{JsonConvert.SerializeObject(logList, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
                if (logList.Count() != 0)
                {
                    _apiLogServiceRepository.AddOperationLogByList(logList);
                }
                transaction.Commit();
                #endregion

                _logger.LogInformation($"{execDesc}結束，資料寫入DB結束時間:{DateTime.Now}，結果:{JsonConvert.SerializeObject(data, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
                return Result.Ok(data);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"{execDesc}失敗，發生異常");
                return Result.Fail<Dictionary<string, long>>($"{execDesc}失敗，發生異常");
            }
        }

        /// <summary>
        /// 產生匯入異動使用者結果檔案
        /// </summary>
        public IWorkbook GetImportEditExcelResult(long userImportId)
        {
            IWorkbook workbook = new XSSFWorkbook();
            ISheet sheet = workbook.CreateSheet("帳號清冊");

            #region Style
            // Font
            IFont font = workbook.CreateFont();
            font.FontHeightInPoints = 14;
            font.FontName = "標楷體";
            // FontBold
            IFont fontBold = workbook.CreateFont();
            fontBold.IsBold = true;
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
            #endregion Style

            IRow row;
            ICell cell;
            int rowIndex = default;

            #region Title
            row = sheet.CreateRow(rowIndex++);
            int col = 0;
            var titleDict = new Dictionary<int, string> {
                { col, "項次" }, { ++col, "會員身分別"}, { ++col, "官兵個人代碼" }, {++col, "入伍日期" }, { ++col, "任官日期" }, { ++col, "志願役士兵生效日" }, { ++col, "志願役士官生效日" },
                { ++col, "志願役軍官生效日" }, { ++col, "退伍日期"}, { ++col, "異動狀態" }, { ++col, "備註" }, { ++col, "需人工作業" }, { ++col, "異動說明" }
            };
            foreach (KeyValuePair<int, string> dict in titleDict)
            {
                cell = row.CreateCell(dict.Key);
                cell.SetCellValue(dict.Value);
                cell.CellStyle = styleTitle;
            }

            #endregion Title

            #region Data

            Dictionary<int, string> propValueDict;
            List<int> styleCenterKeyList = new() { 0, 2, 3, 4, 5, 6, 9 };
            foreach (UserImportDetail o in _userImportDetailRepo.Query().Where(r => r.UserImportId == userImportId).ToList())
            {
                col = 0;
                propValueDict = new() {
                   { col, (o.ItemNo ?? string.Empty) },
                    { ++col, (o.MilitaryNumber ?? string.Empty) },
                    { ++col, (o.MemberType.ToString() ?? string.Empty) },
                    { ++col, (o.CommissioningDate.FormatTwDate(string.Empty, true)) },
                    { ++col, (o.EnlistmentDate.FormatTwDate(string.Empty, true)) },
                    { ++col, (o.SoldierDate.FormatTwDate(string.Empty, true)) },
                    { ++col, (o.SergeantDate.FormatTwDate(string.Empty, true)) },
                    { ++col, (o.OfficerDate.FormatTwDate(string.Empty, true)) },
                    { ++col, (o.DischargeTime.FormatTwDate(string.Empty, true)) },
                    { ++col, o.DataStatus },
                    { ++col, o.Note },
                    { ++col, (o.IsManual ? "V" : string.Empty) },
                    { ++col, o.Comment }
                };
                row = sheet.CreateRow(rowIndex++);
                foreach (KeyValuePair<int, string> dict in propValueDict)
                {
                    int key = dict.Key;
                    cell = row.CreateCell(key);
                    cell.SetCellValue(dict.Value);
                    cell.CellStyle = (styleCenterKeyList.Contains(key) ? styleCenter : style);
                }
            }
            #endregion Data

            return workbook;
        }
        #endregion

        #region 匯入軍校生轉現役軍人
        /// <summary>
        /// 匯入軍校生轉現役軍人使用者檔案
        /// </summary>
        public async Task<Result<Dictionary<string, long>>> ImportChangeExcelAsync(IFormFile file)
        {
            string execDesc = "匯入軍校生轉現役軍人資料";
            _logger.LogInformation($"{execDesc}開始");

            if (file == null) { return Result.Fail<Dictionary<string, long>>("請選擇檔案"); }

            DateTime currDateTime = DateTime.Now;
            DateTime judgeTime = DateTime.Today;
            IWorkbook workbook;
            ISheet sheet;
            long entityUserImportId = default;
            try
            {
                workbook = await ExcelUtil.LoadAsync(file);
                sheet = workbook.GetSheetAt(0);
                if (sheet == null) { return Result.Fail<Dictionary<string, long>>("檔案內容格式錯誤"); }

                // Write file
                string rawFileName = file.FileName;
                string fileName = (Path.GetFileNameWithoutExtension(rawFileName) + "_" + currDateTime.ToString("yyyyMMddHHmmssfff") + Path.GetExtension(rawFileName));
                await _mediaService.SaveMediaAsync(file.OpenReadStream(), fileName, file.ContentType, "member-import");
                // Insert UserImport
                UserImport ui = new() { RawFileName = rawFileName, FileName = fileName };
                _userImportRepo.Add(ui);
                await _userImportRepo.SaveChangesAsync();
                entityUserImportId = ui.Id;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"{execDesc}失敗，檔案格式錯誤");
                return Result.Fail<Dictionary<string, long>>($"{execDesc}失敗，檔案格式錯誤");
            }

            List<UserImportDetail> userImportDetailList = new();
            try
            {
                List<int> dateTimeKey = new() { 3, 4, 5, 6, 7, 8 };
                List<int> intKey = new() { 2 };
                _logger.LogInformation($"{execDesc}確認點，分析資料開始時間:{DateTime.Now}");
                #region 資料分析
                Regex re = new Regex(@"^[A-Za-z0-9]+$");
                DateTime currNextDate = currDateTime.Date.AddDays(1);
                int col = 0;
                Dictionary<int, string> columnDict = new() {
                    { col, "項次" }, { ++col, "官兵個人代碼" }, { ++col, "會員身分別" }, { ++col, "入伍日期" }, { ++col, "任官日期" }, { ++col, "志願役士兵生效日" }, { ++col, "志願役士官生效日" }, { ++col, "志願役軍官生效日" }, { ++col, "退伍日期" },{ ++col, "異動狀態" }, { ++col, "備註" }
                };
                col = 0;
                Dictionary<int, string> jsonDict = new() {
                    { col, "ItemNo" }, { ++col, "MilitaryNumber" }, { ++col, "MemberType" }, { ++col, "EnlistmentDate" }, { ++col, "CommissioningDate" }, { ++col, "SoldierDate" }, { ++col, "SergeantDate" }, { ++col, "OfficerDate" }, { ++col, "DischargeTime" }, { ++col, "DataStatus" }, { ++col, "Note" }
                };

                IRow rowTitle = sheet.GetRow(0);
                for (int i = 1; i <= sheet.LastRowNum; ++i)
                {
                    Dictionary<string, object> objDict = new();
                    List<string> incorrectDateTimeList = new();
                    List<string> incorrectIntList = new();
                    IRow row = sheet.GetRow(i);

                    #region Excel row data 轉成 Dictionary
                    for (int j = 0; j < row.LastCellNum; ++j)
                    {
                        if (!columnDict.ContainsKey(j)) { continue; }

                        DateTime? dt = default;
                        int? num = default;
                        ICell cell = row.GetCell(j);
                        string propName = jsonDict[j];
                        switch (cell.CellType)
                        {
                            case CellType.Blank:
                            case CellType.String:
                                string str = cell.StringCellValue.Trim();
                                //_logger.LogInformation($"{execDesc}確認點，str:{str}");
                                if (dateTimeKey.Contains(j))
                                {
                                    if (!string.IsNullOrEmpty(str) && !string.Equals("0", str))
                                    {
                                        dt = str.ParseTwDateTime("yMMdd");
                                        if (!dt.HasValue)
                                        {
                                            incorrectDateTimeList.Add(rowTitle.GetCell(j).StringCellValue);
                                        }
                                    }
                                    objDict.Add(propName, dt);

                                }
                                else if (intKey.Contains(j))
                                {
                                    if (!string.IsNullOrEmpty(str) && int.TryParse(str, out int parsedInt))
                                    {
                                        num = parsedInt;
                                    }
                                    else if (!string.IsNullOrEmpty(str))
                                    {
                                        incorrectIntList.Add(rowTitle.GetCell(j).StringCellValue);
                                    }
                                    objDict.Add(propName, num);
                                }
                                else
                                {
                                    objDict.Add(propName, str);
                                }
                                break;

                            case CellType.Numeric:
                                double numeric = cell.NumericCellValue;
                                //_logger.LogInformation($"{execDesc}確認點，num:{num}");
                                if (!dateTimeKey.Contains(j))
                                {
                                    objDict.Add(propName, (string.Equals("ItemNo", propName) || string.Equals("MemberType", propName)) ? numeric.ToString("F0") : numeric);
                                }
                                else
                                {
                                    if (DateUtil.IsCellDateFormatted(cell))
                                    {
                                        dt = cell.DateCellValue;
                                    }
                                    else if (numeric != 0)
                                    {
                                        dt = numeric.ToString().ParseTwDateTime("yMMdd");
                                        if (!dt.HasValue)
                                        {
                                            incorrectDateTimeList.Add(rowTitle.GetCell(j).StringCellValue);
                                        }
                                    }
                                    objDict.Add(propName, dt);
                                }
                                break;
                        }
                    }
                    #endregion
                    //_logger.LogInformation($"{execDesc}確認點，data:{JsonConvert.SerializeObject(objDict, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");

                    // Dictionary 轉成物件
                    UserImportDetail objImportDetail = JsonConvert.DeserializeObject<UserImportDetail>(JsonConvert.SerializeObject(objDict, Formatting.None));
                    List<string> errMsg = new List<string>();
                    User entityUser = GetByMilitaryNumber(objImportDetail.MilitaryNumber);
                    // 分析官兵個人代碼
                    if (string.IsNullOrEmpty(objImportDetail.MilitaryNumber))
                    {
                        errMsg.Add("官兵個人代碼必須有值");
                    }
                    else if (!re.IsMatch(objImportDetail.MilitaryNumber))
                    {
                        errMsg.Add("官兵個人代碼必須為純英數");
                    }
                    else if (userImportDetailList.Where(r => string.Equals(r.MilitaryNumber, objImportDetail.MilitaryNumber)).Any())
                    {
                        errMsg.Add("官兵個人代碼於檔案內已重複，此筆資料暫不異動，需人工處理");
                    }
                    else
                    {
                        if (entityUser == null)
                        {
                            errMsg.Add("官兵個人代碼不存在於系統中，無法異動資料");
                        }
                        else if (entityUser.RegistrationTime != null && entityUser.DeactivationTime != null)
                        {
                            errMsg.Add("官兵已註銷帳號，需手動異動資料");
                        }
                    }

                    // 分析身分別
                    if (!objImportDetail.MemberType.HasValue)
                    {
                        errMsg.Add("會員身分別必須有值");
                    }
                    else if (objImportDetail.MemberType.Value != entityUser.MemberType)
                    {
                        errMsg.Add("會員身分別與現有身分別不同");
                    }
                    else if (objImportDetail.MemberType.Value == entityUser.MemberType && entityUser.MemberType != MemberTypeConstants.TYPE_CADET)
                    {
                        errMsg.Add("會員身分別必須為軍校生");
                    }

                    // 分析異動資料狀態
                    if (string.IsNullOrEmpty(objImportDetail.DataStatus.Trim()) || !objImportDetail.DataStatus.Equals(SimplConstants.EDIT_TYPE_CHANGE, StringComparison.OrdinalIgnoreCase))
                    {
                        errMsg.Add($"異動狀態欄位填寫不正確，請輸入正確對應值(身分轉變:{SimplConstants.EDIT_TYPE_CHANGE})");
                    }

                    // 若資料須異動，要判斷日期是否有值
                    if (objImportDetail.DataStatus != null && objImportDetail.DataStatus.Equals(SimplConstants.EDIT_TYPE_CHANGE, StringComparison.OrdinalIgnoreCase))
                    {
                        // 分析日期是否有空
                        if (incorrectDateTimeList.Any())
                        {
                            errMsg.Add(string.Join("、", incorrectDateTimeList.ToArray()) + "等日期欄位格式錯誤");
                        }

                        // 分析入伍日期
                        if (!objImportDetail.EnlistmentDate.HasValue)
                        {
                            errMsg.Add("入伍日期必須有值");
                        }

                        // 分析任官日期
                        if (!objImportDetail.CommissioningDate.HasValue)
                        {
                            errMsg.Add("任官日期必須有值");
                        }

                        // 判斷入伍日期是否相等任官日期
                        if (objImportDetail.EnlistmentDate.HasValue && objImportDetail.CommissioningDate.HasValue)
                        {
                            bool isEnlistmentEqualCommissioning = objImportDetail.EnlistmentDate.Value == objImportDetail.CommissioningDate.Value;
                            objImportDetail.IsCommissioning = !isEnlistmentEqualCommissioning;
                            if (isEnlistmentEqualCommissioning)
                            {
                                errMsg.Add("匯入資料的入伍日與任官日相同，不能異動點數，此筆資料無法異動");
                            }
                            else
                            {
                                objImportDetail.CommissioningConfirmDate = objImportDetail.CommissioningDate;
                            }
                        }
                    }

                    // 判斷是否有錯誤訊息，若有責標記手動處理
                    if (errMsg.Any())
                    {
                        objImportDetail.Comment = string.Join("；", errMsg.ToArray());
                        objImportDetail.IsManual = true;
                    }
                    userImportDetailList.Add(objImportDetail);
                }
                #endregion Anysis
                _logger.LogInformation($"{execDesc}確認點，分析資料結束時間:{DateTime.Now}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"{execDesc}失敗，資料解析異常，請確認匯入檔案是否與範例檔案格式相同");
                return Result.Fail<Dictionary<string, long>>($"{execDesc}失敗，資料解析異常，請確認匯入檔案是否與範例檔案格式相同");
            }

            try
            {
                _logger.LogInformation($"{execDesc}確認點，資料寫入DB開始時間:{DateTime.Now}");
                #region 資料寫入DB
                using var transaction = _context.Database.BeginTransaction();
                Dictionary<string, long> data = new()
                {
                    { SimplConstants.IMPORT_TOTAL_COUNT, userImportDetailList.Count },
                    { SimplConstants.IMPORT_MANUAL_COUNT, userImportDetailList.Where(r => r.IsManual).Count() },
                    { SimplConstants.IMPORT_FAIL_COUNT, userImportDetailList.Where(r => !string.IsNullOrEmpty(r.Comment)).Count() },
                    { SimplConstants.IMPORT_REPEAT_COUNT, 0 },
                    { SimplConstants.IMPORT_ADD_COUNT, 0 },
                };
                //_logger.LogInformation($"{execDesc}確認點，data:{JsonConvert.SerializeObject(data, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
                bool execute = false;
                DateTime now = DateTime.Now;
                int rocYear = now.Year - 1911;

                // 系統操作紀錄所需變數
                var currentUser = await _workContext.GetCurrentUser(); //取得使用者的資料
                string userIp = _workContext.GetUserIp(); //取得使用者的IP

                // 系統操作紀錄暫存列表
                List<SystemOperationLog> logList = new List<SystemOperationLog>();
                List<MilitaryNoticeForm> militaryNoticeList = new List<MilitaryNoticeForm>();      //通知列表
                DateTime scheduledDate = DateTime.Now;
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
                var memberTypeDict = _systemValueRepository.Query().Where(x => x.Type == SimplConstants.MEMBERTYPE)
                .ToDictionary(
                    x => int.TryParse(x.Value, out int type) ? type : 0,
                    x => x.Name
                );
                foreach (UserImportDetail o in userImportDetailList)
                {
                    //_logger.LogInformation($"{execDesc}確認點，UserImportDetail:{JsonConvert.SerializeObject(o, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
                    if (userImportDetailList.Where(r => string.Equals(r.MilitaryNumber, o.MilitaryNumber)).Count() > 1)
                    {
                        o.IsManual = true;
                        if (o.Comment == null || !o.Comment.Contains("官兵個人代碼於檔案內已重複"))
                        {
                            o.Comment += $"{(string.IsNullOrEmpty(o.Comment) ? "" : "；")}官兵個人代碼於檔案內已重複，此筆資料暫不異動，需人工處理";
                        }
                    }
                    o.UserImportId = entityUserImportId;
                    if (o.IsManual) { continue; }

                    // 更新暫存Table
                    if (!execute)
                    {
                        UserImport entityUserImport = GetUserImport(entityUserImportId);
                        if (entityUserImport != null)
                        {
                            entityUserImport.ExecutedOn = DateTime.Now;
                            await _userImportRepo.SaveChangesAsync();
                            execute = true;
                        }
                    }

                    // InsertOrUpdate User
                    User u = GetByMilitaryNumber(o.MilitaryNumber);
                    if (u != null)
                    {
                        List<MilitaryPoints_AdjustmentRecord> cadetMparList = new List<MilitaryPoints_AdjustmentRecord>();
                        List<MilitaryPoints_AdjustmentRecord> activeMparList = new List<MilitaryPoints_AdjustmentRecord>();
                        UserSubData userSub = _userSubDataRepository.Query().FirstOrDefault(x => x.MilitaryNumber == u.MilitaryNumber);
                        UserPointsSummary ups = _userPointsSummaryService.GetByValid(u.Id, currDateTime);
                        UserPointsSummary activeUps = null;
                        string editNote = $"{rocYear}/{now.ToString("MM/dd")}:";
                        User oriU = u;
                        #region 系統操作紀錄參數
                        var operationData = new Dictionary<string, object>();
                        var beforeData = new Dictionary<string, object>();
                        var afterData = new Dictionary<string, object>();
                        operationData.Add("MilitaryNumber", oriU.MilitaryNumber);
                        beforeData.Add("MemberType", oriU.MemberType.HasValue ? oriU.MemberType.Value : 0);
                        beforeData.Add("IsCommissioning", oriU.IsCommissioning);
                        beforeData.Add("AvailableMilitaryPoints", oriU.AvailableMilitaryPoints);
                        beforeData.Add("IsPaused", oriU.IsPaused);
                        beforeData.Add("EnlistmentDate", oriU.EnlistmentDate);
                        beforeData.Add("CommissioningDate", oriU.CommissioningDate);
                        beforeData.Add("SoldierDate", oriU.SoldierDate);
                        beforeData.Add("SergeantDate", oriU.SergeantDate);
                        beforeData.Add("OfficerDate", oriU.OfficerDate);
                        beforeData.Add("DischargeTime", oriU.DischargeTime);
                        #endregion
                        if (o.DataStatus.Equals(SimplConstants.EDIT_TYPE_CHANGE, StringComparison.OrdinalIgnoreCase))
                        {
                            #region 資料異動
                            string editDateStr = "";
                            string sourceNote = $"依據[{file.FileName}]檔案要求(原因:{(!string.IsNullOrEmpty(o.Note.Trim()) ? o.Note : "資料異動需求")}";
                            bool updateEnlistmentDate = default;
                            bool updateCommissioningDate = default;
                            bool updateSoldierDate = default;
                            bool updateSergeantDate = default;
                            bool updateOfficerDate = default;
                            bool updateDischargeTime = default;
                            bool isRetire = default;
                            bool isIncrement = default;
                            int realGivePoints = default;
                            
                            User importUser = new User { Id = u.Id, MemberType = MemberTypeConstants.TYPE_ACTIVE_DUTY_MILITARY, EnlistmentDate = o.EnlistmentDate, CommissioningDate = o.CommissioningDate, SoldierDate = o.SoldierDate, SergeantDate = o.SergeantDate, OfficerDate = o.OfficerDate, MilitaryNumber = u.MilitaryNumber };
                            (realGivePoints, int verifySeniorityYear) = CalculateUserMilitaryPoints(importUser, now, memberTypePointsDict);
                            if(verifySeniorityYear >= 1)
                            {
                                o.IsManual = true;
                                o.Comment = $"軍校生轉現役軍人，任官年資必須小於1年";
                                continue;
                            }
                            int updateMembertype = u.MemberType.Value;

                            #region 入伍、任官、士兵任官、士官任官或軍官任官日異動文字
                            // 判斷是否需異動入伍日
                            if (o.EnlistmentDate != null && !o.EnlistmentDate.Equals(u.EnlistmentDate))
                            {
                                updateEnlistmentDate = true;
                                editDateStr += $"{(editDateStr.Length != 0 ? "," : "")}";
                                editDateStr += $"入伍日由{((DateTime)u.EnlistmentDate).Year - 1911}{(DateTime)u.EnlistmentDate:MMdd}更改為{((DateTime)o.EnlistmentDate).Year - 1911}{(DateTime)o.EnlistmentDate:MMdd}";
                            }

                            // 判斷是否需異動任官日
                            if (o.CommissioningDate != null && !o.CommissioningDate.Equals(u.CommissioningDate))
                            {
                                updateCommissioningDate = true;
                                editDateStr += $"{(editDateStr.Length != 0 ? "," : "")}";
                                editDateStr += $"任官日由{((DateTime)u.CommissioningDate).Year - 1911}{(DateTime)u.CommissioningDate:MMdd}更改為{((DateTime)o.CommissioningDate).Year - 1911}{(DateTime)o.CommissioningDate:MMdd}";
                            }

                            // 判斷是否需異動士兵任官日
                            if (!o.SoldierDate.Equals(u.SoldierDate))
                            {
                                updateSoldierDate = true;
                                editDateStr += $"{(editDateStr.Length != 0 ? "," : "")}";
                                editDateStr += $"士兵任官日由{(u.SoldierDate != null ? $"{((DateTime)u.SoldierDate).Year - 1911}{(DateTime)u.SoldierDate:MMdd}" : "null")}";
                                editDateStr += $"更改為{(o.SoldierDate != null ? $"{((DateTime)o.SoldierDate).Year - 1911}{(DateTime)o.SoldierDate:MMdd}" : "null")}";
                            }

                            // 判斷是否需異動士官任官日
                            if (!o.SergeantDate.Equals(u.SergeantDate))
                            {
                                updateSergeantDate = true;
                                editDateStr += $"{(editDateStr.Length != 0 ? "," : "")}";
                                editDateStr += $"士官任官日由{(u.SergeantDate != null ? $"{((DateTime)u.SergeantDate).Year - 1911}{(DateTime)u.SergeantDate:MMdd}" : "null")}";
                                editDateStr += $"更改為{(o.SergeantDate != null ? $"{((DateTime)o.SergeantDate).Year - 1911}{(DateTime)o.SergeantDate:MMdd}" : "null")}";
                            }

                            // 判斷是否需異動軍官任官日
                            if (!o.OfficerDate.Equals(u.OfficerDate))
                            {
                                updateOfficerDate = true;
                                editDateStr += $"{(editDateStr.Length != 0 ? "," : "")}";
                                editDateStr += $"軍官任官日由{(u.OfficerDate != null ? $"{((DateTime)u.OfficerDate).Year - 1911}{(DateTime)u.OfficerDate:MMdd}" : "null")}";
                                editDateStr += $"更改為{(o.OfficerDate != null ? $"{((DateTime)o.OfficerDate).Year - 1911}{(DateTime)o.OfficerDate:MMdd}" : "null")}";
                            }

                            // 判斷是否需異動退伍日期
                            if (!o.DischargeTime.Equals(u.DischargeTime))
                            {
                                updateDischargeTime = true;
                                editDateStr += $"{(editDateStr.Length != 0 ? "," : "")}";
                                editDateStr += $"退伍日由{(u.DischargeTime != null ? $"{((DateTime)u.DischargeTime).Year - 1911}{(DateTime)u.DischargeTime:MMdd}" : "null")}";
                                editDateStr += $"更改為{(o.DischargeTime != null ? $"{((DateTime)o.DischargeTime).Year - 1911}{(DateTime)o.DischargeTime:MMdd}" : "null")}";
                                if (o.DischargeTime < judgeTime) { isRetire = true; }
                            }
                            #endregion

                            // 判斷是否為現役軍人、軍校生、教育部教官
                            if (u.MemberType.Value == MemberTypeConstants.TYPE_CADET)
                            {
                                // 帳號是否已註冊
                                if (u.RegistrationTime != null)
                                {
                                    // 帳號是否已註銷
                                    if (u.DeactivationTime == null)
                                    {
                                        int originalPoint = (int)u.AvailableMilitaryPoints;
                                        int modifyPoints = 0, resultPoints = default, returnPoint = default, absPoints = default, diffPoint = default;
                                        // 軍校生返還點數
                                        if (u.IsPaused)
                                        {
                                            // 查詢非14(復官點數歸還)與17(專案暫停點數)點數異動紀錄
                                            List<MilitaryPoints_AdjustmentRecord> marList = _MilitaryPointsAdjustmentRecordRepository.Query()
                                                .Where(item => item.CustomerNo.Equals(u.Id.ToString()) && !item.AdjustmentSource.Equals(SimplConstants.MP_TYPE_REINSTATED_GIVE.ToString()) && !item.AdjustmentSource.Equals(SimplConstants.MP_TYPE_PAUSE_TO_ZERO.ToString()))
                                                .ToList();
                                            #region 返還各年度點數
                                            if (marList != null && marList.Count() != 0)
                                            {
                                                // 用點數的年度計算
                                                var pointsByYear = marList
                                                    .GroupBy(m => m.PointsYear)
                                                    .Select(group => new
                                                    {
                                                        Year = group.Key,
                                                        TotalPoints = group.Sum(m => m.AdjustmentPoints * (m.IsAdd ? 1 : -1))
                                                    })
                                                    .ToList();

                                                foreach (var pby in pointsByYear)
                                                {
                                                    returnPoint = pby.TotalPoints;
                                                    resultPoints = u.AvailableMilitaryPoints ?? 0;
                                                    if (pby.Year != currDateTime.Year)
                                                    {
                                                        // 非今年度點數異動 先歸還再收回
                                                        _logger.LogInformation($"{execDesc}確認點，{pby.Year}年返還點數:{returnPoint}");

                                                        if (returnPoint > 0)
                                                        {
                                                            resultPoints = originalPoint + returnPoint;
                                                            // 歸還點數
                                                            MilitaryPoints_AdjustmentRecord marReinstated = AddAdjustmentRecord(u.Id, pby.Year, true, returnPoint, SimplConstants.MP_TYPE_REINSTATED_GIVE, SimplConstants.MP_TYPE_REINSTATED_GIVE_DESC, currentUser.Id, now, originalPoint, resultPoints);
                                                            // 收回點數
                                                            MilitaryPoints_AdjustmentRecord marClean = AddAdjustmentRecord(u.Id, pby.Year, false, returnPoint, SimplConstants.MP_TYPE_YEAR_CLEAN, SimplConstants.MP_TYPE_YEAR_CLEAN_DESC, currentUser.Id, now, resultPoints, originalPoint);

                                                            editDateStr += $"返還{pby.Year - 1911}年凍結點數:{returnPoint}點。";
                                                        }
                                                        else if (returnPoint < 0)
                                                        {
                                                            editDateStr += $"{pby.Year - 1911}年返還點數計算後小於0。";
                                                            o.IsManual = true;
                                                        }
                                                    }
                                                    else
                                                    {
                                                        _logger.LogInformation($"{execDesc}確認點，返還點數:{returnPoint}");

                                                        if (returnPoint >= 0)
                                                        {
                                                            modifyPoints += returnPoint;
                                                            UpdatetMilitaryPoints(ref u, SimplConstants.EDIT_TYPE_RETURN, returnPoint, ref originalPoint, ref resultPoints);
                                                            // 歸還點數
                                                            MilitaryPoints_AdjustmentRecord marReinstated = AddAdjustmentRecord(u.Id, pby.Year, true, returnPoint, SimplConstants.MP_TYPE_REINSTATED_GIVE, SimplConstants.MP_TYPE_REINSTATED_GIVE_DESC, currentUser.Id, now, originalPoint, resultPoints);
                                                            cadetMparList.Add(marReinstated);
                                                            editDateStr += $"返還{pby.Year - 1911}年凍結點數:{returnPoint}點。";
                                                        }
                                                        else
                                                        {
                                                            // 點數計算後小於0 => 更新註記且無法歸還點數，回傳註記，需手動處理
                                                            editDateStr += $"{pby.Year - 1911}年返還點數計算後小於0。";
                                                            o.IsManual = true;
                                                        }
                                                    }
                                                }
                                            }

                                            #endregion 返還各年度點數
                                        }
                                        // 軍校生點數專案扣點
                                        MilitaryPoints_AdjustmentRecord specialDec = AddAdjustmentRecord(u.Id, now.Year, false, originalPoint, SimplConstants.MP_TYPE_SPECIAL_CASE_NO_RETURN, SimplConstants.MP_TYPE_SPECIAL_CASE_NO_RETURN_DESC, currentUser.Id, now, originalPoint, 0);
                                        cadetMparList.Add(specialDec);
                                        #region 更新userPointsSummary
                                        if (ups == null)
                                        {
                                            _MilitaryPointsAdjustmentRecordRepository.SaveChanges();
                                            ups = await _userPointsSummaryService.UpdateUserPointSummary(ups, currDateTime, u, resultPoints, currentUser.Id, currDateTime);
                                            _userPointsSummaryRepository.Add(ups);
                                        }
                                        else
                                        {
                                            while (!_userPointsSummaryService.CheckVersion(ups))
                                            {
                                                ups = _userPointsSummaryService.GetByValid(u.Id, currDateTime);
                                            }
                                            ups.ValidTo = currDateTime; 
                                            ups.LatestUpdatedOn = now;
                                            ups.LatestUpdatedById = currentUser.Id;
                                            ups.AvailablePoints = 0;
                                            ups.ModificationPoints += modifyPoints;
                                            ups.SpecialPoints -= originalPoint;
                                        }
                                        _userPointsSummaryRepository.SaveChanges();
                                        #endregion

                                        // 現役軍人專案發點
                                        MilitaryPoints_AdjustmentRecord specialInc = AddAdjustmentRecord(u.Id, now.Year, true, originalPoint, SimplConstants.MP_TYPE_SPECIAL_CASE_NO_RETURN, SimplConstants.MP_TYPE_SPECIAL_CASE_NO_RETURN_DESC, currentUser.Id, now, 0, originalPoint);
                                        activeMparList.Add(specialInc);
                                        modifyPoints = 0;
                                        activeUps = new UserPointsSummary
                                        {
                                            UserId = u.Id,
                                            MemberType = MemberTypeConstants.TYPE_ACTIVE_DUTY_MILITARY,
                                            ValidFrom = now,
                                            ValidTo = new DateTime(now.Year, 12, 31, 23, 59, 59),
                                            IssuedPoints = 0,
                                            RedeemedPoints = 0,
                                            ModificationPoints = 0,
                                            SpecialPoints = originalPoint,
                                            AvailablePoints = originalPoint,
                                            CreatedById = currentUser.Id,
                                            CreatedOn = now,
                                        };
                                        if (updateDischargeTime && isRetire)
                                        {
                                            isRetire = true;
                                            modifyPoints += originalPoint * -1;
                                            // 退伍收回點數
                                            UpdatetMilitaryPoints(ref u, SimplConstants.EDIT_TYPE_RETIRE, originalPoint, ref originalPoint, ref resultPoints);
                                            // 異動紀錄
                                            MilitaryPoints_AdjustmentRecord marRetire = AddAdjustmentRecord(u.Id, now.Year, false, originalPoint, SimplConstants.MP_TYPE_RETIRE_FREEZE, SimplConstants.MP_TYPE_RETIRE_FREEZE_DESC, currentUser.Id, now, originalPoint, resultPoints);
                                            activeMparList.Add(marRetire);
                                            editDateStr += $",凍結剩餘點數:{originalPoint}";
                                            editNote += $"{editDateStr}{(editDateStr.Equals("") ? "" : "。")}{sourceNote})。更改人編號:{currentUser.Id},姓名:{currentUser.FullName}。";
                                            o.Comment = editNote;
                                        }
                                        else
                                        {
                                            editNote += $"{editDateStr}{(editDateStr.Equals("") ? "" : "。")}{sourceNote})。更改人編號:{currentUser.Id},姓名:{currentUser.FullName}。";
                                            o.Comment = editNote;
                                        }

                                        #region 更新userPointsSummary
                                        activeUps.ModificationPoints += modifyPoints;
                                        activeUps.AvailablePoints = isRetire ? resultPoints : originalPoint;
                                        activeUps.LatestUpdatedOn = now;
                                        _userPointsSummaryRepository.Add(activeUps);
                                        _userPointsSummaryRepository.SaveChanges();
                                        #endregion
                                    }
                                    else
                                    {
                                        editNote += $"{editDateStr}{(editDateStr.Equals("") ? "" : "。")}";
                                        editNote += $"依據[{file.FileName}]檔案要求(原因:{(!string.IsNullOrEmpty(o.Note.Trim()) ? o.Note : "資料異動需求")}";
                                        editNote += $",但因使用者帳號已註銷,僅異動資料)。更改人編號:{currentUser.Id},姓名:{currentUser.FullName}。";
                                        o.IsManual = true;
                                        o.Comment = editNote;
                                    }
                                }
                                else
                                {
                                    editNote += $"{editDateStr}{(editDateStr.Equals("") ? "" : "。")}";
                                    editNote += $"依據[{file.FileName}]檔案要求(原因:{(!string.IsNullOrEmpty(o.Note.Trim()) ? o.Note : "資料異動需求")}";
                                    editNote += $",但因使用者尚未註冊無法補發點數,僅異動資料)。更改人編號:{currentUser.Id},姓名:{currentUser.FullName}。";
                                    u.IsCommissioning = true;
                                    o.IsManual = true;
                                    o.Comment = editNote;
                                }
                                #region 異動入伍、任官、士兵任官、士官任官或軍官任官日
                                // 判斷是否需異動入伍日
                                if (updateEnlistmentDate) { u.EnlistmentDate = o.EnlistmentDate; }
                                // 判斷是否需異動任官日
                                if (updateCommissioningDate) { u.CommissioningDate = o.CommissioningDate; }
                                // 判斷是否需異動士兵任官日
                                if (updateSoldierDate) { u.SoldierDate = o.SoldierDate; }
                                // 判斷是否需異動士官任官日
                                if (updateSergeantDate) { u.SergeantDate = o.SergeantDate; }
                                // 判斷是否需異動軍官任官日
                                if (updateOfficerDate) { u.OfficerDate = o.OfficerDate; }
                                // 判斷是否需要異動退伍日
                                if (updateDischargeTime) { u.DischargeTime = o.DischargeTime; }
                                // 判斷是否需要身分異動
                                // 變更身分
                                u.MemberType = isRetire ? MemberTypeConstants.TYPE_VETERAN : MemberTypeConstants.TYPE_ACTIVE_DUTY_MILITARY;
                                u.IsPaused = false;
                                if (userSub != null)
                                {
                                    userSub.MemberType = isRetire ? MemberTypeConstants.TYPE_VETERAN : MemberTypeConstants.TYPE_ACTIVE_DUTY_MILITARY;
                                }
                                if ( !u.IsPaused && u.CommissioningDate != u.EnlistmentDate && !isRetire)
                                {
                                    u.IsCommissioning = true;
                                }
                                else
                                {
                                    u.IsCommissioning = false;
                                }
                                #endregion

                            }
                            else
                            {
                                editNote += $"{editDateStr}{(editDateStr.Equals("") ? "" : "。")}";
                                editNote += $"依據[{file.FileName}]檔案要求(原因:{(!string.IsNullOrEmpty(o.Note.Trim()) ? o.Note : "資料異動需求")}";
                                editNote += $",但因使用者不為軍校生,無法異動資料)。更改人編號:{currentUser.Id},姓名:{currentUser.FullName}。";
                                o.IsManual = true;
                                o.Comment = editNote;
                            }

                            afterData.Add("IsCommissioning", u.IsCommissioning);
                            afterData.Add("AvailableMilitaryPoints", u.AvailableMilitaryPoints);
                            afterData.Add("EnlistmentDate", u.EnlistmentDate);
                            afterData.Add("CommissioningDate", u.CommissioningDate);
                            afterData.Add("SoldierDate", u.SoldierDate);
                            afterData.Add("SergeantDate", u.SergeantDate);
                            afterData.Add("OfficerDate", u.OfficerDate);
                            afterData.Add("DischargeTime", u.DischargeTime);
                            afterData.Add("MemberType", u.MemberType);
                            // 系統操作紀錄 - CoreUser
                            SystemOperationLog solUser = new SystemOperationLog
                            {
                                SystemType = 2,
                                UserId = currentUser.Id,
                                OperationType = OperationType.MODIFY,
                                FunctionId = FunctionConstants.USER_LIST,
                                OperationTable = DataBaseConstants.CORE_USER,
                                OperationData = JsonConvert.SerializeObject(operationData, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore }),
                                OperationDataCount = 1,
                                OperationBeforeContent = JsonConvert.SerializeObject(beforeData, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore }),
                                OperationAfterContent = JsonConvert.SerializeObject(afterData, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore }),
                                UserIp = userIp,
                                OperationTime = DateTime.Now
                            };
                            logList.Add(solUser);

                            #region 寫入備註
                            UserRemark remark = SetUserRemark(u.Id, editNote, SimplConstants.EDIT_TYPE_CHANGE_DESC, currentUser.Id, now);
                            _userRemarkRepository.Add(remark);

                            // 系統操作紀錄
                            SystemOperationLog solremark = new SystemOperationLog
                            {
                                SystemType = 2,
                                UserId = currentUser.Id,
                                OperationType = OperationType.ADD,
                                FunctionId = FunctionConstants.USER_LIST,
                                OperationTable = DataBaseConstants.CORE_USERREMARK,
                                OperationData = JsonConvert.SerializeObject(remark, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore }),
                                OperationDataCount = 1,
                                OperationBeforeContent = "",
                                OperationAfterContent = "",
                                UserIp = userIp,
                                OperationTime = DateTime.Now
                            };
                            logList.Add(solremark);
                            #endregion

                            #endregion
                        }

                        // 更新異動點數紀錄的upsId
                        if (ups != null && cadetMparList.Count > 0)
                        {
                            cadetMparList.ForEach(x => x.UserPointsSummaryId = ups.Id);
                        }
                        if (activeUps != null && activeMparList.Count > 0)
                        {
                            activeMparList.ForEach(x => x.UserPointsSummaryId = activeUps.Id);
                        }
                    }
                }

                data.Add(SimplConstants.IMPORT_ID, entityUserImportId);
                _userImportDetailRepo.AddRange(userImportDetailList);
                await _userImportDetailRepo.SaveChangesAsync();
                await _MilitaryPointsAdjustmentRecordRepository.SaveChangesAsync();
                await _userRepository.SaveChangesAsync();
                _logger.LogInformation($"{execDesc}確認點，預計發送通知共 {militaryNoticeList.Count()}筆");
                MilitaryNotice(militaryNoticeList);
                _logger.LogInformation($"{execDesc}確認點，寫入發送通知共 {militaryNoticeList.Count()}筆");

                _logger.LogInformation($"{execDesc}確認點，結果:{JsonConvert.SerializeObject(logList, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
                if (logList.Count() != 0)
                {
                    _apiLogServiceRepository.AddOperationLogByList(logList);
                }
                transaction.Commit();
                #endregion

                _logger.LogInformation($"{execDesc}結束，資料寫入DB結束時間:{DateTime.Now}，結果:{JsonConvert.SerializeObject(data, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
                return Result.Ok(data);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"{execDesc}失敗，發生異常");
                return Result.Fail<Dictionary<string, long>>($"{execDesc}失敗，發生異常");
            }
        }

        /// <summary>
        /// 產生匯入軍校生轉現役軍人使用者結果檔案
        /// </summary>
        public IWorkbook GetImportChangeExcelResult(long userImportId)
        {
            IWorkbook workbook = new XSSFWorkbook();
            ISheet sheet = workbook.CreateSheet("帳號清冊");

            #region Style
            // Font
            IFont font = workbook.CreateFont();
            font.FontHeightInPoints = 14;
            font.FontName = "標楷體";
            // FontBold
            IFont fontBold = workbook.CreateFont();
            fontBold.IsBold = true;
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
            #endregion Style

            IRow row;
            ICell cell;
            int rowIndex = default;

            #region Title
            row = sheet.CreateRow(rowIndex++);
            int col = 0;

            var titleDict = new Dictionary<int, string> {
                 { col, "項次" }, { ++col, "會員身分別"}, { ++col, "官兵個人代碼" }, {++col, "入伍日期" }, { ++col, "任官日期" }, { ++col, "志願役士兵生效日" }, { ++col, "志願役士官生效日" },
                { ++col, "志願役軍官生效日" }, { ++col, "退伍日期"}, { ++col, "異動狀態" }, { ++col, "備註" }, { ++col, "需人工作業" }, { ++col, "異動說明" }
            };
            foreach (KeyValuePair<int, string> dict in titleDict)
            {
                cell = row.CreateCell(dict.Key);
                cell.SetCellValue(dict.Value);
                cell.CellStyle = styleTitle;
            }

            #endregion Title

            #region Data

            Dictionary<int, string> propValueDict;
            List<int> styleCenterKeyList = new() { 0, 2, 3, 4, 5, 6, 7, 10 };
            foreach (UserImportDetail o in _userImportDetailRepo.Query().Where(r => r.UserImportId == userImportId).ToList())
            {
                col = 0;
                propValueDict = new() {
                    { col, (o.ItemNo ?? string.Empty) },
                    { ++col, (o.MilitaryNumber ?? string.Empty) },
                    { ++col, (o.MemberType.ToString() ?? string.Empty) },
                    { ++col, (o.CommissioningDate.FormatTwDate(string.Empty, true)) },
                    { ++col, (o.EnlistmentDate.FormatTwDate(string.Empty, true)) },
                    { ++col, (o.SoldierDate.FormatTwDate(string.Empty, true)) },
                    { ++col, (o.SergeantDate.FormatTwDate(string.Empty, true)) },
                    { ++col, (o.OfficerDate.FormatTwDate(string.Empty, true)) },
                    { ++col, (o.DischargeTime.FormatTwDate(string.Empty, true)) },
                    { ++col, o.DataStatus },
                    { ++col, o.Note },
                    { ++col, (o.IsManual ? "V" : string.Empty) },
                    { ++col, o.Comment }
                };
                row = sheet.CreateRow(rowIndex++);
                foreach (KeyValuePair<int, string> dict in propValueDict)
                {
                    int key = dict.Key;
                    cell = row.CreateCell(key);
                    cell.SetCellValue(dict.Value);
                    cell.CellStyle = (styleCenterKeyList.Contains(key) ? styleCenter : style);
                }
            }
            #endregion Data

            return workbook;
        }
        #endregion

        #region 匯入啟用停用VIP名單
        /// <summary>
        /// 匯入啟用停用VIP使用者檔案
        /// </summary>
        public async Task<Result<Dictionary<string, long>>> ImportVIPExcelAsync(IFormFile file)
        {
            string execDesc = "匯入啟用停用VIP會員資料";
            _logger.LogInformation($"{execDesc}開始");

            if (file == null) { return Result.Fail<Dictionary<string, long>>("請選擇檔案"); }

            DateTime currDateTime = DateTime.Now;
            IWorkbook workbook;
            ISheet sheet;
            long entityUserImportId = default;
            try
            {
                workbook = await ExcelUtil.LoadAsync(file);
                sheet = workbook.GetSheetAt(0);
                if (sheet == null) { return Result.Fail<Dictionary<string, long>>("檔案內容格式錯誤"); }

                // Write file
                string rawFileName = file.FileName;
                string fileName = (Path.GetFileNameWithoutExtension(rawFileName) + "_" + currDateTime.ToString("yyyyMMddHHmmssfff") + Path.GetExtension(rawFileName));
                await _mediaService.SaveMediaAsync(file.OpenReadStream(), fileName, file.ContentType, "member-import");
                // Insert UserImport
                UserImport ui = new() { RawFileName = rawFileName, FileName = fileName };
                _userImportRepo.Add(ui);
                await _userImportRepo.SaveChangesAsync();
                entityUserImportId = ui.Id;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"{execDesc}失敗，檔案格式錯誤");
                return Result.Fail<Dictionary<string, long>>($"{execDesc}失敗，檔案格式錯誤");
            }

            List<UserImportDetail> userImportDetailList = new();
            try
            {
                _logger.LogInformation($"{execDesc}確認點，分析資料開始時間:{DateTime.Now}");
                #region 資料分析
                Regex re = new Regex(@"^[A-Za-z0-9]+$");
                DateTime currNextDate = currDateTime.Date.AddDays(1);
                Dictionary<int, string> columnDict = new() {
                    { 0, "項次" }, { 1, "官兵個人代碼" }, { 2, "VIP狀態" }, { 3, "異動狀態" }
                };

                Dictionary<int, string> jsonDict = new() {
                    { 0, "ItemNo" }, { 1, "MilitaryNumber" }, { 2, "DataStatus" }, { 3, "Note" }
                };

                IRow rowTitle = sheet.GetRow(0);
                for (int i = 1; i <= sheet.LastRowNum; ++i)
                {
                    Dictionary<string, object> objDict = new();
                    IRow row = sheet.GetRow(i);

                    #region Excel row data 轉成 Dictionary
                    for (int j = 0; j < row.LastCellNum; ++j)
                    {
                        if (!columnDict.ContainsKey(j)) { continue; }

                        ICell cell = row.GetCell(j);
                        string propName = jsonDict[j];
                        switch (cell.CellType)
                        {
                            case CellType.Blank:
                            case CellType.String:
                                string str = cell.StringCellValue.Trim();
                                //_logger.LogInformation($"{execDesc}確認點，str:{str}");
                                objDict.Add(propName, str);
                                break;

                            case CellType.Numeric:
                                double num = cell.NumericCellValue;
                                //_logger.LogInformation($"{execDesc}確認點，num:{num}");
                                objDict.Add(propName, string.Equals("ItemNo", propName) ? num.ToString("F0") : num);
                                break;
                        }
                    }
                    #endregion
                    //_logger.LogInformation($"{execDesc}確認點，data:{JsonConvert.SerializeObject(objDict, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");

                    // Dictionary 轉成物件
                    UserImportDetail objImportDetail = JsonConvert.DeserializeObject<UserImportDetail>(JsonConvert.SerializeObject(objDict, Formatting.None));
                    List<string> errMsg = new List<string>();
                    User entityUser = GetByMilitaryNumber(objImportDetail.MilitaryNumber);
                    // 分析官兵個人代碼
                    if (string.IsNullOrEmpty(objImportDetail.MilitaryNumber))
                    {
                        errMsg.Add("官兵個人代碼必須有值");
                    }
                    else if (!re.IsMatch(objImportDetail.MilitaryNumber))
                    {
                        errMsg.Add("官兵個人代碼必須為純英數");
                    }
                    else if (userImportDetailList.Where(r => string.Equals(r.MilitaryNumber, objImportDetail.MilitaryNumber)).Any())
                    {
                        errMsg.Add("官兵個人代碼於檔案內已重複，此筆資料暫不異動，需人工處理");
                    }
                    else
                    {
                        if (entityUser == null)
                        {
                            errMsg.Add("官兵個人代碼不存在於系統中，無法異動資料");
                        }
                    }

                    // 分析異動資料狀態
                    if (string.IsNullOrEmpty(objImportDetail.DataStatus.Trim())
                        || !(objImportDetail.DataStatus.Equals(SimplConstants.EDIT_TYPE_VIP_ENABLE, StringComparison.OrdinalIgnoreCase)
                            || objImportDetail.DataStatus.Equals(SimplConstants.EDIT_TYPE_VIP_DISABLE, StringComparison.OrdinalIgnoreCase)))
                    {
                        errMsg.Add($"VIP狀態欄位填寫不正確，請輸入正確對應值(啟用VIP:{SimplConstants.EDIT_TYPE_VIP_ENABLE}或停用VIP:{SimplConstants.EDIT_TYPE_VIP_DISABLE})");
                    }

                    // 判斷是否有錯誤訊息，若有責標記手動處理
                    if (errMsg.Any())
                    {
                        objImportDetail.Comment = string.Join("；", errMsg.ToArray());
                        objImportDetail.IsManual = true;
                    }
                    userImportDetailList.Add(objImportDetail);
                }
                #endregion Anysis
                _logger.LogInformation($"{execDesc}確認點，分析資料結束時間:{DateTime.Now}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"{execDesc}失敗，資料解析異常，請確認匯入檔案是否與範例檔案格式相同");
                return Result.Fail<Dictionary<string, long>>($"{execDesc}失敗，資料解析異常，請確認匯入檔案是否與範例檔案格式相同");
            }

            try
            {
                _logger.LogInformation($"{execDesc}確認點，資料寫入DB開始時間:{DateTime.Now}");
                #region 資料寫入DB
                using var transaction = _context.Database.BeginTransaction();
                Dictionary<string, long> data = new()
                {
                    { SimplConstants.IMPORT_TOTAL_COUNT, userImportDetailList.Count },
                    { SimplConstants.IMPORT_MANUAL_COUNT, userImportDetailList.Where(r => r.IsManual).Count() },
                    { SimplConstants.IMPORT_FAIL_COUNT, userImportDetailList.Where(r => !string.IsNullOrEmpty(r.Comment)).Count() },
                    { SimplConstants.IMPORT_REPEAT_COUNT, 0 },
                    { SimplConstants.IMPORT_ADD_COUNT, 0 },
                };
                //_logger.LogInformation($"{execDesc}確認點，data:{JsonConvert.SerializeObject(data, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
                bool execute = false;
                DateTime now = DateTime.Now;
                int rocYear = now.Year - 1911;

                //系統操作紀錄所需變數
                var currentUser = await _workContext.GetCurrentUser(); //取得使用者的資料
                string userIp = _workContext.GetUserIp(); //取得使用者的IP

                // 系統操作紀錄暫存列表
                List<SystemOperationLog> logList = new List<SystemOperationLog>();
                DateTime judgeTime = DateTime.Today;

                foreach (UserImportDetail o in userImportDetailList)
                {
                    var beforeData = new Dictionary<string, object>();
                    var afterData = new Dictionary<string, object>();
                    var operationData = new Dictionary<string, object>();

                    //_logger.LogInformation($"{execDesc}確認點，UserImportDetail:{JsonConvert.SerializeObject(o, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
                    if (userImportDetailList.Where(r => string.Equals(r.MilitaryNumber, o.MilitaryNumber)).Count() > 1)
                    {
                        o.IsManual = true;
                        if (o.Comment == null || !o.Comment.Contains("官兵個人代碼於檔案內已重複"))
                        {
                            o.Comment += $"{(string.IsNullOrEmpty(o.Comment) ? "" : "；")}官兵個人代碼於檔案內已重複，此筆資料暫不異動，需人工處理";
                        }
                    }

                    o.UserImportId = entityUserImportId;
                    if (o.IsManual) { continue; }

                    // 更新暫存Table
                    if (!execute)
                    {
                        UserImport entityUserImport = GetUserImport(entityUserImportId);
                        if (entityUserImport != null)
                        {
                            entityUserImport.ExecutedOn = DateTime.Now;
                            await _userImportRepo.SaveChangesAsync();
                            execute = true;
                        }
                    }

                    // InsertOrUpdate User
                    User u = GetByMilitaryNumber(o.MilitaryNumber);
                    if (u != null)
                    {
                        User oriU = u;
                        operationData.Add("MilitaryNumber", oriU.MilitaryNumber);
                        beforeData.Add("IsVip", oriU.IsVip);
                        beforeData.Add("DeviceToken", oriU.DeviceToken);
                        #region 資料異動
                        if (!string.IsNullOrEmpty(o.DataStatus.Trim()))
                        {
                            string editNote = $"{rocYear}/{now.ToString("MM/dd")}:";
                            // 判斷是否需VIP狀態
                            string editVipStr = "";
                            if (!u.IsVip.Equals(o.DataStatus.Equals(SimplConstants.EDIT_TYPE_VIP_ENABLE, StringComparison.OrdinalIgnoreCase)))
                            {
                                editVipStr += $"是否為VIP由{u.IsVip}更改為{(o.DataStatus.Equals(SimplConstants.EDIT_TYPE_VIP_ENABLE, StringComparison.OrdinalIgnoreCase) ? "True" : "False")}。";
                                u.IsVip = o.DataStatus.Equals(SimplConstants.EDIT_TYPE_VIP_ENABLE, StringComparison.OrdinalIgnoreCase);
                            }

                            if (string.IsNullOrEmpty(editVipStr))
                            {
                                o.Comment = $"本次使用者資料未異動,異動紀錄:{(!string.IsNullOrEmpty(u.DeviceToken) ? u.DeviceToken : "無")}";
                            }
                            else
                            {
                                editNote += $"{editVipStr}依據[{file.FileName}]檔案要求(原因:{(!string.IsNullOrEmpty(o.Note.Trim()) ? o.Note : "人員VIP狀態異動")}";
                                editNote += $")。更改人編號:{currentUser.Id},姓名:{currentUser.FullName}。";
                                o.Comment = editNote;
                                afterData.Add("IsVip", u.IsVip);
                                afterData.Add("DeviceToken", u.DeviceToken);
                                // 系統操作紀錄 - CoreUser
                                SystemOperationLog solUser = new SystemOperationLog
                                {
                                    SystemType = 2,
                                    UserId = currentUser.Id,
                                    OperationType = OperationType.MODIFY,
                                    FunctionId = FunctionConstants.USER_LIST,
                                    OperationTable = DataBaseConstants.CORE_USER,
                                    OperationData = JsonConvert.SerializeObject(operationData, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore }),
                                    OperationDataCount = 1,
                                    OperationBeforeContent = JsonConvert.SerializeObject(beforeData, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore }),
                                    OperationAfterContent = JsonConvert.SerializeObject(afterData, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore }),
                                    UserIp = userIp,
                                    OperationTime = DateTime.Now
                                };
                                logList.Add(solUser);

                                #region 寫入備註紀錄
                                string type = o.DataStatus.Equals(SimplConstants.EDIT_TYPE_VIP_ENABLE, StringComparison.OrdinalIgnoreCase) ? SimplConstants.EDIT_TYPE_VIP_ENABLE_DESC : SimplConstants.EDIT_TYPE_VIP_DISABLE_DESC;
                                UserRemark remark = SetUserRemark(u.Id, editNote, type, currentUser.Id, now);
                                _userRemarkRepository.Add(remark);

                                SystemOperationLog solremark1 = new SystemOperationLog
                                {
                                    SystemType = 2,
                                    UserId = currentUser.Id,
                                    OperationType = OperationType.ADD,
                                    FunctionId = FunctionConstants.USER_LIST,
                                    OperationTable = DataBaseConstants.CORE_USERREMARK,
                                    OperationData = JsonConvert.SerializeObject(remark, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore }),
                                    OperationDataCount = 1,
                                    OperationBeforeContent = "",
                                    OperationAfterContent = "",
                                    UserIp = userIp,
                                    OperationTime = DateTime.Now
                                };
                                logList.Add(solremark1);
                                #endregion

                            }
                        }
                        else
                        {
                            o.IsManual = true;
                            o.Comment = $"VIP狀態欄位填寫不正確，請輸入正確對應值(啟用VIP:{SimplConstants.EDIT_TYPE_VIP_ENABLE}或停用VIP:{SimplConstants.EDIT_TYPE_VIP_DISABLE})";
                        }
                        #endregion
                    }
                }

                data.Add(SimplConstants.IMPORT_ID, entityUserImportId);
                _userImportDetailRepo.AddRange(userImportDetailList);
                await _userImportDetailRepo.SaveChangesAsync();
                await _userRepository.SaveChangesAsync();
                if (logList.Count() != 0)
                {
                    _apiLogServiceRepository.AddOperationLogByList(logList);
                }
                transaction.Commit();
                #endregion

                _logger.LogInformation($"{execDesc}結束，資料寫入DB結束時間:{DateTime.Now}，結果:{JsonConvert.SerializeObject(data, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
                return Result.Ok(data);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"{execDesc}失敗，發生異常");
                return Result.Fail<Dictionary<string, long>>($"{execDesc}失敗，發生異常");
            }
        }

        /// <summary>
        /// 產生匯入啟用停用VIP使用者結果檔案
        /// </summary>
        public IWorkbook GetImportVIPExcelResult(long userImportId)
        {
            string execDesc = "產生匯入啟用停用VIP使用者結果檔案";
            IWorkbook workbook = new XSSFWorkbook();
            ISheet sheet = workbook.CreateSheet("帳號清冊");

            #region Style
            // Font
            IFont font = workbook.CreateFont();
            font.FontHeightInPoints = 14;
            font.FontName = "標楷體";
            // FontBold
            IFont fontBold = workbook.CreateFont();
            fontBold.IsBold = true;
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
            #endregion Style

            IRow row;
            ICell cell;
            int rowIndex = default;

            #region Title
            row = sheet.CreateRow(rowIndex++);
            var titleDict = new Dictionary<int, string> {
                { 0, "項次" }, { 1, "官兵個人代碼" }, { 2, "VIP狀態" }, { 3, "異動狀態" }, { 4, "需人工作業" }, { 5, "異動說明" }
            };
            foreach (KeyValuePair<int, string> dict in titleDict)
            {
                cell = row.CreateCell(dict.Key);
                cell.SetCellValue(dict.Value);
                cell.CellStyle = styleTitle;
            }

            #endregion Title

            #region Data

            Dictionary<int, string> propValueDict;
            List<int> styleCenterKeyList = new() { 0 };
            foreach (UserImportDetail o in _userImportDetailRepo.Query().Where(r => r.UserImportId == userImportId).ToList())
            {
                //_logger.LogInformation($"{execDesc}確認點，UserImportDetail:{JsonConvert.SerializeObject(o, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
                propValueDict = new() {
                    { 0, (o.ItemNo ?? string.Empty) },
                    { 1, (o.MilitaryNumber ?? string.Empty) },
                    { 2, o.DataStatus },
                    { 3, o.Note },
                    { 4, (o.IsManual ? "V" : string.Empty) },
                    { 5, o.Comment }
                };
                row = sheet.CreateRow(rowIndex++);
                foreach (KeyValuePair<int, string> dict in propValueDict)
                {
                    int key = dict.Key;
                    cell = row.CreateCell(key);
                    cell.SetCellValue(dict.Value);
                    cell.CellStyle = (styleCenterKeyList.Contains(key) ? styleCenter : style);
                }
            }
            #endregion Data

            return workbook;
        }
        #endregion

        #region 匯入專案點數異動名單
        /// <summary>
        /// 匯入專案點數異動使用者檔案
        /// </summary>
        public async Task<Result<Dictionary<string, long>>> ImportSpecialExcelAsync(IFormFile file)
        {
            string execDesc = "匯入專案點數異動會員資料";
            _logger.LogInformation($"{execDesc}開始");

            if (file == null) { return Result.Fail<Dictionary<string, long>>("請選擇檔案"); }

            DateTime currDateTime = DateTime.Now;
            int currentYear = DateTime.Now.Year - 1911;
            IWorkbook workbook;
            ISheet sheet;
            long entityUserImportId = default;
            try
            {
                workbook = await ExcelUtil.LoadAsync(file);
                sheet = workbook.GetSheetAt(0);
                if (sheet == null) { return Result.Fail<Dictionary<string, long>>("檔案內容格式錯誤"); }

                // Write file
                string rawFileName = file.FileName;
                string fileName = (Path.GetFileNameWithoutExtension(rawFileName) + "_" + currDateTime.ToString("yyyyMMddHHmmssfff") + Path.GetExtension(rawFileName));
                await _mediaService.SaveMediaAsync(file.OpenReadStream(), fileName, file.ContentType, "member-import");
                // Insert UserImport
                UserImport ui = new() { RawFileName = rawFileName, FileName = fileName };
                _userImportRepo.Add(ui);
                await _userImportRepo.SaveChangesAsync();
                entityUserImportId = ui.Id;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"{execDesc}失敗，檔案格式錯誤");
                return Result.Fail<Dictionary<string, long>>($"{execDesc}失敗，檔案格式錯誤");
            }

            List<UserImportDetail> userImportDetailList = new();
            try
            {
                _logger.LogInformation($"{execDesc}確認點，分析資料開始時間:{DateTime.Now}");
                #region 資料分析
                Regex re = new Regex(@"^[A-Za-z0-9]+$");
                DateTime currNextDate = currDateTime.Date.AddDays(1);
                Dictionary<int, string> columnDict = new() {
                    { 0, "項次" }, { 1, "官兵個人代碼" }, { 2, "異動年度"}, { 3, "異動點數"}, { 4, "異動狀態" }, { 5, "備註"}
                };

                Dictionary<int, string> jsonDict = new() {
                    { 0, "ItemNo" }, { 1, "MilitaryNumber" }, { 2, "PointsYear"}, { 3, "AdjustmentPoints" }, { 4, "DataStatus" }, { 5, "Note" }
                };
                List<int> intKey = new() { 2, 3 };

                IRow rowTitle = sheet.GetRow(0);
                for (int i = 1; i <= sheet.LastRowNum; ++i)
                {
                    Dictionary<string, object> objDict = new();
                    IRow row = sheet.GetRow(i);

                    #region Excel row data 轉成 Dictionary
                    for (int j = 0; j < row.LastCellNum; ++j)
                    {
                        if (!columnDict.ContainsKey(j)) { continue; }

                        ICell cell = row.GetCell(j);
                        string propName = jsonDict[j];
                        switch (cell.CellType)
                        {
                            case CellType.Blank:
                            case CellType.String:
                                string str = cell.StringCellValue.Trim();
                                if (intKey.Contains(j))
                                {
                                    if (Int32.TryParse(str, out int y))
                                    {
                                        objDict.Add(propName, y);
                                    }
                                    else
                                    {
                                        objDict.Add(propName, null);
                                    }
                                }
                                else
                                {
                                    objDict.Add(propName, str);
                                }
                                //_logger.LogInformation($"{execDesc}確認點，str:{str}");
                                break;

                            case CellType.Numeric:
                                double num = cell.NumericCellValue;
                                //_logger.LogInformation($"{execDesc}確認點，num:{num}");
                                if (intKey.Contains(j))
                                {
                                    objDict.Add(propName, (int)num);
                                }
                                else
                                {
                                    objDict.Add(propName, string.Equals("ItemNo", propName) ? num.ToString("F0") : num);
                                }

                                break;
                        }
                    }
                    #endregion
                    //_logger.LogInformation($"{execDesc}確認點，data:{JsonConvert.SerializeObject(objDict, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");

                    // Dictionary 轉成物件
                    UserImportDetail objImportDetail = JsonConvert.DeserializeObject<UserImportDetail>(JsonConvert.SerializeObject(objDict, Formatting.None));
                    List<string> errMsg = new List<string>();
                    User entityUser = GetByMilitaryNumber(objImportDetail.MilitaryNumber);
                    // 分析官兵個人代碼
                    if (string.IsNullOrEmpty(objImportDetail.MilitaryNumber))
                    {
                        errMsg.Add("官兵個人代碼必須有值");
                    }
                    else if (!re.IsMatch(objImportDetail.MilitaryNumber))
                    {
                        errMsg.Add("官兵個人代碼必須為純英數");
                    }
                    else if (userImportDetailList.Where(r => string.Equals(r.MilitaryNumber, objImportDetail.MilitaryNumber)).Any())
                    {
                        errMsg.Add("官兵個人代碼於檔案內已重複，此筆資料暫不異動，需人工處理");
                    }
                    else
                    {
                        if (entityUser == null)
                        {
                            errMsg.Add("官兵個人代碼不存在於系統中，無法異動資料");
                        }
                    }

                    if (objImportDetail.PointsYear.HasValue)
                    {
                        if (objImportDetail.PointsYear.Value < currentYear)
                        {
                            errMsg.Add($"異動年度不可早於今年({currentYear})");
                        }
                    }
                    else
                    {
                        errMsg.Add("異動年度必須為數字且有值");
                    }

                    if (objImportDetail.AdjustmentPoints.HasValue)
                    {
                        if (objImportDetail.AdjustmentPoints.Value <= 0)
                        {
                            errMsg.Add($"異動點數不可小於或等於0");
                        }
                    }
                    else
                    {
                        errMsg.Add("異動點數必須為數字且有值");
                    }

                    // 分析異動資料狀態
                    if (string.IsNullOrEmpty(objImportDetail.DataStatus.Trim())
                        || !(objImportDetail.DataStatus.Equals(SimplConstants.EDIT_TYPE_MP_INC, StringComparison.OrdinalIgnoreCase)
                            || objImportDetail.DataStatus.Equals(SimplConstants.EDIT_TYPE_MP_DEC, StringComparison.OrdinalIgnoreCase)))
                    {
                        errMsg.Add($"點數異動狀態欄位填寫不正確，請輸入正確對應值( 發點:{SimplConstants.EDIT_TYPE_MP_INC}或扣點:{SimplConstants.EDIT_TYPE_MP_DEC})");
                    }

                    // 判斷是否有錯誤訊息，若有責標記手動處理
                    if (errMsg.Any())
                    {
                        objImportDetail.Comment = string.Join("；", errMsg.ToArray());
                        objImportDetail.IsManual = true;
                    }
                    userImportDetailList.Add(objImportDetail);
                }
                #endregion Anysis
                _logger.LogInformation($"{execDesc}確認點，分析資料結束時間:{DateTime.Now}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"{execDesc}失敗，資料解析異常，請確認匯入檔案是否與範例檔案格式相同");
                return Result.Fail<Dictionary<string, long>>($"{execDesc}失敗，資料解析異常，請確認匯入檔案是否與範例檔案格式相同");
            }

            try
            {
                _logger.LogInformation($"{execDesc}確認點，資料寫入DB開始時間:{DateTime.Now}");
                #region 資料寫入DB
                using var transaction = _context.Database.BeginTransaction();
                Dictionary<string, long> data = new()
                {
                    { SimplConstants.IMPORT_TOTAL_COUNT, userImportDetailList.Count },
                    { SimplConstants.IMPORT_MANUAL_COUNT, userImportDetailList.Where(r => r.IsManual).Count() },
                    { SimplConstants.IMPORT_FAIL_COUNT, userImportDetailList.Where(r => !string.IsNullOrEmpty(r.Comment)).Count() },
                    { SimplConstants.IMPORT_REPEAT_COUNT, 0 },
                    { SimplConstants.IMPORT_ADD_COUNT, 0 },
                };
                //_logger.LogInformation($"{execDesc}確認點，data:{JsonConvert.SerializeObject(data, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
                bool execute = false;
                DateTime now = DateTime.Now;
                int rocYear = now.Year - 1911;

                //系統操作紀錄所需變數
                var currentUser = await _workContext.GetCurrentUser(); //取得使用者的資料
                string userIp = _workContext.GetUserIp(); //取得使用者的IP

                // 系統操作紀錄暫存列表
                List<SystemOperationLog> logList = new List<SystemOperationLog>();
                DateTime judgeTime = DateTime.Today;
                var systemValueCanUsemilitaryPointMemberTypeList = await _systemValueRepository.Query().FirstOrDefaultAsync(x => x.Type == SimplConstants.CAN_USE_MILITARY_POINT_MEMBER_TYPE_LIST);
                List<int> canUseMilitaryPointMemberList = systemValueCanUsemilitaryPointMemberTypeList != null
                    ? systemValueCanUsemilitaryPointMemberTypeList.Value.Split(',')
                        .Select(int.Parse)
                        .ToList()
                    : new List<int>();
                foreach (UserImportDetail o in userImportDetailList)
                {
                    var beforeData = new Dictionary<string, object>();
                    var afterData = new Dictionary<string, object>();
                    var operationData = new Dictionary<string, object>();
                    List<MilitaryPoints_AdjustmentRecord> mparList = new List<MilitaryPoints_AdjustmentRecord>();
                    //_logger.LogInformation($"{execDesc}確認點，UserImportDetail:{JsonConvert.SerializeObject(o, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
                    if (userImportDetailList.Where(r => string.Equals(r.MilitaryNumber, o.MilitaryNumber)).Count() > 1)
                    {
                        o.IsManual = true;
                        if (o.Comment == null || !o.Comment.Contains("官兵個人代碼於檔案內已重複"))
                        {
                            o.Comment += $"{(string.IsNullOrEmpty(o.Comment) ? "" : "；")}官兵個人代碼於檔案內已重複，此筆資料暫不異動，需人工處理";
                        }
                    }

                    o.UserImportId = entityUserImportId;
                    if (o.IsManual) { continue; }

                    // 更新暫存Table
                    if (!execute)
                    {
                        UserImport entityUserImport = GetUserImport(entityUserImportId);
                        if (entityUserImport != null)
                        {
                            entityUserImport.ExecutedOn = DateTime.Now;
                            await _userImportRepo.SaveChangesAsync();
                            execute = true;
                        }
                    }

                    // InsertOrUpdate User
                    User u = GetByMilitaryNumber(o.MilitaryNumber);
                    if (u != null)
                    {
                        User oriU = u;
                        var ups = _userPointsSummaryService.GetByValid(u.Id, currDateTime);
                        operationData.Add("MilitaryNumber", oriU.MilitaryNumber);
                        #region 資料異動
                        if (!string.IsNullOrEmpty(o.DataStatus.Trim()))
                        {
                            string editNote = $"{rocYear}/{now.ToString("MM/dd")}:";
                            int absPoints = 0, resultPoints = 0, originalPoint = 0;
                            bool pointsAdd = o.DataStatus.Equals(SimplConstants.EDIT_TYPE_MP_INC);
                            bool isIncrement = default;
                            string editStr = pointsAdd ? "還點" : "扣點";
                            beforeData.Add("AvailableMilitaryPoints", u.AvailableMilitaryPoints);
                            editNote += $"{o.PointsYear}年度專案點數異動,";
                            /*
                             * 1. 先判斷是否為現役軍人，不是現役軍人直接不做
                             * 2. 是現役軍人判斷是否註冊，沒有註冊不做，只寫進專案異動table
                             * 3. 有註冊判斷是否發點，不發點不做，只寫進專案異動table
                             * 4. 發點，判斷是否為今年的異動，非今年不做，只寫進專案異動table
                             * 5. 今年度異動，若為扣點(用19做)，看點數是否足夠，不夠扣點則扣到0，記錄扣多少、剩餘多少未扣
                             * 6. 若為加點，用19做並寫進專案異動table
                             */
                            if (canUseMilitaryPointMemberList.Contains(u.MemberType.Value))
                            {
                                // 專案異動紀錄
                                MilitaryPoints_SpecialAdjustment mpsadj = new MilitaryPoints_SpecialAdjustment
                                {
                                    UserId = u.Id,
                                    PointsYear = o.PointsYear.Value + 1911,
                                    IsAdd = pointsAdd,
                                    AdjustmentPoints = o.AdjustmentPoints.Value,
                                    UsedPoints = 0,
                                    RemainPoints = o.AdjustmentPoints.Value,
                                    ExecuteStatus = SpecialAdjExecuteStatus.NOTEXECUTED,
                                    CreatedOn = now,
                                    CreatedById = currentUser.Id,
                                    LatestUpdatedOn = now,
                                    LatestUpdatedById = currentUser.Id
                                };
                                if (u.RegistrationTime != null)
                                {
                                    if (u.DeactivationTime == null)
                                    {
                                        if (u.IsCommissioning == true)
                                        {
                                            if (o.PointsYear == currentYear)
                                            {
                                                originalPoint = u.AvailableMilitaryPoints ?? 0;
                                                var specialAdjRecord = _militaryPointsSpecialAdjustmentRepository.Query()
                                                    .Where(x => x.UserId == u.Id && x.PointsYear == now.Year && x.ExecuteStatus != 2)
                                                    .OrderBy(x => x.CreatedOn).ToList();
                                                int a = specialAdjRecord.Sum(x => x.RemainPoints * (x.IsAdd ? 1 : -1));
                                                int b = mpsadj.RemainPoints * (mpsadj.IsAdd ? 1 : -1);
                                                var totalAdjPoints = a + b;
                                                isIncrement = totalAdjPoints >= 0;
                                                absPoints = Math.Abs(totalAdjPoints);
                                                int diff = 0;
                                                if (totalAdjPoints != 0)
                                                {
                                                    if (!isIncrement && originalPoint < absPoints)
                                                    {
                                                        diff = absPoints - originalPoint;
                                                        absPoints = originalPoint;
                                                        editNote += $"扣點{originalPoint}點,不足{diff}點";
                                                    }
                                                    else
                                                    {
                                                        editNote += isIncrement ? $"還點{absPoints}點" : $"統計後扣點{absPoints}點";
                                                    }
                                                    // 異動點數不為0才做
                                                    if (absPoints != 0)
                                                    {
                                                        UpdatetMilitaryPoints(ref u, isIncrement ? SimplConstants.EDIT_TYPE_MP_INC : SimplConstants.EDIT_TYPE_MP_DEC, isIncrement ? absPoints : -absPoints, ref originalPoint, ref resultPoints);
                                                        MilitaryPoints_AdjustmentRecord marAdj = AddAdjustmentRecord(u.Id, now.Year, isIncrement, absPoints, SimplConstants.MP_TYPE_SPECIAL_CASE_NO_RETURN, SimplConstants.MP_TYPE_SPECIAL_CASE_NO_RETURN_DESC, currentUser.Id, now, originalPoint, resultPoints);
                                                        mparList.Add(marAdj);

                                                        SystemOperationLog solMPAdj = new SystemOperationLog
                                                        {
                                                            SystemType = 2,
                                                            UserId = currentUser.Id,
                                                            OperationType = OperationType.ADD,
                                                            FunctionId = FunctionConstants.USER_LIST,
                                                            OperationTable = DataBaseConstants.MILITARY_POINTS_ADJUSTMENT_RECORD,
                                                            OperationData = JsonConvert.SerializeObject(marAdj, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore }),
                                                            OperationDataCount = 1,
                                                            OperationBeforeContent = "",
                                                            OperationAfterContent = "",
                                                            UserIp = userIp,
                                                            OperationTime = DateTime.Now
                                                        };
                                                        logList.Add(solMPAdj);
                                                    }
                                                }

                                                afterData.Add("AvailableMilitaryPoints", u.AvailableMilitaryPoints);

                                                int initialDeduction = Math.Min(diff, mpsadj.RemainPoints);
                                                mpsadj.RemainPoints = isIncrement || pointsAdd ? 0 : initialDeduction;
                                                mpsadj.UsedPoints = mpsadj.AdjustmentPoints - mpsadj.RemainPoints;
                                                mpsadj.ExecuteStatus = isIncrement || pointsAdd
                                                    ? SpecialAdjExecuteStatus.FINISH
                                                    : (mpsadj.RemainPoints == mpsadj.AdjustmentPoints ? SpecialAdjExecuteStatus.NOTEXECUTED : SpecialAdjExecuteStatus.EXECUTED);
                                                diff -= isIncrement || pointsAdd ? 0 : initialDeduction;

                                                specialAdjRecord.ForEach(x =>
                                                {
                                                    bool shouldFinish = isIncrement || x.IsAdd || diff <= 0;

                                                    if (!shouldFinish)
                                                    {
                                                        int deduction = Math.Min(diff, x.RemainPoints);
                                                        x.RemainPoints = deduction;
                                                        x.UsedPoints = x.AdjustmentPoints - x.RemainPoints;
                                                        x.ExecuteStatus = (x.RemainPoints == 0)
                                                                ? SpecialAdjExecuteStatus.FINISH
                                                                : (x.RemainPoints == x.AdjustmentPoints
                                                                    ? SpecialAdjExecuteStatus.NOTEXECUTED
                                                                    : SpecialAdjExecuteStatus.EXECUTED);

                                                        diff -= deduction;
                                                    }
                                                    else
                                                    {
                                                        x.UsedPoints = x.AdjustmentPoints;
                                                        x.RemainPoints = 0;
                                                        x.ExecuteStatus = SpecialAdjExecuteStatus.FINISH;
                                                    }
                                                    x.LatestUpdatedOn = now;
                                                    x.LatestUpdatedById = currentUser.Id;
                                                });
                                            }
                                            else
                                            {
                                                editNote += "因異動年度非今年,不執行點數異動";
                                            }
                                        }
                                        else
                                        {
                                            editNote += "因使用者是否發點為false,不執行點數異動";
                                        }
                                    }
                                    else
                                    {
                                        editNote += "因使用者帳號已註銷,不執行點數異動";
                                    }
                                }
                                else
                                {
                                    editNote += "因使用者尚未註冊,不執行點數異動";
                                }
                                _militaryPointsSpecialAdjustmentRepository.Add(mpsadj);

                                editNote += $"。依據[{file.FileName}]檔案要求(原因:{(!string.IsNullOrEmpty(o.Note.Trim()) ? o.Note : $"專案{editStr}")})。更改人編號:{currentUser.Id},姓名:{currentUser.FullName}。";
                                if (ups == null)
                                {
                                    _MilitaryPointsAdjustmentRecordRepository.SaveChanges();
                                    ups = await _userPointsSummaryService.UpdateUserPointSummary(ups, currDateTime, u, resultPoints, currentUser.Id, new DateTime(currDateTime.Year, 12, 31, 23, 59, 59));
                                    _userPointsSummaryRepository.Add(ups);
                                }
                                else
                                {
                                    while (!_userPointsSummaryService.CheckVersion(ups))
                                    {
                                        ups = _userPointsSummaryService.GetByValid(u.Id, currDateTime);
                                    }
                                    ups.LatestUpdatedOn = now;
                                    ups.LatestUpdatedById = currentUser.Id;
                                    ups.AvailablePoints = resultPoints;
                                    ups.SpecialPoints += absPoints * (isIncrement ? 1 : -1);
                                }
                                _userPointsSummaryRepository.SaveChanges();
                                #region 寫入備註紀錄
                                string type = o.DataStatus.Equals(SimplConstants.EDIT_TYPE_MP_INC, StringComparison.OrdinalIgnoreCase) ? SimplConstants.EDIT_TYPE_MP_INC_DESC : SimplConstants.EDIT_TYPE_MP_DEC_DESC;
                                UserRemark remark = SetUserRemark(u.Id, editNote, type, currentUser.Id, now);
                                _userRemarkRepository.Add(remark);

                                SystemOperationLog solremark1 = new SystemOperationLog
                                {
                                    SystemType = 2,
                                    UserId = currentUser.Id,
                                    OperationType = OperationType.ADD,
                                    FunctionId = FunctionConstants.USER_LIST,
                                    OperationTable = DataBaseConstants.CORE_USERREMARK,
                                    OperationData = JsonConvert.SerializeObject(remark, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore }),
                                    OperationDataCount = 1,
                                    OperationBeforeContent = "",
                                    OperationAfterContent = "",
                                    UserIp = userIp,
                                    OperationTime = DateTime.Now
                                };
                                logList.Add(solremark1);
                                #endregion
                            }
                            else
                            {
                                o.IsManual = true;
                                o.Comment = "使用者身分非現役軍人/軍校生/教育部教官，資料不異動";
                            }

                            // 系統操作紀錄 - CoreUser
                            SystemOperationLog solUser = new SystemOperationLog
                            {
                                SystemType = 2,
                                UserId = currentUser.Id,
                                OperationType = OperationType.MODIFY,
                                FunctionId = FunctionConstants.USER_LIST,
                                OperationTable = DataBaseConstants.CORE_USER,
                                OperationData = JsonConvert.SerializeObject(operationData, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore }),
                                OperationDataCount = 1,
                                OperationBeforeContent = JsonConvert.SerializeObject(beforeData, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore }),
                                OperationAfterContent = JsonConvert.SerializeObject(afterData, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore }),
                                UserIp = userIp,
                                OperationTime = DateTime.Now
                            };
                            logList.Add(solUser);
                        }
                        else
                        {
                            o.IsManual = true;
                            o.Comment = $"異動狀態欄位填寫不正確，請輸入正確對應值(專案扣點:{SimplConstants.EDIT_TYPE_MP_DEC}或專案還點:{SimplConstants.EDIT_TYPE_MP_INC})";
                        }
                        #endregion

                        if(ups!= null && mparList.Count > 0)
                        {
                            mparList.ForEach(x => x.UserPointsSummaryId = ups.Id);
                        }
                    }
                }
                
                data.Add(SimplConstants.IMPORT_ID, entityUserImportId);
                _userImportDetailRepo.AddRange(userImportDetailList);
                await _userImportDetailRepo.SaveChangesAsync();
                await _userRepository.SaveChangesAsync();
                if (logList.Count() != 0)
                {
                    _apiLogServiceRepository.AddOperationLogByList(logList);
                }
                transaction.Commit();
                #endregion

                _logger.LogInformation($"{execDesc}結束，資料寫入DB結束時間:{DateTime.Now}，結果:{JsonConvert.SerializeObject(data, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
                return Result.Ok(data);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"{execDesc}失敗，發生異常");
                return Result.Fail<Dictionary<string, long>>($"{execDesc}失敗，發生異常");
            }
        }

        /// <summary>
        /// 產生匯入專案點數異動結果檔案
        /// </summary>
        public IWorkbook GetImportSpecialExcelResult(long userImportId)
        {
            string execDesc = "產生匯入專案點數異動結果檔案";
            IWorkbook workbook = new XSSFWorkbook();
            ISheet sheet = workbook.CreateSheet("帳號清冊");

            #region Style
            // Font
            IFont font = workbook.CreateFont();
            font.FontHeightInPoints = 14;
            font.FontName = "標楷體";
            // FontBold
            IFont fontBold = workbook.CreateFont();
            fontBold.IsBold = true;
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
            #endregion Style

            IRow row;
            ICell cell;
            int rowIndex = default;

            #region Title
            row = sheet.CreateRow(rowIndex++);
            var titleDict = new Dictionary<int, string> {
                { 0, "項次" }, { 1, "官兵個人代碼" }, { 2, "點數異動狀態" }, { 3, "異動點數" }, { 4, "備註" },{ 5, "需人工作業" }, { 6, "異動說明" }
            };
            foreach (KeyValuePair<int, string> dict in titleDict)
            {
                cell = row.CreateCell(dict.Key);
                cell.SetCellValue(dict.Value);
                cell.CellStyle = styleTitle;
            }
            #endregion Title

            #region Data

            Dictionary<int, string> propValueDict;
            List<int> styleCenterKeyList = new() { 0 };
            foreach (UserImportDetail o in _userImportDetailRepo.Query().Where(r => r.UserImportId == userImportId).ToList())
            {
                //_logger.LogInformation($"{execDesc}確認點，UserImportDetail:{JsonConvert.SerializeObject(o, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
                propValueDict = new() {
                    { 0, (o.ItemNo ?? string.Empty) },
                    { 1, (o.MilitaryNumber ?? string.Empty) },
                    { 2, o.DataStatus },
                    { 3, o.AdjustmentPoints.ToString() ?? string.Empty },
                    { 4, o.Note },
                    { 5, (o.IsManual ? "V" : string.Empty) },
                    { 6, o.Comment }
                };
                row = sheet.CreateRow(rowIndex++);
                foreach (KeyValuePair<int, string> dict in propValueDict)
                {
                    int key = dict.Key;
                    cell = row.CreateCell(key);
                    cell.SetCellValue(dict.Value);
                    cell.CellStyle = (styleCenterKeyList.Contains(key) ? styleCenter : style);
                }
            }
            #endregion Data

            return workbook;
        }
        #endregion

        #region 匯出週報
        /// <summary>
        /// 匯出週報
        /// (未使用)
        /// </summary>
        //public IWorkbook GetExportWeekendReport()
        //{
        //    string execDesc = "匯出週報";
        //    IWorkbook workbook = new XSSFWorkbook();
        //    ISheet sheet = workbook.CreateSheet("總表");
        //    _logger.LogInformation($"{execDesc}開始");
        //    #region Style
        //    // Font
        //    IFont font = workbook.CreateFont();
        //    font.FontHeightInPoints = 12;
        //    font.FontName = "標楷體";
        //    // FontBold
        //    IFont fontBold = workbook.CreateFont();
        //    fontBold.IsBold = true;
        //    fontBold.FontHeightInPoints = 12;
        //    fontBold.FontName = "標楷體";
        //    // Border
        //    ICellStyle styleBorder = workbook.CreateCellStyle();
        //    styleBorder.BorderTop = BorderStyle.Thin;
        //    styleBorder.BorderRight = BorderStyle.Thin;
        //    styleBorder.BorderBottom = BorderStyle.Thin;
        //    styleBorder.BorderLeft = BorderStyle.Thin;
        //    // Style
        //    ICellStyle style = workbook.CreateCellStyle();
        //    style.CloneStyleFrom(styleBorder);
        //    style.SetFont(font);
        //    style.VerticalAlignment = VerticalAlignment.Center;
        //    // StyleTitle
        //    ICellStyle styleTitle = workbook.CreateCellStyle();
        //    styleTitle.CloneStyleFrom(style);
        //    styleTitle.SetFont(fontBold);
        //    styleTitle.Alignment = HorizontalAlignment.Center;
        //    // StyleCenter
        //    ICellStyle styleCenter = workbook.CreateCellStyle();
        //    styleCenter.CloneStyleFrom(style);
        //    styleCenter.Alignment = HorizontalAlignment.Center;
        //    #endregion Style

        //    IRow row;
        //    ICell cell;
        //    int rowIndex = default;

        //    #region Title
        //    row = sheet.CreateRow(rowIndex++);
        //    var titleDict = new Dictionary<int, string> {
        //        { 0, "官兵個人代碼" }, { 1, "應發點數" }, { 2, "實發點數" }, { 3, "已使用點數" }, { 4, "剩餘點數" }, { 5, "是否已註冊" }, { 6, "退伍日期" }
        //        , { 7, "身份" }, { 8, "退伍人員(Y/N)" }, { 9, "VVIP人員(Y/N)" }, { 10, "教育部教官(Y/N)" }
        //    };
        //    foreach (KeyValuePair<int, string> dict in titleDict)
        //    {
        //        cell = row.CreateCell(dict.Key);
        //        cell.SetCellValue(dict.Value);
        //        cell.CellStyle = styleTitle;
        //    }

        //    #endregion Title

        //    #region Data
        //    var currentDate = DateTime.Now.Date;
        //    Dictionary<int, string> propValueDict;
        //    List<int> styleCenterKeyList = new() { 1, 2, 3, 4, 6 };

        //    _logger.LogInformation($"{execDesc}確認點，開始處理人員資料");
        //    List<long> specialAccountId = new List<long>() { 2000, 2001, 2002, 2003 };
        //    var militaryList = _userRepository.Query().Where(x => x.MilitaryNumber != null && (specialAccountId.Contains(x.Id) || x.Id > 25000) && x.IsManualDeactivation != true).OrderBy(x => x.Id).ToList();
        //    foreach (User u in militaryList)
        //    {
        //        //_logger.LogInformation($"{execDesc}確認點，User:{JsonConvert.SerializeObject(u, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
        //        int shouldGivePoint = 0;    // 應發點數
        //        int realGivePoint = 0;      // 實發點數
        //        int usedPoint = 0;          // 已使用點數
        //        int remainPoint = (u.AvailableMilitaryPoints != null ? (int)u.AvailableMilitaryPoints : 0);        // 剩餘點數

        //        // 使用者不為軍眷，進入相關點數換算與發放點數紀錄查詢
        //        if (u.MemberType != null && (u.MemberType == 1 || u.MemberType == 2))
        //        {
        //            if (u.IsInstructor)
        //            {
        //                // 教官，固定應發發點3000
        //                shouldGivePoint = 3000;
        //            }
        //            else
        //            {
        //                // 非教官，不管是否發點，依據任官日計算年資，換算應發點數
        //                if (u.EnlistmentDate != null && u.CommissioningDate != null && u.EnlistmentDate.Value != u.CommissioningDate.Value)
        //                {
        //                    DateTime? seniorityDate = u.SoldierDate != null ? u.SoldierDate : (u.SergeantDate != null ? u.SergeantDate : (u.OfficerDate != null ? u.OfficerDate : u.CommissioningDate));
        //                    DateTime compareBasic = (u.DischargeTime != null && DateTime.Compare(currentDate, (DateTime)u.DischargeTime) > 0) ? (DateTime)u.DischargeTime : currentDate;
        //                    int verifySeniority = 0;
        //                    for (int y = 3; y > 0; y--)
        //                    {
        //                        var verifySeniorityDate = Convert.ToDateTime(seniorityDate).AddYears(y).Date;
        //                        if (DateTime.Compare(compareBasic, verifySeniorityDate) >= 0)
        //                        {
        //                            verifySeniority = y;
        //                            break;
        //                        }
        //                    }
        //                    shouldGivePoint = verifySeniority == 3 ? SimplConstants.MP_FULLY_THIRD_YEAR : (verifySeniority == 2 ? SimplConstants.MP_FULLY_SECOND_YEAR : (verifySeniority == 1 ? SimplConstants.MP_FULLY_FIRST_YEAR : 0));
        //                }
        //            }

        //            // 使用者有註冊，才有相關發點紀錄計算
        //            if (u.RegistrationTime != null)
        //            {
        //                // 判斷點數發放紀錄類型:計算年初核配(10), 任官滿年份(12) & 註冊核配(15)，累加為實發點數
        //                List<string> giveType = new List<string>() { SimplConstants.MP_TYPE_YEAR_GIVE, SimplConstants.MP_TYPE_MEET_SENIORITY, SimplConstants.MP_TYPE_REGISTER_GIVE };
        //                // 判斷點數發放紀錄類型:計算特殊處理(16), EC訂單(20), 退貨作業保留點數(29) & 門市POS(30)，累加為已使用點數
        //                List<string> usedType = new List<string>() { SimplConstants.MP_TYPE_SPECIAL_CASE, SimplConstants.MP_TYPE_EC_ORDER, SimplConstants.MP_TYPE_POS_RETURN_MINUS, SimplConstants.MP_TYPE_POS_ORDER };
        //                // 判斷點數發放紀錄類型:退伍凍結(13), 復官點數退還(14), 專案暫停點數(17)，累加為剩餘點數
        //                List<string> remainType = new List<string>() { SimplConstants.MP_TYPE_RETIRE_FREEZE, SimplConstants.MP_TYPE_REINSTATED_GIVE, SimplConstants.MP_TYPE_PAUSE_TO_ZERO, SimplConstants.MP_TYPE_RETURN_RETIRE_FREEZE };
        //                var mpRecords = _MilitaryPointsAdjustmentRecordRepository.Query().Where(mpr => mpr.CustomerNo.Equals(u.Id.ToString()) && mpr.PointsYear == currentDate.Year).ToList();
        //                foreach (MilitaryPoints_AdjustmentRecord mpr in mpRecords)
        //                {
        //                    if (giveType.Contains(mpr.AdjustmentSource))
        //                    {
        //                        realGivePoint += mpr.AdjustmentPoints * (mpr.IsAdd ? 1 : -1);
        //                    }
        //                    else if (usedType.Contains(mpr.AdjustmentSource))
        //                    {
        //                        usedPoint += mpr.AdjustmentPoints * (mpr.IsAdd ? -1 : 1);
        //                    }
        //                    else if (remainType.Contains(mpr.AdjustmentSource))
        //                    {
        //                        remainPoint += mpr.AdjustmentPoints * (mpr.IsAdd ? -1 : 1);
        //                    }
        //                }

        //                if (u.DischargeTime == null && realGivePoint > shouldGivePoint)
        //                {
        //                    int diffPoint = realGivePoint - shouldGivePoint;
        //                    realGivePoint = realGivePoint - diffPoint;
        //                    usedPoint = (usedPoint > shouldGivePoint) ? usedPoint - diffPoint : usedPoint;
        //                    remainPoint = (remainPoint > shouldGivePoint) ? remainPoint - diffPoint : remainPoint;
        //                }
        //            }
        //        }

        //        propValueDict = new()
        //        {
        //            { 0, u.MilitaryNumber ?? string.Empty },
        //            { 1, shouldGivePoint.ToString() },
        //            { 2, realGivePoint.ToString() },
        //            { 3, usedPoint.ToString() },
        //            { 4, remainPoint.ToString() },
        //            { 5, u.RegistrationTime != null ? "已註冊" : "未註冊" },
        //            { 6, u.DischargeTime != null ? ((DateTime)u.DischargeTime).ToString("yyyy/MM/dd") : "-" },
        //            { 7, u.MemberType != null ? ((int)u.MemberType == 1 ? "現役軍人" : ((int)u.MemberType == 2 ? "退伍/聘雇人員" : "軍眷")) : "軍眷" },
        //            { 8, u.DischargeTime != null ? (DateTime.Compare(currentDate, (DateTime)u.DischargeTime) > 0 ? "Y" : "N") : "N" },
        //            { 9, u.IsVip ? "Y" : "N" },
        //            { 10, u.IsInstructor ? "Y" : "N" }
        //        };
        //        //_logger.LogInformation($"{execDesc}確認點，user_id:{u.Id}. propValueDict:{JsonConvert.SerializeObject(propValueDict, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
        //        row = sheet.CreateRow(rowIndex++);
        //        foreach (KeyValuePair<int, string> dict in propValueDict)
        //        {
        //            int key = dict.Key;
        //            cell = row.CreateCell(key);
        //            cell.SetCellValue(dict.Value);
        //            cell.CellStyle = (styleCenterKeyList.Contains(key) ? styleCenter : style);
        //        }
        //    }
        //    #endregion Data
        //    _logger.LogInformation($"{execDesc}結束");
        //    return workbook;
        //}

        /// <summary>
        /// 匯出週報
        /// </summary>
        public IWorkbook GetExportWeekendReportNew(WeekendReport request)
        {
            string execDesc = "匯出週報";
            IWorkbook workbook = new XSSFWorkbook();
            ISheet sheet = workbook.CreateSheet("總表");
            _logger.LogInformation($"{execDesc}開始");
            #region Style
            // Font
            IFont font = workbook.CreateFont();
            font.FontHeightInPoints = 12;
            font.FontName = "標楷體";
            // FontBold
            IFont fontBold = workbook.CreateFont();
            fontBold.IsBold = true;
            fontBold.FontHeightInPoints = 12;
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
            #endregion Style

            IRow row;
            ICell cell;
            int rowIndex = default;

            #region Title
            row = sheet.CreateRow(rowIndex++);
            var titleDict = new Dictionary<int, string> {
                { 0, "官兵個人代碼" }, { 1, "應發點數" }, { 2, "實發點數" }, { 3, "已使用點數" }, { 4, "剩餘點數" }, { 5, "專案加/扣點" }, { 6, "是否已註冊" }, { 7, "退伍日期" }
                , { 8, "身份" }, { 9, "退伍人員(Y/N)" }, { 10, "VVIP人員(Y/N)" }, { 11, "教育部教官(Y/N)" }, { 12, "專案暫停(Y/N)" }
            };
            foreach (KeyValuePair<int, string> dict in titleDict)
            {
                cell = row.CreateCell(dict.Key);
                cell.SetCellValue(dict.Value);
                cell.CellStyle = styleTitle;
            }
            #endregion Title

            DateTime currentDate;
            bool isTewntyTwentyFour = request.Year == 2024;
            bool isThisYear = request.Year == DateTime.Now.Year;
            if (isThisYear)
            {
                currentDate = DateTime.Now.Date;
            }
            else
            {
                DateTime endOfYear = new DateTime(request.Year, 12, 31);
                currentDate = endOfYear.Date;
            }

            Dictionary<int, string> propValueDict;
            List<int> styleCenterKeyList = new() { 1, 2, 3, 4, 5, 7 };

            _logger.LogInformation($"{execDesc}確認點，開始處理人員資料");
            List<long> specialAccountId = new List<long>() { 2000, 2001, 2002, 2003 };
            var militaryList = _userRepository.Query().Where(x => x.MilitaryNumber != null && (specialAccountId.Contains(x.Id) || x.Id > 25000) && x.IsManualDeactivation != true).OrderBy(x => x.Id).ToList();
            // 身分
            var memberTypeDict = _systemValueRepository.Query().Where(x => x.Type == SimplConstants.MEMBERTYPE)
                .ToDictionary(
                    x => int.TryParse(x.Value, out int type) ? type : 0,
                    x => x.Name
                );
            // 身分年資點數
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
            var systemValue2 = _systemValueRepository.Query().FirstOrDefault(x => x.Type == SimplConstants.IS_MILITARY_MEMBER_TYPE_LIST);
            List<int> militaryMemberTypeList = systemValue2 != null ? systemValue2.Value.Split(',').Select(int.Parse).ToList() : new List<int>();
            // 判斷點數發放紀錄類型:計算年初核配(10), 任官滿年份(12) & 註冊核配(15),特殊處理(點數須補發)(16)，累加為實發點數
            List<string> giveType = new List<string>() { SimplConstants.MP_TYPE_YEAR_GIVE, SimplConstants.MP_TYPE_MEET_SENIORITY, SimplConstants.MP_TYPE_REGISTER_GIVE };
            // 判斷點數發放紀錄類型: EC訂單(20), 退貨作業保留點數(29) & 門市POS(30)，累加為已使用點數
            List<string> usedType = new List<string>() { SimplConstants.MP_TYPE_EC_ORDER, SimplConstants.MP_TYPE_POS_RETURN_MINUS, SimplConstants.MP_TYPE_POS_ORDER };
            // 判斷點數發放紀錄類型:退伍凍結(13), 返還退伍凍結(18), 復官點數退還(14), 專案暫停點數(17), 年末清零(11)，累加為剩餘點數
            List<string> remainType = new List<string>() { SimplConstants.MP_TYPE_RETIRE_FREEZE, SimplConstants.MP_TYPE_REINSTATED_GIVE, SimplConstants.MP_TYPE_PAUSE_TO_ZERO, SimplConstants.MP_TYPE_RETURN_RETIRE_FREEZE, SimplConstants.MP_TYPE_YEAR_CLEAN };
            Dictionary<long, List<UserPointsSummary>> upsList = new Dictionary<long, List<UserPointsSummary>>();
            if (isTewntyTwentyFour)
            {
                usedType.Add(SimplConstants.MP_TYPE_SPECIAL_CASE);
            }
            else
            {
                giveType.Add(SimplConstants.MP_TYPE_SPECIAL_CASE);

                upsList = _userPointsSummaryRepository.Query()
                .Where(x => x.ValidFrom.Year == currentDate.Year)
                .ToList()
                .OrderBy(x => x.Id)
                .GroupBy(x => x.UserId)
                .ToDictionary(g => g.Key, g => g.ToList());
            }
            foreach (User u in militaryList)
            {
                //_logger.LogInformation($"{execDesc}確認點，User:{JsonConvert.SerializeObject(u, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
                int shouldGivePoint = 0;    // 應發點數
                int realGivePoint = 0;      // 實發點數
                int usedPoint = 0;          // 已使用點數
                int specialPoint = 0;      // 專案扣點
                int remainPoint = isThisYear ? (u.AvailableMilitaryPoints != null ? (int)u.AvailableMilitaryPoints : 0) : 0;        // 剩餘點數
                int verifySeniority = 0; // 年資

                // 使用者不為軍眷，進入相關點數換算與發放點數紀錄查詢
                if (u.MemberType.HasValue && militaryMemberTypeList.Contains(u.MemberType.Value))
                {
                    if (u.MemberType == MemberTypeConstants.TYPE_INSTRUCTOR)
                    {
                        // 教官，固定應發發點
                        shouldGivePoint = memberTypePointsDict.TryGetValue(u.MemberType.ToString(), out var typeFive) && typeFive.TryGetValue(0, out int points) ? points : 0;
                    }
                    else
                    {
                        // 非教官，不管是否發點，依據任官日計算年資，換算應發點數
                        if (u.EnlistmentDate != null && u.CommissioningDate != null)
                        {
                            DateTime? seniorityDate;
                            DateTime compareBasic;
                            seniorityDate = u.MemberType.Value == MemberTypeConstants.TYPE_CADET ? u.CommissioningDate
                                : (u.SoldierDate != null ? u.SoldierDate : (u.SergeantDate != null ? u.SergeantDate : (u.OfficerDate != null ? u.OfficerDate : u.CommissioningDate)));
                            compareBasic = (u.DischargeTime != null && DateTime.Compare(currentDate, (DateTime)u.DischargeTime) > 0) ? (DateTime)u.DischargeTime : currentDate;
                            if (u.MemberType.HasValue && seniorityDate.HasValue && seniorityDate.Value > DateTime.MinValue && (u.CommissioningDate != u.EnlistmentDate || (u.CommissioningDate == u.EnlistmentDate && u.MemberType.Value == MemberTypeConstants.TYPE_CADET)))
                            {
                                (verifySeniority, shouldGivePoint) = _militaryPointsService.CaculateSeniorityYearAndPoints(u.MemberType.Value, seniorityDate.Value, compareBasic, memberTypePointsDict);
                            }
                        }
                    }
                    if (isTewntyTwentyFour)
                    {
                        // 使用者有註冊，才有相關發點紀錄計算
                        if (u.RegistrationTime != null)
                        {
                            var mpRecords = _MilitaryPointsAdjustmentRecordRepository.Query().Where(mpr => mpr.CustomerNo.Equals(u.Id.ToString()) && mpr.PointsYear == currentDate.Year).ToList();
                            foreach (MilitaryPoints_AdjustmentRecord mpr in mpRecords)
                            {
                                if (giveType.Contains(mpr.AdjustmentSource))
                                {
                                    realGivePoint += mpr.AdjustmentPoints * (mpr.IsAdd ? 1 : -1);
                                }
                                else if (usedType.Contains(mpr.AdjustmentSource))
                                {
                                    usedPoint += mpr.AdjustmentPoints * (mpr.IsAdd ? -1 : 1);
                                }
                                else if (remainType.Contains(mpr.AdjustmentSource))
                                {
                                    remainPoint += mpr.AdjustmentPoints * (mpr.IsAdd ? -1 : 1);
                                }
                                else if (SimplConstants.MP_TYPE_SPECIAL_CASE_NO_RETURN.Equals(mpr.AdjustmentSource))
                                {
                                    specialPoint += mpr.AdjustmentPoints * (mpr.IsAdd ? 1 : -1);
                                }
                            }

                            if (u.DischargeTime == null && realGivePoint > shouldGivePoint)
                            {
                                int diffPoint = realGivePoint - shouldGivePoint;
                                int tempRealGivePoint = realGivePoint - diffPoint;
                                int tempUsedPoint = (usedPoint > shouldGivePoint) ? usedPoint - diffPoint : usedPoint;
                                int tempRemainPoint = (remainPoint > shouldGivePoint) ? remainPoint - diffPoint : remainPoint;

                                if (tempUsedPoint >= 0)
                                {
                                    realGivePoint = tempRealGivePoint;
                                    usedPoint = tempUsedPoint;
                                    remainPoint = tempRemainPoint;
                                }
                            }
                        }

                        propValueDict = CreateDataDict(shouldGivePoint, realGivePoint, usedPoint, remainPoint, specialPoint, u,u.MemberType.Value, memberTypeDict, currentDate);
                        //_logger.LogInformation($"{execDesc}確認點，user_id:{u.Id}. propValueDict:{JsonConvert.SerializeObject(propValueDict, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
                        row = sheet.CreateRow(rowIndex++);
                        foreach (KeyValuePair<int, string> dict in propValueDict)
                        {
                            int key = dict.Key;
                            cell = row.CreateCell(key);
                            cell.SetCellValue(dict.Value);
                            cell.CellStyle = (styleCenterKeyList.Contains(key) ? styleCenter : style);
                        }
                    }
                    else
                    {
                        if (upsList.TryGetValue(u.Id, out var upsYear))
                        {
                            bool changeMemberType = false;
                            if (upsYear.Count > 1) { changeMemberType = true; }
                            int count = 1;
                            foreach (var ups in upsYear)
                            {
                                realGivePoint = ups.IssuedPoints;
                                usedPoint = Math.Abs(ups.RedeemedPoints+ups.ModificationPoints);
                                specialPoint = ups.SpecialPoints;
                                remainPoint = isThisYear ? (u.AvailableMilitaryPoints != null ? (int)u.AvailableMilitaryPoints : 0) : 0;
                                if (changeMemberType && count != upsYear.Count)
                                {
                                    remainPoint = 0;
                                }
                                
                                propValueDict = CreateDataDict(shouldGivePoint, realGivePoint, usedPoint, remainPoint, specialPoint, u, ups.MemberType,memberTypeDict, currentDate);
                                //_logger.LogInformation($"{execDesc}確認點，user_id:{u.Id}. propValueDict:{JsonConvert.SerializeObject(propValueDict, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
                                row = sheet.CreateRow(rowIndex++);
                                foreach (KeyValuePair<int, string> dict in propValueDict)
                                {
                                    int key = dict.Key;
                                    cell = row.CreateCell(key);
                                    cell.SetCellValue(dict.Value);
                                    cell.CellStyle = (styleCenterKeyList.Contains(key) ? styleCenter : style);
                                }
                                count++;
                            }
                        }
                        else
                        {
                            propValueDict = CreateDataDict(shouldGivePoint, realGivePoint, usedPoint, remainPoint, specialPoint, u, u.MemberType.Value, memberTypeDict, currentDate);
                            //_logger.LogInformation($"{execDesc}確認點，user_id:{u.Id}. propValueDict:{JsonConvert.SerializeObject(propValueDict, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
                            row = sheet.CreateRow(rowIndex++);
                            foreach (KeyValuePair<int, string> dict in propValueDict)
                            {
                                int key = dict.Key;
                                cell = row.CreateCell(key);
                                cell.SetCellValue(dict.Value);
                                cell.CellStyle = (styleCenterKeyList.Contains(key) ? styleCenter : style);
                            }
                        }
                    }
                }
                else
                {
                    propValueDict = CreateDataDict(shouldGivePoint, realGivePoint, usedPoint, remainPoint, specialPoint, u, u.MemberType.Value, memberTypeDict, currentDate);
                    //_logger.LogInformation($"{execDesc}確認點，user_id:{u.Id}. propValueDict:{JsonConvert.SerializeObject(propValueDict, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
                    row = sheet.CreateRow(rowIndex++);
                    foreach (KeyValuePair<int, string> dict in propValueDict)
                    {
                        int key = dict.Key;
                        cell = row.CreateCell(key);
                        cell.SetCellValue(dict.Value);
                        cell.CellStyle = (styleCenterKeyList.Contains(key) ? styleCenter : style);
                    }
                }
            }

            _logger.LogInformation($"{execDesc}結束");
            return workbook;
        }

        public IWorkbook GetExportWeekendReportNewVersion(WeekendReport request)
        {
            string execDesc = "匯出週報";
            IWorkbook workbook = new XSSFWorkbook();
            ISheet sheet = workbook.CreateSheet("總表");
            _logger.LogInformation($"{execDesc}開始");
            #region Style
            // Font
            IFont font = workbook.CreateFont();
            font.FontHeightInPoints = 12;
            font.FontName = "標楷體";
            // FontBold
            IFont fontBold = workbook.CreateFont();
            fontBold.IsBold = true;
            fontBold.FontHeightInPoints = 12;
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
            #endregion Style

            IRow row;
            ICell cell;
            int rowIndex = default;

            #region Title
            row = sheet.CreateRow(rowIndex++);
            var titleDict = new Dictionary<int, string> {
                { 0, "官兵個人代碼" }, { 1, "應發點數" }, { 2, "實發點數" }, { 3, "已使用點數" }, { 4, "剩餘點數" }, { 5, "專案加/扣點" }, { 6, "是否已註冊" }, { 7, "退伍日期" }
                , { 8, "持有點數類型" }, { 9, "身分現況" }, { 10, "VVIP人員(Y/N)" }, { 11, "專案暫停(Y/N)" }
            };
            foreach (KeyValuePair<int, string> dict in titleDict)
            {
                cell = row.CreateCell(dict.Key);
                cell.SetCellValue(dict.Value);
                cell.CellStyle = styleTitle;
            }
            #endregion Title

            DateTime currentDate;
            bool isTewntyTwentyFour = request.Year == 2024;
            bool isThisYear = request.Year == DateTime.Now.Year;
            if (isThisYear)
            {
                currentDate = DateTime.Now.Date;
            }
            else
            {
                DateTime endOfYear = new DateTime(request.Year, 12, 31);
                currentDate = endOfYear.Date;
            }

            Dictionary<int, string> propValueDict;
            List<int> styleCenterKeyList = new() { 1, 2, 3, 4, 5, 7 };

            _logger.LogInformation($"{execDesc}確認點，開始處理人員資料");
            List<long> specialAccountId = new List<long>() { 2000, 2001, 2002, 2003 };
            var militaryList = _userRepository.Query().Where(x => x.MilitaryNumber != null && (specialAccountId.Contains(x.Id) || x.Id > 25000) && x.IsManualDeactivation != true).OrderBy(x => x.Id).ToList();
            // 身分
            var memberTypeDict = _systemValueRepository.Query().Where(x => x.Type == SimplConstants.MEMBERTYPE)
                .ToDictionary(
                    x => int.TryParse(x.Value, out int type) ? type : 0,
                    x => x.Name
                );
            // 身分年資點數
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
            var systemValue2 = _systemValueRepository.Query().FirstOrDefault(x => x.Type == SimplConstants.IS_MILITARY_MEMBER_TYPE_LIST);
            List<int> militaryMemberTypeList = systemValue2 != null ? systemValue2.Value.Split(',').Select(int.Parse).ToList() : new List<int>();
            // 判斷點數發放紀錄類型:計算年初核配(10), 任官滿年份(12) & 註冊核配(15),特殊處理(點數須補發)(16)，累加為實發點數
            List<string> giveType = new List<string>() { SimplConstants.MP_TYPE_YEAR_GIVE, SimplConstants.MP_TYPE_MEET_SENIORITY, SimplConstants.MP_TYPE_REGISTER_GIVE };
            // 判斷點數發放紀錄類型: EC訂單(20), 退貨作業保留點數(29) & 門市POS(30)，累加為已使用點數
            List<string> usedType = new List<string>() { SimplConstants.MP_TYPE_EC_ORDER, SimplConstants.MP_TYPE_POS_RETURN_MINUS, SimplConstants.MP_TYPE_POS_ORDER };
            // 判斷點數發放紀錄類型:退伍凍結(13), 返還退伍凍結(18), 復官點數退還(14), 專案暫停點數(17), 年末清零(11)，累加為剩餘點數
            List<string> remainType = new List<string>() { SimplConstants.MP_TYPE_RETIRE_FREEZE, SimplConstants.MP_TYPE_REINSTATED_GIVE, SimplConstants.MP_TYPE_PAUSE_TO_ZERO, SimplConstants.MP_TYPE_RETURN_RETIRE_FREEZE, SimplConstants.MP_TYPE_YEAR_CLEAN };
            Dictionary<long, List<UserPointsSummary>> upsList = new Dictionary<long, List<UserPointsSummary>>();
            if (isTewntyTwentyFour)
            {
                usedType.Add(SimplConstants.MP_TYPE_SPECIAL_CASE);
            }
            else
            {
                giveType.Add(SimplConstants.MP_TYPE_SPECIAL_CASE);

                upsList = _userPointsSummaryRepository.Query()
                .Where(x => x.ValidFrom.Year == currentDate.Year)
                .ToList()
                .OrderBy(x => x.Id)
                .GroupBy(x => x.UserId)
                .ToDictionary(g => g.Key, g => g.ToList());
            }
            foreach (User u in militaryList)
            {
                //_logger.LogInformation($"{execDesc}確認點，User:{JsonConvert.SerializeObject(u, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
                int shouldGivePoint = 0;    // 應發點數
                int realGivePoint = 0;      // 實發點數
                int usedPoint = 0;          // 已使用點數
                int specialPoint = 0;      // 專案扣點
                int remainPoint = isThisYear ? (u.AvailableMilitaryPoints != null ? (int)u.AvailableMilitaryPoints : 0) : 0;        // 剩餘點數
                int verifySeniority = 0; // 年資

                // 使用者不為軍眷，進入相關點數換算與發放點數紀錄查詢
                if (u.MemberType.HasValue && militaryMemberTypeList.Contains(u.MemberType.Value))
                {
                    if (u.MemberType == MemberTypeConstants.TYPE_INSTRUCTOR)
                    {
                        // 教官，固定應發發點
                        shouldGivePoint = memberTypePointsDict.TryGetValue(u.MemberType.ToString(), out var typeFive) && typeFive.TryGetValue(0, out int points) ? points : 0;
                    }
                    else
                    {
                        // 非教官，不管是否發點，依據任官日計算年資，換算應發點數
                        if (u.EnlistmentDate != null && u.CommissioningDate != null)
                        {
                            DateTime? seniorityDate;
                            DateTime compareBasic;
                            seniorityDate = u.MemberType.Value == MemberTypeConstants.TYPE_CADET ? u.CommissioningDate
                                : (u.SoldierDate != null ? u.SoldierDate : (u.SergeantDate != null ? u.SergeantDate : (u.OfficerDate != null ? u.OfficerDate : u.CommissioningDate)));
                            compareBasic = (u.DischargeTime != null && DateTime.Compare(currentDate, (DateTime)u.DischargeTime) > 0) ? (DateTime)u.DischargeTime : currentDate;
                            if (u.MemberType.HasValue && seniorityDate.HasValue && seniorityDate.Value > DateTime.MinValue && (u.CommissioningDate != u.EnlistmentDate || (u.CommissioningDate == u.EnlistmentDate && u.MemberType.Value == MemberTypeConstants.TYPE_CADET)))
                            {
                                (verifySeniority, shouldGivePoint) = _militaryPointsService.CaculateSeniorityYearAndPoints(u.MemberType.Value, seniorityDate.Value, compareBasic, memberTypePointsDict);
                            }
                        }
                    }
                    if (isTewntyTwentyFour)
                    {
                        // 使用者有註冊，才有相關發點紀錄計算
                        if (u.RegistrationTime != null)
                        {
                            var mpRecords = _MilitaryPointsAdjustmentRecordRepository.Query().Where(mpr => mpr.CustomerNo.Equals(u.Id.ToString()) && mpr.PointsYear == currentDate.Year).ToList();
                            foreach (MilitaryPoints_AdjustmentRecord mpr in mpRecords)
                            {
                                if (giveType.Contains(mpr.AdjustmentSource))
                                {
                                    realGivePoint += mpr.AdjustmentPoints * (mpr.IsAdd ? 1 : -1);
                                }
                                else if (usedType.Contains(mpr.AdjustmentSource))
                                {
                                    usedPoint += mpr.AdjustmentPoints * (mpr.IsAdd ? -1 : 1);
                                }
                                else if (remainType.Contains(mpr.AdjustmentSource))
                                {
                                    remainPoint += mpr.AdjustmentPoints * (mpr.IsAdd ? -1 : 1);
                                }
                                else if (SimplConstants.MP_TYPE_SPECIAL_CASE_NO_RETURN.Equals(mpr.AdjustmentSource))
                                {
                                    specialPoint += mpr.AdjustmentPoints * (mpr.IsAdd ? 1 : -1);
                                }
                            }

                            if (u.DischargeTime == null && realGivePoint > shouldGivePoint)
                            {
                                int diffPoint = realGivePoint - shouldGivePoint;
                                int tempRealGivePoint = realGivePoint - diffPoint;
                                int tempUsedPoint = (usedPoint > shouldGivePoint) ? usedPoint - diffPoint : usedPoint;
                                int tempRemainPoint = (remainPoint > shouldGivePoint) ? remainPoint - diffPoint : remainPoint;

                                if (tempUsedPoint >= 0)
                                {
                                    realGivePoint = tempRealGivePoint;
                                    usedPoint = tempUsedPoint;
                                    remainPoint = tempRemainPoint;
                                }
                            }
                        }

                        propValueDict = CreateDataDictV(shouldGivePoint, realGivePoint, usedPoint, remainPoint, specialPoint, u, u.MemberType.Value, memberTypeDict, currentDate);
                        //_logger.LogInformation($"{execDesc}確認點，user_id:{u.Id}. propValueDict:{JsonConvert.SerializeObject(propValueDict, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
                        row = sheet.CreateRow(rowIndex++);
                        foreach (KeyValuePair<int, string> dict in propValueDict)
                        {
                            int key = dict.Key;
                            cell = row.CreateCell(key);
                            cell.SetCellValue(dict.Value);
                            cell.CellStyle = (styleCenterKeyList.Contains(key) ? styleCenter : style);
                        }
                    }
                    else
                    {
                        if (upsList.TryGetValue(u.Id, out var upsYear))
                        {
                            bool changeMemberType = false;
                            if (upsYear.Count > 1) { changeMemberType = true; }
                            int count = 1;
                            foreach (var ups in upsYear)
                            {
                                realGivePoint = ups.IssuedPoints;
                                usedPoint = Math.Abs(ups.RedeemedPoints + ups.ModificationPoints);
                                specialPoint = ups.SpecialPoints;
                                remainPoint = isThisYear ? (u.AvailableMilitaryPoints != null ? (int)u.AvailableMilitaryPoints : 0) : 0;
                                if (changeMemberType && count != upsYear.Count)
                                {
                                    remainPoint = 0;
                                }
                                propValueDict = CreateDataDictV(shouldGivePoint, realGivePoint, usedPoint, remainPoint, specialPoint, u, ups.MemberType, memberTypeDict, currentDate);
                                //_logger.LogInformation($"{execDesc}確認點，user_id:{u.Id}. propValueDict:{JsonConvert.SerializeObject(propValueDict, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
                                row = sheet.CreateRow(rowIndex++);
                                foreach (KeyValuePair<int, string> dict in propValueDict)
                                {
                                    int key = dict.Key;
                                    cell = row.CreateCell(key);
                                    cell.SetCellValue(dict.Value);
                                    cell.CellStyle = (styleCenterKeyList.Contains(key) ? styleCenter : style);
                                }
                                count++;
                            }
                        }
                        else
                        {
                            propValueDict = CreateDataDictV(shouldGivePoint, realGivePoint, usedPoint, remainPoint, specialPoint, u, null, memberTypeDict, currentDate);
                            //_logger.LogInformation($"{execDesc}確認點，user_id:{u.Id}. propValueDict:{JsonConvert.SerializeObject(propValueDict, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
                            row = sheet.CreateRow(rowIndex++);
                            foreach (KeyValuePair<int, string> dict in propValueDict)
                            {
                                int key = dict.Key;
                                cell = row.CreateCell(key);
                                cell.SetCellValue(dict.Value);
                                cell.CellStyle = (styleCenterKeyList.Contains(key) ? styleCenter : style);
                            }
                        }
                    }
                }
                else
                {
                    propValueDict = CreateDataDictV(shouldGivePoint, realGivePoint, usedPoint, remainPoint, specialPoint, u, null, memberTypeDict, currentDate);
                    //_logger.LogInformation($"{execDesc}確認點，user_id:{u.Id}. propValueDict:{JsonConvert.SerializeObject(propValueDict, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
                    row = sheet.CreateRow(rowIndex++);
                    foreach (KeyValuePair<int, string> dict in propValueDict)
                    {
                        int key = dict.Key;
                        cell = row.CreateCell(key);
                        cell.SetCellValue(dict.Value);
                        cell.CellStyle = (styleCenterKeyList.Contains(key) ? styleCenter : style);
                    }
                }
            }

            _logger.LogInformation($"{execDesc}結束");
            return workbook;
        }

        private Dictionary<int,string> CreateDataDict (int shouldGivePoint, int realGivePoint, int usedPoint, int remainPoint, int specialPoint, User u, int memberType, Dictionary<int, string> memberTypeDict, DateTime currentDate)
        {
            int p = 0;
            if ((memberType == 4 && u.MemberType.Value == 5) || (memberType == 1 && u.MemberType.Value == 2) || (memberType == 6 && u.MemberType.Value == 7))
            {
                memberType =  u.MemberType.Value;
            }
            
            Dictionary<int, string> propValueDict = new()
                {
                    { p, u.MilitaryNumber ?? string.Empty },
                    { ++p, shouldGivePoint.ToString() },
                    { ++p, realGivePoint.ToString() },
                    { ++p, usedPoint.ToString() },
                    { ++p, remainPoint.ToString() },
                    { ++p, specialPoint.ToString() },
                    { ++p, u.RegistrationTime != null ? "已註冊" : "未註冊" },
                    { ++p, u.DischargeTime != null ? ((DateTime)u.DischargeTime).ToString("yyyy/MM/dd") : "-" },
                    { ++p, memberTypeDict.TryGetValue(memberType, out var t )? t : "軍眷" },
                    { ++p, u.DischargeTime != null ? (DateTime.Compare(currentDate, (DateTime)u.DischargeTime) > 0 ? "Y" : "N") : "N" },
                    { ++p, u.IsVip ? "Y" : "N" },
                    { ++p, u.IsInstructor ? "Y" : "N" },
                    { ++p, u.IsPaused ? "Y" : "N"}
                };
            return propValueDict;
        }

        private Dictionary<int, string> CreateDataDictV(int shouldGivePoint, int realGivePoint, int usedPoint, int remainPoint, int specialPoint, User u, int? memberType, Dictionary<int, string> memberTypeDict, DateTime currentDate)
        {
            int p = 0;
            Dictionary<int, string> propValueDict = new()
                {
                    { p, u.MilitaryNumber ?? string.Empty },
                    { ++p, shouldGivePoint.ToString() },
                    { ++p, realGivePoint.ToString() },
                    { ++p, usedPoint.ToString() },
                    { ++p, remainPoint.ToString() },
                    { ++p, specialPoint.ToString() },
                    { ++p, u.RegistrationTime != null ? "已註冊" : "未註冊" },
                    { ++p, u.DischargeTime != null ? ((DateTime)u.DischargeTime).ToString("yyyy/MM/dd") : "-" },
                    { ++p, memberType.HasValue ? (memberTypeDict.TryGetValue(memberType.Value, out var t )? t : "") : "" },
                    { ++p, memberTypeDict.TryGetValue(u.MemberType.Value, out var m )? m : "軍眷" },
                    { ++p, u.IsVip ? "Y" : "N" },
                    { ++p, u.IsPaused ? "Y" : "N"}
                };
            return propValueDict;
        }
        #endregion

        #region 共用方法

        /// <summary>
        /// 依官士兵個人代碼查詢使用者
        /// </summary>
        private User GetByMilitaryNumber(string militaryNumber)
        {
            return _userRepository.Query().Where(r => !string.IsNullOrEmpty(r.MilitaryNumber) && string.Equals(r.MilitaryNumber, militaryNumber)).FirstOrDefault();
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
                    if (resultPoints < 0)
                    {
                        resultPoints = 0;
                    }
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

            DateTime? seniorityDate = u.MemberType.Value == MemberTypeConstants.TYPE_CADET ? u.CommissioningDate
                                : (u.SoldierDate != null ? u.SoldierDate : (u.SergeantDate != null ? u.SergeantDate : (u.OfficerDate != null ? u.OfficerDate : u.CommissioningDate)));
            (verifySeniorityYear, verifyMilitaryPoint) = _militaryPointsService.CaculateSeniorityYearAndPoints(u.MemberType.Value, seniorityDate.Value, now, typePointsDict);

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

        private MilitaryPoints_AdjustmentRecord AddAdjustmentRecord(long userId, int? year, bool isAdd, int adjPoints, string source, string memo, long currentUserId, DateTime now, int marOriginalPoints, int marResultPoints)
        {
            var mar = new MilitaryPoints_AdjustmentRecord
            {
                CustomerNo = userId.ToString(),
                PointsYear = year,
                AdjustmentTime = now,
                AdjustmentSource = source,
                IsAdd = isAdd,
                AdjustmentPoints = adjPoints,
                AdjustmentMemo = memo,
                LatestUpdatedById = currentUserId,
                LatestUpdatedOn = now,
                OriginalPoints = marOriginalPoints,
                ResultPoints = marResultPoints
            };
            _MilitaryPointsAdjustmentRecordRepository.Add(mar);
            return mar;
        }
    }
}
