using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using SimplCommerce.Module.Catalog.Areas.Catalog.ViewModels;
using SimplCommerce.Module.Catalog.Services;
using SimplCommerce.Module.Member.Services;
using SimplCommerce.Module.Orders.Areas.Orders.ViewModels;

namespace SimplCommerce.Module.Core.Areas.Core.Controllers
{
    [Area("Catalog")]
    [Route("api/catalog/product/score")]
    public class ProductScoreApiController : Controller
    {
        private readonly IProductScoreService _productScoreService;
        private readonly IMemberService _menberservice;
        private readonly ILogger _logger;

        public ProductScoreApiController
            (
                IProductScoreService productScoreService,
                IMemberService menberservice,
                ILoggerFactory loggerFactory
            )
        {
            _productScoreService = productScoreService;
            _menberservice = menberservice;
            _logger = loggerFactory.CreateLogger<ProductScoreApiController>();

        }

        /// <summary>
        /// 查詢商品評價
        /// </summary>
        /// <param name="form"></param>
        /// <returns></returns>
        [HttpPost("queryreport")]
        public async Task<IActionResult> QueryReport([FromBody]ProductScoreReportRequest form)
        {
            try
            {
                var res = new Dictionary<string, object>();
                bool success = false;
                var result = await _productScoreService.QueryReport(form);
                if(result.Code == 200)
                {
                    success = true;
                }
                res.Add("success", success);
                res.Add("message", result.Message);
                res.Add("data",result);

                return Json(res);
            }
            catch (Exception ex)
            {
                //_logger.LogError(ex, "商品搜尋發生錯誤");

                // Return a BadRequest result
                return BadRequest();
            }
        }
        /// <summary>
        /// 查詢商品評價
        /// </summary>
        /// <param name="form"></param>
        /// <returns></returns>
        [HttpPost("query")]
        public async Task<IActionResult> Query([FromBody] ProductScoreQueryRequest form)
        {
            try
            {
                var res = new Dictionary<string, object>();
                bool success = false;
                var result = await _productScoreService.Query(form);
                if (result.Code == 200)
                {
                    success = true;
                }
                res.Add("success", success);
                res.Add("message", result.Message);
                res.Add("data", result);

                return Json(res);
            }
            catch (Exception ex)
            {
                //_logger.LogError(ex, "商品搜尋發生錯誤");

                // Return a BadRequest result
                return BadRequest();
            }
        }

        [HttpPost("exportReport")]
        public async Task<IActionResult> BgExportReport([FromBody] ProductScoreReportRequest form)
        {
            try
            {
                form.Page = 0;
                var result = await _productScoreService.QueryReport(form);
                if (result.Data != null && result.Data.Count > 0)
                {
                    var workbook = _productScoreService.BgExportReport(result.Data);
                    var excelDatas = new MemoryStream();
                    workbook.Write(excelDatas);

                    return File(excelDatas.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "商品滿意度統計匯出.xlsx");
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
                _logger.LogError(ex, "商品滿意度統計匯出匯出發生錯誤");
                return BadRequest();
            }
        }

        [HttpPost("export")]
        public async Task<IActionResult> BgExport([FromBody] ProductScoreQueryRequest form)
        {
            try
            {
                form.Page = 0;
                var result = await _productScoreService.Query(form);
                if (result.Data != null && result.Data.Count > 0)
                {
                    var workbook = _productScoreService.BgExport(result.Data);
                    var excelDatas = new MemoryStream();
                    workbook.Write(excelDatas);

                    return File(excelDatas.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "商品滿意度統計匯出.xlsx");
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
                _logger.LogError(ex, "商品滿意度統計匯出發生錯誤");
                return BadRequest();
            }
        }

        [Authorize(Roles = "admin")]
        [HttpPost("calculateProductScore")]
        public async Task<IActionResult> CalculateProductScore()
        {
            var res = new Dictionary<string, object>();
            bool success = false;
            string message = "";

            var s = await _productScoreService.CalculateAll();
            if (s.Code == 200)
            {
                success = true;
                message = s.Message;
            }
            else
            {
                success = false;
                message = s.Message;
            }
            res.Add("success", success);
            res.Add("message", message);
            return Json(res);
        }
    }
}
