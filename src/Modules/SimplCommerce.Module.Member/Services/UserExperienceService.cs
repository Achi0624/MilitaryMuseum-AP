using System;
using Microsoft.Extensions.Logging;
using SimplCommerce.Infrastructure.Data;
using SimplCommerce.Module.Catalog.Models;
using SimplCommerce.Module.Core.Extensions;
using System.Threading.Tasks;
using SimplCommerce.Module.Core.Services;
using SimplCommerce.Module.Member.Areas.Member.ViewModels;
using System.Linq;
using SimplCommerce.Module.Core.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using SimplCommerce.Infrastructure;
using NPOI.SS.Formula.Functions;
using SimplCommerce.Module.Orders.Models;
using Microsoft.Extensions.Configuration;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;

namespace SimplCommerce.Module.Member.Services
{
    public class UserExperienceService : IUserExperienceService
    {
        private readonly ILogger _logger;
        private readonly IApiLogService _apiLogServiceRepository;
        private readonly IWorkContext _workContext;
        private readonly IRepository<UserExperience> _userExperienceRepository;
        private readonly IConfiguration _configuration;
        private readonly IRepository<MessageSendLog> _messageSendLogRepository;
        private readonly IRepository<PhysicalChannel.Models.PhysicalChannel> _physicalChannelRepository;
        private readonly IRepository<SystemValue> _systemValueRepository;

        public UserExperienceService
            (
                ILoggerFactory loggerFactory,
                IApiLogService apiLogServiceRepository,
                IWorkContext workContext,
                IRepository<UserExperience> userExperienceRepository,
                IConfiguration configuration,
                IRepository<MessageSendLog> messageSendLogRepository,
                IRepository<PhysicalChannel.Models.PhysicalChannel> physicalChannelRepository,
                IRepository<SystemValue> systemValueRepository
            )
        {
            _logger = loggerFactory.CreateLogger<UserService>();
            _apiLogServiceRepository = apiLogServiceRepository;
            _workContext = workContext;
            _userExperienceRepository = userExperienceRepository;
            _configuration = configuration;
            _messageSendLogRepository = messageSendLogRepository;
            _physicalChannelRepository = physicalChannelRepository;
            _systemValueRepository = systemValueRepository;
        }

        public async Task<UserExperienceQueryResponse> Query(UserExperienceQueryForm form, long userId)
        {
            string exeDesc = "使用者體驗查詢";

            try
            {
                _logger.LogInformation($"{exeDesc}開始");

                var userExperienceList = _userExperienceRepository.Query().Where(x => x.Type == form.UserExperienceType && x.CreatedById == userId);

                if(form.UserExperienceType.Equals(SimplConstants.USER_EXPERIENCE_PC))
                {
                    userExperienceList = userExperienceList.Include(x => x.PhysicalChannel);
                }

                var result = await userExperienceList
                    .OrderByDescending(x => x.CreatedOn)
                    .Select(x => new UserExperienceItem
                    {
                        Nickname = x.CreateBy.Nickname,
                        Score = x.Score,
                        ScoreReason = x.ScoreReason,
                        CreateOn = x.CreatedOn,
                        PC_Name = x.PhysicalChannel.PC_Name
                    })
                    .ToListAsync();

                UserExperienceQueryResponse res = new UserExperienceQueryResponse()
                {
                    Code = 200,
                    Message = "查詢成功",
                    data = result
                };

                return res;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"{exeDesc} 發生錯誤");
                return new UserExperienceQueryResponse()
                    {
                        Code = -1,
                        Message = "查詢發生錯誤",
                        data = null
                    };
            }
        }

        public async Task<UserExperienceResponse> Save(UserExperienceSaveForm form, User user)
        {
            string exeDesc = "使用者體驗新增";
            _logger.LogInformation($"{exeDesc}開始");

            try
            {
                using var transactionOrder = _userExperienceRepository.BeginTransaction();
                try
                {
                    UserExperience ue = new UserExperience
                    {
                        Type = form.UserExperienceType,
                        PC_Id = form.PC_Id,
                        Score = form.Score,
                        ScoreReason = form.ScoreReason,
                        CreatedById = user.Id,
                        CreatedOn = DateTime.Now
                    };
                    _userExperienceRepository.Add(ue);
                    await _userExperienceRepository.SaveChangesAsync();

                    if (form.UserExperienceType == SimplConstants.USER_EXPERIENCE_PC && form.PC_Id != null)
                    {
                        await CalculatePCScore(form.PC_Id.Value);
                    }

                    

                    SendMessage(form, user);
                    transactionOrder.Commit();

                }
                catch (Exception e)
                {
                    transactionOrder.Rollback();
                    return new UserExperienceResponse
                    {
                        Code = -1,
                        Message = "系統錯誤-使用者體驗新增未完成"
                    };
                }

                return new UserExperienceResponse
                {
                    Code = 200,
                    Message = "填寫完成"
                };
            }
            catch (Exception ex)
            {
                _logger.LogError($"{exeDesc} 發生錯誤", ex);
                return new UserExperienceResponse
                {
                    Code = -1,
                    Message = "系統忙碌中，請稍後。"
                };
            }
        }

        public async Task<UserExperienceQueryByBgResponse> QueryByBg(UserExperienceQueryByBgForm form)
        {
            string exeDesc = "使用者體驗查詢";

            try
            {
                _logger.LogInformation($"{exeDesc}開始");

                var userExperienceList = _userExperienceRepository
                    .Query()
                    .Include(x => x.CreateBy)
                    .Where(x => x.Type == form.UserExperienceType);

                if (form.UserExperienceType.Equals(SimplConstants.USER_EXPERIENCE_PC))
                {
                    userExperienceList = userExperienceList.Include(x => x.PhysicalChannel);
                }

                if (!string.IsNullOrEmpty(form.MilitaryNumber))
                {
                    // 模糊搜尋
                    userExperienceList = userExperienceList.Where(x => x.CreateBy.MilitaryNumber.Contains(form.MilitaryNumber));
                }

                if (!string.IsNullOrEmpty(form.Nickname))
                {
                    // 模糊搜尋
                    userExperienceList = userExperienceList.Where(x => x.CreateBy.Nickname.Contains(form.Nickname));
                }

                if (form.MemberType > 0)
                {
                    // 模糊搜尋
                    userExperienceList = userExperienceList.Where(x => x.CreateBy.MemberType == form.MemberType);
                }

                if (form.IsVip == 1 || form.IsVip == 2)
                {
                    bool vip = false;
                    if (form.IsVip == 1)
                    {
                        vip = true;
                    }
                    userExperienceList = userExperienceList.Where(x => x.CreateBy.IsVip == vip);
                }

                if (form.StartTime != null)
                {
                    userExperienceList = userExperienceList.Where(x => x.CreatedOn > form.StartTime);
                }

                if (form.EndTime != null)
                {
                    userExperienceList = userExperienceList.Where(x => x.CreatedOn <= form.EndTime.Value.AddDays(1));
                }

                if (!string.IsNullOrEmpty(form.PC_Name))
                {
                    userExperienceList = userExperienceList.Where(x => x.PhysicalChannel.PC_Name.Contains(form.PC_Name));
                }

                if (form.Score > 0)
                {
                    if (form.Score == 12)
                    {
                        userExperienceList = userExperienceList.Where(x => x.Score == 1 || x.Score == 2);
                    }
                    else if (form.Score == 45)
                    {
                        userExperienceList = userExperienceList.Where(x => x.Score == 4 || x.Score == 5);
                    }
                    else
                    {
                        userExperienceList = userExperienceList.Where(x => x.Score == form.Score);
                    }
                }

                userExperienceList = userExperienceList.OrderByDescending(x => x.CreatedOn);

                // 每頁顯示的記錄數
                var pageSize = form.ItemsPerPage; 

                // 計算總記錄數
                var totalRecords = userExperienceList.Count();

                var totalPages = 0;

                if (form.CurrentPage > 0)
                {
                    // 計算總頁數
                    totalPages = (int)Math.Ceiling((double)totalRecords / pageSize);

                    // 計算要跳過的記錄數量
                    var recordsToSkip = (form.CurrentPage - 1) * pageSize;

                    userExperienceList = userExperienceList.Skip(recordsToSkip).Take(pageSize);
                }

                var result = await userExperienceList
                    .Select(x => new UserExperienceByBgItem
                    {
                        Nickname = x.CreateBy.Nickname,
                        Score = x.Score,
                        ScoreReason = x.ScoreReason,
                        CreateOn = x.CreatedOn,
                        PC_Name = x.PhysicalChannel.PC_Name,
                        MilitaryNumber = x.CreateBy.MilitaryNumber,
                        MemberType = x.CreateBy.MemberType ?? 0,
                        IsVip = x.CreateBy.IsVip
                    })
                    .ToListAsync();

                UserExperienceQueryByBgResponse res = new UserExperienceQueryByBgResponse()
                {
                    Code = 200,
                    Message = "查詢成功",
                    data = result,
                    TotalPages = totalPages,
                    TotalRecords = totalRecords,
                    CurrentPage = form.CurrentPage
                };

                return res;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"{exeDesc} 發生錯誤");
                return new UserExperienceQueryByBgResponse()
                {
                    Code = -1,
                    Message = "查詢發生錯誤",
                    data = null
                };
            }
        }

        public async Task<UserExperienceQueryByReportResponse> QueryByReport(UserExperienceQueryByReportForm form)
        {
            string exeDesc = "門市體驗統計查詢";

            try
            {
                _logger.LogInformation($"{exeDesc}開始");

                var pcList = _physicalChannelRepository.Query().Include(x => x.City).Where(x => x.Status);

                if (form.CityId > 0)
                {
                    pcList = pcList.Where(x => x.CityId == form.CityId);
                }

                if (!string.IsNullOrEmpty(form.PC_Name))
                {
                    pcList = pcList.Where(x => x.PC_Name.Contains(form.PC_Name));
                }

                if (form.ScoreOptions > 0)
                {
                    if (form.ScoreOptions == 1)
                    {
                        pcList = pcList.Where(x => x.ScoreAverage != null && x.ScoreAverage >= 1 && x.ScoreAverage < 2);
                    }
                    else if (form.ScoreOptions == 2)
                    {
                        pcList = pcList.Where(x => x.ScoreAverage != null && x.ScoreAverage >= 2 && x.ScoreAverage < 3);
                    }
                    else if (form.ScoreOptions == 3)
                    {
                        pcList = pcList.Where(x => x.ScoreAverage != null && x.ScoreAverage >= 3 && x.ScoreAverage < 4);
                    }
                    else if (form.ScoreOptions == 4)
                    {
                        pcList = pcList.Where(x => x.ScoreAverage != null && x.ScoreAverage >= 4 && x.ScoreAverage <= 5);
                    }
                }

                pcList = pcList.OrderByDescending(x => x.ScoreAverage).ThenByDescending(x => x.ScoreCount);

                // 每頁顯示的記錄數
                var pageSize = form.ItemsPerPage;

                // 計算總記錄數
                var totalRecords = pcList.Count();
                var totalPages = 0;
                if(form.CurrentPage > 0)
                {
                    // 計算總頁數
                    totalPages = (int)Math.Ceiling((double)totalRecords / pageSize);

                    // 計算要跳過的記錄數量
                    var recordsToSkip = (form.CurrentPage - 1) * pageSize;
                    pcList = pcList.Skip(recordsToSkip).Take(pageSize);
                }
               
                var resultList = pcList.ToList();

                List<UserExperienceByReportItem> result = new List<UserExperienceByReportItem>();

                foreach (var pc in resultList) 
                { 
                    var ue = _userExperienceRepository.Query()
                        .Where(x => x.Type == SimplConstants.USER_EXPERIENCE_PC && x.PC_Id == pc.Id);

                    UserExperienceByReportItem userExperienceByReportItem = new UserExperienceByReportItem
                    {
                        PC_Id = pc.Id,
                        CityId = pc.CityId,
                        City = pc.City.Value,
                        PC_Name = pc.PC_Name,
                        ScoreCount = pc.ScoreCount != null ? pc.ScoreCount.Value : 0,
                        ScoreAverage = pc.ScoreAverage != null ? pc.ScoreAverage.Value : 0,
                        OneCount = ue.Where(x => x.Score == 1).Count(),
                        TwoCount = ue.Where(x => x.Score == 2).Count(),
                        ThreeCount = ue.Where(x => x.Score == 3).Count(),
                        FourCount = ue.Where(x => x.Score == 4).Count(),
                        FiveCount = ue.Where(x => x.Score == 5).Count(),
                    };

                    result.Add(userExperienceByReportItem);
                }

                UserExperienceQueryByReportResponse res = new UserExperienceQueryByReportResponse()
                {
                    Code = 200,
                    Message = "查詢成功",
                    data = result,
                    TotalPages = totalPages,
                    TotalRecords = totalRecords,
                    CurrentPage = form.CurrentPage
                };

                return res;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"{exeDesc} 發生錯誤");
                return new UserExperienceQueryByReportResponse()
                {
                    Code = -1,
                    Message = "查詢發生錯誤",
                    data = null
                };
            }
        }

        public IWorkbook BgExportAPP(List<UserExperienceByBgItem> data)
        {
            string exeDesc = $"APP體驗意見匯出Excel";
            _logger.LogInformation($"{exeDesc} 開始");

            #region excel 宣告設定
            //建立Excel
            IWorkbook workbook = new XSSFWorkbook();
            ISheet productSheet = workbook.CreateSheet($"APP體驗意見");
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

            IRow userExperienceRow;
            ICell userExpCell;
            int userExRowIndex = default;
            int col = -1;
            userExperienceRow = productSheet.CreateRow(userExRowIndex++);
            #endregion

            //_logger.LogInformation($"{exeDesc} 確認點，填入標頭以及設定欄位寬度");
            foreach (KeyValuePair<int, string> dict in new Dictionary<int, string> { { ++col, "評價日期" }, { ++col, "個人代碼" }, { ++col, "姓名" }, { ++col, "身份" },
                 { ++col, "是否為VIP" },{ ++col, "體驗評分" },{ ++col, "意見" }})
            {
                int key = dict.Key;
                userExpCell = userExperienceRow.CreateCell(dict.Key);
                userExpCell.SetCellValue(dict.Value);
                userExpCell.CellStyle = styleTitle;
            }
            int[] width = { 40, 15, 15, 15, 15, 15, 50 };
            for (int c = 0; c <= col; c++)
            {
                productSheet.SetColumnWidth(c, width[c] * 256);
            }

            //_logger.LogInformation($"{exeDesc} 確認點，填入資料");
            Dictionary<int, string> userExperienceListDict;
            foreach (var d in data)
            {
                col = -1;
                userExperienceListDict = new() {
                            { ++col, d.CreateOn.ToString() ?? string.Empty},
                            { ++col, d.MilitaryNumber ?? string.Empty },
                            { ++col, d.Nickname ?? string.Empty },
                            { ++col, GetMemberType(d.MemberType) },
                            { ++col, (d.IsVip ? "是" : "否") ?? string.Empty },
                            { ++col, d.Score.ToString() ?? string.Empty },
                            { ++col, d.ScoreReason ?? string.Empty },
                        };
                userExperienceRow = productSheet.CreateRow(userExRowIndex++);
                foreach (KeyValuePair<int, string> dict in userExperienceListDict)
                {
                    int key = dict.Key;
                    userExpCell = userExperienceRow.CreateCell(key);
                    userExpCell.SetCellValue(dict.Value);
                    userExpCell.CellStyle = (style);
                }
            }
            _logger.LogInformation($"{exeDesc} 確認點，填入完畢，回傳");
            return workbook;
        }

        public IWorkbook BgExportPc(List<UserExperienceByBgItem> data)
        {
            string exeDesc = $"門市體驗意見匯出Excel";
            _logger.LogInformation($"{exeDesc} 開始");

            #region excel 宣告設定
            //建立Excel
            IWorkbook workbook = new XSSFWorkbook();
            ISheet userExpSheet = workbook.CreateSheet($"門市體驗意見");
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

            IRow userExpRow;
            ICell userExpCell;
            int userExpRowIndex = default;
            int col = -1;
            userExpRow = userExpSheet.CreateRow(userExpRowIndex++);
            #endregion

            //_logger.LogInformation($"{exeDesc} 確認點，填入標頭以及設定欄位寬度");
            foreach (KeyValuePair<int, string> dict in new Dictionary<int, string> { { ++col, "評價日期" }, { ++col, "個人代碼" }, { ++col, "姓名" }, { ++col, "身份" },
                 { ++col, "是否為VIP" },{ ++col, "門市名稱" },{ ++col, "體驗評分" },{ ++col, "意見" }})
            {
                int key = dict.Key;
                userExpCell = userExpRow.CreateCell(dict.Key);
                userExpCell.SetCellValue(dict.Value);
                userExpCell.CellStyle = styleTitle;
            }
            int[] width = { 40, 15, 15, 15, 15, 30, 15, 50 };
            for (int c = 0; c <= col; c++)
            {
                userExpSheet.SetColumnWidth(c, width[c] * 256);
            }

            //_logger.LogInformation($"{exeDesc} 確認點，填入資料");
            Dictionary<int, string> userExperienceListDict;
            foreach (var d in data)
            {
                col = -1;
                userExperienceListDict = new() {
                            { ++col, d.CreateOn.ToString() ?? string.Empty},
                            { ++col, d.MilitaryNumber ?? string.Empty },
                            { ++col, d.Nickname ?? string.Empty },
                            { ++col, GetMemberType(d.MemberType) },
                            { ++col, (d.IsVip ? "是" : "否") ?? string.Empty },
                            { ++col, d.PC_Name ?? string.Empty },
                            { ++col, d.Score.ToString() ?? string.Empty },
                            { ++col, d.ScoreReason ?? string.Empty },
                        };
                userExpRow = userExpSheet.CreateRow(userExpRowIndex++);
                foreach (KeyValuePair<int, string> dict in userExperienceListDict)
                {
                    int key = dict.Key;
                    userExpCell = userExpRow.CreateCell(key);
                    userExpCell.SetCellValue(dict.Value);
                    userExpCell.CellStyle = (style);
                }
            }
            _logger.LogInformation($"{exeDesc} 確認點，填入完畢，回傳");
            return workbook;
        }

        public IWorkbook BgExportPcReport(List<UserExperienceByReportItem> data)
        {
            string exeDesc = $"門市體驗意見匯出Excel";
            _logger.LogInformation($"{exeDesc} 開始");

            #region excel 宣告設定
            //建立Excel
            IWorkbook workbook = new XSSFWorkbook();
            ISheet productSheet = workbook.CreateSheet($"門市體驗意見");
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

            IRow userexperienceRow;
            ICell productCell;
            int productRowIndex = default;
            int col = -1;
            userexperienceRow = productSheet.CreateRow(productRowIndex++);
            #endregion

            //_logger.LogInformation($"{exeDesc} 確認點，填入標頭以及設定欄位寬度");
            foreach (KeyValuePair<int, string> dict in new Dictionary<int, string> { { ++col, "縣市" }, { ++col, "門市名稱" }, { ++col, "評分次數" },
                 { ++col, "平均分數" },{ ++col, "1分總次數" },{ ++col, "2分總次數" },{ ++col, "3分總次數" },{ ++col, "4分總次數" },{ ++col, "5分總次數" },})
            {
                int key = dict.Key;
                productCell = userexperienceRow.CreateCell(dict.Key);
                productCell.SetCellValue(dict.Value);
                productCell.CellStyle = styleTitle;
            }
            int[] width = { 15, 30, 15, 15, 15, 15, 15, 15, 15 };
            for (int c = 0; c <= col; c++)
            {
                productSheet.SetColumnWidth(c, width[c] * 256);
            }

            //_logger.LogInformation($"{exeDesc} 確認點，填入資料");
            Dictionary<int, string> userExperienceListDict;
            foreach (var d in data)
            {
                col = -1;
                userExperienceListDict = new() {
                            { ++col, d.City ?? string.Empty},
                            { ++col, d.PC_Name ?? string.Empty },
                            { ++col, d.ScoreCount.ToString() ?? string.Empty },
                            { ++col, d.ScoreAverage.ToString() ?? string.Empty },
                            { ++col, d.OneCount.ToString() ?? string.Empty },
                            { ++col, d.TwoCount.ToString() ?? string.Empty },
                            { ++col, d.ThreeCount.ToString() ?? string.Empty },
                            { ++col, d.FourCount.ToString() ?? string.Empty },
                            { ++col, d.FiveCount.ToString() ?? string.Empty },
                        };
                userexperienceRow = productSheet.CreateRow(productRowIndex++);
                foreach (KeyValuePair<int, string> dict in userExperienceListDict)
                {
                    int key = dict.Key;
                    productCell = userexperienceRow.CreateCell(key);
                    productCell.SetCellValue(dict.Value);
                    productCell.CellStyle = (style);
                }
            }
            _logger.LogInformation($"{exeDesc} 確認點，填入完畢，回傳");
            return workbook;
        }

        private bool SendMessage(UserExperienceSaveForm form, User user)
        {
            string execDesc = "心願商品-發送通知客服";
            try
            {
                string notifyEmailF = _configuration["config:WHNotifyEmailA"];
                List<string> mailList = notifyEmailF.Split(',').ToList();
                List<MessageSendLog> mslList = new List<MessageSendLog>();

                // 動態插入 HTML 樣板
                string htmlTemplate = "";
                if (form.UserExperienceType == SimplConstants.USER_EXPERIENCE_PC)
                {
                    var pc = _physicalChannelRepository.Query().FirstOrDefault(x => x.Id == form.PC_Id);

                    htmlTemplate = $@"<div><p>系統管理者 您好：</p><p>系統於 {GetTaiwanDate()} {DateTime.Now:HH:mm} 收到會員填寫門市體驗評價，請查看。</p><p>門市名稱：{pc.PC_Name}</p><p>體驗評分：{form.Score} 分</p><p>意見：{form.ScoreReason}</p><p><strong>【會員資料】</strong><br>個人代碼：{user.MilitaryNumber}<br>姓名：{user.Nickname}<br>身分：{GetMemberType(user.MemberType)}<br>VIP：{(user.IsVip ? "是" : "否")}<br></p><p>此信件為系統自動發送，請勿回覆。</p><p>陸軍服裝供售站 {GetTaiwanDate()}</p></div>";
                }
                else
                {
                    htmlTemplate = $@"<div><p>系統管理者 您好：</p><p>系統於 {GetTaiwanDate()} {DateTime.Now:HH:mm} 收到會員填寫APP體驗評價，請查看。</p><p>體驗評分：{form.Score} 分</p><p>意見：{form.ScoreReason}</p><p><strong>【會員資料】</strong><br>個人代碼：{user.MilitaryNumber}<br>姓名：{user.Nickname}<br>身分：{GetMemberType(user.MemberType)}<br>VIP：{(user.IsVip ? "是" : "否")}<br></p><p>此信件為系統自動發送，請勿回覆。</p><p>陸軍服裝供售站 {GetTaiwanDate()}</p></div>";
                }


                


                for (int i = 0; i < mailList.Count; i++)
                {
                    MessageSendLog msl = new MessageSendLog
                    {
                        IsPush = false,
                        IsSms = false,
                        IsEmail = true,
                        IsHtml = true,
                        Title = form.UserExperienceType == SimplConstants.USER_EXPERIENCE_PC ? $"【{SimplConstants.EC_SYSTEM_NAME}】門市體驗通知" : $"【{SimplConstants.EC_SYSTEM_NAME}】APP體驗通知",
                        Content = htmlTemplate,
                        UserId = user.Id,
                        Email = mailList[i],
                        IsRightNow = true,
                        CreatedOn = DateTime.Now
                    };
                    mslList.Add(msl);
                }
                _messageSendLogRepository.AddRange(mslList);
                _messageSendLogRepository.SaveChanges();

                return true;
            }
            catch (Exception e)
            {
                _logger.LogError(e, $"{execDesc}-發生錯誤");
                return false;
            }
        }

        // 轉換會員身份的輔助方法
        private string GetMemberType(int? memberType)
        {
            var memberTypeDict = _systemValueRepository.Query().Where(x => x.Type == SimplConstants.MEMBERTYPE)
                .ToDictionary(
                    x => int.TryParse(x.Value, out int type) ? type : 0,
                    x => x.Name
                );

            string memberTypeName = memberTypeDict.ContainsKey(memberType.HasValue ? memberType.Value : 0) ? memberTypeDict[memberType.Value] : "";

            return memberTypeName;
        }

        private string GetTaiwanDate()
        {
            DateTime now = DateTime.Now;
            int taiwanYear = now.Year - 1911;  // 民國年 = 西元年 - 1911
            string taiwanDate = $"{taiwanYear}/{now:MM/dd}";

            return taiwanDate;
        }

        private async Task CalculatePCScore(long PC_Id)
        {
            var threeMonthsAgo = DateTime.Now.AddMonths(-3);
            var sixMonthsAgo = DateTime.Now.AddMonths(-6);
            var pc = await _physicalChannelRepository.Query().FirstOrDefaultAsync(x => x.Id == PC_Id);

            var ue = _userExperienceRepository.Query().Where(x => x.Type == SimplConstants.USER_EXPERIENCE_PC);

            // 查詢最近三個月的評分數量
            var threeMonthCount = ue
                .Where(x => pc.Id == x.PC_Id.Value && x.CreatedOn > threeMonthsAgo)
                .Count();

            // 如果有評分紀錄則計算平均，否則給 0
            var threeMonthAverage = threeMonthCount > 0
                ? ue
                    .Where(x => pc.Id == x.PC_Id.Value && x.CreatedOn > threeMonthsAgo)
                    .Average(x => x.Score)
                : 0;


            if (threeMonthAverage < 3.9)
            {
                var sixMonthCount = ue
                    .Where(x => pc.Id == x.PC_Id.Value && x.CreatedOn > sixMonthsAgo)
                    .Count();

                var sixMonthAverage = sixMonthCount > 0
                    ? ue
                        .Where(x => pc.Id == x.PC_Id.Value && x.CreatedOn > sixMonthsAgo)
                        .Average(x => x.Score)
                    : 0;

                if (sixMonthAverage < 3.9)
                {
                    pc.ScoreAverage = (decimal?)sixMonthAverage;
                }
                else
                {
                    var allCount = ue
                    .Where(x => pc.Id == x.PC_Id.Value)
                    .Count();

                    var allAverage = allCount > 0
                        ? ue
                            .Where(x => pc.Id == x.PC_Id.Value)
                            .Average(x => x.Score)
                        : 0;

                    pc.ScoreAverage = (decimal?)allAverage;
                }
            }
            else
            {
                pc.ScoreAverage = (decimal?)threeMonthAverage;
            }
            pc.ScoreCount = ue
                    .Where(x => pc.Id == x.PC_Id.Value)
                    .Count();
            pc.LatestUpdatedOn = DateTime.Now;
            pc.LatestUpdatedById = 10;
            await _physicalChannelRepository.SaveChangesAsync();
        }
    }
}
