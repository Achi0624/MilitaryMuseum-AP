using System.Collections.Generic;
using System;
using Microsoft.AspNetCore.Mvc;
using SimplCommerce.Infrastructure.Data;
using SimplCommerce.Module.Core.Models;
using Microsoft.Extensions.Logging;
using SimplCommerce.Module.Core.Services;
using SimplCommerce.Module.Core.Areas.Core.ViewModels;
using SimplCommerce.Module.Catalog.Models;
using System.IO;
using System.IO;
using Newtonsoft.Json;
using Google.Apis.Http;

namespace SimplCommerce.Module.Core.Areas.Core.Controllers
{
    [Area("Core")]
    [Route("api/saleableQuantity")]
    public class SaleableBackendController : Controller
    {
        private readonly ISaleableBackendService _saleableBackendService;
        private readonly ILogger _logger;

        public SaleableBackendController(
            ISaleableBackendService saleableBackendService,
            ILoggerFactory loggerFactory)
        {
            _saleableBackendService = saleableBackendService;
            _logger = loggerFactory.CreateLogger<ApiLogController>();
        }

        /// <summary>
        /// 查詢EC庫存列表
        /// </summary>
        /// <param name="ApiToken"></param>
        /// <returns></returns>
        [HttpPost("query/eCQuantityList")]
        public IActionResult QueryECSaleableQuantityList([FromBody] QueryECSaleableQuantityForm form)
        {
            _logger.LogInformation($"開始後台查詢EC庫存列表");
            try
            {
                var resultList = _saleableBackendService.QueryECSaleableQuantityList(form);
                // 計算總記錄數

                var totalRecords = _saleableBackendService.QueryECSaleabletotalRecords(form);
                // 計算總頁數
                var pageSize = 10;
                if (form != null)
                {
                    pageSize = form.PageSize;
                }
                var totalPages = (int)Math.Ceiling((double)totalRecords / pageSize);
                var res = new
                {
                    List = resultList,
                    TotalPages = totalPages,
                    TotalRecords = totalRecords,
                    CurrentPage = form.CurrentPage
                };

                return Json(res);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "後台查詢EC庫存列表發生錯誤");
                return BadRequest();
            }
        }

        /// <summary>
        /// 查詢EC可銷售量日結列表
        /// </summary>
        /// <param name="ApiToken"></param>
        /// <returns></returns>
        [HttpPost("query/eCQuantityDailyCloseList")]
        public IActionResult QueryECSaleableQuantityDailyCloseList([FromBody] QueryECSaleableQuantityDailyCloseForm form)
        {
            _logger.LogInformation($"開始後台查詢EC可銷售量日結列表");
            var message = string.Empty;
            var success = false;
            var res = new Dictionary<string, object>();

            try
            {
                bool checkStartTime = String.IsNullOrEmpty(form.StartTime.ToString());
                bool checkEndTime = String.IsNullOrEmpty(form.EndTime.ToString());
                if((checkStartTime && !checkEndTime) || (!checkStartTime && checkEndTime))
                {
                    message = "查詢時間範圍必須設定起訖時間。";
                }

                if (form.StartTime != null && form.EndTime != null)
                {
                    if (DateTime.Compare(form.StartTime.Value, form.EndTime.Value) <= 0)
                    {
                        TimeSpan ts = form.EndTime.Value.Subtract(form.StartTime.Value);
                        if (ts.Days > 30)
                        {
                            message = "查詢時間範圍必須在30天內。";
                        }
                    }
                    else
                    {
                        message = "開始時間不能大於結束時間。";
                    }
                }

                if (string.IsNullOrEmpty(message))
                {
                    var resultList = _saleableBackendService.QueryECSaleableQuantityDailyCloseList(form);
                    // 計算總記錄數
                    var totalRecords = _saleableBackendService.QueryECSaleableQuantityDailyCloseTotalRecords(form);
                    // 計算總頁數
                    var totalPages = (int)Math.Ceiling((double)totalRecords / form.PageSize);

                    message = "查詢成功";
                    success = true;

                    res.Add("success", success);
                    res.Add("message", message);
                    res.Add("list", resultList);
                    res.Add("totalRecords", totalRecords);
                    res.Add("totalPages", totalPages);
                    res.Add("CurrentPage" , form.CurrentPage);
                }
                else
                {
                    res.Add("success", success);
                    res.Add("message", message);
                }

                return Json(res);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "後台查詢EC可銷售量日結列表發生錯誤");
                res.Add("success", success);
                res.Add("message", "後台查詢EC可銷售量日結列表發生錯誤");
                return BadRequest();
            }
        }

        /// <summary>
        /// 查詢EC庫存異動紀錄列表
        /// </summary>
        /// <param name="ApiToken"></param>
        /// <returns></returns>
        [HttpPost("query/eCQuantityMovmentList")]
        public IActionResult QueryECSaleableQuantityMovmentList([FromBody] QueryECSaleableQuantityMovmentForm form)
        {
            _logger.LogInformation($"開始後台查詢EC庫存異動紀錄列表");
            var message = string.Empty;
            var success = false;
            var res = new Dictionary<string, object>();

            try
            {
                if (form.StartTime == null && form.EndTime != null) 
                {
                    message = "查詢時間範圍必須設定起訖時間。";
                }
                else if (form.StartTime != null && form.EndTime == null)
                {
                    message = "查詢時間範圍必須設定起訖時間。";
                }
                if(form.StartTime != null && form.EndTime != null) {
                    if (DateTime.Compare(form.StartTime.Value, form.EndTime.Value) <= 0)
                    {
                        TimeSpan ts = form.EndTime.Value.Subtract(form.StartTime.Value);
                        if (ts.Days > 30) 
                        {
                            message = "查詢時間範圍必須在30天內。";
                        }
                    }
                    else 
                    {
                        message = "開始時間不能大於結束時間。";
                    }
                }

                if (string.IsNullOrEmpty(message))
                {
                    var resultList = _saleableBackendService.QueryECSaleableQuantityMovmentList(form);

                    success = true;
                    message = "查詢成功";

                    res.Add("success", success);
                    res.Add("message", message);
                    res.Add("list", resultList);
                }
                else 
                {
                    res.Add("success", success);
                    res.Add("message", message);
                }

                return Json(res);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "後台查詢EC庫存異動紀錄列表發生錯誤");
                res.Add("success", success);
                res.Add("message", "後台查詢EC庫存異動紀錄列表發生錯誤");
                return Json(res);
            }
        }

        /// <summary>
        /// 查詢PC實體通路庫存列表
        /// </summary>
        /// <param name="ApiToken"></param>
        /// <returns></returns>
        [HttpPost("query/pCQuantityList")]
        public IActionResult QueryPCSaleableQuantityList([FromBody] QueryPCSaleableQuantityForm form)
        {
            _logger.LogInformation($"開始後台查詢PC實體通路庫存列表");
            try
            {
                var resultList = _saleableBackendService.QueryPCSaleableQuantityList(form);
                // 計算總記錄數
                var totalRecords = _saleableBackendService.QueryPCSaleableQuantityTotalRecords(form);
                // 計算總頁數
                var totalPages = (int)Math.Ceiling((double)totalRecords / form.PageSize);
                var res = new
                {
                    list = resultList,
                    TotalRecords = totalRecords,
                    TotalPages = totalPages,
                };
                return Json(res);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "後台查詢PC實體通路庫存列表發生錯誤");
                return BadRequest();
            }
        }

        /// <summary>
        /// 後台-訂單管理-資料匯出
        /// </summary>
        /// <param name="apiToken"></param>
        /// <returns></returns>
        [HttpPost("query/exportECSaleableQuantityMovment")]
        public IActionResult BgExportECSaleableQuantityMovment([FromBody] QueryECSaleableQuantityMovmentForm form)
        {
            try
            {
                var resultList = _saleableBackendService.QueryECSaleableQuantityMovmentListForExport(form);
                if (resultList != null && resultList.Count > 0)
                {
                    var workbook = _saleableBackendService.BgExportECSaleableQuantityMovments(resultList);
                    var excelDatas = new MemoryStream();
                    workbook.Write(excelDatas);

                    return File(excelDatas.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "訂單資料匯出.xlsx");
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

        /// <summary>
        /// EC庫存資料匯出
        /// </summary>
        /// <param name="form"></param>
        /// <returns></returns>
        [HttpPost("export/ecQuantity")]
        public IActionResult ExportECSaleableQuantityList([FromBody] QueryECSaleableQuantityForm form)
        {
            string execDesc = "後台EC庫存列表匯出";
            try
            {
                _logger.LogInformation($"{execDesc} call service, from: {JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");

                var resultList = _saleableBackendService.ECSaleableQuantityListForExport(form);
                if (resultList != null && resultList.Count > 0)
                {
                    var workbook = _saleableBackendService.BgExportECSaleableQuantity(resultList);
                    var excelDatas = new MemoryStream();
                    workbook.Write(excelDatas);

                    return File(excelDatas.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "EC庫存資料匯出.xlsx");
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
                _logger.LogError(ex, "後台EC庫存資料匯出發生錯誤");
                return BadRequest();
            }
        }
    }
}
