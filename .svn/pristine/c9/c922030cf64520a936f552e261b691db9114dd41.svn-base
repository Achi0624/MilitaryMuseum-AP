using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using NPOI.SS.Formula.Functions;
using Newtonsoft.Json;
using SimplCommerce.Infrastructure.Data;
using SimplCommerce.Module.Case.Areas.Case.ViewModels;
using SimplCommerce.Module.Core.Areas.Core.Controllers;
using SimplCommerce.Module.Core.Extensions;
using SimplCommerce.Module.Core.Models;
using SimplCommerce.Module.Core.Services;
using SimplCommerce.Module.Member.Areas.Member.ViewModels;
using SimplCommerce.Module.Member.Services;
using NPOI.SS.UserModel;
using NPOI.SS.Util;
using NPOI.XSSF.UserModel;

namespace SimplCommerce.Module.Case.Services
{
    public class CaseListService : ICaseListService
    {
        private const string EntityTypeId = "CaseList";

        private readonly ILogger _logger;
        private readonly IRepository<Core.Models.Case> _repository;
        private readonly IRepository<Core.Models.CaseReply> _replyRepository;
        private readonly IRepository<User> _userRepository;
        private readonly IEntityService _entityService;
        private readonly IMemberService _memberService;
        private readonly IApiLogService _apiLogServiceRepository;
        private readonly ICaseCategoryService _caseCategoryServiceRepository;
        private readonly IWorkContext _workContext;


        public CaseListService(ILoggerFactory loggerFactory
            , IRepository<Core.Models.Case> repository
            , IRepository<Core.Models.CaseReply> replyRepository
            , IRepository<User> userRepository
            , IEntityService entityService
            , IMemberService memberService
            , IApiLogService apiLogServiceRepository
            , ICaseCategoryService caseCategoryServiceRepository
            , IWorkContext workContext)
        {
            _logger = loggerFactory.CreateLogger<ExternalApiController>();
            _repository = repository;
            _entityService = entityService;
            _replyRepository = replyRepository;
            _userRepository = userRepository;
            _memberService = memberService;
            _apiLogServiceRepository = apiLogServiceRepository;
            _caseCategoryServiceRepository = caseCategoryServiceRepository;
            _workContext = workContext;
        }

        public async Task Create(Core.Models.Case caseItem)
        {
            using (var transaction = _repository.BeginTransaction())
            {
                _repository.Add(caseItem);
                await _repository.SaveChangesAsync();
                transaction.Commit();
            }
        }

        public async Task Update(Core.Models.Case caseItem)
        {
            await _repository.SaveChangesAsync();
        }

        public async Task Delete(long id)
        {
            var caseItem = _repository.Query().First(x => x.Id == id);
            await Delete(caseItem);
        }

        public async Task Delete(Core.Models.Case caseItem)
        {
            //caseItem.IsDeleted = true;
            await _entityService.Remove(caseItem.Id, EntityTypeId);
            _repository.SaveChanges();
        }

        /// <summary>
        /// 查詢客服案件清單
        /// </summary>
        /// <param name="form"></param>
        /// <returns></returns>
        public async Task<Dictionary<string, object>> QueryCaseList(CaseListQueryForm form)
        {
            _logger.LogInformation("後臺客服案件清單查詢開始");
            int pageSize = 10;
            //string? memberType = form.MemberType == 1 ? MemberTypeConstants.ACTIVE_DUTY_MILITARY : form.MemberType == 2 ? MemberTypeConstants.VETERAN : form.MemberType == 3 ? MemberTypeConstants.MILITARY_DEPENDENTS : null;

            var caseList = await _repository.Query()
                .Select(c => new
                {
                    c.Id,
                    c.CsNo,
                    c.CS_CCId,
                    c.RelatedOrderNo,
                    c.Customer,
                    c.ClosedOn,
                    c.CS_CC.Name,
                    c.CellPhone,
                    c.Status,
                    c.LatestUpdatedOn,
                    c.CaseTime,
                    c.Identity,
                    c.CustomerId,
                    c.Sex
                })
                .ToListAsync();

            var userList = await _userRepository.Query()
                //.Where(x => (form.MemberType == 0 || x.MemberType == form.MemberType)
                //    && (string.IsNullOrEmpty(form.MilitaryNumber) || x.MilitaryNumber == form.MilitaryNumber))
                .Select(x => new
                {
                    x.Id,
                    x.MilitaryNumber,
                    x.MemberType,
                    x.IsVip,
                    x.IsInstructor
                })
                .ToListAsync();

            var replyList = _replyRepository.Query()
                .GroupBy(r => r.CS_CId)
                .Select(g => g.OrderBy(r => r.Id).FirstOrDefault())
                .AsEnumerable()
                //.Where(r => form.Keyword == null || r.Content.Contains(form.Keyword))
                .ToList();


            var query = from c in caseList
                        join u in userList on c.CustomerId equals u.Id.ToString() into userJoin
                        from user in userJoin.DefaultIfEmpty()  // 使用 left join
                        join r in replyList on c.Id equals r.CS_CId into replyJoin
                        from reply in replyJoin.DefaultIfEmpty()  // 使用 left join
                        select new
                        {
                            CaseId = c.Id,
                            c.CsNo,
                            c.CS_CCId,
                            c.RelatedOrderNo,
                            c.Customer,
                            c.ClosedOn,
                            c.Name, // 注意：這個地方的 c.Name 是從 caseList 中的 CS_CC.Name
                            c.CellPhone,
                            c.Status,
                            c.LatestUpdatedOn,
                            c.CaseTime,
                            c.Identity,
                            c.CustomerId,
                            c.Sex,
                            user?.MilitaryNumber,
                            user?.MemberType,
                            user?.IsVip,
                            user?.IsInstructor,
                            ReplyContent = reply?.Content,
                        };

            var result = query.Where(x => (string.IsNullOrEmpty(form.CsNo) || x.CsNo.Contains(form.CsNo))
                    && (form.CS_CCId == 0 || x.CS_CCId == form.CS_CCId)
                    && (form.Status == 0 || x.Status == form.Status || (form.Status == 99 && x.Status != 9))
                    && (string.IsNullOrEmpty(form.CellPhone) || x.CellPhone == form.CellPhone)
                    && (string.IsNullOrEmpty(form.Customer) || x.Customer == form.Customer)
                    && (string.IsNullOrEmpty(form.RelatedOrderNo) || x.RelatedOrderNo == form.RelatedOrderNo)
                    && (form.CaseTimeStart == null || form.CaseTimeEnd == null || (x.CaseTime >= form.CaseTimeStart && x.CaseTime <= form.CaseTimeEnd.Value.AddDays(1)))
                    && (form.ClosedOnStart == null || form.ClosedOnEnd == null || (x.ClosedOn >= form.ClosedOnStart && x.ClosedOn <= form.ClosedOnEnd.Value.AddDays(1)))
                    && (form.MemberType == 0 || x.MemberType == form.MemberType)
                    && (string.IsNullOrEmpty(form.MilitaryNumber) || x.MilitaryNumber == form.MilitaryNumber)
                    && (form.Keyword == null || x.ReplyContent.Contains(form.Keyword))
                    && (form.IsVip == 0 || x.IsVip == (form.IsVip == 1 ? true : form.IsVip == 1 ? false : null))
                    && (form.IsInstructor == 0 || x.IsInstructor == (form.IsInstructor == 1 ? true : form.IsInstructor == 1 ? false : null))
                    && (form.Sex == 0 || x.Sex == form.Sex))
                .AsEnumerable()
                .ToList()
                .OrderBy(x => x.Status)
                .ThenBy(x => x.CaseTime);

            int totalRecords = result.Count();
            int totalPages = (int)Math.Ceiling((double)totalRecords / pageSize);
            var data = result.Skip((form.Page - 1) * pageSize).Take(pageSize).ToList();

            var res = new Dictionary<string, object>
            {
                { "Data", data },
                { "TotalPages", totalPages },
                { "TotalRecords", totalRecords},
                { "Page", form.Page},
                { "Index", Enumerable.Range((form.Page - 1) * pageSize + 1, data.Count).ToList()}
            };
            _logger.LogInformation("後臺客服案件清單查詢結束");
            return res;
        }

        /// <summary>
        /// 結案客服案件
        /// </summary>
        /// <param name="caseId"></param>
        /// <returns></returns>
        public async Task<int> CloseCase(long caseId)
        {
            string exeDesc = "結案客服案件";
            _logger.LogInformation($"{exeDesc} 開始，案件ID：{caseId}");

            #region 系統操作紀錄
            //系統操作紀錄所需變數
            var currentUser = await _workContext.GetCurrentUser(); //取得使用者的資料
            string userIp = _workContext.GetUserIp(); //取得使用者的IP
            DateTime now = DateTime.Now;
            var beforeData = new Dictionary<string, object>();
            var afterData = new Dictionary<string, object>();
            var operationData = new Dictionary<string, object>();

            //系統操作紀錄
            SystemOperationLog sol = new SystemOperationLog
            {
                SystemType = 2,
                UserId = currentUser.Id,
                OperationType = OperationType.MODIFY,
                FunctionId = FunctionConstants.CASE_LIST,
                OperationTable = DataBaseConstants.CS_CASE,
                //OperationData = "",
                OperationDataCount = 1,
                //OperationBeforeContent = "",
                //OperationAfterContent = "",
                UserIp = userIp,
                OperationTime = now
            };
            #endregion

            try
            {
                var queryCase = _repository.Query().Where(x => x.Id == caseId).FirstOrDefault();
                if (queryCase != null)
                {
                    beforeData.Add("Status", queryCase.Status);
                    beforeData.Add("ClosedOn", queryCase.ClosedOn);
                    beforeData.Add("ClosedById", queryCase.ClosedById);

                    #region 更新客服案件狀態(結案)
                    queryCase.Status = 9;
                    queryCase.ClosedOn = now;
                    queryCase.ClosedById = currentUser.Id;
                    queryCase.LatestUpdatedOn = now;
                    queryCase.LatestUpdatedById = currentUser.Id;
                    await Update(queryCase);
                    #endregion

                    afterData.Add("Status", queryCase.Status);
                    afterData.Add("ClosedOn", queryCase.ClosedOn);
                    afterData.Add("ClosedById", queryCase.ClosedById);

                    operationData.Add("CaseId", queryCase.Id);
                    operationData.Add("CaseNo", queryCase.CsNo);
                    operationData.Add("UserId", queryCase.CustomerId);

                    sol.OperationData = JsonConvert.SerializeObject(operationData, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                    sol.OperationBeforeContent = JsonConvert.SerializeObject(beforeData, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                    sol.OperationAfterContent = JsonConvert.SerializeObject(afterData, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });

                    //儲存
                    _apiLogServiceRepository.AddOperationLog(sol);

                    #region 建立系統通知訊息
                    CaseNoticeForm caseNoticeForm = new CaseNoticeForm();
                    caseNoticeForm = new CaseNoticeForm
                    {
                        CsNo = queryCase.CsNo,
                        Class = 3,
                        IsEmail = true,
                        IsPush = true,
                        IsRightNow = true,
                        IsSms = true,
                        ScheduledDate = now

                    };

                    bool c = _memberService.CaseNotice(caseNoticeForm);
                    if (c)
                    {
                        _logger.LogInformation("客服案件推播 建立成功");
                    }
                    else
                    {
                        _logger.LogWarning("客服案件推播 建立失敗");
                    }
                    #endregion
                }
                else
                {
                    return 401;
                }

                return 200;
            }
            catch (Exception ex)
            {

                _logger.LogError(ex, $"{exeDesc}發生錯誤");
                return 400;
            }


        }

        public List<CaseExport> QueryCaseListForExport(CaseListQueryForm form)
        {
            _logger.LogInformation("後臺客服案件清單查詢(Export)開始");
            //int pageSize = 10;
            //string? memberType = form.MemberType == 1 ? MemberTypeConstants.ACTIVE_DUTY_MILITARY : form.MemberType == 2 ? MemberTypeConstants.VETERAN : form.MemberType == 3 ? MemberTypeConstants.MILITARY_DEPENDENTS : null;

            var caseList = _repository.Query()
                .Include(x => x.ClosedBy)
                .Select(c => new
                {
                    c.Id,
                    c.CsNo,
                    c.CS_CCId,
                    c.RelatedOrderNo,
                    c.Customer,
                    c.ClosedOn,
                    c.CS_CC.Name,
                    c.CellPhone,
                    c.Status,
                    c.LatestUpdatedOn,
                    c.CaseTime,
                    c.Identity,
                    c.CustomerId,
                    c.Sex,
                    c.Email,
                    c.LatestRepliedTime,
                    c.CreatedOn,
                    ClosedByName = c.ClosedBy.FullName,
                })
                .ToList();

            var userList = _userRepository.Query()
                //.Where(x => (form.MemberType == 0 || x.MemberType == form.MemberType)
                //    && (string.IsNullOrEmpty(form.MilitaryNumber) || x.MilitaryNumber == form.MilitaryNumber))
                .Select(x => new
                {
                    x.Id,
                    x.MilitaryNumber,
                    x.MemberType,
                    x.IsVip,
                    x.IsInstructor
                })
                .ToList();

            var replyList = _replyRepository.Query()
                .GroupBy(r => r.CS_CId)
                .Select(g => g.OrderBy(r => r.Id).FirstOrDefault())
                .AsEnumerable()
                //.Where(r => form.Keyword == null || r.Content.Contains(form.Keyword))
                .ToList();


            var query = from c in caseList
                        join u in userList on c.CustomerId equals u.Id.ToString() into userJoin
                        from user in userJoin.DefaultIfEmpty()  // 使用 left join
                        join r in replyList on c.Id equals r.CS_CId into replyJoin
                        from reply in replyJoin.DefaultIfEmpty()  // 使用 left join
                        select new
                        {
                            CaseId = c.Id,
                            c.CsNo,
                            c.CS_CCId,
                            c.RelatedOrderNo,
                            c.Customer,
                            c.ClosedOn,
                            c.Name, // 注意：這個地方的 c.Name 是從 caseList 中的 CS_CC.Name
                            c.CellPhone,
                            c.Status,
                            c.LatestUpdatedOn,
                            c.CaseTime,
                            c.Identity,
                            c.CustomerId,
                            user?.MilitaryNumber,
                            user?.MemberType,
                            ReplyContent = reply?.Content,
                            user?.IsVip,
                            user?.IsInstructor,
                            c.Sex,
                            c.Email,
                            c.LatestRepliedTime,
                            c.CreatedOn,
                            c.ClosedByName
                        };

            var result = query.Where(x => (string.IsNullOrEmpty(form.CsNo) || x.CsNo == form.CsNo)
                    && (form.CS_CCId == 0 || x.CS_CCId == form.CS_CCId)
                    && (form.Status == 0 || x.Status == form.Status || (form.Status == 99 && x.Status != 9))
                    && (string.IsNullOrEmpty(form.CellPhone) || x.CellPhone == form.CellPhone)
                    && (string.IsNullOrEmpty(form.Customer) || x.Customer == form.Customer)
                    && (string.IsNullOrEmpty(form.RelatedOrderNo) || x.RelatedOrderNo == form.RelatedOrderNo)
                    && (form.CaseTimeStart == null || form.CaseTimeEnd == null || (x.CaseTime >= form.CaseTimeStart && x.CaseTime <= form.CaseTimeEnd.Value.AddDays(1)))
                    && (form.ClosedOnStart == null || form.ClosedOnEnd == null || (x.ClosedOn >= form.ClosedOnStart && x.ClosedOn <= form.ClosedOnEnd.Value.AddDays(1)))
                    && (form.MemberType == 0 || x.MemberType == form.MemberType)
                    && (string.IsNullOrEmpty(form.MilitaryNumber) || x.MilitaryNumber == form.MilitaryNumber)
                    && (form.IsVip == 0 || x.IsVip == (form.IsVip == 1 ? true : form.IsVip == 1 ? false : null))
                    && (form.IsInstructor == 0 || x.IsInstructor == (form.IsInstructor == 1 ? true : form.IsInstructor == 1 ? false : null))
                    && (form.Keyword == null || x.ReplyContent.Contains(form.Keyword))
                    && (form.Sex == 0 || x.Sex == form.Sex))
                .Select(x => new CaseExport
                {
                    CsNo = x.CsNo,
                    CaseTime = x.CaseTime,
                    CS_CCId = _caseCategoryServiceRepository.queryCaseCategoryName(x.CS_CCId),
                    RelatedOrderNo = x.RelatedOrderNo,
                    MilitaryNumber = x.MilitaryNumber,
                    Customer = x.Customer,
                    Identity = x.Identity,
                    Sex = x.Sex == 1 ? "男" : "女",
                    CellPhone = x.CellPhone,
                    Email = x.Email,
                    Status = x.Status == 1 ? "等待客服回覆" : x.Status == 2 ? "客服已回覆" : x.Status == 9 ? "案件結案" : "其他",
                    LatestRepliedTime = x.LatestRepliedTime,
                    CreatedOn = x.CreatedOn,
                    LatestUpdatedOn = x.LatestUpdatedOn,
                    ClosedByName = x.ClosedByName,
                    ClosedOn = x.ClosedOn,
                })
                //.AsEnumerable()
                .OrderBy(x => x.Status)
                .ThenBy(x => x.CaseTime)
                .ToList();

            _logger.LogInformation("後臺客服案件清單查詢(Export)結束");
            return result;
        }

        public IWorkbook BgExportCase(List<CaseExport> caseList)
        {
            //建立Excel
            IWorkbook workbook = new XSSFWorkbook();
            ISheet caseSheet = workbook.CreateSheet("客服案件資料匯出");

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

            IRow caseRow;
            ICell caseCell;
            int caseRowIndex = default;
            caseRow = caseSheet.CreateRow(caseRowIndex++);

            foreach (KeyValuePair<int, string> dict in new Dictionary<int, string>
                {
                    { 0, "項次" }, { 1, "案件標號" }, { 2, "案件成立時間" }, { 3, "問題類別" }, { 4, "關聯訂單號碼" }
                    , { 5, "個人代碼" }, { 6, "客戶姓名" }, { 7, "客戶身分" }, { 8, "客戶性別" }, { 9, "客戶手機" }
                    , { 10, "客戶Email" }, {11, "案件狀態" }, { 12, "最後回覆時間" }, { 13, "案件建立時間" }, { 14, "最後修改時間" }
                    , { 15, "結案人員" }, { 16, "結案時間"}
                })
            {
                int key = dict.Key;
                caseCell = caseRow.CreateCell(dict.Key);
                caseCell.SetCellValue(dict.Value);
                caseCell.CellStyle = styleTitle;
            }
            int[] width = { 10, 35, 38, 20, 35, 20, 25, 25, 15, 20, 25, 18, 38, 38, 38, 20, 38 };
            //int[] width = { 10, 10, 10, 10, 10, 10, 10, 10, 10, 10, 10, 10, 10, 10, 10, 10, 10 };
            for (int c = 0; c <= 16; c++)
            {
                caseSheet.SetColumnWidth(c, width[c] * 256);
            }

            Dictionary<int, string> caseListDict;
            foreach (var caseitem in caseList)
            {
                caseListDict = new() {
                            { 0, caseRowIndex.ToString() ?? string.Empty },
                            { 1, caseitem.CsNo?? string.Empty },
                            { 2, caseitem.CaseTime?.ToString("yyyy/M/d tt hh:mm:ss") ?? string.Empty },
                            { 3, caseitem.CS_CCId ?? string.Empty },
                            { 4, caseitem.RelatedOrderNo ?? string.Empty },
                            { 5, caseitem.MilitaryNumber ?? string.Empty },
                            { 6, caseitem.Customer ?? string.Empty },
                            { 7, caseitem.Identity ?? string.Empty },
                            { 8, caseitem.Sex ?? string.Empty },
                            { 9, caseitem.CellPhone ?? string.Empty },
                            { 10, caseitem.Email ?? string.Empty },
                            { 11, caseitem.Status ?? string.Empty },
                            { 12, caseitem.LatestRepliedTime?.ToString("yyyy/M/d tt hh:mm:ss") ?? string.Empty },
                            { 13, caseitem.CreatedOn?.ToString("yyyy/M/d tt hh:mm:ss") ?? string.Empty },
                            { 14, caseitem.LatestUpdatedOn?.ToString("yyyy/M/d tt hh:mm:ss") ?? string.Empty },
                            { 15, caseitem.ClosedByName ?? string.Empty },
                            { 16, caseitem.ClosedOn?.ToString("yyyy/M/d tt hh:mm:ss") ?? string.Empty }
                        };
                caseRow = caseSheet.CreateRow(caseRowIndex++);
                foreach (KeyValuePair<int, string> dict in caseListDict)
                {
                    int key = dict.Key;
                    caseCell = caseRow.CreateCell(key);
                    caseCell.SetCellValue(dict.Value);
                    caseCell.CellStyle = (style);
                }
            }

            return workbook;
        }
    }
}

