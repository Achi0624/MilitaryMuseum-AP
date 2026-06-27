using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using NPOI.SS.UserModel;
using SimplCommerce.Module.Catalog.Areas.Catalog.ViewModels;
using SimplCommerce.Module.Catalog.Models;
using SimplCommerce.Module.Core.Models;

namespace SimplCommerce.Module.Catalog.Services
{
    public interface ICatalogService
    {
        Task<List<Catalog_Menu>> GetCatalog();

        Task Create(Catalog_Menu catalog);

        bool Update(Catalogform form, ref Dictionary<string, object> beforeData, ref Dictionary<string, object> afterData);

        Task<Dictionary<string, object>> Delete(CatalogQueryform form);

        Task<List<Catalogform>> Query(CatalogQueryform form);

        object GetCatalogDetail(long id);

        bool EditPreOrderQuantity(EditPreOrderForm form, ref Dictionary<string, object> beforeData, ref Dictionary<string, object> afterData);

        object QueryPreOrder(QueryPreOrderForm form);

        Task<IActionResult> ProcessUploadAsync(UploadData formData);

        List<Dictionary<string, object>> CheckPreOrderQuantity();

        DateTime CartGetShippingDate(long productId, int quantity);

        List<ExportPreOrderData> QueryPreOrderForExport(QueryPreOrderForm form);

        IWorkbook BgExportPreOrder(List<ExportPreOrderData> preOrderList);

        Task<Dictionary<string, object>> RemoveMenuProductCombination(RemoveForm form);

        Task<Dictionary<string, object>> AddMenuProductCombination(AddForm form);

        Task<Dictionary<string, object>> UpdateMenuProductSort(SortForm req);

        Task<List<Catalog_Menu>> QueryMenu(CatalogQueryform form);

        Task<IEnumerable<AllMenuResult>> GetAllCatalogMenuList();

        Task<IWorkbook> BgExportMenu(List<Catalog_Menu> menuList);
    }
}
