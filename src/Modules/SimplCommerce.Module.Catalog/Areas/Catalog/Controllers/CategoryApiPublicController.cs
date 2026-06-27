using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using SimplCommerce.Infrastructure.Data;
using SimplCommerce.Module.Catalog.Areas.Catalog.ViewModels;
using SimplCommerce.Module.Catalog.Models;

namespace SimplCommerce.Module.Catalog.Areas.Catalog.Controllers
{

    [Area("Catalog")]
    public class CategoryApiPublicController : Controller
    {
        private readonly IRepository<Category> _categoryRepository;
        private readonly IRepository<Product> _productRepository;
        public CategoryApiPublicController(IRepository<Product> productRepository,IRepository<Category> categoryRepository
            )
        {            
            _productRepository = productRepository;
            _categoryRepository = categoryRepository;
            
        }
        /// <summary>
        /// 分類列表
        /// </summary>
        /// <returns></returns>
        [HttpGet("api/batch-military-category")]
        public IActionResult CategoryDetail()
        {
            var categories = _categoryRepository.Query().Where(x => !x.IsDeleted && x.IncludeInMenu && x.IsMilitary).ToList();

            var categoryPublicMenuItem = new List<CategoryPublicMenuItem>();
            //var topCategories = categories.Where(x => !x.ParentId.HasValue).OrderByDescending(x => x.DisplayOrder);
            foreach (var category in categories)
            {
                var categoryMenuItem = Map(category);
                categoryPublicMenuItem.Add(categoryMenuItem);
            }
            var response = new MilitaryCategoryResponse()
            {
                MilitaryCategoryDataCount = categoryPublicMenuItem.Count(),
                MilitaryCategoryList = categoryPublicMenuItem
            };
            string jsonResponse = JsonConvert.SerializeObject(response, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
            return Content(jsonResponse, "application/json");
        }

        private CategoryPublicMenuItem Map(Category category)
        {
            var CategoryPublicMenuItem = new CategoryPublicMenuItem
            {
                CategoryId = category.Id,
                CategoryName = category.Name,
                ParentCategoryId = category.ParentId,
                IsDeleted = category.IsDeleted
            };
            return CategoryPublicMenuItem;
        }
    }
}
