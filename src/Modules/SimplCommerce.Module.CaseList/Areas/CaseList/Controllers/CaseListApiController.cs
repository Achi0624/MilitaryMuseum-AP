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
using Microsoft.Net.Http.Headers;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using SimplCommerce.Infrastructure.Data;
using SimplCommerce.Module.CaseCategory.Models;
using SimplCommerce.Module.CaseList.Areas.CaseList.ViewModels;
using SimplCommerce.Module.CaseList.Models;
using SimplCommerce.Module.CaseList.Services;
using SimplCommerce.Module.Core.Extensions;
using SimplCommerce.Module.Core.Services;

namespace SimplCommerce.Module.CaseList.Areas.CaseList.Controllers
{
    [Area("CaseList")]
    [Authorize(Roles = "admin")]
    [Route("api/case-list")]
    public class CaseListApiController : Controller
    {
        private readonly IRepository<CaseItem> _repository;
        private readonly IRepository<CaseReply> _replyRepository;
        private readonly IRepository<Core.Models.CaseCategory> _categoryRepository;
        private readonly IRepository<CaseAttachFile> _attachFileRepository;
        private readonly ICaseListService _service;
        private readonly ICaseReplyService _replyService;
        private readonly ICaseAttachFileService _attachFileService;
        private readonly IWorkContext _workContext;
        private readonly IMediaService _mediaService;

        public CaseListApiController(IRepository<CaseItem> repository,
                                                    IRepository<CaseReply> replyRepository,
                                                    IRepository<CaseAttachFile> attachFileRepository,
                                                    ICaseListService service,
                                                    ICaseReplyService replyService,
                                                    ICaseAttachFileService attachFileService,
                                                    IWorkContext workContext,
                                                    IMediaService mediaService,
                                                    IRepository<Core.Models.CaseCategory> categoryRepository)
        {
            _repository = repository;
            _replyRepository = replyRepository;
            _attachFileRepository = attachFileRepository;
            _service = service;
            _replyService = replyService;
            _attachFileService = attachFileService;
            _workContext = workContext;
            _mediaService = mediaService;
            _categoryRepository = categoryRepository;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var caseList = await _repository.Query().ToListAsync();

            return Json(caseList);
        }

        [HttpPost("queryCaseItem/{id}")]
        public async Task<IActionResult> QueryCaseItem(long id)
        {
            var caseItem = await _repository.Query().FirstOrDefaultAsync(x => x.Id == id);
            if (caseItem == null)
            {
                return NotFound();
            }

            //利用自訂義的函式檢查時間是否為 1900-01-01
            caseItem.DealTime = CheckDateTimeIsNull(caseItem.DealTime);
            caseItem.RepliedTime = CheckDateTimeIsNull(caseItem.RepliedTime);
            caseItem.ClosedOn = CheckDateTimeIsNull(caseItem.ClosedOn);
 
            var model = new CaseItemForm
            {
               
                Id = caseItem.Id,
                CaseTime = caseItem.CaseTime,
                CS_NonEcSource = caseItem.CS_NonEcSource,
                CS_CCId = caseItem.CS_CCId,
                RelatedOrderNo = caseItem.RelatedOrderNo,
                CustomerId = caseItem.CustomerId,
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
                ClosedById = caseItem.ClosedById,
                ClosedOn = caseItem.ClosedOn,
                ClosedNote = caseItem.ClosedNote
            };

            return Json(model);
        }
        [HttpPost]
        [Authorize(Roles = "admin")]
        public async Task<IActionResult> Post([FromBody] CaseItemForm form)
        {
            if (ModelState.IsValid)
            {
                var model = new CaseItem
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
        [Authorize(Roles = "admin")]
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
                    var caseItem = new CaseItem()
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

        [HttpPost("getCaseReplyList/{id}")]
        [Authorize(Roles = "admin")]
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

        [HttpPost("sendCaseReply/{id}")]
        [Authorize(Roles = "admin")]
        public async Task<IActionResult> sendCaseReply(long id, [FromForm] CaseReplyFrom form)
        {
            var caseItem = _repository.Query().FirstOrDefault(x => x.Id == id);
            if (caseItem == null)
            {
                return NotFound();
            }

            var currentUser = await _workContext.GetCurrentUser();

            //送出回覆要用到 Service，建立 CaseReplyService
            if (ModelState.IsValid)
            {
                var model = new CaseReply
                {
                    CS_CId = id,
                    Role = form.Role,
                    Content = form.Content,
                    CreatedById = currentUser.Id,
                    CreatedOn = DateTime.Now
                };

                await _replyService.Create(model);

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

                caseItem.Status = 3;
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
    }
}
