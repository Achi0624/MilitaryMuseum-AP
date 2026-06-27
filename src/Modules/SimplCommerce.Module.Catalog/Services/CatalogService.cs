using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using NPOI.SS.UserModel;
using NPOI.SS.Util;
using NPOI.XSSF.UserModel;
using SimplCommerce.Infrastructure.Data;
using SimplCommerce.Infrastructure.Extensions;
using SimplCommerce.Module.Catalog.Areas.Catalog.ViewModels;
using SimplCommerce.Module.Catalog.Models;
using SimplCommerce.Module.Core.Areas.Core.ViewModels;
using SimplCommerce.Module.Core.Extensions;
using SimplCommerce.Module.Core.Models;
using SimplCommerce.Module.Core.Services;

namespace SimplCommerce.Module.Catalog.Services
{
    public class CatalogService : ICatalogService
    {
        private const string EntityTypeId = "Catalog";
        private readonly ILogger _logger;
        private readonly IRepository<Catalog_Menu> _catalogMenuRepository;
        private readonly IRepository<MenuCategoryCombination> _menuCategoryCombinationRepository;
        private readonly IRepository<MenuProductCombination> _menuProductCombinationRepository;
        private readonly IEntityService _entityService;
        private readonly IRepository<Category> _categoryRepository;
        private readonly IRepository<Product> _productRepository;
        private readonly IWorkContext _workContext;
        private readonly IRepository<EcPreOrderQuantity> _ecPreOrderQuantityRepository;
        private readonly IRepository<EcPreOrderQuantityMovment> _ecPreOrderQuantityMovmentRepository;
        private readonly IRepository<EcPreOrderQuantityMovmentDetail> _ecPreOrderQuantityMovmentDetailRepository;
        private readonly IRepository<ECSaleableQuantity> _ecSaleableQuantityRepository;
        private readonly IRepository<SystemOperationLog> _systemOperationLogRepository;
        private readonly IApiLogService _apiLogServiceRepository;

        public CatalogService(ILoggerFactory loggerFactory
            , IRepository<Catalog_Menu> catalogMenurepository
            , IEntityService entityService
            , IRepository<MenuCategoryCombination> menuCategoryCombinationRepository
            , IRepository<Category> categoryRepository
            , IRepository<MenuProductCombination> menuProductCombinationRepository
            , IRepository<Product> productRepository
            , IWorkContext workContext
            , IRepository<EcPreOrderQuantity> ecPreOrderQuantityRepository
            , IRepository<EcPreOrderQuantityMovment> ecPreOrderQuantityMovmentRepository
            , IRepository<EcPreOrderQuantityMovmentDetail> ecPreOrderQuantityMovmentDetailRepository
            , IRepository<ECSaleableQuantity> ecSaleableQuantityRepository
            , IRepository<SystemOperationLog> systemOperationLogRepository
            , IApiLogService apiLogServiceRepository)
        {
            _logger = loggerFactory.CreateLogger<CatalogService>();
            _menuCategoryCombinationRepository = menuCategoryCombinationRepository;
            _catalogMenuRepository = catalogMenurepository;
            _entityService = entityService;
            _categoryRepository = categoryRepository;
            _menuProductCombinationRepository = menuProductCombinationRepository;
            _productRepository = productRepository;
            _workContext = workContext;
            _ecPreOrderQuantityRepository = ecPreOrderQuantityRepository;
            _ecPreOrderQuantityMovmentRepository = ecPreOrderQuantityMovmentRepository;
            _ecPreOrderQuantityMovmentDetailRepository = ecPreOrderQuantityMovmentDetailRepository;
            _ecSaleableQuantityRepository = ecSaleableQuantityRepository;
            _systemOperationLogRepository = systemOperationLogRepository;
            _apiLogServiceRepository = apiLogServiceRepository;
        }

        public async Task<List<Catalog_Menu>> GetCatalog()
        {
            var catalogItems = await _catalogMenuRepository.Query().ToListAsync();
            return catalogItems;
        }

        public async Task Create(Catalog_Menu catalog)
        {
            using (var transaction = _catalogMenuRepository.BeginTransaction())
            {
                _catalogMenuRepository.Add(catalog);
                await _catalogMenuRepository.SaveChangesAsync();
                transaction.Commit();
            }
        }

        public bool Update(Catalogform form, ref Dictionary<string, object> beforeData, ref Dictionary<string, object> afterData)
        {
            var success = false;
            var catalogData = _catalogMenuRepository.Query().Where(x => x.Id == form.Id).FirstOrDefault();
            var currentUser = _workContext.GetCurrentUser();
            var userId = currentUser.Result.Id;

            if (!form.parentMenuId.HasValue || form.parentMenuId <= 0)
            {
                form.parentMenuId = null;
            }

            if (catalogData != null)
            {
                success = true;
                if (catalogData.MenuName != form.menuName)
                {
                    beforeData.Add("MenuName", catalogData.MenuName);
                    afterData.Add("MenuName", form.menuName);
                    catalogData.MenuName = form.menuName;
                }
                if (catalogData.ParentMenuId != form.parentMenuId)
                {
                    beforeData.Add("ParentMenuId", catalogData.ParentMenuId);
                    afterData.Add("ParentMenuId", form.parentMenuId);
                    catalogData.ParentMenuId = form.parentMenuId;
                }
                if (catalogData.MenuType != form.menuType)
                {
                    beforeData.Add("MenuType", catalogData.MenuType);
                    afterData.Add("MenuType", form.menuType);
                    catalogData.MenuType = form.menuType;
                }
                if (catalogData.IsPublished != form.IsPublished)
                {
                    beforeData.Add("IsPublished", catalogData.IsPublished);
                    afterData.Add("IsPublished", form.IsPublished);
                    catalogData.IsPublished = form.IsPublished;
                }
                if (form.ImageFile != null)
                {
                    beforeData.Add("ImageName", catalogData.ImageName);
                    afterData.Add("ImageName", form.ImageName);
                    beforeData.Add("ImageUrl", catalogData.ImageUrl);
                    afterData.Add("ImageUrl", form.ImageUrl);
                    catalogData.ImageName = form.ImageName;
                    catalogData.ImageUrl = form.ImageUrl;
                }

                catalogData.LatestUpdatedById = userId;
                catalogData.LatestUpdatedOn = DateTime.Now;

                _catalogMenuRepository.SaveChanges();
            }
            else
            {
                var catalogMenuQuery = _catalogMenuRepository.Query();
                var currentMaxMenuLevel = catalogMenuQuery.Where(x => x.ParentMenuId == form.parentMenuId).Max(x => x.MenuLevel);

                //如果是空新增一筆資料
                var catalogMenu = new Catalog_Menu
                {
                    MenuName = form.menuName,
                    MenuLevel = currentMaxMenuLevel + 1,
                    ParentMenuId = form.parentMenuId,
                    MenuType = form.menuType,
                    IsPublished = form.IsPublished,
                    IsAvailable = true,
                    ImageName = form.ImageName,
                    ImageUrl = form.ImageUrl,
                    CreatedById = userId,
                    CreatedOn = DateTime.Now
                };

                _catalogMenuRepository.Add(catalogMenu);
                _catalogMenuRepository.SaveChanges();
            }
            return success;
        }

        public async Task<Dictionary<string, object>> Delete(CatalogQueryform form)
        {
            var res = new Dictionary<string, object>();
            string message = "刪除成功";
            bool success = true;

            var catalogItem = await _catalogMenuRepository.Query().FirstOrDefaultAsync(x => x.MenuName == form.menuName);
            if (catalogItem != null)
            {
                _catalogMenuRepository.Remove(catalogItem);
                await _catalogMenuRepository.SaveChangesAsync();
            }
            else
            {
                message = "";
                success = false;
            }

            res.Add("message", message);
            res.Add("success", success);
            return res;
        }

        public async Task<List<Catalogform>> Query(CatalogQueryform form)
        {
            var catalogQuery = _catalogMenuRepository.Query();

            if (!string.IsNullOrEmpty(form?.menuName))
            {
                catalogQuery = catalogQuery.Where(x => x.MenuName.Contains(form.menuName));
            }

            if (form.IsPublished > 0)
            {
                var isPublished = form.IsPublished switch
                {
                    1 => true,
                    2 => false,
                    _ => throw new Exception("不合法的請求參數")
                };
                catalogQuery = catalogQuery.Where(x => x.IsPublished == isPublished);
            }

            var catalogList = await catalogQuery.ToListAsync();
            if (catalogList.Any())
            {
                var result = catalogList.Select(x => new Catalogform
                {
                    Id = x.Id,
                    menuName = x.MenuName,
                    menuLevel = x.MenuLevel,
                    parentMenuId = x.ParentMenuId,
                    menuType = x.MenuType,
                    IsPublished = x.IsPublished
                }).ToList();

                return result;
            }

            return new List<Catalogform>(); // 返回空的列表表示未找到匹配
        }

        public object GetCatalogDetail(long id)
        {
            #region 館別對分類
            //var categoryResult = new List<Category>();
            //var queryCategory = _menuCategoryCombinationRepository.Query()
            //    .Where(x => x.MenuId == id)
            //    .ToList();
            //foreach (var item in queryCategory)
            //{
            //    var category = _categoryRepository.Query().Where(x => x.Id == item.CategoryId).FirstOrDefault();

            //    if (category != null)
            //    {
            //        categoryResult.Add(category);
            //    }
            //}
            #endregion

            #region 館別對商品
            var productResult = new List<JObject>();
            var queryProduct = _menuProductCombinationRepository.Query()
                .Where(x => x.MenuId == id)
                .OrderBy(x => x.Sort)
                .ToList();
            foreach (var item in queryProduct)
            {
                var product = _productRepository.Query()
                    .Where(x => x.Id == item.ProductId)
                    .Select(x => new
                    {
                        x.Id,
                        x.MetaTitle,
                        x.Name,
                        x.BarCode,
                        x.IsPublished,
                        x.IsVisibleIndividually
                    })
                    .FirstOrDefault();

                if (product != null)
                {
                    var jObject = JObject.Parse(product.ToJsonString(camelCase: true));
                    jObject["sort"] = item.Sort;

                    productResult.Add(jObject);
                }
            }
            #endregion

            var result = new
            {
                //categoryList = categoryResult,
                productList = productResult
            };

            return result;
        }

        /// <summary>
        /// 刪除商品與館別的關聯
        /// </summary>
        /// <param name="form"></param>
        /// <returns></returns>
        public async Task<Dictionary<string, object>> RemoveMenuProductCombination(RemoveForm form)
        {
            string exeDesc = "刪除商品與館別的關聯";
            _logger.LogInformation($"{exeDesc} 開始，參數:{JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");

            var res = new Dictionary<string, object>();
            string message = "刪除成功";
            bool success = true;

            //系統操作紀錄所需變數
            var currentUser = await _workContext.GetCurrentUser(); //取得使用者的資料
            string userIp = _workContext.GetUserIp(); //取得使用者的IP
            DateTime now = DateTime.Now;
            var operationData = new Dictionary<string, object>();

            var mpc = await _menuProductCombinationRepository.Query()
                .FirstOrDefaultAsync(x => x.MenuId == form.MenuId && x.ProductId == form.ProductId);
            if (mpc != null)
            {
                _menuProductCombinationRepository.Remove(mpc);
                await _menuProductCombinationRepository.SaveChangesAsync();

                //系統操作紀錄
                operationData.Add("MenuId", form.MenuId);
                operationData.Add("ProductId", form.ProductId);

                SystemOperationLog sol = new SystemOperationLog
                {
                    SystemType = 2,
                    UserId = currentUser.Id,
                    OperationType = OperationType.DELETE,
                    FunctionId = FunctionConstants.CATALOG_MENU,
                    OperationTable = DataBaseConstants.CATALOG_MENUPRODUCTCOMBINATION,
                    OperationData = JsonConvert.SerializeObject(operationData, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore }),
                    OperationDataCount = 1,
                    UserIp = userIp,
                    OperationTime = now
                };

                //儲存
                _apiLogServiceRepository.AddOperationLog(sol);
            }
            else
            {
                message = "";
                success = false;
            }

            res.Add("message", message);
            res.Add("success", success);

            _logger.LogInformation($"{exeDesc} 結束");
            return res;
        }

        /// <summary>
        /// 新增商品與館別的關聯
        /// </summary>
        /// <param name="form"></param>
        /// <returns></returns>
        public async Task<Dictionary<string, object>> AddMenuProductCombination(AddForm form)
        {
            string exeDesc = "新增商品與館別的關聯";
            _logger.LogInformation($"{exeDesc} 開始，參數:{JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");

            var res = new Dictionary<string, object>();
            string message = "新增成功";
            bool success = true;

            //系統操作紀錄所需變數
            var currentUser = await _workContext.GetCurrentUser(); //取得使用者的資料
            string userIp = _workContext.GetUserIp(); //取得使用者的IP
            DateTime now = DateTime.Now;
            var operationData = new Dictionary<string, object>
            {
                { "MenuId", form.MenuId },
                { "ProductIds", form.ProductIds }
            };

            //先取得館別的資料List，降冪排列，取得第一筆資料的Sort 之後新增的資料 Sort數字開始往下加
            //沒有資料從1開始
            var mpcList = await _menuProductCombinationRepository.Query()
                .Where(x => x.MenuId == form.MenuId)
                .OrderByDescending(x => x.Sort)
                .ToListAsync();
            int sortIndex = 1;
            if ( mpcList.Count > 0)
            {
                sortIndex = mpcList[0].Sort;
            }

            //先取得商品資料列表 
            List<long> pList = await _productRepository.Query()
                .Select(x => x.Id)
                .ToListAsync();

            List<MenuProductCombination> newMpcList = new List<MenuProductCombination>();

            foreach(long pId in form.ProductIds)
            {
                if (!pList.Contains(pId))
                {
                    // 查無此商品
                    continue;
                }
                if (mpcList.Any(x => x.ProductId == pId))
                {
                    // 資料重複
                    continue;
                }

                newMpcList.Add(new MenuProductCombination
                {
                    MenuId = form.MenuId,
                    ProductId = pId,
                    CreatedOn = now,
                    CreatedById = currentUser.Id,
                    LatestUpdatedById = currentUser.Id,
                    LatestUpdatedOn = now,
                    Sort = ++sortIndex,
                });
            }
            _menuProductCombinationRepository.AddRange(newMpcList);
            await _menuProductCombinationRepository.SaveChangesAsync();

            //系統操作紀錄
            SystemOperationLog sol = new SystemOperationLog
            {
                SystemType = 2,
                UserId = currentUser.Id,
                OperationType = OperationType.ADD,
                FunctionId = FunctionConstants.CATALOG_MENU,
                OperationTable = DataBaseConstants.CATALOG_MENUPRODUCTCOMBINATION,
                OperationData = JsonConvert.SerializeObject(operationData, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore }),
                OperationDataCount = 1,
                UserIp = userIp,
                OperationTime = now
            };

            //儲存
            _apiLogServiceRepository.AddOperationLog(sol);

            res.Add("message", message);
            res.Add("success", success);

            _logger.LogInformation($"{exeDesc} 結束");
            return res;
        }

        public async Task<Dictionary<string, object>> UpdateMenuProductSort(SortForm req)
        {
            string exeDesc = "館別商品排序";
            _logger.LogInformation($"{exeDesc} 開始，參數:{JsonConvert.SerializeObject(req, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");

            var res = new Dictionary<string, object>();
            string message = "更新成功";
            bool success = true;

            //系統操作紀錄所需變數
            var currentUser = await _workContext.GetCurrentUser(); //取得使用者的資料
            string userIp = _workContext.GetUserIp(); //取得使用者的IP
            DateTime now = DateTime.Now;
            var beforeData = new Dictionary<string, object>();
            var afterData = new Dictionary<string, object>();
            var operationData = new Dictionary<string, object>();
            bool hasChanges = false;
            int count = 0;

            var menuId = req.MenuId;
            var mpcQuery = _menuProductCombinationRepository.Query();
            var mpcList = await mpcQuery.Where(x => x.MenuId == menuId).ToListAsync();
            //operationData.Add("MenusIdList", menuIds);

            foreach (var item in mpcList)
            {
                var data = req.UpdateMenuProductSorts.FirstOrDefault(x => x.productId == item.ProductId);
                List<object> beforeChanges = new List<object>();
                List<object> afterChanges = new List<object>();
                
                if (item.Sort != data.Sort)
                {
                    beforeChanges.Add(item.Sort);
                    afterChanges.Add(data.Sort);
                    item.Sort = data.Sort;
                    hasChanges = true;
                    count++;
                }

                var itemIdString = item.Id.ToString();
                if (beforeChanges.Any())
                {
                    beforeData[itemIdString] = beforeChanges;
                }
                if (afterChanges.Any())
                {
                    afterData[itemIdString] = afterChanges;
                }
            }

            if (hasChanges)
            {
                //系統操作紀錄
                operationData.Add("MenusIdList", beforeData.Keys);
                SystemOperationLog sol = new SystemOperationLog
                {
                    SystemType = 2,
                    UserId = currentUser.Id,
                    OperationType = OperationType.MODIFY,
                    FunctionId = FunctionConstants.CATALOG_MENU,
                    OperationTable = DataBaseConstants.CATALOG_MENU,
                    OperationData = JsonConvert.SerializeObject(operationData, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore }),
                    OperationDataCount = count,
                    OperationBeforeContent = JsonConvert.SerializeObject(beforeData, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore }),
                    OperationAfterContent = JsonConvert.SerializeObject(afterData, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore }),
                    UserIp = userIp,
                    OperationTime = now
                };
                _apiLogServiceRepository.AddOperationLog(sol);

                await _menuProductCombinationRepository.SaveChangesAsync();
            }
            else
            {
                message = "無資料異動";
                success = false;
            }

            res.Add("message", message);
            res.Add("success", success);
            _logger.LogInformation($"{exeDesc} 結束");
            return res;
        }

        /// <summary>
        /// 後臺-館別資料維護
        /// 館別列表
        /// </summary>
        /// <param name="form"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<List<Catalog_Menu>> QueryMenu(CatalogQueryform form)
        {
            var catalogMenuQuery = _catalogMenuRepository.Query().Where(x => x.IsAvailable);



            var allMenu = await catalogMenuQuery.ToListAsync();
            var topMenu = allMenu.Where(x => !x.ParentMenuId.HasValue).OrderBy(x => x.MenuLevel).ToList();

            foreach (var item in topMenu)
            {
                SortMenu(item);
            }

            var allFlattenMenuList = new List<Catalog_Menu>();

            foreach (var item in topMenu)
            {
                var flattenMenuList = FlattenMenu(item);
                allFlattenMenuList.AddRange(flattenMenuList);
            }

            if (form?.IsPublished > 0)
            {
                var isPublished = form.IsPublished switch
                {
                    1 => true,
                    2 => false,
                    _ => throw new Exception("不合法的請求參數")
                };
                allFlattenMenuList = allFlattenMenuList.Where(x => x.IsPublished == isPublished).ToList();
            }
            if (!string.IsNullOrEmpty(form.menuName))
            {
                allFlattenMenuList = allFlattenMenuList.Where(x => x.MenuName.Contains(form.menuName)).ToList();
            }
            return allFlattenMenuList;
        }

        /// <summary>
        /// 後臺-查全部館別的清單
        /// </summary>
        /// <returns></returns>
        public async Task<IEnumerable<AllMenuResult>> GetAllCatalogMenuList()
        {
            var allMenu = await _catalogMenuRepository.Query().ToListAsync();
            var topMenu = allMenu.Where(x => !x.ParentMenuId.HasValue).OrderBy(x => x.MenuLevel);
            var refMenuFormList = new List<MenuForm>();

            foreach (var item in topMenu)
            {
                FlattenMenu(item, ref refMenuFormList);
            }

            var mappingData = refMenuFormList.Select(x => new AllMenuResult
            {
                menuId = x.MenuId,
                menuName = x.MenuName,
                isPublished = x.IsPublished,
                parentId = x.ParentMenuId
            });

            return mappingData;
        }

        public async Task<IWorkbook> BgExportMenu(List<Catalog_Menu> catalogMenuList)
        {
            string exeDesc = "館別資料匯出Excel";
            _logger.LogInformation($"{exeDesc} 開始");

            #region excel 宣告設定
            //建立Excel
            IWorkbook workbook = new XSSFWorkbook();
            ISheet menuSheet = workbook.CreateSheet("館別資料匯出");
            // Font
            IFont font = workbook.CreateFont();
            font.FontHeightInPoints = 14;
            font.FontName = "標楷體";
            // FontBold
            IFont fontBold = workbook.CreateFont();
            fontBold.IsBold = false;
            fontBold.FontHeightInPoints = 14;
            fontBold.FontName = "標楷體";
            // Border
            ICellStyle styleBorder = workbook.CreateCellStyle();
            styleBorder.BorderTop = BorderStyle.Thin;
            styleBorder.BorderRight = BorderStyle.Thin;
            styleBorder.BorderBottom = BorderStyle.Thin;
            styleBorder.BorderLeft = BorderStyle.Thin;
            // Style
            ICellStyle style = workbook.CreateCellStyle();
            style.CloneStyleFrom(styleBorder);
            style.SetFont(font);
            style.VerticalAlignment = VerticalAlignment.Center;
            // StyleTitle
            ICellStyle styleTitle = workbook.CreateCellStyle();
            styleTitle.CloneStyleFrom(style);
            styleTitle.SetFont(fontBold);
            styleTitle.Alignment = HorizontalAlignment.Center;
            // StyleCenter
            ICellStyle styleCenter = workbook.CreateCellStyle();
            styleCenter.CloneStyleFrom(style);
            styleCenter.Alignment = HorizontalAlignment.Center;

            IRow menuRow;
            ICell menuCell;
            int menuRowIndex = default;
            menuRow = menuSheet.CreateRow(menuRowIndex++);
            #endregion

            //_logger.LogInformation($"{exeDesc} 確認點，填入標頭以及設定欄位寬度");
            foreach (KeyValuePair<int, string> dict in new Dictionary<int, string> { { 0, "館別ID" }, { 1, "館別名稱" }, { 2, "上層館別名稱(ID)" }, { 3, "是否發布" }})
            {
                int key = dict.Key;
                menuCell = menuRow.CreateCell(dict.Key);
                menuCell.SetCellValue(dict.Value);
                menuCell.CellStyle = styleTitle;
            }
            int[] width = { 10, 15, 35, 25 };
            for (int c = 0; c <= 3; c++)
            {
                menuSheet.SetColumnWidth(c, width[c] * 256);
            }
            var menuList = catalogMenuList.Select(x => new
            {
                x.Id,
                x.MenuName,
                x.ParentMenuId,
                x.IsPublished
            }).ToList();
            var mappingData = await GetAllCatalogMenuList();

            //_logger.LogInformation($"{exeDesc} 確認點，填入資料");
            Dictionary<int, string> menuListDict;
            foreach (var menu in menuList)
            {
                menuListDict = new() {
                            { 0, menu.Id.ToString() ?? string.Empty},
                            { 1, menu.MenuName ?? string.Empty },
                            { 2, mappingData.Where(x => x.menuId == menu.ParentMenuId).Select(x => x.menuName).FirstOrDefault() },
                            { 3, menu.IsPublished ? "是" : "否"}
                        };
                menuRow = menuSheet.CreateRow(menuRowIndex++);
                foreach (KeyValuePair<int, string> dict in menuListDict)
                {
                    int key = dict.Key;
                    menuCell = menuRow.CreateCell(key);
                    menuCell.SetCellValue(dict.Value);
                    menuCell.CellStyle = (style);
                }
            }
            _logger.LogInformation($"{exeDesc} 確認點，填入完畢，回傳");
            return workbook;
        }

        private void SortMenu(Catalog_Menu menu)
        {
            menu.Children = menu.Children.OrderBy(c => c.MenuLevel).ToList();

            foreach (var child in menu.Children)
            {
                SortMenu(child);
            }
        }

        private static IEnumerable<Catalog_Menu> FlattenMenu(Catalog_Menu root)
        {
            var flattenedList = new List<Catalog_Menu>();

            // 遞迴扁平化
            FlattenInternal(root, flattenedList);

            return flattenedList;
        }

        private static void FlattenInternal(Catalog_Menu node, List<Catalog_Menu> flattenedList)
        {
            if (node == null)
                return;

            // 將當前節點加到扁平化列表
            flattenedList.Add(node);

            // 遞迴處理子節點
            foreach (var child in node.Children)
            {
                FlattenInternal(child, flattenedList);
            }
        }

        /// <summary>
        /// 遞迴將menu階層攤平
        /// </summary>
        /// <param name="menu"></param>
        /// <param name="refMenuFormList"></param>
        private void FlattenMenu(Catalog_Menu menu, ref List<MenuForm> refMenuFormList)
        {
            var currentMenuName = menu.MenuName;
            if (!string.IsNullOrEmpty(menu?.ParentMenu?.MenuName))
            {
                currentMenuName = $"{menu.ParentMenu.MenuName} >> {menu.MenuName}";
            }

            var menuForm = new MenuForm
            {
                MenuId = menu.Id,
                MenuName = currentMenuName,
                MenuLevel = menu.MenuLevel,
                ParentMenuId = menu.ParentMenuId,
                IsPublished = menu.IsPublished
            };

            refMenuFormList.Add(menuForm);

            foreach (var item in menu.Children)
            {
                item.ParentMenu.MenuName = currentMenuName;
            }

            foreach (var childMenu in menu.Children.OrderBy(x => x.MenuLevel))
            {
                FlattenMenu(childMenu, ref refMenuFormList);
            }
        }

        #region 分批預購
        public bool EditPreOrderQuantity(EditPreOrderForm form, ref Dictionary<string, object> beforeData, ref Dictionary<string, object> afterData)
        {
            string execDesc = "後臺-編輯預購產品數量[SERVICE]";
            using var transaction = _ecPreOrderQuantityMovmentRepository.BeginTransaction();
            try
            {
                _logger.LogInformation($"{execDesc} start");
                var success = false;
                DateTime now = DateTime.Now;
                var preOrderData = _ecPreOrderQuantityRepository.Query().Where(x => x.Id == form.Id).FirstOrDefault();
                var currentUser = _workContext.GetCurrentUser();

                if (preOrderData == null)
                {
                    return success;
                }
                int oriQuantity = preOrderData.PreOrderQuantity;
                _logger.LogInformation($"{execDesc} start, form:{JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })},原數量：{oriQuantity}");

                beforeData.Add("PreOrderQuantity", oriQuantity);
                preOrderData.PreOrderQuantity = form.Quantity;
                afterData.Add("PreOrderQuantity", form.Quantity);
                preOrderData.LatestUpdatedById = currentUser.Result.Id;
                preOrderData.LatestUpdatedOn = now;
                _logger.LogInformation($"{execDesc} start,修改後:{JsonConvert.SerializeObject(preOrderData, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })},原數量：{oriQuantity}");

                EcPreOrderQuantityMovment epom = new EcPreOrderQuantityMovment
                {
                    MovmentSource = 2,
                    MovmentReason = SaleableQuantityMovmentReason.SINGLE_MODIFY,
                    MovmentTime = now
                };
                epom.MovmentNo = epom.CreateNewMovmentNo();
                _ecPreOrderQuantityMovmentRepository.Add(epom);
                _ecPreOrderQuantityMovmentRepository.SaveChanges();


                EcPreOrderQuantityMovmentDetail movmentDetail = new EcPreOrderQuantityMovmentDetail
                {
                    EcPreOrderQuantityMovmentId = epom.Id,
                    EPOQ_Id = preOrderData.Id,
                    ProductId = preOrderData.ProductId,
                    BarCode = preOrderData.BarCode,
                    QuantityAdjustment = (form.Quantity - oriQuantity) >= 0,
                    OriginalQuantity = oriQuantity,
                    MovmentQuantity = Math.Abs(form.Quantity - oriQuantity),
                    ResultQuantity = form.Quantity
                };
                _ecPreOrderQuantityMovmentDetailRepository.Add(movmentDetail);
                _ecPreOrderQuantityMovmentDetailRepository.SaveChanges();
                transaction.Commit();
                _logger.LogInformation($"{execDesc} end");
                success = true;

                return success;
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                _logger.LogError(ex, $"{execDesc} - 發生錯誤,修改後:{JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
                return false;
            }
        }

        public object QueryPreOrder(QueryPreOrderForm form)
        {
            // 備註：預設時間是為了查詢資料庫快一點，不要用null去跟資料庫要資料
            DateTime? start = DateTime.Now;


            if (form?.CurrentPage > 0)
            {
                var ecpqrQuery = _ecPreOrderQuantityRepository.Query();

                ecpqrQuery = ecpqrQuery.Where(x => x.PreOrderShippingDate.Date > (form.StartTime.HasValue ? form.StartTime : start));
                if (form != null && form.EndTime.HasValue)
                {
                    ecpqrQuery = ecpqrQuery.Where(x => x.PreOrderShippingDate.Date <= form.EndTime.Value);
                }
                if (form != null && !string.IsNullOrEmpty(form.ProductBarCode))
                {
                    //paymentStart = orm.PaymentStartTime.Value;
                    ecpqrQuery = ecpqrQuery.Where(x => x.BarCode == form.ProductBarCode);
                }

                //排序
                ecpqrQuery = ecpqrQuery.OrderBy(x => x.BarCode).ThenBy(x => x.PreOrderShippingDate).Include(x => x.Product);

                // 每頁顯示的記錄數
                var pageSize = form.ItemsPerPage;
                // 計算總記錄數
                var totalRecords = ecpqrQuery.Count();
                // 計算總頁數
                var totalPages = (int)Math.Ceiling((double)totalRecords / pageSize);
                // 計算要跳過的記錄數量
                var recordsToSkip = (form.CurrentPage - 1) * pageSize;
                // 執行分頁查詢
                var pageData = ecpqrQuery.Skip(recordsToSkip).Take(pageSize).ToList();

                var data = pageData.Select(x => new {
                    x.Id,
                    x.BarCode,
                    ProductName = x.Product.Name,
                    x.PreOrderShippingDate,
                    x.PreOrderQuantity,
                    x.IsFinal
                });
                return new
                {
                    List = data,
                    TotalPages = totalPages,
                    TotalRecords = totalRecords,
                    CurrentPage = form.CurrentPage
                };
            }
            return null;
        }

        public async Task<IActionResult> ProcessUploadAsync(UploadData formData)
        {
            string exeDesc = "後臺預購產品整批新增excel上傳";
            _logger.LogInformation($"{exeDesc} 開始");

            DateTime now = DateTime.Now;
            var user = _workContext.GetCurrentUser();
            long userId = user.Result.Id;
            string userIp = _workContext.GetUserIp();

            NPOI.SS.UserModel.DataFormatter formatter = new NPOI.SS.UserModel.DataFormatter(CultureInfo.InvariantCulture);

            List<Dictionary<string, object>> beforeData = new List<Dictionary<string, object>>();
            List<Dictionary<string, object>> afterData = new List<Dictionary<string, object>>();
            List<Dictionary<string, object>> operationData = new List<Dictionary<string, object>>();
            int count = 0;

            //判斷是否有上傳檔案
            if (formData?.File == null || formData.File.Length == 0)
            {
                _logger.LogWarning("無上傳的檔案");
                return new JsonResult(new
                {
                    success = false,
                    message = "無上傳的檔案",
                });
            }

            using (var stream = new MemoryStream())
            {
                await formData.File.CopyToAsync(stream); //上傳文件copy到stream
                stream.Position = 0; //重置stream的位置

                //創建 Excel 
                XSSFWorkbook workbook;
                try
                {
                    workbook = new XSSFWorkbook(stream);
                }
                catch (Exception ex)
                {
                    _logger.LogError("創建 Excel 發生錯誤", ex);
                    return new JsonResult(new
                    {
                        success = false,
                        message = $"{exeDesc} 發生錯誤，ex:{ex}"
                    });
                }

                Dictionary<string, string> errorData = new Dictionary<string, string>(); //建一個錯誤的dic
                errorData.Add($"欄位或資料", "錯誤原因");

                List<EcPreOrderQuantity> validDataList = new List<EcPreOrderQuantity>(); //資料暫存區

                var sheet = workbook.GetSheetAt(0); //取得第一個工作表
                var rowCount = sheet.PhysicalNumberOfRows; //取得Excel總行數
                _logger.LogInformation($"{exeDesc} 確認點，總共{rowCount}行");

                //先把db資料拉出
                var productList = _productRepository.Query();
                var ecPreOrderQuantityList = _ecPreOrderQuantityRepository.Query();
                var ecSaleableQuantity = _ecSaleableQuantityRepository.Query();

                // 逐行檢查資料正確性，正確的資料建立 data 存入 validDataList裡，若有錯誤資料，存入errorData，最後寫入Excel回傳
                // 第一行為欄位名稱，資料從第二行開始讀取
                for (int row = 1; row < rowCount; row++)
                {
                    var currentRow = sheet.GetRow(row); //取得行資料
                    if (currentRow == null) continue;

                    var cellCount = 3;//一共3個欄位
                    for (int col = 0; col < cellCount; col++)
                    {
                        var cell = currentRow.GetCell(col);
                        var cellValue = cell?.ToString();
                        //三個欄位必填
                        if (string.IsNullOrWhiteSpace(cellValue))
                        {
                            _logger.LogWarning("資料欄位有空值");
                            errorData.Add($"儲存格：{CellReference.ConvertNumToColString(col)}{row + 1}", "資料欄位為空值");
                            continue;
                        }

                        //barCode檢查
                        if (col == 0)
                        {
                            var result = productList.Where(x => x.BarCode == cellValue).FirstOrDefault();
                            if (result == null)
                            {
                                _logger.LogWarning($"此貨號不在資料庫中，BarCode:{cellValue}");
                                errorData.Add($"儲存格：{CellReference.ConvertNumToColString(col)}{row + 1}", $"此貨號{cellValue}不在資料庫中");
                            }
                        }
                        //日期格式檢查
                        else if (col == 1)
                        {
                            string dateString = formatter.FormatCellValue(cell);
                            if (!DateTime.TryParseExact(dateString, "yyyy/MM/dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime dateValue))
                            {
                                _logger.LogWarning("日期格式不正確");
                                errorData.Add($"儲存格：{CellReference.ConvertNumToColString(col)}{row + 1}", "日期格式不正確");
                            }
                            else if (dateValue < DateTime.Today)
                            {
                                _logger.LogWarning("日期必須大於今天");
                                errorData.Add($"儲存格：{CellReference.ConvertNumToColString(col)}{row + 1}", "日期必須大於今天");
                            }
                        }
                        //數量檢查
                        else if (col == 2)
                        {
                            if (int.TryParse(cell?.ToString(), out int quantity))
                            {
                                if (quantity <= 0)
                                {
                                    _logger.LogWarning("數量小於等於0");
                                    errorData.Add($"儲存格：{CellReference.ConvertNumToColString(col)}{row + 1}", "數量小於等於0");
                                }
                            }
                            else
                            {
                                _logger.LogWarning("數量必須是大於0的整數，不可有小數點");
                                errorData.Add($"儲存格：{CellReference.ConvertNumToColString(col)}{row + 1}", "數量必須是大於0的整數，不可有小數點");
                            }
                        }
                    }

                    if (errorData.Count > 1)
                    {
                        continue;
                    }

                    //取得BarCorde
                    var tempBarCode = currentRow.GetCell(0)?.ToString();
                    //取得preOrderShippingDate
                    string dateString1 = formatter.FormatCellValue(currentRow.GetCell(1));
                    DateTime.TryParseExact(dateString1, "yyyy/MM/dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime tempDate);
                    //取得quantity
                    _ = int.TryParse(currentRow.GetCell(2)?.ToString(), out int tempQuantity);

                    _logger.LogInformation($"{exeDesc} 確認點，BarCode:{tempBarCode}，PreOrderShippingDate:{tempDate}，Quantity:{tempQuantity}");

                    //判斷這筆資料在DB是否重複
                    var checkData = ecPreOrderQuantityList.Where(x => x.BarCode == tempBarCode
                        && x.PreOrderShippingDate == tempDate
                        && (x.IsFinal != EcPreOrderIsFinalStatus.IS_FINAL || x.IsFinal != EcPreOrderIsFinalStatus.NOT_FINAL)
                        ).FirstOrDefault();

                    if (checkData != null)
                    {
                        _logger.LogWarning($"此貨號{tempBarCode}與此日期{tempDate}已存在資料");
                        errorData.Add($"貨號：{tempBarCode}，預計出貨日期： {(tempDate.Year - 1911):D3}/{tempDate.Month:D2}/{tempDate.Day:D2}", "此貨號與日期的預購已存在");
                        continue;
                    }

                    //判斷這筆資料是否重複上傳
                    var checkDuplicate = validDataList.Where(x => x.BarCode == tempBarCode && x.PreOrderShippingDate == tempDate).Count();
                    if (checkDuplicate > 0)
                    {
                        _logger.LogWarning($"此貨號{tempBarCode}與此日期{tempDate}，資料重複");
                        errorData.Add($"貨號：{tempBarCode}，預計出貨日期： {(tempDate.Year - 1911):D3}/{tempDate.Month:D2}/{tempDate.Day:D2}", "此貨號與日期的預購資料重複");
                        continue;
                    }

                    var tempProduct = productList.Where(x => x.BarCode == tempBarCode).FirstOrDefault();
                    if (tempProduct != null)
                    {
                        EcPreOrderQuantity data = new EcPreOrderQuantity
                        {
                            BarCode = tempBarCode,
                            ProductId = productList.Where(x => x.BarCode == tempBarCode).Select(x => x.Id).FirstOrDefault(),
                            PreOrderShippingDate = tempDate,
                            PreOrderQuantity = tempQuantity,
                            CreatedOn = now,
                            CreatedById = userId,
                            LatestUpdatedById = userId,
                            LatestUpdatedOn = now,
                            IsFinal = EcPreOrderIsFinalStatus.NOT_FINAL,
                        };
                        validDataList.Add(data);
                    }
                    else
                    {
                        _logger.LogWarning($"此貨號{tempBarCode}查無此商品");
                        errorData.Add($"貨號：{tempBarCode}", "查無此商品");
                        continue;
                    }
                }

                if (errorData.Count > 1)
                {
                    //有錯誤訊息就不insert資料進DB，returnu 一個錯誤的excel明細
                    using (XSSFWorkbook errorWorkbook = createErrorExcel(errorData))
                    {
                        using (var excelDatas = new MemoryStream())
                        {
                            errorWorkbook.Write(excelDatas);
                            return new FileContentResult(excelDatas.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet")
                            {
                                FileDownloadName = "Errors.xlsx"
                            };
                        }
                    }
                }
                else
                {
                    //保留庫存
                    _logger.LogInformation($"{exeDesc} 確認點，保留庫存");
                    var latestShippingDates = validDataList
                        .GroupBy(item => item.BarCode)  // 先按商品編號分組
                        .Select(group => new
                        {
                            BarCode = group.Key,
                            ProductId = group.First().ProductId,
                            PreOrderShippingDate = group.Max(item => item.PreOrderShippingDate)  // 找到每組中的最大日期
                        })
                        .ToList();

                    foreach (var finalDate in latestShippingDates)
                    {
                        _logger.LogInformation($"{exeDesc} 確認點，保留庫存 BarCode:{finalDate.BarCode}, ProductId:{finalDate.ProductId}, ShippingDate:{finalDate.PreOrderShippingDate}");
                        //查詢商品的保留庫存資料
                        var originalFinalDate = _ecPreOrderQuantityRepository.Query().Where(x => x.BarCode == finalDate.BarCode && x.IsFinal == EcPreOrderIsFinalStatus.IS_FINAL).FirstOrDefault();
                        if (originalFinalDate != null)
                        {
                            //有保留庫存，判斷預計出貨日期
                            if (finalDate.PreOrderShippingDate.AddYears(2) > originalFinalDate.PreOrderShippingDate)
                            {
                                //beforeData[originalFinalDate.BarCode] = $"isFinal: {originalFinalDate.IsFinal}";
                                var tempBeforeData = new Dictionary<string, object>
                                {
                                    { "BarCode", originalFinalDate.BarCode },
                                    { "isFinal", originalFinalDate.IsFinal }
                                };
                                beforeData.Add(tempBeforeData);

                                originalFinalDate.IsFinal = EcPreOrderIsFinalStatus.DISABLE_FINAL;

                                var tempAfterData = new Dictionary<string, object>
                                {
                                    { "BarCode", originalFinalDate.BarCode },
                                    { "isFinal", originalFinalDate.IsFinal }
                                };
                                afterData.Add(tempBeforeData);

                                originalFinalDate.LatestUpdatedOn = now;
                                originalFinalDate.LatestUpdatedById = userId;

                                validDataList.Add(new EcPreOrderQuantity
                                {
                                    BarCode = finalDate.BarCode,
                                    ProductId = finalDate.ProductId,
                                    PreOrderShippingDate = finalDate.PreOrderShippingDate.AddYears(2),
                                    PreOrderQuantity = SimplConstants.PREORDER_FINAL_QUANTITY,
                                    CreatedOn = now,
                                    CreatedById = userId,
                                    LatestUpdatedById = userId,
                                    LatestUpdatedOn = now,
                                    IsFinal = EcPreOrderIsFinalStatus.IS_FINAL,
                                });
                            }
                        }
                        else
                        {
                            //沒有保留庫存，直接新增
                            validDataList.Add(new EcPreOrderQuantity
                            {
                                BarCode = finalDate.BarCode,
                                ProductId = finalDate.ProductId,
                                PreOrderShippingDate = finalDate.PreOrderShippingDate.AddYears(2),
                                PreOrderQuantity = SimplConstants.PREORDER_FINAL_QUANTITY,
                                CreatedOn = now,
                                CreatedById = userId,
                                LatestUpdatedById = userId,
                                LatestUpdatedOn = now,
                                IsFinal = EcPreOrderIsFinalStatus.IS_FINAL,
                            });
                        }

                        var tempOperationData = new Dictionary<string, object>
                        {
                            { "BarCode", finalDate.BarCode }
                        };
                        operationData.Add(tempOperationData);
                    }

                    //insert資料進ecPreOrderQuantity
                    _ecPreOrderQuantityRepository.AddRange(validDataList);
                    _ecPreOrderQuantityRepository.SaveChanges();

                    #region ecPreOrderQuantityMovment
                    //insert資料進ecPreOrderQuantityMovment
                    EcPreOrderQuantityMovment movment = new EcPreOrderQuantityMovment
                    {
                        MovmentSource = 2,
                        MovmentReason = SaleableQuantityMovmentReason.BATCH_INSERT,
                        MovmentTime = now,
                    };
                    movment.MovmentNo = movment.CreateNewMovmentNo();

                    _ecPreOrderQuantityMovmentRepository.Add(movment);
                    _ecPreOrderQuantityMovmentRepository.SaveChanges();
                    #endregion

                    #region ecPreOrderQuantityMovmentDetail
                    //insert資料進ecPreOrderQuantityMovmentDetail
                    long movmentId = movment.Id;
                    List<EcPreOrderQuantityMovmentDetail> detailList = new List<EcPreOrderQuantityMovmentDetail>();
                    foreach (var validData in validDataList)
                    {
                        var oriQuantity = 0;
                        var resQuantity = 0 + validData.PreOrderQuantity;
                        EcPreOrderQuantityMovmentDetail detail = new EcPreOrderQuantityMovmentDetail
                        {
                            EcPreOrderQuantityMovmentId = movmentId,
                            EPOQ_Id = validData.Id,
                            ProductId = validData.ProductId,
                            BarCode = validData.BarCode,
                            QuantityAdjustment = true,
                            MovmentQuantity = validData.PreOrderQuantity,
                            OriginalQuantity = oriQuantity,
                            ResultQuantity = resQuantity
                        };
                        detailList.Add(detail);
                        count++;
                    }
                    _ecPreOrderQuantityMovmentDetailRepository.AddRange(detailList);
                    _ecPreOrderQuantityMovmentDetailRepository.SaveChanges();
                    #endregion

                    #region 系統操作紀錄
                    //insert資料進systemOperationLog
                    SystemOperationLog sol = new SystemOperationLog
                    {
                        SystemType = 2,
                        UserId = userId,
                        OperationType = OperationType.IMPORT,
                        FunctionId = FunctionConstants.PRODUCT_PREORDER,
                        OperationTable = $"{DataBaseConstants.SALEABLE_ECPREORDERQUANTITY}, {DataBaseConstants.SALEABLE_ECPREORDERQUANTITYMOVMENT}, {DataBaseConstants.SALEABLE_ECPREORDERQUANTITYMOVMENTDETAIL}",
                        OperationData = JsonConvert.SerializeObject(operationData, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore }),
                        OperationDataCount = count,
                        OperationBeforeContent = JsonConvert.SerializeObject(beforeData, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore }),
                        OperationAfterContent = JsonConvert.SerializeObject(afterData, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore }),
                        UserIp = userIp,
                        OperationTime = now
                    };

                    _systemOperationLogRepository.Add(sol);
                    _systemOperationLogRepository.SaveChanges();
                    #endregion

                    _logger.LogInformation($"{exeDesc}結束");
                    return new JsonResult(new
                    {
                        success = true,
                        message = "上傳成功"
                    });
                }
            }
        }

        private XSSFWorkbook createErrorExcel(Dictionary<string, string> errorData)
        {
            XSSFWorkbook errorWorkbook = new XSSFWorkbook();
            ISheet errorSheet = errorWorkbook.CreateSheet("Errors");
            errorSheet.SetColumnWidth(0, 50 * 256);
            errorSheet.SetColumnWidth(1, 35 * 256);

            int rowIndex = 0;
            foreach (var kvp in errorData)
            {
                IRow errorRow = errorSheet.CreateRow(rowIndex);
                errorRow.CreateCell(0).SetCellValue(kvp.Key);
                errorRow.CreateCell(1).SetCellValue(kvp.Value);
                rowIndex++;
            }

            return errorWorkbook;
        }

        public List<Dictionary<string, object>> CheckPreOrderQuantity()
        {
            string exeDesc = $"檢查可預購商品的預購庫存批次";
            List<Dictionary<string, object>> result = new List<Dictionary<string, object>>();

            try
            {
                _logger.LogInformation($"{exeDesc}開始(Service)");

                _logger.LogInformation($"{exeDesc}確認點，撈資料");
                var productList = _productRepository.Query();
                var ecPreOrderQuantityList = _ecPreOrderQuantityRepository.Query();

                var publishProductList = productList.Where(x => x.IsPublished && x.IsPreOrder.Value)
                    .Select(x => new
                    {
                        x.Id,
                        x.Name,
                        x.BarCode,
                    })
                    .ToList();

                var publishEcPreOrderQuantityList = ecPreOrderQuantityList
                    .Where(x => x.PreOrderQuantity > 0
                        && x.PreOrderShippingDate > DateTime.Now
                        && x.IsFinal == EcPreOrderIsFinalStatus.NOT_FINAL
                        && publishProductList.Any(p => p.Id == x.ProductId))
                    .ToList();

                var latestShippingDates = publishEcPreOrderQuantityList
                    .GroupBy(x => x.ProductId)
                    .Select(group => new
                    {
                        ProductId = group.Key,
                        BarCode = group.First().BarCode,
                        LatestPreOrderShippingDate = group.OrderByDescending(x => x.PreOrderShippingDate).FirstOrDefault()?.PreOrderShippingDate
                    })
                    .Where(x => x.LatestPreOrderShippingDate != null)
                    .ToList();


                _logger.LogInformation($"{exeDesc}確認點，開始檢查");
                //先檢查所有上架商品是否都有預購庫存
                foreach (var product in publishProductList)
                {
                    if (!publishEcPreOrderQuantityList.Any(x => x.ProductId == product.Id))
                    {
                        //System.Diagnostics.Debug.WriteLine($"{product.BarCode}上架商品無預購庫存，需要補預購庫存");
                        Dictionary<string, object> res = new Dictionary<string, object>();
                        res.Add("ProductBarCode", product.BarCode);
                        res.Add("Note", "無預購庫存");
                        result.Add(res);

                    }
                }

                //再檢查預購庫存中 上架商品的庫存 最後預計出貨日期距離現在小於60天
                foreach (var epoq in latestShippingDates)
                {
                    TimeSpan difference = epoq.LatestPreOrderShippingDate.Value - DateTime.Now;
                    if (difference.TotalDays < 60)
                    {
                        //System.Diagnostics.Debug.WriteLine($"{epoq.BarCode}上架商品 最後預計出貨日期為{epoq.PreOrderShippingDate}，請補預購庫存");
                        Dictionary<string, object> res = new Dictionary<string, object>();
                        res.Add("ProductBarCode", epoq.BarCode);
                        res.Add("Note", $"距離最後預計出貨日期剩下不到60天");
                        result.Add(res);
                    }
                }

                _logger.LogInformation($"{exeDesc}結束(Service)");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"{exeDesc}發生錯誤");

            }
            return result;
        }

        public DateTime CartGetShippingDate(long productId, int quantity)
        {
            //_logger.LogInformation($"CartGetShippingDate 開始, ProductId:{productId}, quantity:{quantity}");
            var preOrderShippingDateList = _ecPreOrderQuantityRepository.Query()
                .Where(x => x.ProductId == productId
                    && x.PreOrderShippingDate > DateTime.Now
                    && x.IsFinal != EcPreOrderIsFinalStatus.DISABLE_FINAL)
                .OrderBy(x => x.PreOrderShippingDate)
                .Select(x => new { x.PreOrderShippingDate, x.PreOrderQuantity })
                .ToList();

            DateTime date = DateTime.MinValue;
            foreach (var x in preOrderShippingDateList)
            {
                if (x.PreOrderQuantity - quantity >= 0)
                {
                    date = x.PreOrderShippingDate;
                    break;
                }
                quantity -= x.PreOrderQuantity;
            }
            //_logger.LogInformation($"CartGetShippingDate 結束, date:{date}");
            return date;
        }

        public List<ExportPreOrderData> QueryPreOrderForExport(QueryPreOrderForm form)
        {
            // 備註：預設時間是為了查詢資料庫快一點，不要用null去跟資料庫要資料
            DateTime? start = DateTime.Now;
            var ecpqrQuery = _ecPreOrderQuantityRepository.Query();

            ecpqrQuery = ecpqrQuery.Where(x => x.PreOrderShippingDate.Date > (form.StartTime.HasValue ? form.StartTime : start));
            if (form != null && form.EndTime.HasValue)
            {
                ecpqrQuery = ecpqrQuery.Where(x => x.PreOrderShippingDate.Date <= form.EndTime.Value);
            }
            if (form != null && !string.IsNullOrEmpty(form.ProductBarCode))
            {
                //paymentStart = orm.PaymentStartTime.Value;
                ecpqrQuery = ecpqrQuery.Where(x => x.BarCode == form.ProductBarCode);
            }

            //排序
            ecpqrQuery = ecpqrQuery.OrderBy(x => x.BarCode).ThenBy(x => x.PreOrderShippingDate).Include(x => x.Product);

            var resultdata = ecpqrQuery.Select(x => new ExportPreOrderData
            {
                Id = x.Id,
                BarCode = x.BarCode,
                ProductName = x.Product.Name,
                PreOrderShippingDate = x.PreOrderShippingDate,
                PreOrderQuantity = x.PreOrderQuantity,
                IsFinal = x.IsFinal
            }).ToList();

            return resultdata;
        }

        public IWorkbook BgExportPreOrder(List<ExportPreOrderData> preOrderProductList)
        {
            //建立Excel
            IWorkbook workbook = new XSSFWorkbook();
            ISheet popSheet = workbook.CreateSheet("預購商品資料匯出");

            IDataFormat dataFormat = workbook.CreateDataFormat();
            short numFormat = dataFormat.GetFormat("#,##0");
            short DateFormat = dataFormat.GetFormat("yyyy/MM/dd");
            // Font
            IFont font = workbook.CreateFont();
            font.FontHeightInPoints = 14;
            font.FontName = "標楷體";
            // FontBold
            IFont fontBold = workbook.CreateFont();
            fontBold.IsBold = false;
            fontBold.FontHeightInPoints = 14;
            fontBold.FontName = "標楷體";
            // Border
            ICellStyle styleBorder = workbook.CreateCellStyle();
            styleBorder.BorderTop = BorderStyle.Thin;
            styleBorder.BorderRight = BorderStyle.Thin;
            styleBorder.BorderBottom = BorderStyle.Thin;
            styleBorder.BorderLeft = BorderStyle.Thin;
            // Style
            ICellStyle style = workbook.CreateCellStyle();
            style.CloneStyleFrom(styleBorder);
            style.SetFont(font);
            style.VerticalAlignment = VerticalAlignment.Center;
            // StyleTitle
            ICellStyle styleTitle = workbook.CreateCellStyle();
            styleTitle.CloneStyleFrom(style);
            styleTitle.SetFont(fontBold);
            styleTitle.Alignment = HorizontalAlignment.Center;
            // StyleCenter
            ICellStyle styleCenter = workbook.CreateCellStyle();
            styleCenter.CloneStyleFrom(style);
            styleCenter.Alignment = HorizontalAlignment.Center;
            // StyleCenterNum
            ICellStyle StyleCenterNum = workbook.CreateCellStyle();
            StyleCenterNum.CloneStyleFrom(style);
            StyleCenterNum.VerticalAlignment = VerticalAlignment.Center;
            StyleCenterNum.DataFormat = numFormat;
            // StyleCenterDate
            ICellStyle StyleCenterDate = workbook.CreateCellStyle();
            StyleCenterDate.CloneStyleFrom(style);
            StyleCenterDate.Alignment = HorizontalAlignment.Center;
            StyleCenterDate.DataFormat = DateFormat;

            IRow popRow;
            NPOI.SS.UserModel.ICell popCell;
            int popRowIndex = default;
            popRow = popSheet.CreateRow(popRowIndex++);
            var col = -1;
            foreach (KeyValuePair<int, string> dict in new Dictionary<int, string> { { ++col, "項次" }, { ++col, "貨號" }, { ++col, "商品名稱" }, { ++col, "預計出貨日期" }, { ++col, "數量" }, { ++col, "是否為保留庫存" } })
            {
                int key = dict.Key;
                popCell = popRow.CreateCell(dict.Key);
                popCell.SetCellValue(dict.Value);
                popCell.CellStyle = styleTitle;
            }
            int[] width = { 10, 15, 50, 20, 20, 25 };
            for (int c = 0; c <= col; c++)
            {
                popSheet.SetColumnWidth(c, width[c] * 256);
            }

            Dictionary<int, object> preOrderListDict;
            foreach (var pop in preOrderProductList)
            {
                preOrderListDict = new() {
                            { 0, popRowIndex.ToString() ?? string.Empty},
                            { 1, pop.BarCode?? string.Empty },
                            { 2, pop.ProductName.ToString() ?? string.Empty},
                            { 3, pop.PreOrderShippingDate},
                            { 4, (int)pop.PreOrderQuantity},
                            { 5, pop.IsFinal == EcPreOrderIsFinalStatus.NOT_FINAL ?"否":(pop.IsFinal == EcPreOrderIsFinalStatus.IS_FINAL)?"是":(pop.IsFinal == EcPreOrderIsFinalStatus.DISABLE_FINAL)? "停用": string.Empty }
                        };
                popRow = popSheet.CreateRow(popRowIndex++);
                foreach (KeyValuePair<int, object> dict in preOrderListDict)
                {
                    int key = dict.Key;
                    popCell = popRow.CreateCell(key);
                    if (key == 5)
                    {
                        popCell.SetCellValue(dict.Value.ToString());
                        popCell.CellStyle = (styleCenter);
                    }
                    else if (key == 4)
                    {
                        popCell.SetCellValue((int)dict.Value);
                        popCell.CellStyle = (StyleCenterNum);
                    }
                    else if (key == 3)
                    {
                        popCell.SetCellValue((DateTime)dict.Value);
                        popCell.CellStyle = (StyleCenterDate);
                    }
                    else
                    {
                        popCell.SetCellValue(dict.Value.ToString());
                        popCell.CellStyle = (style);
                    }
                }
            }
            return workbook;
        }
        #endregion
    }
}
