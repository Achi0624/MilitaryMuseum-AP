using System.Linq;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using SimplCommerce.Infrastructure.Data;
using SimplCommerce.Module.Core.Services;
using SimplCommerce.Module.Faq.Models;
using SimplCommerce.Module.Faq.Areas.Faq.ViewModels;
using SimplCommerce.Infrastructure.Web.SmartTable;
using SimplCommerce.Module.Core.Extensions;
using SimplCommerce.Module.Faq.Services;
using System.Threading.Tasks;
using System.Collections.Generic;
using static SimplCommerce.Module.Faq.Areas.Faq.ViewModels.FaqApiForm;
using Microsoft.Extensions.Logging;
using System;

namespace SimplCommerce.Module.Faq.Areas.Faq.Controllers
{
    [Area("Faq")]
    [Route("api/public/faq-items")]
    public class FaqIApiPublicController : Controller
    {
        private readonly IRepository<FaqItem> _FaqItemRepository;
        private readonly IRepository<FaqCategory> _FaqCategoryRepository;
        private readonly ILogger _logger;

        public FaqIApiPublicController(IRepository<FaqItem> FaqItemRepository, IRepository<FaqCategory> FaqCategoryRepository, ILoggerFactory loggerFactory)
        {
            _FaqItemRepository = FaqItemRepository;
            _FaqCategoryRepository = FaqCategoryRepository;
            _logger = loggerFactory.CreateLogger<FaqIApiPublicController>();
        }

        /// <summary>
        /// 常見問題
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetFaq()
        {
            try
            {
                var faqCategory = await _FaqCategoryRepository.Query().Where(x => !x.IsDeleted).OrderBy(x => x.Sort).ToListAsync();
                var faqItem = await _FaqItemRepository.Query().Where(x => !x.IsDeleted).OrderBy(x => x.Sort).ToListAsync();
                List<FaqCategoryDetail> fcList = new List<FaqCategoryDetail>();
                List<FaqITemDetail> fiList = new List<FaqITemDetail>();
                if (faqCategory.Count > 0)
                {
                    foreach (var c in faqCategory)
                    {
                        var fcd = new FaqCategoryDetail
                        {
                            id = c.Id,
                            name = c.Name,
                            sort = c.Sort
                        };
                        fcList.Add(fcd);
                    }
                }
                if (faqItem.Count > 0)
                {
                    foreach (var i in faqItem)
                    {
                        var fid = new FaqITemDetail
                        {
                            id = i.Id,
                            name = i.Name,
                            content = i.Content,
                            sort = i.Sort,
                            categoryId = i.CategoryId
                        };
                        fiList.Add(fid);
                    }
                }

                var form = new FaqApiForm
                {
                    faqCategoryDetails = fcList,
                    faqITemDetails = fiList
                };

                return Json(form);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "常見問題列表發生錯誤");
                return BadRequest();
            }
        }
    }
}
