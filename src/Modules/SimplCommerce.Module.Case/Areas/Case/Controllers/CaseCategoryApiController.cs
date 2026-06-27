using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.JsonPatch.Operations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using SimplCommerce.Infrastructure.Data;
using SimplCommerce.Module.Case.Areas.Case.ViewModels;
using SimplCommerce.Module.Case.Services;
using SimplCommerce.Module.Core.Extensions;
using SimplCommerce.Module.Core.Models;
using SimplCommerce.Module.Core.Services;
using SimplCommerce.Module.Member.Models;

namespace SimplCommerce.Module.Case.Areas.Case.Controllers
{
    [Area("Case")]
    [Route("api/case-categories")]
    public class CaseCategoryApiController : Controller
    {
        private readonly IRepository<CaseCategory> _repository;
        private readonly IRepository<SystemOperationLog> _systemOperationLogrepository;
        private readonly ICaseCategoryService _service;
        private readonly IWorkContext _workContext;

        public CaseCategoryApiController(IRepository<CaseCategory> repository,
            IRepository<SystemOperationLog> systemOperationLogrepository,
            ICaseCategoryService service,
            IWorkContext workContext)
        {
            _repository = repository;
            _service = service;
            _systemOperationLogrepository = systemOperationLogrepository;
            _workContext = workContext;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var categoryList = await _repository.Query().Where(x => !x.IsDeleted).ToListAsync();

            return Json(categoryList);
        }

        [HttpPost("queryCaseCategory/{id}")]
        public async Task<IActionResult> QueryCaseCategory(long id)
        {
            var category = await _repository.Query().FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == id);
            if (category == null)
            {
                return NotFound();
            }

            var model = new CaseCategoryForm
            {
                Id = category.Id,
                Name = category.Name,
                IsPublished = category.IsPublished,
            };

            return Json(model);
        }
        [HttpPost]
        [Authorize(Roles = "admin")]
        public async Task<IActionResult> Post([FromBody] CaseCategoryForm form)
        {
            if (ModelState.IsValid)
            {
                var model = new CaseCategory
                {
                    Name = form.Name,
                    IsPublished = form.IsPublished,
                    CreatedById = form.CreatedById,
                    CreatedOn = form.CreatedOn,
                    LatestUpdatedById = form.LatestUpdatedById,
                    LatestUpdatedOn = form.LatestUpdatedOn
                };

                await _service.Create(model);
                return CreatedAtAction(nameof(Get), new { id = model.Id }, null);
            }

            return BadRequest(ModelState);
        }

        [HttpPut]
        public async Task<IActionResult> Put([FromBody] CaseCategoryForm form)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            //系統操作紀錄所需變數
            var currentUser = await _workContext.GetCurrentUser(); //取得使用者的資料
            string userIp = _workContext.GetUserIp(); //取得使用者的IP
            DateTime now = DateTime.Now;
            var beforeData = new Dictionary<string, object>();
            var afterData = new Dictionary<string, object>();
            var operationData = new Dictionary<string, object>
            {
                { "Id", form.Id },
                { "Name", form.Name }
            };
            bool isChange = false;

            //系統操作紀錄
            SystemOperationLog sol = new SystemOperationLog
            {
                SystemType = 2,
                UserId = currentUser.Id,
                FunctionId = FunctionConstants.CASE_CATEGORIES,
                OperationTable = DataBaseConstants.CS_CASECATEGORY,
                OperationData = JsonConvert.SerializeObject(operationData, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore }),
                OperationDataCount = 1,
                UserIp = userIp,
                OperationTime = now
            };

            var success = true;
            var message = "更新成功";
            if (string.IsNullOrEmpty(form.Name))
            {
                success = false;
                message += "請輸入訊息名稱\n";
            }
            if (success)
            {
                if (form.Id != null)
                {
                    var category = _repository.Query().FirstOrDefault(x => x.Id == form.Id);
                    if (category == null)
                    {
                        success = false;
                        message = string.Format("更新失敗，查詢不到Id:{0}資料", form.Id);
                    }
                    else
                    {
                        if (category.Name != form.Name)
                        {
                            beforeData.Add("Name", category.Name);
                            afterData.Add("Name", form.Name);
                            category.Name = form.Name;
                            isChange = true;
                        }
                        if (category.IsPublished != form.IsPublished)
                        {
                            beforeData.Add("IsPublished", category.IsPublished);
                            afterData.Add("IsPublished", form.IsPublished);
                            category.IsPublished = form.IsPublished;
                            isChange = true;
                        }
                        if (isChange)
                        {
                            category.LatestUpdatedOn = DateTime.Now;
                            category.LatestUpdatedById = currentUser.Id;
                            await _service.Update(category);

                            sol.OperationType = Core.Models.OperationType.MODIFY;
                            sol.OperationBeforeContent = JsonConvert.SerializeObject(beforeData, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                            sol.OperationAfterContent = JsonConvert.SerializeObject(afterData, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });

                            //儲存
                            _systemOperationLogrepository.Add(sol);
                            _systemOperationLogrepository.SaveChanges();
                        }

                    }
                }
                else
                {
                    var category = new CaseCategory()
                    {
                        Name = form.Name,
                        IsPublished = form.IsPublished,
                        CreatedById = currentUser.Id,
                        CreatedOn = DateTime.Now,
                        LatestUpdatedById = currentUser.Id,
                        LatestUpdatedOn = DateTime.Now
                    };
                    await _service.Create(category);
                    message = "新增成功";

                    sol.OperationType = Core.Models.OperationType.ADD;

                    //儲存
                    //_apiLogServiceRepository.AddOperationLog(sol);
                    //儲存
                    _systemOperationLogrepository.Add(sol);
                    _systemOperationLogrepository.SaveChanges();
                }
            }
            var res = new Dictionary<string, object>();
            res.Add("success", success);
            res.Add("message", message);
            return Json(res);
        }

        [HttpDelete("{id}")]
        //[Authorize(Roles = "admin")]
        public async Task<IActionResult> Delete(long id)
        {
            var category = await _repository.Query().FirstOrDefaultAsync(x => x.Id == id);
            if (category == null)
            {
                return NotFound();
            }
            //系統操作紀錄所需變數
            var currentUser = await _workContext.GetCurrentUser(); //取得使用者的資料
            string userIp = _workContext.GetUserIp(); //取得使用者的IP
            DateTime now = DateTime.Now;
            var operationData = new Dictionary<string, object>
            {
                { "Id", category.Id },
                { "Name", category.Name }
            };

            //系統操作紀錄
            SystemOperationLog sol = new SystemOperationLog
            {
                SystemType = 2,
                UserId = currentUser.Id,
                OperationType = Core.Models.OperationType.DELETE,
                FunctionId = FunctionConstants.CASE_CATEGORIES,
                OperationTable = DataBaseConstants.CS_CASECATEGORY,
                OperationData = JsonConvert.SerializeObject(operationData, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore }),
                OperationDataCount = 1,
                UserIp = userIp,
                OperationTime = now
            };

            _systemOperationLogrepository.Add(sol);
            _systemOperationLogrepository.SaveChanges();

            await _service.Delete(category);
            return NoContent();
        }
    }
}
