using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.DataProtection.XmlEncryption;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Net.Http.Headers;
using Newtonsoft.Json;
using NPOI.SS.Formula.Functions;
using SimplCommerce.Infrastructure.Data;
using SimplCommerce.Module.Case.Areas.Case.ViewModels;
using SimplCommerce.Module.Case.Models;
using SimplCommerce.Module.Case.Services;
using SimplCommerce.Module.Core.Data;
using SimplCommerce.Module.Core.Extensions;
using SimplCommerce.Module.Core.Models;
using SimplCommerce.Module.Core.Services;
using SimplCommerce.Module.Member.Models;
using SimplCommerce.Module.Member.Services;
using SimplCommerce.Module.Orders.Models;
using SimplCommerce.Module.Orders.Services;

namespace SimplCommerce.Module.Case.Areas.Case.Controllers
{
    [Area("Case")]
    [Route("api/public/case")]
    public class CaseApiPublicController : Controller
    {
        private readonly IRepository<Core.Models.CaseCategory> _caseCategoryRepository;
        private readonly IRepository<Core.Models.Case> _caseItemRepository;
        private readonly IRepository<Core.Models.CaseReply> _caseReplyRepository;
        private readonly IRepository<CaseAttachFile> _caseAttachRepository;
        private readonly IRepository<ApiToken> _apiTokenRepository;
        private readonly ICaseCategoryService _caseCategoryservice;
        private readonly ICaseListService _caseListService;
        private readonly ICaseReplyService _caseReplyService;
        private readonly ICaseAttachFileService _attachFileService;
        private readonly IMediaService _mediaService;
        private readonly IMemberService _memberService;
        private readonly ICaptchaService _captchaService;
        private readonly IRepository<OrderNumber> _orderNumberRepository;
        private readonly INoticeService _noticeService;
        private readonly IOrderService _orderService;        
        private readonly ILogger _logger;
        private readonly SimplDbContext _dbContext;

        public CaseApiPublicController(
            IRepository<Core.Models.Case> caseItemRepository,
            IRepository<Core.Models.CaseCategory> caseCategoryRepository,
            IRepository<Core.Models.CaseReply> caseReplyRepository,
            IRepository<CaseAttachFile> caseAttachFileRepository,
            IRepository<ApiToken> apiTokenRepository,
            ICaseListService caseListService,
            ICaseCategoryService caseCategoryService,
            ICaseReplyService caseReplyService,
            ICaseAttachFileService attachFileService,
            IMediaService mediaService,
            IMemberService memberService,
            ICaptchaService captchaService,
            IRepository<OrderNumber> orderNumberRepository,
            ILoggerFactory loggerFactory,
            INoticeService noticeService,
            IOrderService orderService,
            SimplDbContext dbContext,
            int numberOfDigits = 6)
        {
            _caseItemRepository = caseItemRepository;
            _caseCategoryRepository = caseCategoryRepository;
            _caseReplyRepository = caseReplyRepository;
            _caseAttachRepository = caseAttachFileRepository;
            _apiTokenRepository = apiTokenRepository;
            _caseListService = caseListService;
            _caseCategoryservice = caseCategoryService;
            _caseReplyService = caseReplyService;
            _attachFileService = attachFileService;
            _mediaService = mediaService;
            _memberService = memberService;
            _captchaService = captchaService;
            _orderNumberRepository = orderNumberRepository;
            _noticeService = noticeService;
            _orderService = orderService;
            _dbContext = dbContext;
            _logger = loggerFactory.CreateLogger<CaseApiPublicController>();
        }

         /// <summary>
         /// 客服案件類別列表
         /// </summary>
         /// <returns></returns>
        [HttpGet("caseCategory")]
        public async Task<IActionResult> GetcaseCategoryList()
        {
            try
            {
                var categoryList = await _caseCategoryRepository.Query().Where(x => !x.IsDeleted).OrderBy(x => x.Id).ToListAsync();

                List<CaseCategoryApiForm> formList = new List<CaseCategoryApiForm>();
                if (categoryList != null)
                {
                    foreach (var c in categoryList)
                    {
                        var form = new CaseCategoryApiForm
                        {
                            Id = c.Id,
                            Name = c.Name
                        };
                        formList.Add(form);
                    }
                }
                else
                {
                    return NotFound();
                }

                return Json(formList);
            }
            catch(Exception ex)
            {
                _logger.LogError(ex, "客服案件類別列表發生錯誤");
                return BadRequest();
            }
        }
 
         /// <summary>
         /// 客服案件新增
         /// </summary>
         /// <param name="form"></param>
         /// <returns></returns>
        [HttpPost("createCase")]
        public async Task<IActionResult> CreateCase([FromForm] CaseForm form)
        {
            string execDesc = "呼叫外部API[EC平台]客服案件更新通知";
            try
            {
                var message = "";
                var success = true;
                DateTime now = DateTime.Now;
                DateTime today = new DateTime(now.Year, now.Month, now.Day, 0, 0, 0);


                if (!_captchaService.VerifyCheckCode(form.SessId, CaptchaService.TYPE_CS_ADD_CASE, form.CheckCode))
                {
                    return Json(new Dictionary<string, object>()
                    {
                        { "success", false },
                        { "message", "圖形驗證碼輸入錯誤。" }
                    });
                }
                var u = _memberService.GetUser(form.ApiToken);
                if (u != null && u.Success && u.User != null)
                {
                    // 會員
                    if (string.IsNullOrEmpty(form.CS_CCId))
                    {
                        message += "請選擇客服類別\n";
                    }
                    else if (!string.IsNullOrEmpty(form.CS_CCId) && !long.TryParse(form.CS_CCId, out long ccId))
                    {
                        message += "客服類別格式錯誤\n";
                    }
                    if (string.IsNullOrEmpty(message))
                    {
                        //取得或建立CaseNo流水號
                        int caseNumber = await _orderService.UpdateOrderNumber(_dbContext, SimplConstants.CASE_NUMBER_ECCS, today, await _orderNumberRepository.Query().Where(x => x.Type.Equals(SimplConstants.CASE_NUMBER_ECCS) && x.Date == today).FirstOrDefaultAsync());
                        string csno = string.Format("{0}{1}{2:00}{3:00}{4:0000}", u.User.IsVip ? SimplConstants.VIP_CASE_NUMBER_ECCS : SimplConstants.CASE_NUMBER_ECCS, (now.Year - 1911), now.Month, now.Day, caseNumber);


                        long caseCategoryId = long.Parse(form.CS_CCId);
                        var caseCategory = _caseCategoryRepository.Query().Where(x => x.Id == caseCategoryId).FirstOrDefault();
                        if (caseCategory != null)
                        {
                            // 案件成立存基本資料
                            var caseItem = new Core.Models.Case
                            {
                                CsNo = csno,
                                CaseTime = now,
                                CS_CCId = caseCategoryId,
                                CustomerId = u.User.Id.ToString(),
                                Status = 1,
                                RelatedOrderNo = string.IsNullOrEmpty(form.RelatedOrderNo)? null: form.RelatedOrderNo,
                                Customer = u.User.Nickname,
                                CellPhone=u.User.PhoneNumber,
                                Email = u.User.Email,
                                Sex = u.User.Sex,
                                Identity = form.Identity,
                                CreatedOn = now,
                                CreatedById = u.User.Id,
                                LatestUpdatedOn = now,
                                LatestUpdatedById = u.User.Id
                            };
                            await _caseListService.Create(caseItem);
                            CreatedAtAction(nameof(CreateCase), new { id = caseItem.Id }, null);

                            // 存訊息內容
                            var reply = new Core.Models.CaseReply
                            {
                                CS_CId = caseItem.Id,
                                Role = 1,
                                Content = form.Content,
                                CreatedById = u.User.Id,
                                CreatedOn = now
                            };
                            await _caseReplyService.Create(reply);
                            CreatedAtAction(nameof(CreateCase), new { id = reply.Id }, null);

                            // 如有附加檔案(存)
                            if (form.AttachFiles.Count > 0)
                            {
                                var FileList = new List<CaseAttachFile>();
                                foreach (var file in form.AttachFiles)
                                {
                                    var OriginFileName = file.FileName;
                                    var FileName = await SaveFile(file);
                                    //var FilePath = _mediaService.GetMediaUrl(FileName);
                                    var DateTimeSQL = now.ToString("yyyy-MM-dd HH:mm:ss");
                                    FileList.Add(new CaseAttachFile()
                                    {
                                        CS_CRId = reply.Id,
                                        Role = 1,
                                        FileName = FileName,
                                        //FilePath = GetMediaUrl 因為取得實體路徑很麻煩，FilePath 先不儲存沒關係，檔案與其他的放在一起。
                                        CreatedById = u.User.Id,
                                        CreatedOn = now
                                    });
                                }
                                await _attachFileService.CreateRange(FileList);
                            }

                            GetEcCustomerNoticeViewModel api42 = new GetEcCustomerNoticeViewModel
                            {
                                ApiToken = form.ApiToken,
                                CsNo = csno,
                                NoticeType = 1,
                                ReplyId = reply.Id
                            };

                           var response =  _noticeService.GetAPI42(SimplConstants.EC_API_KEY, SimplConstants.EC_SECRET, api42);
                            _logger.LogInformation($"{execDesc}回應，參數:{JsonConvert.SerializeObject(response, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");

                            message = "已成功送出。";
                        }
                        else
                        {
                            success = false;
                            message = "客服案件類別不存在。";
                        }
                    }
                    else
                    {
                        success = false;
                    }
                }
                else
                {
                    // 非會員
                    if (string.IsNullOrEmpty(form.CustomerName))
                    {
                        message += "請填寫姓名\n";
                    }
                   if(string.IsNullOrEmpty(form.Sex))  
                    {
                        message += "請填寫性別\n";
                    }
                    else if (!string.IsNullOrEmpty(form.Sex) && !"1".Equals(form.Sex) && !"2".Equals(form.Sex))
                    {
                        message += "性別格式錯誤\n";
                    }
                    else if (!string.IsNullOrEmpty(form.Sex) && !int.TryParse(form.Sex, out int s))
                    {
                        message += "性別格式錯誤\n";
                    }
                    if (string.IsNullOrEmpty(form.Identity))
                    {
                        message += "請填寫身分\n";
                    }
                    if (string.IsNullOrEmpty(form.CellPhone))
                    {
                        message += "請填寫手機號碼\n";
                    }
                    else if (form.CellPhone.Length > 20)
                    {
                        message += "手機長度不可超過20字元\n";
                    }
                    if (string.IsNullOrEmpty(form.CS_CCId))
                    {
                        message += "請選擇客服類別\n";
                    }
                    else if (!string.IsNullOrEmpty(form.CS_CCId) && !long.TryParse(form.CS_CCId, out long ccId))
                    {
                        message += "客服類別格式錯誤\n";
                    }
                    if (string.IsNullOrEmpty(form.Email))
                    {
                        message += "請填寫Email\n";
                    }
                    else if (form.Email.Length > 255)
                    {
                        message += "Email長度不可超過255字元\n";
                    }
                    if (string.IsNullOrEmpty(form.Content))
                    {
                        message += "請填寫訊息\n";
                    }
                    if (string.IsNullOrEmpty(message))
                    {
                        var mail = IsValidEmail(form.Email);
                        if (mail)
                        {
                            int caseNumber = await _orderService.UpdateOrderNumber(_dbContext, SimplConstants.CASE_NUMBER_ECCS, today, await _orderNumberRepository.Query().Where(x => x.Type.Equals(SimplConstants.CASE_NUMBER_ECCS) && x.Date == today).FirstOrDefaultAsync());
                            string csno = string.Format("{0}{1}{2:00}{3:00}{4:0000}", SimplConstants.CASE_NUMBER_ECCS, (now.Year - 1911), now.Month, now.Day, caseNumber);

                            long caseCategoryId = long.Parse(form.CS_CCId);
                            var caseCategory = _caseCategoryRepository.Query().Where(x => x.Id == caseCategoryId).FirstOrDefault();
                            if (caseCategory != null)
                            {
                                int sex = int.Parse(form.Sex);
                                var caseItem = new Core.Models.Case
                                {
                                    CsNo = csno,
                                    CaseTime = now,
                                    CS_CCId = caseCategoryId,
                                    Customer = form.CustomerName,
                                    Identity = form.Identity,
                                    Sex = sex,
                                    CellPhone = form.CellPhone,
                                    Email = form.Email,
                                    Country = form.County,
                                    Status = 1,
                                    CreatedOn = now,
                                    LatestUpdatedOn = now
                                };
                                await _caseListService.Create(caseItem);
                                CreatedAtAction(nameof(CreateCase), new { id = caseItem.Id }, null);

                                var reply = new Core.Models.CaseReply
                                {
                                    CS_CId = caseItem.Id,
                                    Role = 1,
                                    Content = form.Content,
                                    CreatedOn = now
                                };
                                await _caseReplyService.Create(reply);
                                CreatedAtAction(nameof(CreateCase), new { id = reply.Id }, null);

                                if (form.AttachFiles.Count > 0)
                                {
                                    var FileList = new List<CaseAttachFile>();
                                    foreach (var file in form.AttachFiles)
                                    {
                                        var OriginFileName = file.FileName;
                                        var FileName = await SaveFile(file);
                                        FileList.Add(new CaseAttachFile()
                                        {
                                            CS_CRId = reply.Id,
                                            Role = 1,
                                            FileName = FileName,
                                            CreatedOn = now
                                        });
                                    }
                                    await _attachFileService.CreateRange(FileList);
                                }
                                message = "已成功送出。";
                            }
                            else
                            {
                                success = false;
                                message = "客服案件類別不存在。";
                            }
                        }
                        else
                        {
                            message += "Email格式錯誤。";
                            success = false;
                        }
                    }
                    else
                    {
                        success = false;
                    }
                }
                var res = new Dictionary<string, object>();
                res.Add("success", success);
                res.Add("message", message);
                return Json(res);
            }
            catch(Exception ex)
            {
                _logger.LogError(ex, "客服案件新增發生錯誤");
                return BadRequest();
            }
        }

        /// <summary>
        /// 客服專區問答紀錄-列表
        /// </summary>
        /// <param name="apiToken"></param>
        /// <returns></returns>
        [HttpPost("getCaseList")]
        public async Task<IActionResult> GetCaseList([FromBody] CaseToken form)
        {
            try
            {
                bool success = true;
                string message = "";
                var res = new Dictionary<string, object>();
                var u = _memberService.GetUser(form.ApiToken);
                if (u != null && u.Success && u.User != null)
                {
                    var c = await _caseItemRepository.Query().Where(x => x.CustomerId == u.User.Id.ToString()).OrderByDescending(x => x.LatestUpdatedOn).ThenByDescending(x => x.CaseTime).ToListAsync();
                    if (c.Count == 0)
                    {
                        message = "沒有客服問答紀錄。";
                    }
                    else if (c.Count > 0)
                    {
                        List<CaseListForm> caseList = new List<CaseListForm>();
                        foreach (var item in c)
                        {
                            string statusName;
                            switch (item.Status)
                            {
                                case 1:
                                    statusName = "待處理";
                                    break;
                                case 2:
                                    statusName = "客服處理中";
                                    break;
                                case 3:
                                    statusName = "客服已回覆";
                                    break;
                                case 9:
                                    statusName = "案件結案";
                                    break;
                                default:
                                    statusName = "其他";
                                    break;
                            }
                            var CaselistForm = new CaseListForm
                            {
                                CaseId = item.Id,
                                CaseCategoryId = item.CS_CCId,
                                ReplyTime = item.RepliedTime?.ToString("yyyy/MM/dd HH:mm:ss"),
                                Status = item.Status,
                                StatusName = statusName,
                                CaseTime = item.CaseTime?.ToString("yyyy/MM/dd HH:mm:ss"),
                            };
                            var reply = await _caseReplyRepository.Query().Where(x => x.CS_CId == item.Id).FirstOrDefaultAsync();
                            var caseCategory = await _caseCategoryRepository.Query().Where(x => x.Id == item.CS_CCId).FirstOrDefaultAsync();
                            if (caseCategory == null)
                            {
                                CaselistForm.CategoryName = null;
                            }
                            else
                            {
                                CaselistForm.CategoryName = caseCategory.Name;
                            }
                            if (reply != null)
                            {
                                CaselistForm.Content = reply.Content;
                            }
                            caseList.Add(CaselistForm);
                        }
                        res.Add("reply", caseList);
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
            catch(Exception ex)
            {
                _logger.LogError(ex, "客服專區問答紀錄-列表發生錯誤");
                return BadRequest();
            }
            
        }

        /// <summary>
        /// 後臺用 會員管理-會員明細-客服紀錄
        /// </summary>
        /// <param name="apiToken"></param>
        /// <returns></returns>
        [HttpGet("bg/getCaseList")]
        public async Task<IActionResult> BgGetCaseList(long userId)
        {
            try
            {
                bool success = true;
                string message = "";
                var res = new Dictionary<string, object>();
                
                var u = _memberService.GetUserById(userId);
                if (u.Success)
                {
                    var c = await _caseItemRepository.Query()
                        .Where(x => x.CustomerId == u.User.Id.ToString() 
                        && (x.CreatedOn == null || x.CreatedOn.Value.Year == DateTime.Now.Year))
                        .OrderByDescending(x => x.LatestUpdatedOn)
                        .ThenByDescending(x => x.CaseTime)
                        .ToListAsync();
                    if (c.Count == 0)
                    {
                        message = "沒有客服問答紀錄。";
                    }
                    else if (c.Count > 0)
                    {
                        List<CaseListForm> caseList = new List<CaseListForm>();
                        foreach (var item in c)
                        {
                            string statusName;
                            switch (item.Status)
                            {
                                case 1:
                                    statusName = "待處理";
                                    break;
                                case 2:
                                    statusName = "客服處理中";
                                    break;
                                case 3:
                                    statusName = "客服已回覆";
                                    break;
                                case 9:
                                    statusName = "案件結案";
                                    break;
                                default:
                                    statusName = "其他";
                                    break;
                            }
                            var form = new CaseListForm
                            {
                                CaseId = item.Id,
                                CaseCategoryId = item.CS_CCId,
                                LatestRepliedTime = item.LatestUpdatedOn?.ToString("yyyy/MM/dd HH:mm:ss"),
                                Status = item.Status,
                                StatusName = statusName,
                                CaseTime = item.CaseTime?.ToString("yyyy/MM/dd HH:mm:ss"),
                                CsNo = item.CsNo,
                                ClosedOn = item.ClosedOn?.ToString("yyyy/MM/dd HH:mm:ss"),

                            };
                            var reply = await _caseReplyRepository.Query().Where(x => x.CS_CId == item.Id).FirstOrDefaultAsync();
                            var caseCategory = await _caseCategoryRepository.Query().Where(x => x.Id == item.CS_CCId).FirstOrDefaultAsync();
                            if (caseCategory == null)
                            {
                                form.CategoryName = null;
                            }
                            else
                            {
                                form.CategoryName = caseCategory.Name;
                            }
                            if (reply != null)
                            {
                                form.Content = reply.Content;
                            }
                            caseList.Add(form);
                        }
                        res.Add("reply", caseList);
                    }
                }
                else
                {
                    success = false;
                    message = u.Message;
                }
                res.Add("message", message);
                res.Add("success", success);
                return Json(res);
                
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "後台 會員管理-會員明細-客服紀錄-列表發生錯誤");
                return BadRequest();
            }
        }

        /// <summary>
        /// 客服專區問答紀錄-單則明細
        /// </summary>
        /// <param name="caseItemId"></param>
        /// <param name="apiToken"></param>
        /// <returns></returns>
        [HttpPost("getCase")]
        public async Task<IActionResult> GetCase([FromBody] CaseToken  form)
        {
            try
            {
                bool success = true;
                string message = "";
                var res = new Dictionary<string, object>();
                var u = _memberService.GetUser(form.ApiToken);
                if (u != null && u.Success && u.User != null)
                {
                    if (!string.IsNullOrEmpty(form.CaseItemId))
                    {
                        long cId;
                        if (long.TryParse(form.CaseItemId, out cId))
                        {
                            var caseItem = await _caseItemRepository.Query().Where(x => x.Id == cId && x.CustomerId == u.User.Id.ToString()).FirstOrDefaultAsync();
                            if (caseItem != null)
                            {
                                var caseForm = new CaseListForm
                                {
                                    CaseId = caseItem.Id,
                                    CaseCategoryId = caseItem.CS_CCId,
                                    ReplyTime = caseItem.RepliedTime?.ToString("yyyy/MM/dd HH:mm:ss"),
                                    Status = caseItem.Status,
                                    CaseTime = caseItem.CaseTime?.ToString("yyyy/MM/dd HH:mm:ss"),
                                    RelatedOrderNo = caseItem.RelatedOrderNo
                                };
                                var caseCategory = await _caseCategoryRepository.Query().Where(x => x.Id == caseItem.CS_CCId).FirstOrDefaultAsync();
                                if (caseCategory == null)
                                {
                                    caseForm.CategoryName = null;
                                }
                                else
                                {
                                    caseForm.CategoryName = caseCategory.Name;
                                }
                                res.Add("case", caseForm);
                                var replyList = await _caseReplyRepository.Query().Where(x => x.CS_CId == cId).OrderByDescending(x => x.CreatedOn).ToListAsync();
                                if (replyList != null)
                                {
                                    var caseReplyList = new List<CaseApiForm>();
                                    foreach (var reply in replyList)
                                    {
                                        var caseReply = new CaseApiForm();
                                        caseReply.replyForm = new ReplyForm
                                        {
                                            ReplyId = reply.Id,
                                            Role = reply.Role,
                                            RoleName = reply.Role == 1 ? "客戶" : "客服",
                                            Content = reply.Content,
                                            CreatedOn = reply.CreatedOn
                                        };

                                        var caseAttach = await _caseAttachRepository.Query().Where(a => a.CS_CRId == reply.Id).ToListAsync();
                                        if (caseAttach != null)
                                        {
                                            foreach (var attach in caseAttach)
                                            {
                                                var FileUrl = _mediaService.GetMediaUrl(attach.FileName);
                                                caseReply.attachFormList.Add(new AttachForm()
                                                {
                                                    AttachId = attach.Id,
                                                    FileName = attach.FileName,
                                                    Role = attach.Role,
                                                    RoleName = attach.Role == 1 ? "客戶" : "客服",
                                                    FileUrl = FileUrl,
                                                });
                                            }
                                        }
                                        caseReplyList.Add(caseReply);
                                    }
                                    res.Add("replyList", caseReplyList);
                                }
                            }
                            else
                            {
                                success = false;
                                message = "查詢不到客服案件。";
                            }
                        }
                    }
                    else
                    {
                        success = false;
                        message = "請選擇要查看的客服紀錄。";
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
            catch(Exception ex)
            {
                _logger.LogError(ex, "客服專區問答紀錄-單則明細發生錯誤");
                return BadRequest();
            }
        }

        /// <summary>
        /// 客服專區問答紀錄-回覆
        /// </summary>
        /// <param name="form"></param>
        /// <param name="apiToken"></param>
        /// <returns></returns>
        [HttpPost("replyCase")]
        public async Task<IActionResult> EditReply([FromForm] CaseReplyApiForm form)
        {
            string execDesc = "呼叫外部API[EC平台]客服案件更新通知";
            try
            {
                var message = "";
                var success = true;
                var res = new Dictionary<string, object>();
                var u = _memberService.GetUser(form.ApiToken);
                if (u != null && u.Success && u.User != null)
                {
                    if (string.IsNullOrEmpty(form.Content))
                    {
                        success = false;
                        message = "請輸入訊息。";
                    }
                    else
                    {
                        var caseItem = await _caseItemRepository.Query().Where(x => x.Id == form.CaseItemId).FirstOrDefaultAsync();
                        if (caseItem != null)
                        {
                            // 客服案件主檔更改狀態
                            caseItem.Status = 1;
                            caseItem.LatestUpdatedOn = DateTime.Now;
                            await _caseListService.Update(caseItem);

                            // 新增可服案件回覆紀錄
                            var reply = new Core.Models.CaseReply
                            {
                                CS_CId = caseItem.Id,
                                Role = 1,
                                Content = form.Content,
                                CreatedById = u.User.Id,
                                CreatedOn = DateTime.Now
                            };
                            await _caseReplyService.Create(reply);
                            CreatedAtAction(nameof(CreateCase), new { id = reply.Id }, null);

                            // 新增客服案件附加檔案
                            if (form.AttachFiles.Count > 0)
                            {
                                var FileList = new List<CaseAttachFile>();
                                foreach (var file in form.AttachFiles)
                                {
                                    var OriginFileName = file.FileName;
                                    var FileName = await SaveFile(file);
                                    FileList.Add(new CaseAttachFile()
                                    {
                                        CS_CRId = reply.Id,
                                        Role = 1,
                                        FileName = FileName,
                                        CreatedOn = DateTime.Now
                                    });
                                }
                                await _attachFileService.CreateRange(FileList);
                            }

                            GetEcCustomerNoticeViewModel api42 = new GetEcCustomerNoticeViewModel
                            {
                                ApiToken = form.ApiToken,
                                CsNo = caseItem.CsNo,
                                NoticeType = 2,
                                ReplyId = reply.Id
                            };

                            var response = _noticeService.GetAPI42(SimplConstants.EC_API_KEY, SimplConstants.EC_SECRET, api42);
                            _logger.LogInformation($"{execDesc}回應，參數:{JsonConvert.SerializeObject(response, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");

                            message = "回覆成功";
                        }
                        else
                        {
                            success = false;
                            message = "查詢不到客服案件。";
                        }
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
                _logger.LogError(ex, "客服專區問答紀錄-單則明細發生錯誤");
                return BadRequest();
            }
        }

        private async Task<string> SaveFile(IFormFile file)
        {
            var originalFileName = ContentDispositionHeaderValue.Parse(file.ContentDisposition).FileName.Value.Trim('"');
            var fileName = $"{Guid.NewGuid()}{Path.GetExtension(originalFileName)}";
            await _mediaService.SaveMediaAsync(file.OpenReadStream(), fileName, file.ContentType);
            return fileName;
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
    }
}
