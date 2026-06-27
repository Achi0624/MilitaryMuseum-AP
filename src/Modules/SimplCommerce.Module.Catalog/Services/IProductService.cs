using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using NPOI.SS.UserModel;
using SimplCommerce.Infrastructure;
using SimplCommerce.Module.Catalog.Areas.Catalog.ViewModels;
using SimplCommerce.Module.Catalog.Models;
using SimplCommerce.Module.Core.Areas.Core.ViewModels;

namespace SimplCommerce.Module.Catalog.Services
{
    public interface IProductService
    {
        void Create(Product product);

        void Update(Product product);

        Task Delete(Product product);

        Task<ProductDetailForm> ProductDetail(long id);

        ProductHistoryData ProductHistory(long id);

        PCQuntityResult GetPCSaleableQuantity(long productId);

        ECSaleableQuantity GetECSaleableQuantity(long productId);

        int GetECSaleableTotalQuantity(long productId);

        ECSaleableQuantity GetProductInCartECSaleableQuantity(long productId);

        List<ProductAttributeValue> GetProductAttributeList(long productId);

        ProductAttribute GetProductAttribute(long attributeId);

        Dictionary<string, List<MenuProductForm>> GetProductsByMenu(long menuId, long userid);

        Dictionary<string, List<MenuProductForm>> GetProductsByMenuPage(long menuId, long userid, int currentPage, int sortType, bool isQueryAll = false);

        Task<bool> AutoChangePublished();

        Task<string> SaveFile(IFormFile file, string barcode);

        Task<IActionResult> ImportPriceExcelAsync(IFormFile file);

        Task<IActionResult> ImportMenuExcelAsync(IFormFile file);

        List<LowerMenu> GetLowerMenu();

        Task<Dictionary<string, object>> UpdateProductMainMenuIdBackend(UpdateProductMenuId form);

        Task<IWorkbook> ExportProductList(List<ExportProductForm> productList);

    }
}
