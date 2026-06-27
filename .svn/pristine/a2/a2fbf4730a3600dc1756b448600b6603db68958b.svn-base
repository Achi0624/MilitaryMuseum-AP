using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SimplCommerce.Infrastructure.Data;
using SimplCommerce.Module.Core.Models;
using SimplCommerce.Module.Core.Services;
using SimplCommerce.Module.Member.Models;
using SimplCommerce.Module.Member.Services;
using Microsoft.AspNetCore.Authorization;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using Newtonsoft.Json;
using NPOI.POIFS.Crypt.Dsig;
using SimplCommerce.Infrastructure;
using SimplCommerce.Module.Member.Areas.Member.ViewModels;

namespace SimplCommerce.Module.Member.Areas.Member.Controllers
{
    [Area("Member")]
    [Route("api/bgApi/member")]
    public class MemberApiController : Controller
    {
        private readonly IRecaptchaService _recaptchaService;
        private readonly IMemberService _memberService;
        private readonly IEmailSender _iEmailSender;
        private readonly IRepository<User> _userRepository;
        private readonly IRepository<UserAddress> _userAddressRepository;
        private readonly IRepository<UserClothingSize> _userClothingSizeRepository;
        private readonly IRepository<UserExClothingSize> _userExClothingSizeRepository;
        private readonly IRepository<MilitaryPoints_AdjustmentRecord> _adjustmentRecordRepository;
        private readonly UserManager<User> _userManager;
        private readonly ILogger _logger;
        private readonly IRepository<PhysicalChannel.Models.PhysicalChannel> _physicalChannelRepository;
        private readonly IRepository<SystemValue> _systemValueRepository;
        private readonly IRepository<MessageSendLog> _messageSendLogRepository;
        private readonly IRepository<ApiToken> _apiTokenRepository;
        private readonly IRepository<CityArea> _cityAreaRepository;
        private readonly IRepository<Notice> _noticeRepository;
        private readonly IRepository<Address> _addressRepository;
        private readonly IImportMemberService _importMemberService;

        public MemberApiController(
            IRecaptchaService recaptchaService,
            IMemberService memberService,
            IEmailSender iEmailSender,
            IRepository<User> userRepository,
            IRepository<UserAddress> userAddressRepository,
            IRepository<UserClothingSize> userClothingSizeRepository,
            IRepository<UserExClothingSize> userExClothingSizeRepository,
            IRepository<MilitaryPoints_AdjustmentRecord> adjustmentRecordRepository,
            UserManager<User> userManager,
            ILoggerFactory loggerFactory,
            IRepository<PhysicalChannel.Models.PhysicalChannel> physicalChannelRepository,
            IRepository<SystemValue> systemValueRepository,
            IRepository<MessageSendLog> messageSendLogRepository,
            IRepository<ApiToken> apiTokenRepository,
            IRepository<CityArea> cityAreaRepository,
            IRepository<Notice> noticeRepository,
            IRepository<Address> addressRepository,
            IImportMemberService importMemberService)
        {
            _recaptchaService = recaptchaService;
            _memberService = memberService;
            _iEmailSender = iEmailSender;
            _userRepository = userRepository;
            _userAddressRepository = userAddressRepository;
            _userClothingSizeRepository = userClothingSizeRepository;
            _userExClothingSizeRepository = userExClothingSizeRepository;
            _adjustmentRecordRepository = adjustmentRecordRepository;
            _userManager = userManager;
            _logger = loggerFactory.CreateLogger<MemberApiPublicController>();
            _physicalChannelRepository = physicalChannelRepository;
            _systemValueRepository = systemValueRepository;
            _apiTokenRepository = apiTokenRepository;
            _cityAreaRepository = cityAreaRepository;
            _noticeRepository = noticeRepository;
            _messageSendLogRepository = messageSendLogRepository;
            _addressRepository = addressRepository;

            //移除只允許英數的檢查
            _userManager.UserValidators.Clear();
            _addressRepository = addressRepository;
            _importMemberService = importMemberService;
        }

        /// <summary>
        /// 後台-會員列表
        /// </summary>
        /// <returns></returns>
        [HttpGet("list")]
        public async Task<IActionResult> GetMemberList()
        {
            try
            {
                _logger.LogInformation("取得GetMemberList開始");
                bool success = true;
                string message = "查詢成功";
                var res = new Dictionary<string, object>();
                List<MemberList> memberList = await _userRepository.Query()
                    .Where(x => x.MilitaryNumber != null && x.UserType == 2)
                    .Select(x => new MemberList
                    {
                        Id = x.Id,
                        NickName = x.Nickname,
                        PhoneNumber = x.PhoneNumber,
                        Telephone = x.Telephone,
                        Email = x.Email,
                        LatestUpdatedOn = x.LatestUpdatedOn
                    })
                    .ToListAsync();

                if (memberList.Count() > 0)
                {
                    res.Add("memberList", memberList);
                }
                else
                {
                    success = false;
                    message = "無會員資料";
                }
                res.Add("success", success);
                res.Add("message", message);
                _logger.LogInformation("取得GetMemberList結束");
                return Json(res);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "取得GetMemberList發生錯誤");
                return BadRequest();
            }
        }

        /// <summary>
        /// 後台-會員列表
        /// </summary>
        /// <returns></returns>
        [HttpGet("{id}")]
        public async Task<IActionResult> QueryUser(long id)
        {
            try
            {
                _logger.LogInformation("取得QueryUser開始");
                bool success = true;
                string message = "查詢成功";
                var res = new Dictionary<string, object>();
                User user = await _userRepository.Query().Where(x => x.Id == id).FirstOrDefaultAsync();

                if (user != null)
                {
                    res.Add("user", user);
                }
                else
                {
                    success = false;
                    message = "無會員資料";
                }
                res.Add("success", success);
                res.Add("message", message);
                _logger.LogInformation("取得QueryUser結束");
                return Json(res);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "取得QueryUser發生錯誤");
                return BadRequest();
            }
        }

        #region 匯入新增會員
        /// <summary>
        /// 後臺匯入新增會員範例下載
        /// </summary>
        /// <returns></returns>
        [HttpPost("importAddFileExample")]
        public IActionResult SampleFile()
        {
            string execDesc = "後臺匯入新增會員範例下載";
            _logger.LogInformation($"{execDesc}開始");
            try
            {
                //範例資料
                List<Dictionary<string, object>> sample = new List<Dictionary<string, object>>
                {
                    new Dictionary<string, object>
                    {
                        { "ItemNo", "1" },
                        { "UnitCode", "" },
                        { "MilitaryNumber", "F00000001" },
                        { "MilitaryActivationPassword", "1234567890001" },
                        { "CommissioningConfirmDate", "" },
                        { "EnlistmentDate", "1110101" },
                        { "DischargeTime", "" },
                        { "CommissioningDate", "1110201" },
                        { "SoldierDate", "1110301" },
                        { "SergeantDate", "" },
                        { "OfficerDate", "" },
                        { "MemberType", "1"}
                    },
                    new Dictionary<string, object>
                    {
                        { "ItemNo", "2" },
                        { "UnitCode", "" },
                        { "MilitaryNumber", "F00000002" },
                        { "MilitaryActivationPassword", "1234567890002" },
                        { "CommissioningConfirmDate", "" },
                        { "EnlistmentDate", "990101" },
                        { "DischargeTime", "" },
                        { "CommissioningDate", "990201" },
                        { "SoldierDate", "" },
                        { "SergeantDate", "1000201" },
                        { "OfficerDate", "" },
                        { "MemberType", "1"}
                    },
                    new Dictionary<string, object>
                    {
                        { "ItemNo", "3" },
                        { "UnitCode", "" },
                        { "MilitaryNumber", "F00000003" },
                        { "MilitaryActivationPassword", "1234567890003" },
                        { "CommissioningConfirmDate", "" },
                        { "EnlistmentDate", "990101" },
                        { "DischargeTime", "1140301" },
                        { "CommissioningDate", "1000201" },
                        { "SoldierDate", "" },
                        { "SergeantDate", "1000201" },
                        { "OfficerDate", "1070301" },
                        { "MemberType", "1"}
                    },
                    new Dictionary<string, object>
                    {
                        { "ItemNo", "4" },
                        { "UnitCode", "" },
                        { "MilitaryNumber", "F00000004" },
                        { "MilitaryActivationPassword", "1234567890004" },
                        { "CommissioningConfirmDate", "" },
                        { "EnlistmentDate", "990101" },
                        { "DischargeTime", "1140301" },
                        { "CommissioningDate", "1000201" },
                        { "SoldierDate", "" },
                        { "SergeantDate", "" },
                        { "OfficerDate", "" },
                        { "MemberType", "4"}
                    },
                    new Dictionary<string, object>
                    {
                        { "ItemNo", "5" },
                        { "UnitCode", "" },
                        { "MilitaryNumber", "F00000005" },
                        { "MilitaryActivationPassword", "1234567890005" },
                        { "CommissioningConfirmDate", "" },
                        { "EnlistmentDate", "1000101" },
                        { "DischargeTime", "1140301" },
                        { "CommissioningDate", "1010201" },
                        { "SoldierDate", "" },
                        { "SergeantDate", "" },
                        { "OfficerDate", "" },
                        { "MemberType", "4"}
                    },
                    new Dictionary<string, object>
                    {
                        { "ItemNo", "6" },
                        { "UnitCode", "" },
                        { "MilitaryNumber", "F00000006" },
                        { "MilitaryActivationPassword", "1234567890006" },
                        { "CommissioningConfirmDate", "" },
                        { "EnlistmentDate", "990101" },
                        { "DischargeTime", "1140831" },
                        { "CommissioningDate", "1000201" },
                        { "SoldierDate", "" },
                        { "SergeantDate", "" },
                        { "OfficerDate", "" },
                        { "MemberType", "6"}
                    },
                    new Dictionary<string, object>
                    {
                        { "ItemNo", "7" },
                        { "UnitCode", "" },
                        { "MilitaryNumber", "F00000007" },
                        { "MilitaryActivationPassword", "1234567890007" },
                        { "CommissioningConfirmDate", "" },
                        { "EnlistmentDate", "" },
                        { "DischargeTime", "" },
                        { "CommissioningDate", "" },
                        { "SoldierDate", "" },
                        { "SergeantDate", "" },
                        { "OfficerDate", "" },
                        { "MemberType", "8"}
                    }
                };

                XSSFWorkbook errorWorkbook = new XSSFWorkbook();
                ISheet sampleShet = errorWorkbook.CreateSheet("新增名單");
                
                ICellStyle cellStyle = errorWorkbook.CreateCellStyle();
                cellStyle.BorderTop = BorderStyle.Thin;
                cellStyle.BorderBottom = BorderStyle.Thin;
                cellStyle.BorderLeft = BorderStyle.Thin;
                cellStyle.BorderRight = BorderStyle.Thin;
                cellStyle.WrapText = true;
                cellStyle.VerticalAlignment = VerticalAlignment.Center;

                IDataFormat dateFormat = errorWorkbook.CreateDataFormat();

                ICellStyle dateStyle = errorWorkbook.CreateCellStyle();
                dateStyle.BorderTop = BorderStyle.Thin;
                dateStyle.BorderBottom = BorderStyle.Thin;
                dateStyle.BorderLeft = BorderStyle.Thin;
                dateStyle.BorderRight = BorderStyle.Thin;
                dateStyle.WrapText = true;
                dateStyle.VerticalAlignment = VerticalAlignment.Center;

                int rowIndex = 0;
                IRow firstrow = sampleShet.CreateRow(rowIndex);
                ICell title01 = firstrow.CreateCell(0);
                title01.SetCellValue("項次");
                title01.CellStyle = cellStyle;
                ICell title02 = firstrow.CreateCell(1);
                title02.SetCellValue("單位代號");
                title02.CellStyle = cellStyle;
                ICell title03 = firstrow.CreateCell(2);
                title03.SetCellValue("官兵個人代碼");
                title03.CellStyle = cellStyle;
                ICell title04 = firstrow.CreateCell(3);
                title04.SetCellValue("預設密碼");
                title04.CellStyle = cellStyle;
                ICell title05 = firstrow.CreateCell(4);
                title05.SetCellValue("會員身分別");
                title05.CellStyle = cellStyle;
                ICell title06 = firstrow.CreateCell(5);
                title06.SetCellValue("任本職日期");
                title06.CellStyle = cellStyle;
                ICell title07 = firstrow.CreateCell(6);
                title07.SetCellValue("入伍日期");
                title07.CellStyle = cellStyle;
                ICell title08 = firstrow.CreateCell(7);
                title08.SetCellValue("退伍日期");
                title08.CellStyle = cellStyle;
                ICell title09 = firstrow.CreateCell(8);
                title09.SetCellValue("任官日期");
                title09.CellStyle = cellStyle;
                ICell title10 = firstrow.CreateCell(9);
                title10.SetCellValue("志願役士兵生效日");
                title10.CellStyle = cellStyle;
                ICell title11 = firstrow.CreateCell(10);
                title11.SetCellValue("志願役士官生效日");
                title11.CellStyle = cellStyle;
                ICell title12 = firstrow.CreateCell(11);
                title12.SetCellValue("志願役軍官生效日");
                title12.CellStyle = cellStyle;
                

                rowIndex++;
                int maxColumns = 0;
                foreach (var s in sample)
                {
                    IRow sampleRow = sampleShet.CreateRow(rowIndex);

                    ICell ItemNo = sampleRow.CreateCell(0);
                    ItemNo.SetCellValue(s["ItemNo"].ToString());
                    ItemNo.CellStyle = cellStyle;

                    ICell UnitCode = sampleRow.CreateCell(1);
                    UnitCode.SetCellValue(s["UnitCode"].ToString());
                    UnitCode.CellStyle = cellStyle;

                    ICell MilitaryNumber = sampleRow.CreateCell(2);
                    MilitaryNumber.SetCellValue(s["MilitaryNumber"].ToString());
                    MilitaryNumber.CellStyle = dateStyle;

                    ICell MilitaryActivationPassword = sampleRow.CreateCell(3);
                    MilitaryActivationPassword.SetCellValue(s["MilitaryActivationPassword"].ToString());
                    MilitaryActivationPassword.CellStyle = dateStyle;

                    ICell MemberType = sampleRow.CreateCell(4);
                    MemberType.SetCellValue(s["MemberType"].ToString());
                    MemberType.CellStyle = dateStyle;

                    ICell CommissioningConfirmDate = sampleRow.CreateCell(5);
                    CommissioningConfirmDate.SetCellValue(s["CommissioningConfirmDate"].ToString());
                    CommissioningConfirmDate.CellStyle = dateStyle;

                    ICell EnlistmentDate = sampleRow.CreateCell(6);
                    EnlistmentDate.SetCellValue(s["EnlistmentDate"].ToString());
                    EnlistmentDate.CellStyle = dateStyle;

                    ICell DischargeTime = sampleRow.CreateCell(7);
                    DischargeTime.SetCellValue(s["DischargeTime"].ToString());
                    DischargeTime.CellStyle = dateStyle;

                    ICell CommissioningDate = sampleRow.CreateCell(8);
                    CommissioningDate.SetCellValue(s["CommissioningDate"].ToString());
                    CommissioningDate.CellStyle = dateStyle;

                    ICell SoldierDate = sampleRow.CreateCell(9);
                    SoldierDate.SetCellValue(s["SoldierDate"].ToString());
                    SoldierDate.CellStyle = dateStyle;

                    ICell SergeantDate = sampleRow.CreateCell(10);
                    SergeantDate.SetCellValue(s["SergeantDate"].ToString());
                    SergeantDate.CellStyle = dateStyle;

                    ICell OfficerDate = sampleRow.CreateCell(11);
                    OfficerDate.SetCellValue(s["OfficerDate"].ToString());
                    OfficerDate.CellStyle = dateStyle;

                    

                    rowIndex++;
                    maxColumns = Math.Max(maxColumns, sampleRow.LastCellNum);
                }

                for (int i = 0; i < maxColumns; i++)
                {
                    sampleShet.SetColumnWidth(maxColumns, 20 * 256);
                }
                MemoryStream ms = new MemoryStream();
                errorWorkbook.Write(ms);
                return File(ms.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"EC後台-{execDesc}-匯入格式.xlsx");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"{execDesc}發生錯誤");
                return BadRequest($"{execDesc}發生錯誤");
            }
        }

        /// <summary>
        /// 上傳新增會員資料檔案
        /// </summary>
        /// <param name="file"></param>
        /// <returns></returns>
        [HttpPost("importAddExcel")]
        public async Task<ActionResult> importAddExcelAsync(IFormFile file)
        {
            string execDesc = "上傳新增會員資料檔案";
            _logger.LogInformation($"{execDesc}開始");
            try
            {
                var result = await _importMemberService.ImportExcelAsync(file);
                if (result.Success)
                {
                    long userImportId = result.Value[SimplConstants.IMPORT_ID];
                    UserImport entity = _importMemberService.GetUserImport(userImportId);
                    if (entity == null)
                    {
                        _logger.LogWarning($"{execDesc}失敗，查無匯入結果");
                        return Json(Result.Fail<Dictionary<string, long>>($"{execDesc}失敗，查無匯入結果"));
                    }

                    using MemoryStream ms = new MemoryStream();
                    _importMemberService.GetImportExcelResult(userImportId).Write(ms);
                    Response.Clear();
                    Response.Headers.Add("Content-Disposition", string.Format("attachment; filename=\"{0}\"; filename*=UTF-8''{0}", HttpUtility.UrlEncode(entity.FileName)));
                    _logger.LogInformation($"{execDesc}成功，並產生結果檔案");
                    return File(ms.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"{file.FileName}-匯入結果.xlsx");
                }
                _logger.LogWarning($"{execDesc}失敗，匯入檔案失敗 result:{JsonConvert.SerializeObject(result, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
                return Json(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"{execDesc}發生錯誤");
                return Json(Result.Fail<Dictionary<string, long>>($"{execDesc}失敗，發生錯誤"));
            }
        }
        #endregion

        #region 匯入異動會員
        /// <summary>
        /// 匯入異動會員範例
        /// </summary>
        /// <returns></returns>
        [HttpPost("importEditFileExample")]
        public IActionResult EditSampleFile()
        {
            string execDesc = "後臺匯入異動會員範例下載";
            _logger.LogInformation($"{execDesc}開始");
            try
            {
                List<Dictionary<string, object>> sample = new List<Dictionary<string, object>>
                {
                    new Dictionary<string, object>
                    {{ "ItemNo", "1" },{ "MemberType", "1"},{ "MilitaryNumber", "F00000001" },{ "EnlistmentDate", "" },{ "CommissioningDate", "" },{ "SoldierDate", "" },{ "SergeantDate", "" },{ "OfficerDate", "" },{ "DischargeTime", ""},{ "DataStatus", "PAUSE" },{ "Note", "留職停薪" }},
                    new Dictionary<string, object>
                    {{ "ItemNo", "2" },{ "MemberType", "4"},{ "MilitaryNumber", "F00000002" },{ "EnlistmentDate", "" },{ "CommissioningDate", "" },{ "SoldierDate", "" },{ "SergeantDate", "" },{ "OfficerDate", "" },{ "DischargeTime", ""},{ "DataStatus", "PAUSE" },{ "Note", "暫停點數" }},
                    new Dictionary<string, object>
                    {{ "ItemNo", "3" },{ "MemberType", "1"},{ "MilitaryNumber", "F00000003" },{ "EnlistmentDate", "" },{ "CommissioningDate", "" },{ "SoldierDate", "" },{ "SergeantDate", "" },{ "OfficerDate", "" },{ "DischargeTime", ""},{ "DataStatus", "RETURN" },{ "Note", "留職停薪還原" }},
                    new Dictionary<string, object>
                    {{ "ItemNo", "4" },{ "MemberType", "4"},{ "MilitaryNumber", "F00000004" },{ "EnlistmentDate", "" },{ "CommissioningDate", "" },{ "SoldierDate", "" },{ "SergeantDate", "" },{ "OfficerDate", "" },{ "DischargeTime", ""},{ "DataStatus", "RETURN" },{ "Note", "暫停點數還原" }},
                    new Dictionary<string, object>
                    {{ "ItemNo", "5" },{ "MemberType", "1"},{ "MilitaryNumber", "F00000005" },{ "EnlistmentDate", "990101" },{ "CommissioningDate", "1000201" },{ "SoldierDate", "" },{ "SergeantDate", "1000201" },{ "OfficerDate", "1070301" },{ "DischargeTime", "1140831"},{ "DataStatus", "EDIT" },{ "Note", "日期錯誤" }},
                    new Dictionary<string, object>
                    {{ "ItemNo", "6" },{ "MemberType", "4"},{ "MilitaryNumber", "F00000006" },{ "EnlistmentDate", "1110627" },{ "CommissioningDate", "1110626" },{ "SoldierDate", "" },{ "SergeantDate", "" },{ "OfficerDate", "" },{ "DischargeTime", "1140901"},{ "DataStatus", "EDIT" },{ "Note", "日期錯誤" }},
                    new Dictionary<string, object>
                    {{ "ItemNo", "7" },{ "MemberType", "6"},{ "MilitaryNumber", "F00000007" },{ "EnlistmentDate", "1140301" },{ "CommissioningDate", "1140302" },{ "SoldierDate", "" },{ "SergeantDate", "" },{ "OfficerDate", "" },{ "DischargeTime", "1140831"},{ "DataStatus", "EDIT" },{ "Note", "日期錯誤" }},
                    new Dictionary<string, object>
                    {{ "ItemNo", "8" },{ "MemberType", "2"},{ "MilitaryNumber", "F00000008" },{ "EnlistmentDate", "" },{ "CommissioningDate", "" },{ "SoldierDate", "" },{ "SergeantDate", "" },{ "OfficerDate", "" },{ "DischargeTime", ""},{ "DataStatus", "CANCEL" },{ "Note", "刪除退伍日期" }},
                    new Dictionary<string, object>
                    {{ "ItemNo", "9" },{ "MemberType", "5"},{ "MilitaryNumber", "F00000009" },{ "EnlistmentDate", "1120809" },{ "CommissioningDate", "1120901" },{ "SoldierDate", "" },{ "SergeantDate", "" },{ "OfficerDate", "" },{ "DischargeTime", ""},{ "DataStatus", "CANCEL" },{ "Note", "復學" }},
                    new Dictionary<string, object>
                    {{ "ItemNo", "10" },{ "MemberType", "7"},{ "MilitaryNumber", "F00000010" },{ "EnlistmentDate", "" },{ "CommissioningDate", "" },{ "SoldierDate", "" },{ "SergeantDate", "" },{ "OfficerDate", "" },{ "DischargeTime", "1140831"},{ "DataStatus", "CANCEL" },{ "Note", "刪除退伍日期" }},
                };
                XSSFWorkbook errorWorkbook = new XSSFWorkbook();
                ISheet sampleShet = errorWorkbook.CreateSheet("異動名單");

                ICellStyle cellStyle = errorWorkbook.CreateCellStyle();
                cellStyle.BorderTop = BorderStyle.Thin;
                cellStyle.BorderBottom = BorderStyle.Thin;
                cellStyle.BorderLeft = BorderStyle.Thin;
                cellStyle.BorderRight = BorderStyle.Thin;
                cellStyle.WrapText = true;
                cellStyle.VerticalAlignment = VerticalAlignment.Center;

                ICellStyle centerStyle = errorWorkbook.CreateCellStyle();
                centerStyle.BorderTop = BorderStyle.Thin;
                centerStyle.BorderBottom = BorderStyle.Thin;
                centerStyle.BorderLeft = BorderStyle.Thin;
                centerStyle.BorderRight = BorderStyle.Thin;
                centerStyle.WrapText = true;
                centerStyle.VerticalAlignment = VerticalAlignment.Center;
                centerStyle.Alignment = HorizontalAlignment.Center;

                IDataFormat dateFormat = errorWorkbook.CreateDataFormat();

                ICellStyle dateStyle = errorWorkbook.CreateCellStyle();
                dateStyle.BorderTop = BorderStyle.Thin;
                dateStyle.BorderBottom = BorderStyle.Thin;
                dateStyle.BorderLeft = BorderStyle.Thin;
                dateStyle.BorderRight = BorderStyle.Thin;
                dateStyle.WrapText = true;
                dateStyle.VerticalAlignment = VerticalAlignment.Center;

                int rowIndex = 0;
                int colIndex = 0;
                IRow firstrow = sampleShet.CreateRow(rowIndex);
                
                ICell title00 = firstrow.CreateCell(colIndex);
                title00.SetCellValue("項次");
                title00.CellStyle = cellStyle;
                ICell title01 = firstrow.CreateCell(++colIndex);
                title01.SetCellValue("官兵個人代碼");
                title01.CellStyle = cellStyle;
                ICell title02 = firstrow.CreateCell(++colIndex);
                title02.SetCellValue("會員身分別");
                title02.CellStyle = cellStyle;
                ICell title03 = firstrow.CreateCell(++colIndex);
                title03.SetCellValue("入伍日期");
                title03.CellStyle = cellStyle;
                ICell title04 = firstrow.CreateCell(++colIndex);
                title04.SetCellValue("任官日期");
                title04.CellStyle = cellStyle;
                ICell title05 = firstrow.CreateCell(++colIndex);
                title05.SetCellValue("志願役士兵生效日");
                title05.CellStyle = cellStyle;
                ICell title06 = firstrow.CreateCell(++colIndex);
                title06.SetCellValue("志願役士官生效日");
                title06.CellStyle = cellStyle;
                ICell title07 = firstrow.CreateCell(++colIndex);
                title07.SetCellValue("志願役軍官生效日");
                title07.CellStyle = cellStyle;
                ICell title08 = firstrow.CreateCell(++colIndex);
                title08.SetCellValue("退伍日期");
                title08.CellStyle = cellStyle;
                ICell title09 = firstrow.CreateCell(++colIndex);
                title09.SetCellValue("異動狀態");
                title09.CellStyle = cellStyle;
                ICell title10 = firstrow.CreateCell(++colIndex);
                title10.SetCellValue("備註");
                title10.CellStyle = cellStyle;

                rowIndex++;
                int maxColumns = 0;
                
                foreach (var s in sample)
                {
                    IRow sampleRow = sampleShet.CreateRow(rowIndex);
                    colIndex = 0;

                    ICell ItemNo = sampleRow.CreateCell(colIndex);
                    ItemNo.SetCellValue(s["ItemNo"].ToString());
                    ItemNo.CellStyle = cellStyle;

                    ICell MilitaryNumber = sampleRow.CreateCell(++colIndex);
                    MilitaryNumber.SetCellValue(s["MilitaryNumber"].ToString());
                    MilitaryNumber.CellStyle = cellStyle;

                    ICell MemberType = sampleRow.CreateCell(++colIndex);
                    MemberType.SetCellValue(s["MemberType"].ToString());
                    MemberType.CellStyle = centerStyle;

                    ICell EnlistmentDate = sampleRow.CreateCell(++colIndex);
                    EnlistmentDate.SetCellValue(s["EnlistmentDate"].ToString());
                    EnlistmentDate.CellStyle = dateStyle;

                    ICell CommissioningDate = sampleRow.CreateCell(++colIndex);
                    CommissioningDate.SetCellValue(s["CommissioningDate"].ToString());
                    CommissioningDate.CellStyle = dateStyle;

                    ICell SoldierDate = sampleRow.CreateCell(++colIndex);
                    SoldierDate.SetCellValue(s["SoldierDate"].ToString());
                    SoldierDate.CellStyle = dateStyle;

                    ICell SergeantDate = sampleRow.CreateCell(++colIndex);
                    SergeantDate.SetCellValue(s["SergeantDate"].ToString());
                    SergeantDate.CellStyle = dateStyle;

                    ICell OfficerDate = sampleRow.CreateCell(++colIndex);
                    OfficerDate.SetCellValue(s["OfficerDate"].ToString());
                    OfficerDate.CellStyle = dateStyle;

                    ICell DischargeTime = sampleRow.CreateCell(++colIndex);
                    DischargeTime.SetCellValue(s["DischargeTime"].ToString());
                    DischargeTime.CellStyle = dateStyle;

                    ICell DataStatus = sampleRow.CreateCell(++colIndex);
                    DataStatus.SetCellValue(s["DataStatus"].ToString());
                    DataStatus.CellStyle = cellStyle;

                    ICell Note = sampleRow.CreateCell(++colIndex);
                    Note.SetCellValue(s["Note"].ToString());
                    Note.CellStyle = cellStyle;

                    rowIndex++;
                    maxColumns = Math.Max(maxColumns, sampleRow.LastCellNum);
                }

                for (int i = 0; i < maxColumns; i++)
                {
                    sampleShet.SetColumnWidth(maxColumns, 20 * 256);
                }
                MemoryStream ms = new MemoryStream();
                errorWorkbook.Write(ms);
                return File(ms.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"EC後台-{execDesc}-匯入格式.xlsx");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"{execDesc}發生錯誤");
                return BadRequest($"{execDesc}發生錯誤");
            }
        }

        /// <summary>
        /// 上傳異動會員資料檔案
        /// </summary>
        /// <param name="file"></param>
        /// <returns></returns>
        [HttpPost("importEditExcel")]
        public async Task<ActionResult> importEditExcelAsync(IFormFile file)
        {
            string execDesc = "上傳異動會員資料檔案";
            _logger.LogInformation($"{execDesc}開始");
            try
            {
                var result = await _importMemberService.ImportEditExcelAsync(file);
                if (result.Success)
                {
                    long userImportId = result.Value[SimplConstants.IMPORT_ID];
                    UserImport entity = _importMemberService.GetUserImport(userImportId);
                    if (entity == null)
                    {
                        _logger.LogWarning($"{execDesc}失敗，查無匯入結果");
                        return Json(Result.Fail<Dictionary<string, long>>($"{execDesc}失敗，查無匯入結果"));
                    }

                    using MemoryStream ms = new MemoryStream();
                    _importMemberService.GetImportEditExcelResult(userImportId).Write(ms);
                    Response.Clear();
                    Response.Headers.Add("Content-Disposition", string.Format("attachment; filename=\"{0}\"; filename*=UTF-8''{0}", HttpUtility.UrlEncode(entity.FileName)));
                    _logger.LogInformation($"{execDesc}成功，並產生結果檔案");
                    return File(ms.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"{file.FileName}-匯入結果.xlsx");
                }
                _logger.LogWarning($"{execDesc}失敗，匯入檔案失敗 result:{JsonConvert.SerializeObject(result, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
                return Json(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"{execDesc}發生錯誤");
                return Json(Result.Fail<Dictionary<string, long>>($"{execDesc}失敗，發生錯誤"));
            }
        }
        #endregion

        #region 匯入軍校生轉現役軍人
        /// <summary>
        /// 匯入軍校生轉現役軍人範例
        /// </summary>
        /// <returns></returns>
        [HttpPost("importChangeExample")]
        public IActionResult ChangeSampleFile()
        {
            string execDesc = "後臺匯入軍校生轉現役軍人範例下載";
            _logger.LogInformation($"{execDesc}開始");
            try
            {
                List<Dictionary<string, object>> sample = new List<Dictionary<string, object>>
                {
                    new Dictionary<string, object>
                    {{ "ItemNo", "1" },{ "MemberType", "4"},{ "MilitaryNumber", "F00000001" },{ "EnlistmentDate", "1140301" },{ "CommissioningDate", "1140302" },{ "SoldierDate", "" },{ "SergeantDate", "" },{ "OfficerDate", "" },{ "DischargeTime", ""},{ "DataStatus", "CHANGE" },{ "Note", "畢業轉現役軍人" }},
                    new Dictionary<string, object>
                    {{ "ItemNo", "2" },{ "MemberType", "4"},{ "MilitaryNumber", "F00000002" },{ "EnlistmentDate", "1140803" },{ "CommissioningDate", "1140801" },{ "SoldierDate", "1140801" },{ "SergeantDate", "" },{ "OfficerDate", "" },{ "DischargeTime", "1150301"},{ "DataStatus", "CHANGE" },{ "Note", "畢業轉現役軍人" }},
                };
                XSSFWorkbook errorWorkbook = new XSSFWorkbook();
                ISheet sampleShet = errorWorkbook.CreateSheet("異動名單");

                ICellStyle cellStyle = errorWorkbook.CreateCellStyle();
                cellStyle.BorderTop = BorderStyle.Thin;
                cellStyle.BorderBottom = BorderStyle.Thin;
                cellStyle.BorderLeft = BorderStyle.Thin;
                cellStyle.BorderRight = BorderStyle.Thin;
                cellStyle.WrapText = true;
                cellStyle.VerticalAlignment = VerticalAlignment.Center;

                ICellStyle centerStyle = errorWorkbook.CreateCellStyle();
                centerStyle.BorderTop = BorderStyle.Thin;
                centerStyle.BorderBottom = BorderStyle.Thin;
                centerStyle.BorderLeft = BorderStyle.Thin;
                centerStyle.BorderRight = BorderStyle.Thin;
                centerStyle.WrapText = true;
                centerStyle.VerticalAlignment = VerticalAlignment.Center;
                centerStyle.Alignment = HorizontalAlignment.Center;

                IDataFormat dateFormat = errorWorkbook.CreateDataFormat();

                ICellStyle dateStyle = errorWorkbook.CreateCellStyle();
                dateStyle.BorderTop = BorderStyle.Thin;
                dateStyle.BorderBottom = BorderStyle.Thin;
                dateStyle.BorderLeft = BorderStyle.Thin;
                dateStyle.BorderRight = BorderStyle.Thin;
                dateStyle.WrapText = true;
                dateStyle.VerticalAlignment = VerticalAlignment.Center;

                int rowIndex = 0;
                int colIndex = 0;
                IRow firstrow = sampleShet.CreateRow(rowIndex);

                ICell title00 = firstrow.CreateCell(colIndex);
                title00.SetCellValue("項次");
                title00.CellStyle = cellStyle;
                ICell title01 = firstrow.CreateCell(++colIndex);
                title01.SetCellValue("官兵個人代碼");
                title01.CellStyle = cellStyle;
                ICell title02 = firstrow.CreateCell(++colIndex);
                title02.SetCellValue("會員身分別");
                title02.CellStyle = cellStyle;
                ICell title03 = firstrow.CreateCell(++colIndex);
                title03.SetCellValue("入伍日期");
                title03.CellStyle = cellStyle;
                ICell title04 = firstrow.CreateCell(++colIndex);
                title04.SetCellValue("任官日期");
                title04.CellStyle = cellStyle;
                ICell title05 = firstrow.CreateCell(++colIndex);
                title05.SetCellValue("志願役士兵生效日");
                title05.CellStyle = cellStyle;
                ICell title06 = firstrow.CreateCell(++colIndex);
                title06.SetCellValue("志願役士官生效日");
                title06.CellStyle = cellStyle;
                ICell title07 = firstrow.CreateCell(++colIndex);
                title07.SetCellValue("志願役軍官生效日");
                title07.CellStyle = cellStyle;
                ICell title08 = firstrow.CreateCell(++colIndex);
                title08.SetCellValue("退伍日期");
                title08.CellStyle = cellStyle;
                ICell title09 = firstrow.CreateCell(++colIndex);
                title09.SetCellValue("異動狀態");
                title09.CellStyle = cellStyle;
                ICell title10 = firstrow.CreateCell(++colIndex);
                title10.SetCellValue("備註");
                title10.CellStyle = cellStyle;

                rowIndex++;
                int maxColumns = 0;

                foreach (var s in sample)
                {
                    IRow sampleRow = sampleShet.CreateRow(rowIndex);
                    colIndex = 0;

                    ICell ItemNo = sampleRow.CreateCell(colIndex);
                    ItemNo.SetCellValue(s["ItemNo"].ToString());
                    ItemNo.CellStyle = cellStyle;

                    ICell MilitaryNumber = sampleRow.CreateCell(++colIndex);
                    MilitaryNumber.SetCellValue(s["MilitaryNumber"].ToString());
                    MilitaryNumber.CellStyle = cellStyle;

                    ICell MemberType = sampleRow.CreateCell(++colIndex);
                    MemberType.SetCellValue(s["MemberType"].ToString());
                    MemberType.CellStyle = centerStyle;

                    ICell EnlistmentDate = sampleRow.CreateCell(++colIndex);
                    EnlistmentDate.SetCellValue(s["EnlistmentDate"].ToString());
                    EnlistmentDate.CellStyle = dateStyle;

                    ICell CommissioningDate = sampleRow.CreateCell(++colIndex);
                    CommissioningDate.SetCellValue(s["CommissioningDate"].ToString());
                    CommissioningDate.CellStyle = dateStyle;

                    ICell SoldierDate = sampleRow.CreateCell(++colIndex);
                    SoldierDate.SetCellValue(s["SoldierDate"].ToString());
                    SoldierDate.CellStyle = dateStyle;

                    ICell SergeantDate = sampleRow.CreateCell(++colIndex);
                    SergeantDate.SetCellValue(s["SergeantDate"].ToString());
                    SergeantDate.CellStyle = dateStyle;

                    ICell OfficerDate = sampleRow.CreateCell(++colIndex);
                    OfficerDate.SetCellValue(s["OfficerDate"].ToString());
                    OfficerDate.CellStyle = dateStyle;

                    ICell DischargeTime = sampleRow.CreateCell(++colIndex);
                    DischargeTime.SetCellValue(s["DischargeTime"].ToString());
                    DischargeTime.CellStyle = dateStyle;

                    ICell DataStatus = sampleRow.CreateCell(++colIndex);
                    DataStatus.SetCellValue(s["DataStatus"].ToString());
                    DataStatus.CellStyle = cellStyle;

                    ICell Note = sampleRow.CreateCell(++colIndex);
                    Note.SetCellValue(s["Note"].ToString());
                    Note.CellStyle = cellStyle;

                    rowIndex++;
                    maxColumns = Math.Max(maxColumns, sampleRow.LastCellNum);
                }

                for (int i = 0; i < maxColumns; i++)
                {
                    sampleShet.SetColumnWidth(maxColumns, 20 * 256);
                }
                MemoryStream ms = new MemoryStream();
                errorWorkbook.Write(ms);
                return File(ms.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"EC後台-{execDesc}-匯入格式.xlsx");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"{execDesc}發生錯誤");
                return BadRequest($"{execDesc}發生錯誤");
            }
        }

        /// <summary>
        /// 上傳軍校生轉現役軍人資料檔案
        /// </summary>
        /// <param name="file"></param>
        /// <returns></returns>
        [HttpPost("importChangeExcel")]
        public async Task<ActionResult> importChnageExcelAsync(IFormFile file)
        {
            string execDesc = "上傳軍校生轉現役軍人檔案";
            _logger.LogInformation($"{execDesc}開始");
            try
            {
                var result = await _importMemberService.ImportChangeExcelAsync(file);
                if (result.Success)
                {
                    long userImportId = result.Value[SimplConstants.IMPORT_ID];
                    UserImport entity = _importMemberService.GetUserImport(userImportId);
                    if (entity == null)
                    {
                        _logger.LogWarning($"{execDesc}失敗，查無匯入結果");
                        return Json(Result.Fail<Dictionary<string, long>>($"{execDesc}失敗，查無匯入結果"));
                    }

                    using MemoryStream ms = new MemoryStream();
                    _importMemberService.GetImportChangeExcelResult(userImportId).Write(ms);
                    Response.Clear();
                    Response.Headers.Add("Content-Disposition", string.Format("attachment; filename=\"{0}\"; filename*=UTF-8''{0}", HttpUtility.UrlEncode(entity.FileName)));
                    _logger.LogInformation($"{execDesc}成功，並產生結果檔案");
                    return File(ms.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"{file.FileName}-匯入結果.xlsx");
                }
                _logger.LogWarning($"{execDesc}失敗，匯入檔案失敗 result:{JsonConvert.SerializeObject(result, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
                return Json(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"{execDesc}發生錯誤");
                return Json(Result.Fail<Dictionary<string, long>>($"{execDesc}失敗，發生錯誤"));
            }
        }
        #endregion

        #region 匯入啟用/停用VIP會員
        /// <summary>
        /// 匯入設定VIP會員範例
        /// </summary>
        /// <returns></returns>
        [HttpPost("importVIPFileExample")]
        public IActionResult VIPSampleFile()
        {
            string execDesc = "後臺設定VIP會員範例下載";
            _logger.LogInformation($"{execDesc}開始");
            try
            {
                List<Dictionary<string, object>> sample = new List<Dictionary<string, object>>
                {
                    new Dictionary<string, object>
                    {
                        { "ItemNo", "1" },
                        { "MilitaryNumber", "F00000001" },
                        { "DataStatus", "ENABLE" },
                        { "Note", "屬VIP會員" }
                    },
                    new Dictionary<string, object>
                    {
                        { "ItemNo", "2" },
                        { "MilitaryNumber", "F00000002" },
                        { "DataStatus", "ENABLE" },
                        { "Note", "屬VIP會員" }
                    },
                    new Dictionary<string, object>
                    {
                        { "ItemNo", "3" },
                        { "MilitaryNumber", "F00000003" },
                        { "DataStatus", "DISABLE" },
                        { "Note", "已退伍,移除VIP會員" }
                    }
                };
                XSSFWorkbook errorWorkbook = new XSSFWorkbook();
                ISheet sampleShet = errorWorkbook.CreateSheet("VIP名單");

                ICellStyle cellStyle = errorWorkbook.CreateCellStyle();
                cellStyle.BorderTop = BorderStyle.Thin;
                cellStyle.BorderBottom = BorderStyle.Thin;
                cellStyle.BorderLeft = BorderStyle.Thin;
                cellStyle.BorderRight = BorderStyle.Thin;
                cellStyle.WrapText = true;
                cellStyle.VerticalAlignment = VerticalAlignment.Center;

                IDataFormat dateFormat = errorWorkbook.CreateDataFormat();

                ICellStyle dateStyle = errorWorkbook.CreateCellStyle();
                dateStyle.BorderTop = BorderStyle.Thin;
                dateStyle.BorderBottom = BorderStyle.Thin;
                dateStyle.BorderLeft = BorderStyle.Thin;
                dateStyle.BorderRight = BorderStyle.Thin;
                dateStyle.WrapText = true;
                dateStyle.VerticalAlignment = VerticalAlignment.Center;

                int rowIndex = 0;
                IRow firstrow = sampleShet.CreateRow(rowIndex);
                ICell title01 = firstrow.CreateCell(0);
                title01.SetCellValue("項次");
                title01.CellStyle = cellStyle;
                ICell title02 = firstrow.CreateCell(1);
                title02.SetCellValue("官兵個人代碼");
                title02.CellStyle = cellStyle;
                ICell title03 = firstrow.CreateCell(2);
                title03.SetCellValue("VIP狀態");
                title03.CellStyle = cellStyle;
                ICell title04 = firstrow.CreateCell(3);
                title04.SetCellValue("備註");
                title04.CellStyle = cellStyle;

                rowIndex++;
                int maxColumns = 0;
                foreach (var s in sample)
                {
                    IRow sampleRow = sampleShet.CreateRow(rowIndex);

                    ICell ItemNo = sampleRow.CreateCell(0);
                    ItemNo.SetCellValue(s["ItemNo"].ToString());
                    ItemNo.CellStyle = cellStyle;

                    ICell MilitaryNumber = sampleRow.CreateCell(1);
                    MilitaryNumber.SetCellValue(s["MilitaryNumber"].ToString());
                    MilitaryNumber.CellStyle = dateStyle;

                    ICell DataStatus = sampleRow.CreateCell(2);
                    DataStatus.SetCellValue(s["DataStatus"].ToString());
                    DataStatus.CellStyle = dateStyle;

                    ICell Note = sampleRow.CreateCell(3);
                    Note.SetCellValue(s["Note"].ToString());
                    Note.CellStyle = dateStyle;

                    rowIndex++;
                    maxColumns = Math.Max(maxColumns, sampleRow.LastCellNum);
                }

                for (int i = 0; i < maxColumns; i++)
                {
                    sampleShet.SetColumnWidth(maxColumns, 20 * 256);
                }
                MemoryStream ms = new MemoryStream();
                errorWorkbook.Write(ms);
                return File(ms.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"EC後台-{execDesc}-匯入格式.xlsx");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"{execDesc}發生錯誤");
                return BadRequest($"{execDesc}發生錯誤");
            }
        }

        /// <summary>
        /// 上傳啟用/停用VIP會員資料檔案
        /// </summary>
        /// <param name="file"></param>
        /// <returns></returns>
        [HttpPost("importVIPExcel")]
        public async Task<ActionResult> importVIPExcelAsync(IFormFile file)
        {
            string execDesc = "上傳啟用/停用VIP會員資料檔案";
            _logger.LogInformation($"{execDesc}開始");
            try
            {
                var result = await _importMemberService.ImportVIPExcelAsync(file);
                if (result.Success)
                {
                    long userImportId = result.Value[SimplConstants.IMPORT_ID];
                    UserImport entity = _importMemberService.GetUserImport(userImportId);
                    if (entity == null)
                    {
                        _logger.LogWarning($"{execDesc}失敗，查無匯入結果");
                        return Json(Result.Fail<Dictionary<string, long>>($"{execDesc}失敗，查無匯入結果"));
                    }

                    using MemoryStream ms = new MemoryStream();
                    _importMemberService.GetImportVIPExcelResult(userImportId).Write(ms);
                    Response.Clear();
                    Response.Headers.Add("Content-Disposition", string.Format("attachment; filename=\"{0}\"; filename*=UTF-8''{0}", HttpUtility.UrlEncode(entity.FileName)));
                    _logger.LogInformation($"{execDesc}成功，並產生結果檔案");
                    return File(ms.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"{file.FileName}-匯入結果.xlsx");
                }
                _logger.LogWarning($"{execDesc}失敗，匯入檔案失敗 result:{JsonConvert.SerializeObject(result, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
                return Json(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"{execDesc}發生錯誤");
                return Json(Result.Fail<Dictionary<string, long>>($"{execDesc}失敗，發生錯誤"));
            }
        }
        #endregion

        #region 匯入專案點數異動會員
        /// <summary>
        /// 後臺匯入專案會員範例下載
        /// </summary>
        /// <returns></returns>
        [HttpPost("importSpecialFileExample")]
        public IActionResult SpecialSampleFile()
        {
            string execDesc = "後臺匯入專案點數異動會員範例下載";
            _logger.LogInformation($"{execDesc}開始");
            try
            {
                List<Dictionary<string, object>> sample = new List<Dictionary<string, object>>
                {
                    new Dictionary<string, object>
                    {
                        { "ItemNo", "1" },
                        { "MilitaryNumber", "F00000001" },
                        { "PointsYear", 114 },
                        { "AdjustmentPoints", 1000 },
                        { "DataStatus", "MPINC" },
                        { "Note", "專案發點" }
                    },
                    new Dictionary<string, object>
                    {
                        { "ItemNo", "2" },
                        { "MilitaryNumber", "F00000002" },
                        { "PointsYear", 114},
                        { "AdjustmentPoints", 500 },
                        { "DataStatus", "MPDEC" },
                        { "Note", "專案扣點" }
                    },
                    new Dictionary<string, object>
                    {
                        { "ItemNo", "3" },
                        { "MilitaryNumber", "F00000003" },
                        { "PointsYear", 115 },
                        { "AdjustmentPoints", 1000 },
                        { "DataStatus", "MPINC" },
                        { "Note", "專案發點" }
                    }
                };
                XSSFWorkbook errorWorkbook = new XSSFWorkbook();
                ISheet sampleShet = errorWorkbook.CreateSheet("專案點數異動名單");

                ICellStyle cellStyle = errorWorkbook.CreateCellStyle();
                cellStyle.BorderTop = BorderStyle.Thin;
                cellStyle.BorderBottom = BorderStyle.Thin;
                cellStyle.BorderLeft = BorderStyle.Thin;
                cellStyle.BorderRight = BorderStyle.Thin;
                cellStyle.WrapText = true;
                cellStyle.VerticalAlignment = VerticalAlignment.Center;

                IDataFormat dateFormat = errorWorkbook.CreateDataFormat();

                ICellStyle dateStyle = errorWorkbook.CreateCellStyle();
                dateStyle.BorderTop = BorderStyle.Thin;
                dateStyle.BorderBottom = BorderStyle.Thin;
                dateStyle.BorderLeft = BorderStyle.Thin;
                dateStyle.BorderRight = BorderStyle.Thin;
                dateStyle.WrapText = true;
                dateStyle.VerticalAlignment = VerticalAlignment.Center;

                int rowIndex = 0;
                IRow firstrow = sampleShet.CreateRow(rowIndex);
                ICell title01 = firstrow.CreateCell(0);
                title01.SetCellValue("項次");
                title01.CellStyle = cellStyle;
                ICell title02 = firstrow.CreateCell(1);
                title02.SetCellValue("官兵個人代碼");
                title02.CellStyle = cellStyle;
                ICell title03 = firstrow.CreateCell(2);
                title03.SetCellValue("異動年度");
                title03.CellStyle = cellStyle;
                ICell title04 = firstrow.CreateCell(3);
                title04.SetCellValue("異動點數");
                title04.CellStyle = cellStyle;
                ICell title05 = firstrow.CreateCell(4);
                title05.SetCellValue("異動類別");
                title05.CellStyle = cellStyle;
                ICell title06 = firstrow.CreateCell(5);
                title06.SetCellValue("備註");
                title06.CellStyle = cellStyle;

                rowIndex++;
                int maxColumns = 0;
                foreach (var s in sample)
                {
                    IRow sampleRow = sampleShet.CreateRow(rowIndex);

                    ICell cell01 = sampleRow.CreateCell(0);
                    cell01.SetCellValue(s["ItemNo"].ToString());
                    cell01.CellStyle = cellStyle;

                    ICell cell02 = sampleRow.CreateCell(1);
                    cell02.SetCellValue(s["MilitaryNumber"].ToString());
                    cell02.CellStyle = cellStyle;

                    ICell cell03 = sampleRow.CreateCell(2);
                    cell03.SetCellValue(s["PointsYear"].ToString());
                    cell03.CellStyle = cellStyle;

                    ICell cell04 = sampleRow.CreateCell(3);
                    cell04.SetCellValue(s["AdjustmentPoints"].ToString());
                    cell04.CellStyle = cellStyle;

                    ICell cell05 = sampleRow.CreateCell(4);
                    cell05.SetCellValue(s["DataStatus"].ToString());
                    cell05.CellStyle = cellStyle;

                    ICell cell06 = sampleRow.CreateCell(5);
                    cell06.SetCellValue(s["Note"].ToString());
                    cell06.CellStyle = dateStyle;


                    rowIndex++;
                    maxColumns = Math.Max(maxColumns, sampleRow.LastCellNum);
                }

                for (int i = 0; i < maxColumns; i++)
                {
                    sampleShet.SetColumnWidth(maxColumns, 20 * 256);
                }
                MemoryStream ms = new MemoryStream();
                errorWorkbook.Write(ms);
                return File(ms.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"EC後台-{execDesc}-匯入格式.xlsx");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"{execDesc}發生錯誤");
                return BadRequest($"{execDesc}發生錯誤");
            }
        }

        /// <summary>
        /// 上傳專案會員資料檔案
        /// </summary>
        /// <param name="file"></param>
        /// <returns></returns>
        [HttpPost("importSpecialExcel")]
        public async Task<ActionResult> importSpecialExcelAsync(IFormFile file)
        {
            string execDesc = "上傳專案會員資料檔案";
            _logger.LogInformation($"{execDesc}開始");
            try
            {
                var result = await _importMemberService.ImportSpecialExcelAsync(file);
                if (result.Success)
                {
                    long userImportId = result.Value[SimplConstants.IMPORT_ID];
                    UserImport entity = _importMemberService.GetUserImport(userImportId);
                    if (entity == null)
                    {
                        _logger.LogWarning($"{execDesc}失敗，查無匯入結果");
                        return Json(Result.Fail<Dictionary<string, long>>($"{execDesc}失敗，查無匯入結果"));
                    }

                    using MemoryStream ms = new MemoryStream();
                    _importMemberService.GetImportSpecialExcelResult(userImportId).Write(ms);
                    Response.Clear();
                    Response.Headers.Add("Content-Disposition", string.Format("attachment; filename=\"{0}\"; filename*=UTF-8''{0}", HttpUtility.UrlEncode(entity.FileName)));
                    _logger.LogInformation($"{execDesc}成功，並產生結果檔案");
                    return File(ms.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"{file.FileName}-匯入結果.xlsx");
                }
                _logger.LogWarning($"{execDesc}失敗，匯入檔案失敗 result:{JsonConvert.SerializeObject(result, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
                return Json(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"{execDesc}發生錯誤");
                return Json(Result.Fail<Dictionary<string, long>>($"{execDesc}失敗，發生錯誤"));
            }
        }
        #endregion


        [HttpPost("exportWeekendRepost")]
        public async Task<ActionResult> ExportWeekendRepost([FromBody]WeekendReport request)
        {
            string execDesc = "匯出週報檔案";
            _logger.LogInformation($"{execDesc}開始");
            try
            {
                using MemoryStream ms = new MemoryStream();
                _importMemberService.GetExportWeekendReportNew(request).Write(ms);
                Response.Clear();
                Response.Headers.Add("Content-Disposition", string.Format("attachment; filename=\"{0}\"; filename*=UTF-8''{0}", HttpUtility.UrlEncode("週報檔案")));
                _logger.LogInformation($"{execDesc}成功，並產生結果檔案");
                return File(ms.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"週報檔案_{DateTime.Now.Year-1911}{DateTime.Now.ToString("MMdd")}.xlsx");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"{execDesc}發生錯誤");
                return Json(Result.Fail<Dictionary<string, long>>($"{execDesc}失敗，發生錯誤"));
            }
        }

        //[HttpPost("querySmsMPush")]
        //public async Task<ActionResult> QuerySmsMPush(long sssId, long mslId)
        //{
        //    string execDesc = "查詢簡訊發送結果";
        //    _logger.LogInformation($"{execDesc}開始");
        //    try
        //    {
        //        var msl = _messageSendLogRepository.Query().Where(x => x.Id == mslId).FirstOrDefault();
        //        var msl = _messageSendLogRepository.Query().Where(x => x.Id == mslId).FirstOrDefault();
        //        await _memberService.querySmsMPush(phoneNumber, messageId);
        //        return Json(Result.Success("查詢成功"));
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex, $"{execDesc}發生錯誤");
        //        return Json(Result.Fail<Dictionary<string, long>>($"{execDesc}失敗，發生錯誤"));
        //    }
        //}
    }
}
