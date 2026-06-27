using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SimplCommerce.Infrastructure.Data;
using SimplCommerce.Module.CasePredefinedMessage.Areas.CasePredefinedMessage.ViewModels;
using SimplCommerce.Module.CasePredefinedMessage.Services;
using SimplCommerce.Module.Core.Extensions;

namespace SimplCommerce.Module.CasePredefinedMessage.Areas.CasePredefinedMessage.Controllers
{
    [Area("CasePredefinedMessage")]
    [Authorize(Roles = "admin")]
    [Route("api/case-predefinedMessagies")]
    public class CasePredefinedMessageApiController : Controller
    {
        private readonly IRepository<Models.CasePredefinedMessage> _casePredefinedMessageRepository;
        private readonly IRepository<CaseCategory.Models.CaseCategory> _caseCategoryRepository;
        private readonly ICasePredefinedMessageService _casePredefinedMessageService;
        private readonly IWorkContext _workContext;


        public CasePredefinedMessageApiController(IRepository<Models.CasePredefinedMessage> casePredefinedMessageRepository, ICasePredefinedMessageService messageService,  IRepository<CaseCategory.Models.CaseCategory> caseCategoryRepository, IWorkContext workContext)
        {
            _casePredefinedMessageRepository = casePredefinedMessageRepository;
            _caseCategoryRepository = caseCategoryRepository;
            _casePredefinedMessageService = messageService;
            _workContext = workContext;
        }

        [HttpGet("{categoryId}")]
        public async Task<IActionResult> Get(long categoryId)
        {
            var category = _caseCategoryRepository.Query().FirstOrDefault(x => x.Id == categoryId);
            var messageList = await _casePredefinedMessageRepository.Query().Where(x => !x.IsDeleted && x.CategoryId == categoryId).ToListAsync();
            var res = new ListVm
            {
                category = category,
                list = messageList
            };
            return Json(res);
        }

        [HttpPost("queryPredefinedMessage/{id}")]
        public async Task<IActionResult> QueryPredefinedMessage(long id)
        {
            var message = await _casePredefinedMessageRepository.Query().FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == id);
            if (message == null)
            {
                return NotFound();
            }

            var model = new CasePredefinedMessageForm
            {
                Id = message.Id,
                Name = message.Name,
                Content = message.Content
            };

            return Json(model);
        }
        [HttpPost]
        [Authorize(Roles = "admin")]
        public async Task<IActionResult> Post([FromBody] CasePredefinedMessageForm message)
        {
            if (ModelState.IsValid)
            {
                var model = new Models.CasePredefinedMessage
                {
                    Name = message.Name,
                    CategoryId = message.CategoryId,
                    Content = message.Content,
                    IsDeleted = message.IsDeleted,
                    CreatedById = message.CreatedById,
                    CreatedOn = message.CreatedOn,
                    LatestUpdatedById = message.LatestUpdatedById,
                    LatestUpdatedOn = message.LatestUpdatedOn
                };

                await _casePredefinedMessageService.Create(model);
                return CreatedAtAction(nameof(Get), new { id = model.Id }, null);
            }

            return BadRequest(ModelState);
        }

        [HttpPut]
        [Authorize(Roles = "admin")]
        public async Task<IActionResult> Put([FromBody] CasePredefinedMessageForm from)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
           
            var currentUser = await _workContext.GetCurrentUser();
            bool success = true;
            string message = "更新成功";
            if (String.IsNullOrEmpty(from.Name))
            {
                success = false;
                message += "請輸入訊息名稱\n";
            }else if(from.Name.Length > 100)
            {
                success = false;
                message += "訊息名稱長度不可超過100個字元\n";
            }
            if (String.IsNullOrEmpty(from.Content))
            {
                success = false;
                message += "請輸入訊息內容\n";
            }
            else if (from.Content.Length > 450)
            {
                success = false;
                message += "訊息名稱長度不可超過450個字元\n";
            }
            if (success)
            {
                if (from.Id != null)
                {
                    var dbMessage = _casePredefinedMessageRepository.Query().FirstOrDefault(x => x.Id == from.Id);
                    if (dbMessage == null)
                    {
                        success = false;
                        message = String.Format("更新失敗，查詢不到Id:{0}資料", from.Id);
                    }
                    else
                    {
                        dbMessage.Name = from.Name;
                        dbMessage.Content = from.Content;
                        dbMessage.LatestUpdatedOn = DateTime.Now;
                        dbMessage.LatestUpdatedById = currentUser.Id;
                        await _casePredefinedMessageService.Update(dbMessage);
                    }
                }
                else
                {
                    var dbMessage = new Models.CasePredefinedMessage()
                    {
                        Name = from.Name,
                        CategoryId = from.CategoryId,
                        Content = from.Content,
                        CreatedById = currentUser.Id,
                        CreatedOn = DateTime.Now,
                        LatestUpdatedById = currentUser.Id,
                        LatestUpdatedOn = DateTime.Now
                    };
                    await _casePredefinedMessageService.Create(dbMessage);
                    message = "新增成功";
                }
            }
            Dictionary < string, object> res = new Dictionary<string, object>();
            res.Add("success", success);
            res.Add("message", message);
            return Json(res);
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "admin")]
        public async Task<IActionResult> Delete(long id)
        {
            var message = await _casePredefinedMessageRepository.Query().FirstOrDefaultAsync(x => x.Id == id);
            if (message == null)
            {
                return NotFound();
            }

            await _casePredefinedMessageService.Delete(message);
            return NoContent();
        }
    }
}
