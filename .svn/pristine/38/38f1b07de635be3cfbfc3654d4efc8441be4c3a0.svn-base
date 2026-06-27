using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Net.Http.Headers;
using SimplCommerce.Infrastructure.Data;
using SimplCommerce.Infrastructure.Web.SmartTable;
using SimplCommerce.Module.Core.Extensions;
using SimplCommerce.Module.Core.Models;
using SimplCommerce.Module.Core.Services;
using SimplCommerce.Module.Faq.Models;
using SimplCommerce.Module.Faq.Areas.Faq.ViewModels;
using SimplCommerce.Module.Faq.Services;
using System.Collections.Generic;
using SimplCommerce.Module.Catalog.Models;
using Newtonsoft.Json;

namespace SimplCommerce.Module.Faq.Areas.Faq.Controllers
{
    [Area("Faq")]
    [Route("api/faq-items")]
    public class FaqItemApiController : Controller
    {
        private readonly IRepository<FaqItem> _FaqItemRepository;
        private readonly IFaqItemService _FaqItemService;          
        private readonly IFaqCategoryService _FaqCategoryService;
        private readonly IWorkContext _workContext;
        private readonly IApiLogService _apiLogServiceRepository;

        public FaqItemApiController(IRepository<FaqItem> FaqItemRepository, 
            IFaqItemService FaqItemService, 
            IFaqCategoryService FaqCategoryService, 
            IWorkContext workContext,
            IApiLogService apiLogServiceRepository)
        {
            _FaqItemRepository = FaqItemRepository;
            _FaqItemService = FaqItemService;
            _FaqCategoryService = FaqCategoryService;
            _workContext = workContext;
            _apiLogServiceRepository = apiLogServiceRepository;
        }
        
        [HttpPost("grid")]
        //[Authorize(Roles = "admin")]
        public IActionResult Get([FromBody] SmartTableParam param)
        {
            var query = _FaqItemRepository.Query().Where(x => !x.IsDeleted);

            if (param.Search.PredicateObject != null)
            {
                dynamic search = param.Search.PredicateObject;

                if (search.Name != null)
                {
                    string name = search.Name;
                    query = query.Where(x => x.Name.Contains(name));
                }
            }
            var sort = new Sort
            {
                Predicate = "Sort",
                Reverse = false
            };
            param.Sort = sort;
            // query = query.OrderBy(x => x.Category.Sort).ThenBy(x => x.Sort);
            //param.Sort.Predicate = "Category.Sort";
            //if (!string.IsNullOrWhiteSpace(param.Sort.Predicate))
            //{
            //    if (param.Sort.Predicate == "Category.Sort")
            //    {
            //        query = query.OrderBy(x => x.Category.Sort).ThenBy(x => x.Sort);
            //    }
            //}
            var FaqItems = query.ToSmartTableResult(
                param,
                x => new
                {
                    Sort = x.Sort,
                    Id = x.Id,
                    Name = x.Name,
                    IsPublished = x.IsPublished,
                    CategoryName = x.Category.Name,
                    CategorySort = x.Category.Sort,
                    CreatedOn = x.CreatedOn

                });
            return Json(FaqItems);
        }
        

        [HttpGet("{id}")]
        //[Authorize(Roles = "admin")]
        public async Task<IActionResult> Get(long id)
        {
            var faqItem = await _FaqItemRepository.Query()
               .Include(x => x.Category)
               .FirstOrDefaultAsync(x => x.Id == id);

            if(faqItem == null)
            {
                return NotFound();
            }

            var model = new FaqItemForm()
            {
                Id = faqItem.Id,
                Name = faqItem.Name,
                Content = faqItem.Content,
                IsPublished = faqItem.IsPublished,
                CategoryId = faqItem.CategoryId,
                Sort = faqItem.Sort
            };

            return Json(model);
        }
        

        [HttpPost]
        //[Authorize(Roles = "admin")]
        public async Task<IActionResult> Post(FaqItemForm model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            //系統操作紀錄所需變數
            var currentUser = await _workContext.GetCurrentUser(); //取得使用者的資料
            string userIp = _workContext.GetUserIp(); //取得使用者的IP
            DateTime now = DateTime.Now;
            var operationData = new Dictionary<string, object>
            {
                { "Name", model.Name },
                { "Content", model.Content }
            };

            var FaqItem = new FaqItem
            {
                Name = model.Name,
                Content = model.Content,
                IsPublished = model.IsPublished,
                CategoryId = model.CategoryId,
                Sort = model.Sort,
                CreatedBy = currentUser,
                CreatedOn = DateTime.Now
            };
            _FaqItemService.Create(FaqItem);

            //系統操作紀錄
            SystemOperationLog sol = new SystemOperationLog
            {
                SystemType = 2,
                UserId = currentUser.Id,
                OperationType = OperationType.ADD,
                FunctionId = FunctionConstants.FAQ_ITEMS,
                OperationTable = DataBaseConstants.FAQ_FAQITEM,
                OperationData = JsonConvert.SerializeObject(operationData, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore }),
                OperationDataCount = 1,
                UserIp = userIp,
                OperationTime = now
            };

            //儲存
            _apiLogServiceRepository.AddOperationLog(sol);

            return CreatedAtAction(nameof(Get), new { id = FaqItem.Id }, null);
        }

        [HttpPut("{id}")]
        //[Authorize(Roles = "admin")]
        public async Task<IActionResult> Put(long id, FaqItemForm model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            } 

            var faqItem = await _FaqItemRepository.Query()
                .Include(x => x.Category)
                .FirstOrDefaultAsync(x => x.Id == id);
            if(faqItem == null)
            {
                return NotFound();
            }

            //系統操作紀錄所需變數
            var currentUser = await _workContext.GetCurrentUser(); //取得使用者的資料
            string userIp = _workContext.GetUserIp(); //取得使用者的IP
            DateTime now = DateTime.Now;
            var beforeData = new Dictionary<string, object>();
            var afterData = new Dictionary<string, object>();
            var operationData = new Dictionary<string, object>();
            operationData.Add("Id", faqItem.Id);
            bool isChange = false;

            if (faqItem.Name != model.Name)
            {
                beforeData.Add("Name", faqItem.Name);
                afterData.Add("Name", model.Name);
                faqItem.Name = model.Name;
                isChange = true;
            }
            if (faqItem.Content != model.Content)
            {
                beforeData.Add("Content", faqItem.Content);
                afterData.Add("Content", model.Content);
                faqItem.Content = model.Content;
                isChange = true;
            }
            if (faqItem.CategoryId != model.CategoryId)
            {
                beforeData.Add("CategoryId", faqItem.CategoryId);
                afterData.Add("CategoryId", model.CategoryId);
                faqItem.CategoryId = model.CategoryId;
                isChange = true;
            }
            if (faqItem.Sort != model.Sort)
            {
                beforeData.Add("Sort", faqItem.Sort);
                afterData.Add("Sort", model.Sort);
                faqItem.Sort = model.Sort;
                isChange = true;
            }
            if (faqItem.IsPublished != model.IsPublished)
            {
                beforeData.Add("IsPublished", faqItem.IsPublished);
                afterData.Add("IsPublished", model.IsPublished);
                faqItem.IsPublished = model.IsPublished;
                isChange = true;
            }

            if (isChange)
            {
                faqItem.LatestUpdatedOn = DateTime.Now;
                faqItem.LatestUpdatedBy = currentUser;

                _FaqItemService.Update(faqItem);

                //系統操作紀錄
                SystemOperationLog sol = new SystemOperationLog
                {
                    SystemType = 2,
                    UserId = currentUser.Id,
                    OperationType = OperationType.MODIFY,
                    FunctionId = FunctionConstants.FAQ_ITEMS,
                    OperationTable = DataBaseConstants.FAQ_FAQITEM,
                    OperationData = JsonConvert.SerializeObject(operationData, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore }),
                    OperationDataCount = 1,
                    OperationBeforeContent = JsonConvert.SerializeObject(beforeData, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore }),
                    OperationAfterContent = JsonConvert.SerializeObject(afterData, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore }),
                    UserIp = userIp,
                    OperationTime = now
                };

                //儲存
                _apiLogServiceRepository.AddOperationLog(sol);
            }

            return Accepted();
        }

        [HttpPut("sort")]
        //[Authorize(Roles = "admin")]
        public async Task<IActionResult> SaveSortable([FromBody]FaqSortForm form)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            //系統操作紀錄所需變數
            var currentUser = await _workContext.GetCurrentUser(); //取得使用者的資料
            string userIp = _workContext.GetUserIp(); //取得使用者的IP
            DateTime now = DateTime.Now;
            List<Dictionary<string, object>> beforeData = new List<Dictionary<string, object>>();
            List<Dictionary<string, object>> afterData = new List<Dictionary<string, object>>();
            List<Dictionary<string, object>> operationData = new List<Dictionary<string, object>>();
            int count = 0;

            string[] ids = form.Ids.Split(',');
            string[] sorts = form.Sorts.Split(",");
            for (var i = 0; i < ids.Length-1; i++)
            {
                var tempBeforeData = new Dictionary<string, object>();
                var tempAfterData = new Dictionary<string, object>();
                var tempOperationData = new Dictionary<string, object>();

                var faqItem = await _FaqItemRepository.Query()
               .Include(x => x.Category)
               .FirstOrDefaultAsync(x => x.Id == int.Parse(ids[i]));
                if (faqItem == null)
                {
                    return NotFound();
                }

                if(faqItem.Sort != int.Parse(sorts[i]))
                {
                    tempOperationData.Add("ID", faqItem.Id);
                    tempOperationData.Add("Name", faqItem.Name);
                    tempBeforeData.Add("ID", faqItem.Id);
                    tempBeforeData.Add("Sort", faqItem.Sort);
                    tempAfterData.Add("ID", faqItem.Id);
                    tempAfterData.Add("Sort", int.Parse(sorts[i]));
                    count++;

                    beforeData.Add(tempBeforeData);
                    afterData.Add(tempAfterData);
                    operationData.Add(tempOperationData);

                    faqItem.Sort = int.Parse(sorts[i]);
                    faqItem.LatestUpdatedOn = DateTime.Now;
                    faqItem.LatestUpdatedBy = currentUser;

                    _FaqItemService.Update(faqItem);
                }
                
            }
            if (count != 0)
            {
                SystemOperationLog sol = new SystemOperationLog
                {
                    SystemType = 2,
                    UserId = currentUser.Id,
                    OperationType = OperationType.MODIFY,
                    FunctionId = FunctionConstants.FAQ_ITEMS,
                    OperationTable = DataBaseConstants.FAQ_FAQITEM,
                    OperationData = JsonConvert.SerializeObject(operationData, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore }),
                    OperationDataCount = 1,
                    OperationBeforeContent = JsonConvert.SerializeObject(beforeData, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore }),
                    OperationAfterContent = JsonConvert.SerializeObject(afterData, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore }),
                    UserIp = userIp,
                    OperationTime = now
                };

                _apiLogServiceRepository.AddOperationLog(sol);
            }
            
            return Accepted();
        }

        [HttpDelete("{id}")]
        ///[Authorize(Roles = "admin")]
        public async Task<IActionResult> Delete(long id)
        {
            var FaqItem = await _FaqItemRepository.Query().FirstOrDefaultAsync(x => x.Id == id);
            if (FaqItem == null)
            {
                return NotFound();
            }

            //系統操作紀錄所需變數
            var currentUser = await _workContext.GetCurrentUser(); //取得使用者的資料
            string userIp = _workContext.GetUserIp(); //取得使用者的IP
            DateTime now = DateTime.Now;
            var operationData = new Dictionary<string, object>
            {
                { "ID", FaqItem.Id },
                { "Name", FaqItem.Name }
            };

            //系統操作紀錄
            SystemOperationLog sol = new SystemOperationLog
            {
                SystemType = 2,
                UserId = currentUser.Id,
                OperationType = OperationType.DELETE,
                FunctionId = FunctionConstants.FAQ_ITEMS,
                OperationTable = DataBaseConstants.FAQ_FAQITEM,
                OperationData = JsonConvert.SerializeObject(operationData, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore }),
                OperationDataCount = 1,
                UserIp = userIp,
                OperationTime = now
            };

            //儲存
            _apiLogServiceRepository.AddOperationLog(sol);

            await _FaqItemService.Delete(FaqItem);

            return NoContent();
        }
    }
}
