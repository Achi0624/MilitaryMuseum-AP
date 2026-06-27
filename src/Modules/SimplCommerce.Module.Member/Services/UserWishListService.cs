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
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;

namespace SimplCommerce.Module.Member.Services
{
    public class UserWishListService : IUserWishListService
    {
        private readonly ILogger _logger;
        private readonly IApiLogService _apiLogServiceRepository;
        private readonly IWorkContext _workContext;
        private readonly IRepository<UserWishList> _userUserWishListRepository;
        private readonly IConfiguration _configuration;
        private readonly IRepository<MessageSendLog> _messageSendLogRepository;
        private readonly IRepository<SystemValue> _systemValueRepository;

        public UserWishListService
            (
                ILoggerFactory loggerFactory,
                IApiLogService apiLogServiceRepository,
                IWorkContext workContext,
                IRepository<UserWishList> userUserWishListRepository,
                IConfiguration configuration,
                IRepository<MessageSendLog> messageSendLogRepository,
                IRepository<SystemValue> systemValueRepository
            )
        {
            _logger = loggerFactory.CreateLogger<UserService>();
            _apiLogServiceRepository = apiLogServiceRepository;
            _workContext = workContext;
            _userUserWishListRepository = userUserWishListRepository;
            _configuration = configuration;
            _messageSendLogRepository = messageSendLogRepository;
            _systemValueRepository = systemValueRepository;
        }

        public async Task<UserWishListQueryResponse> Query(UserWishListRequest form, long userId)
        {
            string exeDesc = "使用者心願清單查詢";

            try
            {
                _logger.LogInformation($"{exeDesc}開始");

                var userExperienceList = _userUserWishListRepository.Query().Where(x => x.CreatedById == userId);

                var result = await userExperienceList
                    .OrderByDescending(x => x.CreatedOn)
                    .Select(x => new UserWishListItem
                    {
                        Content = x.Content,
                        HighestAcceptedPrice = x.HighestAcceptedPrice,
                        Nickname = x.CreateBy.Nickname,
                        CreateOn = x.CreatedOn,
                    })
                    .ToListAsync();

                UserWishListQueryResponse res = new UserWishListQueryResponse()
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
                return new UserWishListQueryResponse()
                    {
                        Code = -1,
                        Message = "查詢發生錯誤",
                        data = null
                    };
            }
        }

        public async Task<UserWishListResponse> Save(UserWishListSaveForm form, User user)
        {
            string exeDesc = "使用者心願清單新增";
            _logger.LogInformation($"{exeDesc}開始");

            try
            {
                using var transactionOrder = _userUserWishListRepository.BeginTransaction();
                try
                {
                    UserWishList userWishList = new UserWishList
                    {
                        Content = form.Content,
                        HighestAcceptedPrice = form.HighestAcceptedPrice,
                        CreatedById = user.Id,
                        CreatedOn = DateTime.Now
                    };
                    _userUserWishListRepository.Add(userWishList);
                    await _userUserWishListRepository.SaveChangesAsync();

                    SendMessage(form, user);

                    transactionOrder.Commit();
                }
                catch (Exception e)
                {
                    transactionOrder.Rollback();
                    return new UserWishListResponse
                    {
                        Code = -1,
                        Message = "系統錯誤-使用者心願清單新增未完成"
                    };
                }

                return new UserWishListResponse
                {
                    Code = 200,
                    Message = "填寫完成"
                };
            }
            catch (Exception ex)
            {
                _logger.LogError($"{exeDesc} 發生錯誤", ex);
                return new UserWishListResponse
                {
                    Code = -1,
                    Message = "系統忙碌中，請稍後。"
                };
            }
        }

        public async Task<UserWishListQueryByBgResponse> QueryByBg(UserWishListQueryForm form)
        {
            string exeDesc = "使用者心願清單查詢";

            try
            {
                _logger.LogInformation($"{exeDesc}開始");

                var userWishList = _userUserWishListRepository.Query();

                if (!string.IsNullOrEmpty(form.MilitaryNumber))
                {
                    // 模糊搜尋
                    userWishList = userWishList.Where(x => x.CreateBy.MilitaryNumber.Contains(form.MilitaryNumber));
                }

                if (!string.IsNullOrEmpty(form.Nickname))
                {
                    // 模糊搜尋
                    userWishList = userWishList.Where(x => x.CreateBy.Nickname.Contains(form.Nickname));
                }

                if (form.MemberType > 0)
                {
                    // 模糊搜尋
                    userWishList = userWishList.Where(x => x.CreateBy.MemberType == form.MemberType);
                }

                if (form.IsVip == 1 || form.IsVip == 2)
                {
                    bool vip = false;
                    if (form.IsVip == 1)
                    {
                        vip = true;
                    }
                    userWishList = userWishList.Where(x => x.CreateBy.IsVip == vip);
                }

                if (form.StartTime != null)
                {
                    userWishList = userWishList.Where(x => x.CreatedOn > form.StartTime);
                }

                if (form.EndTime != null)
                {
                    userWishList = userWishList.Where(x => x.CreatedOn <= form.EndTime.Value.AddDays(1));
                }

                userWishList = userWishList.OrderByDescending(x => x.CreatedOn);

                // 每頁顯示的記錄數
                var pageSize = form.ItemsPerPage;

                // 計算總記錄數
                var totalRecords = userWishList.Count();
                var totalPages = 0;
                if(form.CurrentPage > 0)
                {
                    // 計算總頁數
                    totalPages = (int)Math.Ceiling((double)totalRecords / pageSize);

                    // 計算要跳過的記錄數量
                    var recordsToSkip = (form.CurrentPage - 1) * pageSize;

                    userWishList = userWishList.Skip(recordsToSkip).Take(pageSize);
                }
                var result = await userWishList
                    .OrderByDescending(x => x.CreatedOn)
                    .Select(x => new UserWishListByBgItem
                    {
                        Content = x.Content,
                        HighestAcceptedPrice = x.HighestAcceptedPrice,
                        Nickname = x.CreateBy.Nickname,
                        CreateOn = x.CreatedOn,
                        MemberType = x.CreateBy.MemberType ?? 0,
                        MilitaryNumber = x.CreateBy.MilitaryNumber,
                        IsVip = x.CreateBy.IsVip
                    })
                    .ToListAsync();

                UserWishListQueryByBgResponse res = new UserWishListQueryByBgResponse()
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
                return new UserWishListQueryByBgResponse()
                {
                    Code = -1,
                    Message = "查詢發生錯誤",
                    data = null
                };
            }
        }

        public IWorkbook BgExport(List<UserWishListByBgItem> data)
        {
            string exeDesc = "心願商品匯出Excel";
            _logger.LogInformation($"{exeDesc} 開始");

            #region excel 宣告設定
            //建立Excel
            IWorkbook workbook = new XSSFWorkbook();
            ISheet userWishSheet = workbook.CreateSheet("商品評價");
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

            IRow userWishRow;
            ICell userWishCell;
            int userWishRowIndex = default;
            int col = -1;
            userWishRow = userWishSheet.CreateRow(userWishRowIndex++);
            #endregion

            //_logger.LogInformation($"{exeDesc} 確認點，填入標頭以及設定欄位寬度");
            foreach (KeyValuePair<int, string> dict in new Dictionary<int, string> { { ++col, "填寫日期" }, { ++col, "個人代碼" }, { ++col, "姓名" }, { ++col, "身份" },
                 { ++col, "是否為VIP" },{ ++col, "商品名稱/說明" },{ ++col, "最高接受價格" }})
            {
                int key = dict.Key;
                userWishCell = userWishRow.CreateCell(dict.Key);
                userWishCell.SetCellValue(dict.Value);
                userWishCell.CellStyle = styleTitle;
            }
            int[] width = { 40, 35, 35, 15, 15, 15, 15, 50 };
            for (int c = 0; c <= col; c++)
            {
                userWishSheet.SetColumnWidth(c, width[c] * 256);
            }

            //_logger.LogInformation($"{exeDesc} 確認點，填入資料");
            Dictionary<int, string> userWishListDict;
            foreach (var d in data)
            {
                col = -1;
                userWishListDict = new() {
                            { ++col, d.CreateOn.ToString() ?? string.Empty},
                            { ++col, d.MilitaryNumber ?? string.Empty },
                            { ++col, d.Nickname ?? string.Empty },
                            { ++col, GetMemberType(d.MemberType) },
                            { ++col, d.IsVip ? "是" : "否" ?? string.Empty },
                            { ++col, d.Content ?? string.Empty },
                            { ++col, d.HighestAcceptedPrice.ToString() ?? string.Empty }
                        };
                userWishRow = userWishSheet.CreateRow(userWishRowIndex++);
                foreach (KeyValuePair<int, string> dict in userWishListDict)
                {
                    int key = dict.Key;
                    userWishCell = userWishRow.CreateCell(key);
                    userWishCell.SetCellValue(dict.Value);
                    userWishCell.CellStyle = (style);
                }
            }
            _logger.LogInformation($"{exeDesc} 確認點，填入完畢，回傳");
            return workbook;
        }


        private bool SendMessage(UserWishListSaveForm form, User user)
        {
            string execDesc = "心願商品-發送通知客服";
            try
            {
                string notifyEmailF = _configuration["config:WHNotifyEmailA"];
                List<string> mailList = notifyEmailF.Split(',').ToList();
                List<MessageSendLog> mslList = new List<MessageSendLog>();

                // 動態插入 HTML 樣板
                string htmlTemplate = $@"<div><p>系統管理者 您好：</p><p>系統於 {GetTaiwanDate()} {DateTime.Now:HH:mm} 收到會員心願商品，請查看。</p><p>商品名稱/說明：{form.Content}</p><p>最高價格：{form.HighestAcceptedPrice} 元</p><p><strong>【會員資料】</strong><br>個人代碼：{user.MilitaryNumber}<br>姓名：{user.Nickname}<br>身分：{GetMemberType(user.MemberType)}<br>VIP：{(user.IsVip ? "是" : "否")}<br></p><p>此信件為系統自動發送，請勿回覆。</p><p>陸軍服裝供售站 {GetTaiwanDate()}</p></div>";


                for (int i = 0; i < mailList.Count; i++)
                {
                    MessageSendLog msl = new MessageSendLog
                    {
                        IsPush = false,
                        IsSms = false,
                        IsEmail = true,
                        IsHtml = true,
                        Title = $"【{SimplConstants.EC_SYSTEM_NAME}】心願商品通知",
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
    }
}
