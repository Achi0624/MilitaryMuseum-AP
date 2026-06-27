using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SimplCommerce.Infrastructure.Data;
using SimplCommerce.Module.CaseCategory.Areas.CaseCategory.ViewModels;
using SimplCommerce.Module.CaseCategory.Services;
using SimplCommerce.Module.Core.Extensions;

namespace SimplCommerce.Module.CaseCategory.Areas.CaseCategory.Controllers
{
    [Area("CaseCategory")]
    [Route("api/case-categories")]
    public class CaseCategoryApiController : Controller
    {
        private readonly IRepository<Models.CaseCategory> _repository;
        private readonly ICaseCategoryService _service;
        private readonly IWorkContext _workContext;


        public CaseCategoryApiController(IRepository<Models.CaseCategory> repository, ICaseCategoryService service, IWorkContext workContext)
        {
            _repository = repository;
            _service = service;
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
                var model = new Models.CaseCategory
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
        [Authorize(Roles = "admin")]
        public async Task<IActionResult> Put([FromBody] CaseCategoryForm form)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var currentUser = await _workContext.GetCurrentUser();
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
                        category.Name = form.Name;
                        category.IsPublished = form.IsPublished;
                        category.LatestUpdatedOn = DateTime.Now;
                        category.LatestUpdatedById = currentUser.Id;
                        await _service.Update(category);
                    }
                }
                else
                {
                    var category = new Models.CaseCategory()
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
            var category = await _repository.Query().FirstOrDefaultAsync(x => x.Id == id);
            if (category == null)
            {
                return NotFound();
            }

            await _service.Delete(category);
            return NoContent();
        }
    }
}
