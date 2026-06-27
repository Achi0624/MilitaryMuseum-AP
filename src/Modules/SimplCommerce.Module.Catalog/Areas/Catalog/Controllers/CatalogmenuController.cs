using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Net.Http.Headers;
using Newtonsoft.Json;
using SimplCommerce.Infrastructure.Data;
using SimplCommerce.Module.Catalog.Areas.Catalog.ViewModels;
using SimplCommerce.Module.Catalog.Services;
using SimplCommerce.Module.Core.Areas.Core.ViewModels;
using SimplCommerce.Module.Core.Extensions;
using SimplCommerce.Module.Core.Models;
using SimplCommerce.Module.Core.Services;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using System.Globalization;
using SimplCommerce.Module.Catalog.Models;

namespace SimplCommerce.Module.Catalog.Areas.Catalog.Controllers
{
    [Area("Catalog")]
    [Route("api/Catalog")]
    public class CatalogmenuController : Controller
    {
        private readonly IMediaService _mediaService;
        private readonly ICatalogService _catalogService;
        private readonly IApiLogService _apiLogServiceRepository;
        private readonly ILogger _logger;
        private readonly IWorkContext _workContext;
        private readonly IRepository<Catalog_Menu> _catalogMenuRepository;
        private readonly IRepository<EcPreOrderQuantity> _ecPreOrderQuantityRepository;
        private readonly IRepository<SystemOperationLog> _systemOperationLogRepository;


        public CatalogmenuController(
            IMediaService mediaService,
            ICatalogService catalogService,
            IApiLogService apiLogServiceRepository,
            IWorkContext workContext,
            ILoggerFactory loggerFactory,
            IRepository<Catalog_Menu> catalogMenuRepository,
            IRepository<EcPreOrderQuantity> ecPreOrderQuantityRepository,
            IRepository<SystemOperationLog> systemOperationLogRepository)
        {
            _mediaService = mediaService;
            _catalogService = catalogService;
            _apiLogServiceRepository = apiLogServiceRepository;
            _workContext = workContext;
            _logger = loggerFactory.CreateLogger<ProductApiPublicController>();
            _catalogMenuRepository = catalogMenuRepository;
            _ecPreOrderQuantityRepository = ecPreOrderQuantityRepository;
            _systemOperationLogRepository = systemOperationLogRepository;
        }

        [HttpGet("GetCatalog")]
        public IActionResult GetCatalog()
        {
            var catalogItems = _catalogMenuRepository.Query();

            var catalogItemDtos = catalogItems.Select(item => new Catalog_Menu
            {
                MenuName = item.MenuName,
                MenuLevel = item.MenuLevel,
                ParentMenuId = item.ParentMenuId,
                MenuType = item.MenuType,
                IsPublished = item.IsPublished,
                CreatedById = item.CreatedById,
                CreatedOn = item.CreatedOn,
                LatestUpdatedById = item.LatestUpdatedById,
                LatestUpdatedOn = item.LatestUpdatedOn,
            }).ToList();

            if (catalogItemDtos.Any())
            {
                return Ok(catalogItemDtos);
            }
            else
            {
                return NotFound();
            }
        }

        /// <summary>
        /// 後臺館別新增或編輯
        /// </summary>
        /// <param name="ApiToken"></param>
        /// <param name="form"></param>
        /// <returns></returns>
        [HttpPost("update")]
        public async Task<IActionResult> Update([FromForm] Catalogform model)
        {
            try
            {
                if (model == null)
                {
                    return BadRequest(new
                    {
                        success = false,
                        message = "請求參數不合法"
                    });
                }

                var success = false;
                var message = string.Empty;
                var res = new Dictionary<string, object>();

                //系統操作紀錄所需變數
                var currentUser = await _workContext.GetCurrentUser(); //取得使用者的資料
                string userIp = _workContext.GetUserIp(); //取得使用者的IP
                DateTime now = DateTime.Now;
                var beforData = new Dictionary<string, object>();
                var afterData = new Dictionary<string, object>();
                var operationData = new Dictionary<string, object>();
                operationData.Add("MenuId", model.Id);
                operationData.Add("MenuName", model.menuName);

                //系統操作紀錄
                SystemOperationLog sol = new SystemOperationLog
                {
                    SystemType = 2,
                    UserId = currentUser.Id,
                    //OperationType = 3,
                    FunctionId = FunctionConstants.CATALOG_MENU,
                    OperationTable = "",
                    //OperationData = "",
                    OperationDataCount = 1,
                    //OperationBeforeContent = "",
                    //OperationAfterContent = "",
                    UserIp = userIp,
                    OperationTime = now
                };

                if (model.ImageFile != null)
                {
                    var fileName = await SaveFile(model.ImageFile);
                    model.ImageName = fileName;
                    model.ImageUrl = _mediaService.GetMediaUrl(fileName);
                }

                var result = _catalogService.Update(model, ref beforData, ref afterData);

                if (result)
                {
                    success = true;
                    message = "更新成功";

                    sol.OperationData = JsonConvert.SerializeObject(operationData, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                    sol.OperationBeforeContent = JsonConvert.SerializeObject(beforData, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                    sol.OperationAfterContent = JsonConvert.SerializeObject(afterData, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                    sol.OperationType = OperationType.MODIFY;
                }
                else
                {
                    success = true;
                    message = "新增成功";

                    sol.OperationType = OperationType.ADD;
                    sol.OperationData = JsonConvert.SerializeObject(operationData, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                }

                _apiLogServiceRepository.AddOperationLog(sol);

                res.Add("success", success);
                res.Add("message", message);

                return Json(res);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "館別新增或編輯發生錯誤");
                return BadRequest();
            }
        }

        /// <summary>
        /// 後臺-館別排序更新
        /// </summary>
        /// <param name="req"></param>
        /// <returns></returns>
        [HttpPost("update-menu-sort")]
        public async Task<IActionResult> UpdateMenuSort([FromBody] List<UpdateMenuSort> req)
        {
            try
            {
                if (req == null)
                {
                    return BadRequest(new
                    {
                        success = false,
                        message = "請求參數不合法"
                    });
                }

                //系統操作紀錄所需變數
                var currentUser = await _workContext.GetCurrentUser(); //取得使用者的資料
                string userIp = _workContext.GetUserIp(); //取得使用者的IP
                DateTime now = DateTime.Now;
                var beforeData = new Dictionary<string, object>();
                var afterData = new Dictionary<string, object>();
                var operationData = new Dictionary<string, object>();
                bool hasChanges = false;

                var menuIds = req.Select(x => x.MenuId);
                var catalogMenuQuery = _catalogMenuRepository.Query();
                var pendingUpdateList = await catalogMenuQuery.Where(x => menuIds.Contains(x.Id)).ToListAsync();
                //operationData.Add("MenusIdList", menuIds);

                foreach (var item in pendingUpdateList)
                {
                    var data = req.FirstOrDefault(x => x.MenuId == item.Id);
                    List<object> beforeChanges = new List<object>();
                    List<object> afterChanges = new List<object>();
                    if (item.ParentMenuId != data.ParentMenuId)
                    {
                        //儲存變更前的資料(item.ParentMenuId)到beforData
                        //儲存變更後的資料(data.ParentMenuId)afterData
                        beforeChanges.Add(item.ParentMenuId);
                        afterChanges.Add(data.ParentMenuId);
                        item.ParentMenuId = data.ParentMenuId;
                        hasChanges = true;
                    }
                    if (item.MenuLevel != data.MenuLevel)
                    {
                        beforeChanges.Add(item.MenuLevel);
                        afterChanges.Add(data.MenuLevel);
                        item.MenuLevel = data.MenuLevel;
                        hasChanges = true;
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
                    operationData.Add("MenusIdList", beforeData.Keys);
                    //系統操作紀錄
                    SystemOperationLog sol = new SystemOperationLog
                    {
                        SystemType = 2,
                        UserId = currentUser.Id,
                        OperationType = OperationType.MODIFY,
                        FunctionId = FunctionConstants.CATALOG_MENU,
                        OperationTable = DataBaseConstants.CATALOG_MENU,
                        OperationData = JsonConvert.SerializeObject(operationData, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore }),
                        OperationDataCount = pendingUpdateList.Count(),
                        OperationBeforeContent = JsonConvert.SerializeObject(beforeData, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore }),
                        OperationAfterContent = JsonConvert.SerializeObject(afterData, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore }),
                        UserIp = userIp,
                        OperationTime = now
                    };
                    _apiLogServiceRepository.AddOperationLog(sol);

                    await _catalogMenuRepository.SaveChangesAsync();
                }

                return Json(new
                {
                    success = true,
                    message = "館別排序，更新成功"
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "館別排序，發生錯誤");
                return BadRequest(new
                {
                    success = false,
                    message = "館別排序，發生錯誤"
                });
            }
        }

        [HttpDelete("delete")]
        [Authorize(Roles = "admin")]
        public async Task<IActionResult> Delete(CatalogQueryform form)
        {
            return Json(await _catalogService.Delete(form));
        }

        /// <summary>
        /// 後臺館別查詢
        /// </summary>
        /// <param name="form"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        [HttpPost("query")]
        public async Task<IActionResult> Query([FromBody] CatalogQueryform form)
        {
            string exeDesc = "後臺館別查詢";
            _logger.LogInformation($"{exeDesc} 開始，參數：{JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");

            var allFlattenMenuList = await _catalogService.QueryMenu(form);

            _logger.LogInformation($"{exeDesc} 結束");
            return Ok(allFlattenMenuList);
        }        

        [HttpGet("queryCatalogMenu/{id}")]
        public async Task<IActionResult> QueryCatalogMenu(long id)
        {
            var catalogMenu = await _catalogMenuRepository.Query().FirstOrDefaultAsync(x => x.Id == id);
            if (catalogMenu == null)
            {
                return NotFound();
            }

            var model = new Catalogform
            {
                Id = catalogMenu.Id,
                menuName = catalogMenu.MenuName,
                menuLevel = catalogMenu.MenuLevel,
                parentMenuId = catalogMenu.ParentMenuId,
                menuType = catalogMenu.MenuType,
                IsPublished = catalogMenu.IsPublished,
                ImageUrl = catalogMenu.ImageUrl,
                ImageName = catalogMenu.ImageName
            };

            return Json(model);
        }

        /// <summary>
        /// 後臺館別明細分類及商品對照表
        /// </summary>
        /// <param name="ApiToken"></param>
        /// <param name="form"></param>
        /// <returns></returns>
        [HttpPost("GetCatalogDetail")]
        public async Task<IActionResult> GetCatalogDetail([FromBody] CatalogDetail form)
        {
            string exeDesc = "後臺館別明細分類及商品對照表";
            _logger.LogInformation($"{exeDesc} 開始，參數：{JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");

            try
            {
                bool success = false;
                string message = "";
                var res = new Dictionary<string, object>();
                var category = _catalogService.GetCatalogDetail(form.menuId);
                if (category != null)
                {
                    success = true;
                    message = "成功";
                    res.Add("data", category);
                }
                res.Add("success", success);
                res.Add("message", message);

                _logger.LogInformation($"{exeDesc} 結束");
                return Ok(res);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "後臺館別明細分類及商品對照表發生錯誤");
                return BadRequest();
            }
        }

        /// <summary>
        /// 取得所有館別清單
        /// </summary>
        /// <returns></returns>
        [HttpGet("all-catalog-menu-list")]
        public async Task<IActionResult> GetAllCatalogMenuList()
        {
            try
            {
                var mappingData = await _catalogService.GetAllCatalogMenuList();

                var json = JsonConvert.SerializeObject(mappingData, Formatting.None, new JsonSerializerSettings()
                {
                    ReferenceLoopHandling = ReferenceLoopHandling.Ignore
                });

                return Ok(json);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"{MethodBase.GetCurrentMethod().Name} 發生錯誤");

                throw;
            }
        }

        private async Task<string> SaveFile(IFormFile file)
        {
            var originalFileName = ContentDispositionHeaderValue.Parse(file.ContentDisposition).FileName.Value.Trim('"');
            var fileName = $"{Guid.NewGuid()}{Path.GetExtension(originalFileName)}";
            await _mediaService.SaveMediaAsync(file.OpenReadStream(), fileName, file.ContentType);

            return fileName;
        }

        /// <summary>
        /// 後臺-館別商品明細-刪除商品與館別的關聯
        /// </summary>
        /// /// <param name="form"></param>
        /// <returns></returns>
        [HttpPost("Remove-Menu-Product-Combination")]
        public async Task<IActionResult> RemoveMenuProductCombination([FromBody] RemoveForm form)
        {
            try
            {
                return Json(await _catalogService.RemoveMenuProductCombination(form));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"{MethodBase.GetCurrentMethod().Name} 發生錯誤");
                throw;
            }
        }

        /// <summary>
        /// 後臺-館別商品明細-新增商品與館別的關聯
        /// </summary>
        /// <param name="form"></param>
        /// <returns></returns>
        [HttpPost("Add-Menu-Product-Combination")]
        public async Task<IActionResult> AddMenuProductCombination([FromBody] AddForm form)
        {
            try
            {
                return Json(await _catalogService.AddMenuProductCombination(form));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"{MethodBase.GetCurrentMethod().Name} 發生錯誤");
                throw;
            }
        }

        /// <summary>
        /// 後臺-館別排序更新
        /// </summary>
        /// <param name="req"></param>
        /// <returns></returns>
        [HttpPost("update-menu-product-sort")]
        public async Task<IActionResult> UpdateMenuProductSort([FromBody] SortForm req)
        {
            try
            {
                if (req == null)
                {
                    return BadRequest(new
                    {
                        success = false,
                        message = "請求參數不合法"
                    });
                }

                var res = await _catalogService.UpdateMenuProductSort(req);
                return Json(res);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "館別排序，發生錯誤");
                return BadRequest(new
                {
                    success = false,
                    message = "館別排序，發生錯誤"
                });
            }
        }

        /// <summary>
        /// 後台-館別管理-資料匯出
        /// </summary>
        /// <param name="apiToken"></param>
        /// <returns></returns>
        [HttpPost("BgExportMenu")]
        public async Task<IActionResult> BgExportMenu([FromBody] CatalogQueryform form)
        {
            try
            {
                var resultList = await _catalogService.QueryMenu(form);
                if (resultList != null && resultList.Count > 0)
                {
                    var workbook = await _catalogService.BgExportMenu(resultList);
                    var excelDatas = new MemoryStream();
                    workbook.Write(excelDatas);

                    return File(excelDatas.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "館別資料匯出.xlsx");
                }
                else
                {
                    _logger.LogWarning("要匯出的檔案為空");
                    return Ok();
                }
                //return Json(resultList);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "後台訂單列表匯出發生錯誤");
                return BadRequest();
            }
        }

        #region 分批預購
        /// <summary>
        /// 後臺預購產品整批新增excel上傳
        /// </summary>
        /// <param name="ApiToken"></param>
        /// <param name="form"></param>
        /// <returns></returns>
        [HttpPost("uploadFile")]
        public async Task<IActionResult> uploadFile([FromForm] UploadData formData)
        {
            try
            {
                return await _catalogService.ProcessUploadAsync(formData);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "後臺預購產品整批新增excel上傳發生錯誤");
                return BadRequest();
            }
        }

        /// <summary>
        /// 後臺預購產品列表查詢
        /// </summary>
        /// <returns></returns>
        [HttpPost("getPreOrderProduct")]
        public IActionResult getPreOrderProduct([FromBody] QueryPreOrderForm form)
        {
            string execDesc = "後臺預購產品列表查詢";
            try
            {
                _logger.LogInformation($"{execDesc} call service, from: {JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
                var resultList = _catalogService.QueryPreOrder(form);

                return Json(resultList);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "查詢訂單列表發生錯誤");
                return BadRequest();
            }
        }

        /// <summary>
        /// 後臺-查詢分批預購明細
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpPost("queryPreOrder/{id}")]
        public async Task<IActionResult> QueryPreOrder(long id)
        {
            string execDesc = "後臺預購產品單筆查詢";
            try
            {
                _logger.LogInformation($"{execDesc}- 查詢ID：{id}");
                var preOrder = await _ecPreOrderQuantityRepository.Query().Include(x => x.Product).Where(x => x.Id == id).FirstOrDefaultAsync();
                if (preOrder == null)
                {
                    _logger.LogInformation($"{execDesc}- 查詢ID：{id}，查無資料");
                    return NotFound();
                }

                var model = new PreOrderForm
                {
                    Id = preOrder.Id,
                    Barcode = preOrder.BarCode,
                    ProductName = preOrder.Product.Name,
                    PreOrderShippingDate = preOrder.PreOrderShippingDate,
                    Quantity = preOrder.PreOrderQuantity
                };

                return Json(model);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"{execDesc}-發生錯誤");
                return BadRequest();
            }
        }

        /// <summary>
        /// 後臺-編輯分批預購
        /// </summary>
        /// <param name="form"></param>
        /// <returns></returns>
        [HttpPost("editPreOrder")]
        public async Task<IActionResult> EditPreOrder([FromBody] EditPreOrderForm form)
        {
            string execDesc = "後臺-編輯預購產品數量";
            try
            {
                _logger.LogInformation($"{execDesc} start,form:{JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
                var res = new Dictionary<string, object>();

                if (form.Quantity < 0)
                {
                    res.Add("success", false);
                    res.Add("message", "預購產品可預購數量必須大於等於0");
                    return Json(res);
                }
                var preOrder = await _ecPreOrderQuantityRepository.Query().Include(x => x.Product).Where(x => x.Id == form.Id).FirstOrDefaultAsync();
                if (preOrder == null)
                {
                    return NotFound();
                }

                if (preOrder.IsFinal == EcPreOrderIsFinalStatus.IS_FINAL || preOrder.IsFinal == EcPreOrderIsFinalStatus.DISABLE_FINAL)
                {
                    res.Add("success", false);
                    res.Add("message", "保留庫存無法編輯");
                    return Json(res);
                }

                if (form.Quantity == preOrder.PreOrderQuantity)
                {
                    res.Add("success", false);
                    res.Add("message", "更改數量與可預購數量相同");
                    return Json(res);
                }

                //系統操作紀錄所需變數
                var currentUser = await _workContext.GetCurrentUser(); //取得使用者的資料
                string userIp = _workContext.GetUserIp(); //取得使用者的IP
                DateTime now = DateTime.Now;
                var beforeData = new Dictionary<string, object>();
                var afterData = new Dictionary<string, object>();
                var operationData = new Dictionary<string, object>
            {
                { "Id", form.Id },
                { "Quantity", form.Quantity }
            };

                //系統操作紀錄
                SystemOperationLog sol = new SystemOperationLog
                {
                    SystemType = 2,
                    UserId = currentUser.Id,
                    FunctionId = FunctionConstants.PRODUCT_PREORDER,
                    OperationTable = DataBaseConstants.SALEABLE_ECPREORDERQUANTITY,
                    OperationData = JsonConvert.SerializeObject(operationData, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore }),
                    OperationDataCount = 1,
                    UserIp = userIp,
                    OperationTime = now
                };
                _logger.LogInformation($"{execDesc} call service,form:{JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
                bool result = _catalogService.EditPreOrderQuantity(form, ref beforeData, ref afterData);
                if (result)
                {
                    sol.OperationType = OperationType.MODIFY;
                    sol.OperationBeforeContent = JsonConvert.SerializeObject(beforeData, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                    sol.OperationAfterContent = JsonConvert.SerializeObject(afterData, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                    //儲存
                    _systemOperationLogRepository.Add(sol);
                    _systemOperationLogRepository.SaveChanges();

                    res.Add("success", true);
                    res.Add("message", "編輯成功");
                    return Json(res);
                }
                else
                {
                    _logger.LogInformation($"{execDesc} call service,result;{result},form:{JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
                    res.Add("success", false);
                    res.Add("message", "編輯失敗，請重新操作");
                    return Json(res);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"{execDesc}-發生錯誤");
                return BadRequest();
            }
        }

        /// <summary>
        /// 後臺預購範例
        /// </summary>
        /// <returns></returns>
        [HttpPost("sampleFile")]
        public IActionResult SampleFile()
        {
            _logger.LogInformation($"後臺分批預購範例下載");
            try
            {
                List<Dictionary<string, object>> sample = new List<Dictionary<string, object>>
                {
                    new Dictionary<string, object>
                    {
                        { "Barcode", "0977876" },
                        { "PreOrderShippingDate", new DateTime(2024,5,31) },
                        { "Quantity", 100 }
                    },
                    new Dictionary<string, object>
                    {
                        { "Barcode", "0977876" },
                        { "PreOrderShippingDate", new DateTime(2024,6,30) },
                        { "Quantity", 200 }
                    }
                };
                XSSFWorkbook errorWorkbook = new XSSFWorkbook();
                ISheet errorSheet = errorWorkbook.CreateSheet("整批新增");
                errorSheet.SetColumnWidth(0, 25 * 256);
                errorSheet.SetColumnWidth(1, 20 * 256);
                errorSheet.SetColumnWidth(2, 10 * 256);


                ICellStyle cellStyle = errorWorkbook.CreateCellStyle();
                cellStyle.BorderTop = BorderStyle.Thin;
                cellStyle.BorderBottom = BorderStyle.Thin;
                cellStyle.BorderLeft = BorderStyle.Thin;
                cellStyle.BorderRight = BorderStyle.Thin;
                cellStyle.WrapText = true;
                cellStyle.VerticalAlignment = VerticalAlignment.Center;

                IDataFormat dateFormat = errorWorkbook.CreateDataFormat();
                short dateFormatIndex = dateFormat.GetFormat("yyyy/MM/dd");

                ICellStyle dateStyle = errorWorkbook.CreateCellStyle();
                dateStyle.BorderTop = BorderStyle.Thin;
                dateStyle.BorderBottom = BorderStyle.Thin;
                dateStyle.BorderLeft = BorderStyle.Thin;
                dateStyle.BorderRight = BorderStyle.Thin;
                dateStyle.WrapText = true;
                dateStyle.VerticalAlignment = VerticalAlignment.Center;
                dateStyle.DataFormat = dateFormatIndex;
                int rowIndex = 0;
                IRow firstrow = errorSheet.CreateRow(rowIndex);
                ICell title1 = firstrow.CreateCell(0);
                title1.SetCellValue("*貨號\n(請輸入完整，包含0)");
                title1.CellStyle = cellStyle;
                ICell title2 = firstrow.CreateCell(1);
                title2.SetCellValue("*預計出貨日期");
                title2.CellStyle = cellStyle;
                ICell title3 = firstrow.CreateCell(2);
                title3.SetCellValue("*數量");
                title3.CellStyle = cellStyle;
                firstrow.Height = 30 * 20;
                rowIndex++;
                int maxColumns = 0;
                foreach (var s in sample)
                {
                    IRow errorRow = errorSheet.CreateRow(rowIndex);
                    ICell barcode = errorRow.CreateCell(0);
                    barcode.SetCellValue(s["Barcode"].ToString());
                    barcode.CellStyle = cellStyle;
                    DateTime dateValue = (DateTime)s["PreOrderShippingDate"];
                    ICell preOrderShippingDate = errorRow.CreateCell(1);
                    preOrderShippingDate.SetCellValue(dateValue);
                    preOrderShippingDate.CellStyle = dateStyle;
                    ICell quantity = errorRow.CreateCell(2);
                    quantity.SetCellValue((int)s["Quantity"]);
                    quantity.CellStyle = cellStyle;
                    rowIndex++;
                    maxColumns = Math.Max(maxColumns, errorRow.LastCellNum);
                }
                for (int i = 0; i < maxColumns; i++)
                {
                    errorSheet.SetColumnWidth(maxColumns, 20 * 256);
                }
                MemoryStream ms = new MemoryStream();
                errorWorkbook.Write(ms);
                return File(ms.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "EC後台-商品預購數量整批新增-匯入格式.xlsx");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "後臺預購上傳範例發生錯誤");
                return BadRequest("後臺預購上傳範例發生錯誤");
            }
        }

        /// <summary>
        /// 後台-商品預購-資料匯出
        /// </summary>
        /// <returns></returns>
        [HttpPost("exportPreOrderProduct")]
        public IActionResult ExportPreOrderProduct([FromBody] QueryPreOrderForm form)
        {
            string execDesc = "預購商品資料匯出";
            try
            {
                _logger.LogInformation($"{execDesc} call service, from: {JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
                var resultList = _catalogService.QueryPreOrderForExport(form);

                if (resultList != null && resultList.Count > 0)
                {
                    var workbook = _catalogService.BgExportPreOrder(resultList);
                    var excelDatas = new MemoryStream();
                    workbook.Write(excelDatas);

                    return File(excelDatas.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "預購商品資料匯出.xlsx");
                }
                else
                {
                    _logger.LogWarning("要匯出的檔案為空");
                    return null;
                }
                //return Json(resultList);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"{execDesc}匯出發生錯誤");
                return BadRequest();
            }
        }
        #endregion
    }
}
