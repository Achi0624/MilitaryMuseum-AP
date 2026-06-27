using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Net.Http.Headers;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using NPOI.OpenXmlFormats.Dml.Diagram;
using SimplCommerce.Infrastructure;
using SimplCommerce.Infrastructure.Data;
using SimplCommerce.Module.Case.Areas.Case.ViewModels;
using SimplCommerce.Module.Case.Models;
using SimplCommerce.Module.Case.Services;
using SimplCommerce.Module.Core.Extensions;
using SimplCommerce.Module.Core.Models;
using SimplCommerce.Module.Core.Services;
using SimplCommerce.Module.Member.Areas.Member.ViewModels;
using SimplCommerce.Module.Member.Services;

namespace SimplCommerce.Module.Case.Areas.Case.Controllers
{
    [Area("Case")]
    [Route("api/case-list")]
    public class CaseListApiController : Controller
    {
        private readonly IRepository<Core.Models.Case> _repository;
        private readonly IRepository<Core.Models.CaseReply> _replyRepository;
        private readonly IRepository<Core.Models.CaseCategory> _categoryRepository;
        private readonly IRepository<CaseAttachFile> _attachFileRepository;
        private readonly IRepository<User> _userRepository;
        private readonly ICaseListService _service;
        private readonly ICaseReplyService _replyService;
        private readonly ICaseAttachFileService _attachFileService;
        private readonly IWorkContext _workContext;
        private readonly IMediaService _mediaService;
        private readonly IMemberService _memberService;
        private readonly ILogger _logger;


        public CaseListApiController(IRepository<Core.Models.Case> repository,
                                                    IRepository<Core.Models.CaseReply> replyRepository,
                                                    IRepository<CaseAttachFile> attachFileRepository,
                                                    ICaseListService service,
                                                    ICaseReplyService replyService,
                                                    ICaseAttachFileService attachFileService,
                                                    IRepository<Core.Models.CaseCategory> categoryRepository,
                                                    IWorkContext workContext,
                                                    IMediaService mediaService,
                                                    IMemberService memberService,
                                                    IRepository<User> userRepository,
                                                    ILoggerFactory loggerFactory)
        {
            _repository = repository;
            _replyRepository = replyRepository;
            _attachFileRepository = attachFileRepository;
            _service = service;
            _replyService = replyService;
            _attachFileService = attachFileService;
            _categoryRepository = categoryRepository;
            _workContext = workContext;
            _mediaService = mediaService;
            _memberService = memberService;
            _userRepository = userRepository;
            _logger = loggerFactory.CreateLogger<CaseApiPublicController>();
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var caseList = await _repository.Query()
                .Include(x => x.CS_CC)
                .Include(x => x.CreatedBy)
                .Include(x => x.LatestUpdatedBy)
                .Include(x => x.ClosedBy)
                .Select(x => new
                {
                    x.Id,
                    x.CsNo,
                    x.CaseTime,
                    x.CS_NonEcSource,
                    x.CS_CCId,
                    x.RelatedOrderNo,
                    x.CustomerId,
                    customer = x.Customer!,
                    identity = x.Identity!,
                    x.Sex,
                    cellPhone = x.CellPhone!,
                    email = x.Email!,
                    x.Country,
                    status = x.Status!,
                    x.LatestRepliedTime,
                    x.DealTime,
                    x.RepliedTime,
                    x.CreatedById,
                    CreatedByName = x.CreatedBy.UserName,
                    x.CreatedOn,
                    x.LatestUpdatedById,
                    LatestUpdatedByName = x.LatestUpdatedBy.UserName,
                    x.LatestUpdatedOn,
                    x.ClosedById,
                    ClosedByName = x.ClosedBy.UserName,
                    x.ClosedOn,
                    x.ClosedNote,
                    name = x.CS_CC.Name!,

                })
                .ToListAsync();

            return Json(caseList);
        }

        /// <summary>
        /// 查詢客服案件明細
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpPost("queryCaseItem/{id}")]
        public async Task<IActionResult> QueryCaseById(long id)
        {
            string exeDesc = "查詢客服案件明細";
            _logger.LogInformation($"{exeDesc} 開始，案件ID：{id}");

            var caseItem = await _repository.Query()
                .Include(x => x.LatestUpdatedBy)
                .Include(x => x.ClosedBy)
                .FirstOrDefaultAsync(x => x.Id == id);
            if (caseItem == null)
            {
                return NotFound();
            }

            var user = _userRepository.Query()
                .Where(x => x.Id.ToString().Equals(caseItem.CustomerId))
                .Select(x => new
                {
                    x.MilitaryNumber,
                    x.IsVip,
                    x.IsInstructor
                })
                .FirstOrDefault();

            //var closedUser = _userRepository.Query()
            //    .Where(x => x.Id == caseItem.ClosedById)
            //    .Select(x => x.FullName)
            //    .FirstOrDefault();

            //利用自訂義的函式檢查時間是否為 1900-01-01
            caseItem.DealTime = CheckDateTimeIsNull(caseItem.DealTime);
            caseItem.RepliedTime = CheckDateTimeIsNull(caseItem.RepliedTime);
            caseItem.ClosedOn = CheckDateTimeIsNull(caseItem.ClosedOn);

            var model = new CaseItemForm
            {
                Id = caseItem.Id,
                CsNo = caseItem.CsNo,
                CaseTime = caseItem.CaseTime,
                CS_NonEcSource = caseItem.CS_NonEcSource,
                CS_CCId = caseItem.CS_CCId,

                RelatedOrderNo = caseItem.RelatedOrderNo,
                CustomerId = user.MilitaryNumber,
                Customer = caseItem.Customer,
                Identity = caseItem.Identity,
                Sex = caseItem.Sex,
                CellPhone = caseItem.CellPhone,
                Email = caseItem.Email,
                Country = caseItem.Country,
                Status = caseItem.Status,
                DealTime = caseItem.DealTime,
                RepliedTime = caseItem.RepliedTime,
                CreatedById = caseItem.CreatedById,
                CreatedOn = caseItem.CreatedOn,
                LatestUpdatedById = caseItem.LatestUpdatedById,
                LatestUpdatedOn = caseItem.LatestUpdatedOn,
                LatestUpdatedByName = caseItem.LatestUpdatedBy?.FullName,
                ClosedById = caseItem.ClosedBy?.Id,
                ClosedByName = caseItem.ClosedBy?.FullName,
                ClosedOn = caseItem.ClosedOn,
                ClosedNote = caseItem.ClosedNote,
                IsInstructor = user.IsInstructor,
                IsVip = user.IsVip,
            };
            _logger.LogInformation($"{exeDesc} 結束");
            return Json(model);
        }

        [HttpPost]
        [Authorize(Roles = "admin")]
        public async Task<IActionResult> Post([FromBody] CaseItemForm form)
        {
            if (ModelState.IsValid)
            {
                var model = new Core.Models.Case
                {
                    CaseTime = form.CaseTime,
                    CS_NonEcSource = form.CS_NonEcSource,
                    CS_CCId = form.CS_CCId,
                    RelatedOrderNo = form.RelatedOrderNo,
                    CustomerId = form.CustomerId,
                    Customer = form.Customer,
                    Identity = form.Identity,
                    Sex = form.Sex,
                    CellPhone = form.CellPhone,
                    Email = form.Email,
                    Country = form.Country,
                    Status = form.Status,
                    DealTime = form.DealTime,
                    RepliedTime = form.RepliedTime,
                    CreatedById = form.CreatedById,
                    CreatedOn = form.CreatedOn,
                    LatestUpdatedById = form.LatestUpdatedById,
                    LatestUpdatedOn = form.LatestUpdatedOn,
                    ClosedById = form.ClosedById,
                    ClosedOn = form.ClosedOn,
                    ClosedNote = form.ClosedNote
                };

                await _service.Create(model);
                return CreatedAtAction(nameof(Get), new { id = model.Id }, null);
            }

            return BadRequest(ModelState);
        }

        [HttpPut]
        //[Authorize(Roles = "admin")]
        public async Task<IActionResult> Put([FromBody] CaseItemForm form)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var currentUser = await _workContext.GetCurrentUser();
            var success = true;
            var message = "更新成功";
            if (string.IsNullOrEmpty(form.Customer))
            {
                success = false;
                message += "請輸入客戶姓名\n";
            }
            if (success)
            {
                if (form.Id != null)
                {
                    var caseItem = _repository.Query().FirstOrDefault(x => x.Id == form.Id);
                    if (caseItem == null)
                    {
                        success = false;
                        message = string.Format("更新失敗，查詢不到Id:{0}資料", form.Id);
                    }
                    else
                    {
                        caseItem.CaseTime = form.CaseTime;
                        caseItem.CS_NonEcSource = form.CS_NonEcSource;
                        caseItem.CS_CCId = form.CS_CCId;
                        caseItem.RelatedOrderNo = form.RelatedOrderNo;
                        caseItem.CustomerId = form.CustomerId;
                        caseItem.Customer = form.Customer;
                        caseItem.Identity = form.Identity;
                        caseItem.Sex = form.Sex;
                        caseItem.CellPhone = form.CellPhone;
                        caseItem.Email = form.Email;
                        caseItem.Country = form.Country;
                        caseItem.Status = form.Status;
                        caseItem.DealTime = form.DealTime;
                        caseItem.RepliedTime = form.RepliedTime;
                        caseItem.CreatedById = form.CreatedById;
                        caseItem.CreatedOn = form.CreatedOn;
                        caseItem.LatestUpdatedById = currentUser.Id;
                        caseItem.LatestUpdatedOn = DateTime.Now;
                        caseItem.ClosedById = form.ClosedById;
                        caseItem.ClosedOn = form.ClosedOn;
                        caseItem.ClosedNote = form.ClosedNote;
                        await _service.Update(caseItem);
                    }
                }
                else
                {
                    var caseItem = new Core.Models.Case()
                    {
                        CaseTime = form.CaseTime,
                        CS_NonEcSource = form.CS_NonEcSource,
                        CS_CCId = form.CS_CCId,
                        RelatedOrderNo = form.RelatedOrderNo,
                        CustomerId = form.CustomerId,
                        Customer = form.Customer,
                        Identity = form.Identity,
                        Sex = form.Sex,
                        CellPhone = form.CellPhone,
                        Email = form.Email,
                        Country = form.Country,
                        Status = form.Status,
                        DealTime = form.DealTime,
                        RepliedTime = form.RepliedTime,
                        CreatedById = currentUser.Id,
                        CreatedOn = DateTime.Now,
                        LatestUpdatedById = currentUser.Id,
                        LatestUpdatedOn = DateTime.Now,
                        ClosedById = form.ClosedById,
                        ClosedOn = form.ClosedOn,
                        ClosedNote = form.ClosedNote
                    };
                    await _service.Create(caseItem);
                    message = "新增成功";
                }
            }
            var res = new Dictionary<string, object>();
            res.Add("success", success);
            res.Add("message", message);
            return Json(res);
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "admin")]
        public async Task<IActionResult> Delete(long id)
        {
            var caseItem = await _repository.Query().FirstOrDefaultAsync(x => x.Id == id);
            if (caseItem == null)
            {
                return NotFound();
            }

            await _service.Delete(caseItem);
            return NoContent();
        }

        /// <summary>
        /// 取得客服案件的回覆
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpPost("getCaseReplyList/{id}")]
        public async Task<IActionResult> getCaseReplyList(long id)
        {
            var caseReplyList = await _replyRepository.Query().Where(c => c.CS_CId == id).ToListAsync();
            var caseReplyVmList = new List<CaseReplyVm>();
            foreach (var reply in caseReplyList)
            {
                var caseReplyVm = new CaseReplyVm()
                {
                    reply = reply
                };
                var caseAttach = await _attachFileRepository.Query().Where(a => a.CS_CRId == reply.Id).ToListAsync();
                foreach (var attach in caseAttach)
                {
                    var FileUrl = _mediaService.GetMediaUrl(attach.FileName);
                    caseReplyVm.attachList.Add(new attachFileVm()
                    {
                        attach = attach,
                        fileUrl = FileUrl
                    });
                }
                caseReplyVmList.Add(caseReplyVm);
            }

            return Json(caseReplyVmList);
        }

        /// <summary>
        /// 回覆客服案件
        /// </summary>
        /// <param name="id"></param>
        /// <param name="form"></param>
        /// <returns></returns>
        [HttpPost("sendCaseReply/{id}")]
        //[Authorize(Roles = "admin")]
        public async Task<IActionResult> sendCaseReply(long id, [FromForm] CaseReplyFrom form)
        {
            var caseItem = _repository.Query().FirstOrDefault(x => x.Id == id);
            if (caseItem == null)
            {
                return NotFound();
            }
            else
            {
                caseItem.LatestUpdatedOn = DateTime.Now;
            }
            string CsNo = caseItem.CsNo;
            var currentUser = await _workContext.GetCurrentUser();
            CaseNoticeForm caseNoticeForm = new CaseNoticeForm();
            //送出回覆要用到 Service，建立 CaseReplyService
            if (ModelState.IsValid)
            {
                var model = new Core.Models.CaseReply
                {
                    CS_CId = id,
                    Role = form.Role,
                    Content = form.Content,
                    CreatedById = currentUser.Id,
                    CreatedOn = DateTime.Now
                };

                await _replyService.Create(model);
                caseNoticeForm = new CaseNoticeForm
                {
                    CsNo = CsNo,
                    Class = 2,
                    IsEmail = true,
                    IsPush = true,
                    IsRightNow = true,
                    IsSms = true,
                    ScheduledDate = DateTime.Now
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

                var FileList = new List<CaseAttachFile>();
                foreach (var file in form.AttachFiles)
                {
                    var OriginFileName = file.FileName;
                    var FileName = await SaveFile(file);
                    //var FilePath = _mediaService.GetMediaUrl(FileName);
                    var DateTimeSQL = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                    FileList.Add(new CaseAttachFile()
                    {
                        CS_CRId = model.Id,
                        Role = form.Role,
                        FileName = FileName,
                        //FilePath = GetMediaUrl 因為取得實體路徑很麻煩，FilePath 先不儲存沒關係，檔案與其他的放在一起。
                        CreatedById = currentUser.Id,
                        CreatedOn = DateTime.Now
                    });
                }
                await _attachFileService.CreateRange(FileList);

                caseItem.Status = 2;
                caseItem.RepliedTime = DateTime.Now;
                if (caseItem.DealTime == null || caseItem.DealTime.Value.ToString("yyyy-MM-dd") == "1900-01-01")
                {
                    caseItem.DealTime = DateTime.Now;
                }
                await _service.Update(caseItem);
                return Accepted();
            }
            return BadRequest(ModelState);
        }

        private DateTime? CheckDateTimeIsNull(DateTime? time)
        {
            if (time == null)
            {
                return null;
            }
            else if (time.Value.ToString("yyyy-MM-dd") == "1900-01-01")
            {
                return null;
            }
            else
            {
                return time;
            }
        }

        private async Task<string> SaveFile(IFormFile file)
        {
            var originalFileName = ContentDispositionHeaderValue.Parse(file.ContentDisposition).FileName.Value.Trim('"');
            var fileName = $"{Guid.NewGuid()}{Path.GetExtension(originalFileName)}";
            await _mediaService.SaveMediaAsync(file.OpenReadStream(), fileName, file.ContentType);
            return fileName;
        }

        /// <summary>
        /// 客服案件結案
        /// </summary>
        /// <param name="form"></param>
        /// <returns></returns>
        [HttpPost("closeCase")]
        //[Authorize(Roles = "admin")]
        public async Task<IActionResult> CloseCase([FromBody] StatusForm form)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            _logger.LogInformation($"客服案件結案開始");

            var success = true;
            var message = "更新成功";

            int code = await _service.CloseCase(form.Id);

            if (code == 200)
            {
                message = "客服案件結案完成";
            }
            else if (code == 401)
            {
                success = false;
                message = "查無客服案件";
            }
            else
            {
                success = false;
                message = "查無客服案件";
            }

            var res = new Dictionary<string, object>();
            res.Add("success", success);
            res.Add("message", message);
            _logger.LogInformation($"客服案件結案結束");
            return Json(res);
        }

        /// <summary>
        /// 查詢客服案件清單
        /// </summary>
        /// <param name="form"></param>
        /// <returns></returns>
        [HttpPost("queryList")]
        public async Task<IActionResult> QueryList([FromBody] CaseListQueryForm form)
        {
            var currentUser = await _workContext.GetCurrentUser();
            _logger.LogInformation($"{currentUser.Id}後臺客服案件清單查詢開始");
            try
            {
                var result = await _service.QueryCaseList(form);
                if (result != null)
                {
                    _logger.LogInformation($"{currentUser.Id}後臺客服案件清單查詢結束");
                    return Ok(result);
                }
                else
                {
                    return BadRequest("找不到案例 ");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"{currentUser.Id}後臺客服案件清單查詢發生錯誤，EX:{ex}");
                return BadRequest();
            }


        }

        /// <summary>
        /// 後台-客服案件管理-資料匯出
        /// </summary>
        /// <param name="apiToken"></param>
        /// <returns></returns>
        [HttpPost("exportCases")]
        public async Task<IActionResult> BgExportCases([FromBody] CaseListQueryForm form)
        {
            try
            {
                var resultList = _service.QueryCaseListForExport(form);
                if (resultList != null && resultList.Count > 0)
                {
                    var workbook = _service.BgExportCase(resultList);
                    var excelDatas = new MemoryStream();
                    workbook.Write(excelDatas);

                    return File(excelDatas.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "客服案件資料匯出.xlsx");
                }
                else
                {
                    _logger.LogWarning("要匯出的檔案為空");
                    return Ok();
                }
                //return Json(resultList);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "後台客服案件列表匯出發生錯誤");
                return BadRequest();
            }
        }
    }
}
