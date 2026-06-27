using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using NPOI.POIFS.Crypt.Dsig;
using SimplCommerce.Infrastructure.Data;
using SimplCommerce.Module.Catalog.Models;
using SimplCommerce.Module.Core.Extensions;
using SimplCommerce.Module.Core.Models;
using SimplCommerce.Module.Core.Services;
using SimplCommerce.Module.Faq.Areas.Faq.ViewModels;
using SimplCommerce.Module.Faq.Models;
using SimplCommerce.Module.Faq.Services;

namespace SimplCommerce.Module.Faq.Areas.Faq.Controllers
{
    [Area("Faq")]
    [Route("api/faq-categories")]
    public class FaqCategoryApiController : Controller
    {
        private readonly IRepository<FaqCategory> _categoryRepository;
        private readonly IRepository<FaqItem> _faqItemRepository;
        private readonly IFaqCategoryService _categoryService;
        private readonly IWorkContext _workContext;
        private readonly IApiLogService _apiLogServiceRepository;

        public FaqCategoryApiController(
            IRepository<FaqCategory> categoryRepository, 
            IFaqCategoryService categoryService, 
            IRepository<FaqItem> faqItemRepository, 
            IWorkContext workContext,
            IApiLogService apiLogServiceRepository)
        {
            _categoryRepository = categoryRepository;
            _faqItemRepository = faqItemRepository;
            _categoryService = categoryService;
            _workContext = workContext;
            _apiLogServiceRepository = apiLogServiceRepository;
        }

        [HttpGet]
        [ApiExplorerSettings(IgnoreApi = true)]
        public async Task<IActionResult> Get()
        {
            var categoryList = await _categoryRepository.Query().Where(x => !x.IsDeleted).OrderBy(x => x.Sort).ToListAsync();


            return Json(categoryList);
        }
        
        [HttpGet("{id}")]
        [ApiExplorerSettings(IgnoreApi = true)]
        public async Task<IActionResult> Get(long id)
        {
            var category = await _categoryRepository.Query().FirstOrDefaultAsync(x => x.Id == id);
            if(category == null)
            {
                return NotFound();
            }

            var model = new FaqCategoryForm
            {
                Id = category.Id,
                Name = category.Name,
                MetaTitle = category.MetaTitle,
                MetaKeywords = category.MetaKeywords,
                MetaDescription = category.MetaDescription,
                IsPublished = category.IsPublished,
                Sort = category.Sort,
                CreatedOn = category.CreatedOn
            };

            return Json(model);
        }
        
        [HttpPost]
        //[Authorize(Roles = "admin")]
        public async Task<IActionResult> Post([FromBody] FaqCategoryForm model)
        {
            if (ModelState.IsValid)
            {
                //系統操作紀錄所需變數
                var currentUser = await _workContext.GetCurrentUser(); //取得使用者的資料
                string userIp = _workContext.GetUserIp(); //取得使用者的IP
                DateTime now = DateTime.Now;
                var operationData = new Dictionary<string, object>();
                operationData.Add("Name", model.Name);

                var category = new FaqCategory
                {
                    Name = model.Name,
                    MetaTitle = model.MetaTitle,
                    MetaKeywords = model.MetaKeywords,
                    MetaDescription = model.MetaDescription,
                    IsPublished = model.IsPublished,
                    Sort = model.Sort,
                    CreatedOn = DateTime.Now,
                    CreatedBy = currentUser
                };

                await _categoryService.Create(category);

                //系統操作紀錄
                SystemOperationLog sol = new SystemOperationLog
                {
                    SystemType = 2,
                    UserId = currentUser.Id,
                    OperationType = OperationType.ADD,
                    FunctionId = FunctionConstants.FAQ_CATEGORIES,
                    OperationTable = DataBaseConstants.FAQ_FAQCATEGORY,
                    OperationData = JsonConvert.SerializeObject(operationData, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore }),
                    OperationDataCount = 1,
                    UserIp = userIp,
                    OperationTime = now
                };
                _apiLogServiceRepository.AddOperationLog(sol);

                return CreatedAtAction(nameof(Get), new { id = category.Id }, null);
            }

            return BadRequest(ModelState);
        }

        [HttpPut("{id}")]
        //[Authorize(Roles = "admin")]
        public async Task<IActionResult> Put(long id, [FromBody] FaqCategoryForm model)
        {
            if (ModelState.IsValid)
            {
                //系統操作紀錄所需變數
                var currentUser = await _workContext.GetCurrentUser(); //取得使用者的資料
                string userIp = _workContext.GetUserIp(); //取得使用者的IP
                DateTime now = DateTime.Now;
                var beforeData = new Dictionary<string, object>();
                var afterData = new Dictionary<string, object>();
                var operationData = new Dictionary<string, object>();
                operationData.Add("ID", id);
                bool isChange = false;

                var category = _categoryRepository.Query().FirstOrDefault(x => x.Id == id);
                if (category.Name != model.Name)
                {
                    beforeData.Add("Name", category.Name);
                    afterData.Add("Name", model.Name);
                    isChange = true;
                    category.Name = model.Name;
                }
                if (category.MetaTitle != model.MetaTitle)
                {
                    beforeData.Add("MetaTitle", category.MetaTitle);
                    afterData.Add("MetaTitle", model.MetaTitle);
                    isChange = true;
                    category.MetaTitle = model.MetaTitle;
                }
                if (category.MetaKeywords != model.MetaKeywords)
                {
                    beforeData.Add("MetaKeywords", category.MetaKeywords);
                    afterData.Add("MetaKeywords", model.MetaKeywords);
                    isChange = true;
                    category.MetaKeywords = model.MetaKeywords;
                }
                if (category.MetaDescription != model.MetaDescription)
                {
                    beforeData.Add("MetaDescription", category.MetaDescription);
                    afterData.Add("MetaDescription", model.MetaDescription);
                    isChange = true;
                    category.MetaDescription = model.MetaDescription;
                }
                if (category.IsPublished != model.IsPublished)
                {
                    beforeData.Add("IsPublished", category.IsPublished);
                    afterData.Add("IsPublished", model.IsPublished);
                    isChange = true;
                    category.IsPublished = model.IsPublished;
                }
                if (category.Sort != model.Sort)
                {
                    beforeData.Add("Sort", category.Sort);
                    afterData.Add("Sort", model.Sort);
                    isChange = true;
                    category.Sort = model.Sort;
                }

                if (isChange)
                {
                    category.LatestUpdatedOn = DateTime.Now;
                    category.LatestUpdatedBy = currentUser;

                    await _categoryService.Update(category);

                    //系統操作紀錄
                    SystemOperationLog sol = new SystemOperationLog
                    {
                        SystemType = 2,
                        UserId = currentUser.Id,
                        OperationType = OperationType.MODIFY,
                        FunctionId = FunctionConstants.FAQ_CATEGORIES,
                        OperationTable = DataBaseConstants.FAQ_FAQCATEGORY,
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

            return BadRequest(ModelState);
        }

        [HttpPut("sort")]
        //[Authorize(Roles = "admin")]
        public async Task<IActionResult> SaveSortable([FromBody] FaqSortForm form)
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
            for (var i = 0; i < ids.Length; i++)
            {
                var tempBeforeData = new Dictionary<string, object>();
                var tempAfterData = new Dictionary<string, object>();
                var tempOperationData = new Dictionary<string, object>();

                var category = await _categoryRepository.Query().FirstOrDefaultAsync(x => x.Id == int.Parse(ids[i]));
                if (category == null)
                {
                    return NotFound();
                }
                if (category.Sort != int.Parse(sorts[i]))
                {
                    tempOperationData.Add("ID", category.Id);
                    tempOperationData.Add("Name", category.Name);
                    tempBeforeData.Add("ID", category.Id);
                    tempBeforeData.Add("Sort", category.Sort);
                    tempAfterData.Add("ID", category.Id);
                    tempAfterData.Add("Sort", int.Parse(sorts[i]));
                    count++;

                    beforeData.Add(tempBeforeData);
                    afterData.Add(tempAfterData);
                    operationData.Add(tempOperationData);

                    category.Sort = int.Parse(sorts[i]);
                    category.LatestUpdatedOn = DateTime.Now;
                    category.LatestUpdatedBy = currentUser;
                }

                await _categoryService.Update(category);
            }

            if (count != 0)
            {
                SystemOperationLog sol = new SystemOperationLog
                {
                    SystemType = 2,
                    UserId = currentUser.Id,
                    OperationType = OperationType.MODIFY,
                    FunctionId = FunctionConstants.FAQ_CATEGORIES,
                    OperationTable = DataBaseConstants.FAQ_FAQCATEGORY,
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
        //[Authorize(Roles = "admin")]
        public async Task<IActionResult> Delete(long id)
        {
            var category = await _categoryRepository.Query().FirstOrDefaultAsync(x => x.Id == id);
            if (category == null)
            {
                return NotFound();
            }
            else
            {
                var faqItem = _faqItemRepository.Query().Where(x => !x.IsDeleted && x.CategoryId == category.Id).ToList();
                if (faqItem.Count == 0)
                {
                    //系統操作紀錄所需變數
                    var currentUser = await _workContext.GetCurrentUser(); //取得使用者的資料
                    string userIp = _workContext.GetUserIp(); //取得使用者的IP
                    DateTime now = DateTime.Now;
                    var operationData = new Dictionary<string, object>
                    {
                        { "ID", id },
                        { "Name", category.Name }
                    };

                    category.LatestUpdatedBy = currentUser;
                    category.LatestUpdatedOn = DateTime.Now;

                    await _categoryService.Delete(category);

                    //系統操作紀錄
                    SystemOperationLog sol = new SystemOperationLog
                    {
                        SystemType = 2,
                        UserId = currentUser.Id,
                        OperationType = OperationType.DELETE,
                        FunctionId = FunctionConstants.FAQ_CATEGORIES,
                        OperationTable = DataBaseConstants.FAQ_FAQCATEGORY,
                        OperationData = JsonConvert.SerializeObject(operationData, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore }),
                        OperationDataCount = 1,
                        UserIp = userIp,
                        OperationTime = now
                    };
                    _apiLogServiceRepository.AddOperationLog(sol);

                    return NoContent();
                }
                else
                {
                    return NotFound();
                }
            }
        }
    }
}
