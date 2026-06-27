using System.Collections.Generic;
using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SimplCommerce.Infrastructure.Data;
using SimplCommerce.Module.Core.Models;
using SimplCommerce.Module.Member.Models;
using MediatR;
using Microsoft.Extensions.Logging;
using SimplCommerce.Module.Core.Extensions;
using SimplCommerce.Module.Core.Services;
using SimplCommerce.Module.Orders.Models;
using SimplCommerce.Module.Core.Areas.Core.ViewModels;
using SimplCommerce.Module.Catalog.Models;
using FirebaseAdmin.Messaging;
using SimplCommerce.Module.Core.Services.Util;
using System.Reflection.Metadata;
using NPOI.HPSF;

namespace SimplCommerce.Module.Core.Areas.Core.Controllers
{
    [Area("Core")]
    [Route("api/report")]
    public class ReportBackendController : Controller
    {
        private readonly IEmailSender _emailSender;
        private readonly IReportService _reportService;
        private readonly ILogger _logger;

        public ReportBackendController(
            IEmailSender emailSender,
            IReportService reportService,
            ILoggerFactory loggerFactory)
        {
            _emailSender = emailSender;
            _reportService = reportService;
            _logger = loggerFactory.CreateLogger<ApiLogController>();
        }

        /// <summary>
        /// 查詢點數異常
        /// </summary>
        /// <param name="ApiToken"></param>
        /// <returns></returns>
        [HttpPost("query/queryPointsError")]
        public IActionResult QueryPointsError()
        {
            _logger.LogInformation($"開始查詢點數異常");
            try
            {
                var resultList = _reportService.QueryUserPaymentReport();
                byte[] data = new ExcelUtil().ExportExcel("點數異常", "點數異常"
                     , new string[] { "會員ID", "總共付款", "總共點數", "訂單總金額", "會員現有點數", "總共點數+會員現有點數" }
                     , new string[] { "UserId", "TotalPayment", "TotalMilitaryPoints", "TotalProductAmount", "AvailableMilitaryPoints", "TotalMilitaryPointsAndAvailableMilitaryPoints" }
                , resultList);
                //測試用寄信
                DateTime now = DateTime.Now;
                string timeNo = now.ToString("yyyyMMddHHmmss");
                string[] emails = SimplConstants.REPORT_EMAIL.Split(",");
                foreach (string email in emails) 
                {
                    _emailSender.SendEmailWithFileAsync(email, "點數異常報表", "點數異常報表", data, "點數異常_" + timeNo + ".xlsx", "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", false);
                }
                return Json(resultList);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "查詢點數異常發生錯誤");
                return BadRequest();
            }
        }

        /// <summary>
        /// 查詢註冊會員數
        /// </summary>
        /// <param name="ApiToken"></param>
        /// <returns></returns>
        [HttpPost("query/queryRegisterUser")]
        public IActionResult QueryTotalRegisterUserReport()
        {
            _logger.LogInformation($"開始查詢註冊會員數");
            try
            {
                var resultList = _reportService.QueryTotalRegisterUserReport();
                byte[] data = new ExcelUtil().ExportExcel("查詢註冊會員數", "查詢註冊會員數"
                     , new string[] { "會員總數", "註冊會員總數"}
                     , new string[] { "TotalUser", "TotalRegisterUser" }
                , resultList);
                //測試用寄信
                DateTime now = DateTime.Now;
                string timeNo = now.ToString("yyyyMMddHHmmss");
                string[] emails = SimplConstants.REPORT_EMAIL.Split(",");
                foreach (string email in emails)
                {
                    _emailSender.SendEmailWithFileAsync(email, "註冊會員數報表", "註冊會員數報表", data, "註冊會員數_" + timeNo + ".xlsx", "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", false);
                }
                //return File(data, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "查詢註冊會員數_" + DateTime.Now.ToString("yyyyMMddHHmmss") + ".xlsx");
                return Json(resultList);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "查詢註冊會員數發生錯誤");
                return BadRequest();
            }
        }

        /// <summary>
        /// 查詢未退貨/取消訂單總數
        /// </summary>
        /// <param name="ApiToken"></param>
        /// <returns></returns>
        [HttpPost("query/queryNotCancelOrder")]
        public IActionResult QueryNotCancelOrderReport()
        {
            _logger.LogInformation($"開始查詢未退貨/取消訂單總數");
            try
            {
                var resultList = _reportService.QueryNotCancelOrderReport();
                byte[] data = new ExcelUtil().ExportExcel("未退貨取消訂單總數", "未退貨取消訂單總數"
                     , new string[] { "未退貨/取消訂單總數", "總花費公費點數", "總花費自費金額", "總訂單金額(自費+公費)" }
                     , new string[] { "TotalOrders", "TotalMilitaryPoints", "TotalPayment", "TotalProductAmount" }
                , resultList);
                //測試用寄信
                DateTime now = DateTime.Now;
                string timeNo = now.ToString("yyyyMMddHHmmss");
                string[] emails = SimplConstants.REPORT_EMAIL.Split(",");
                foreach (string email in emails)
                {
                    _emailSender.SendEmailWithFileAsync(email, "未退貨取消訂單總數報表", "未退貨取消訂單總數報表", data, "未退貨取消訂單總數_" + timeNo + ".xlsx", "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", false);
                }
                //string email = "ray.chi@ebti.com.tw";
                //_emailSender.SendEmailWithFileAsync(email, "未退貨取消訂單總數報表", "未退貨取消訂單總數報表", data, "未退貨取消訂單總數_" + timeNo + ".xlsx", "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", false); 
                return Json(resultList);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "查詢未退貨/取消訂單總數發生錯誤");
                return BadRequest();
            }
        }

        /// <summary>
        /// 查詢未退貨/取消訂單的品項總數
        /// </summary>
        /// <param name="ApiToken"></param>
        /// <returns></returns>
        [HttpPost("query/queryNotCancelOrderProductDetail")]
        public IActionResult QueryNotCancelOrderProductDetailReport()
        {
            _logger.LogInformation($"開始查詢未退貨/取消訂單的品項總數");
            try
            {
                var resultList = _reportService.QueryNotCancelOrderProductDetailReport();
                byte[] data = new ExcelUtil().ExportExcel("未退貨取消訂單的品項總數", "未退貨取消訂單的品項總數總數"
                     , new string[] { "商品編號", "品項總數" }
                     , new string[] { "ProductBarCode", "TotalCount" }
                , resultList);
                //測試用寄信
                DateTime now = DateTime.Now;
                string timeNo = now.ToString("yyyyMMddHHmmss");
                string[] emails = SimplConstants.REPORT_EMAIL.Split(",");
                foreach (string email in emails)
                {
                    _emailSender.SendEmailWithFileAsync(email, "未退貨取消訂單的品項報表", "未退貨取消訂單的品項報表", data, "未退貨取消訂單的品項_" + timeNo + ".xlsx", "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", false);
                }
                //string email = "ray.chi@ebti.com.tw";
                //_emailSender.SendEmailWithFileAsync(email, "未退貨取消訂單的品項報表", "未退貨取消訂單的品項報表", data, "未退貨取消訂單的品項_" + timeNo + ".xlsx", "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", false);
                return Json(resultList);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "查詢未退貨/取消訂單的品項總數發生錯誤");
                return BadRequest();
            }
        }

        /// <summary>
        /// 查詢訂單與明細的點數/自費/總金額不符合的資料
        /// </summary>
        /// <param name="ApiToken"></param>
        /// <returns></returns>
        [HttpPost("query/queryOrderComparePayment")]
        public IActionResult QueryOrderComparePaymentReport()
        {
            _logger.LogInformation($"開始查詢訂單與明細的點數/自費/總金額不符合的資料");
            try
            {
                var resultList = _reportService.QueryOrderComparePaymentReport();
                byte[] data = new ExcelUtil().ExportExcel("訂單與明細的金額不符合的資料", "訂單與明細的金額不符合的資料"
                     , new string[] { "訂單來源", "POSTORENO", "成立日期", "訂單狀態", "個人代碼", "手機號碼", "訂單點數", "訂單自費", "訂單總金額", "明細點數", "明細自費", "明細總金額" }
                     , new string[] { "OrderSource", "PosStoreNo", "CreatedOn", "OrderStatus", "MilitaryNumber", "PhoneNumber", "TotalMilitaryPoints", "TotalPayment", "TotalProductAmount", "DetailTotalMilitaryPoints", "DetailTotalPayment", "DetailTotalPrice" }
                , resultList);
                //測試用寄信
                DateTime now = DateTime.Now;
                string timeNo = now.ToString("yyyyMMddHHmmss");
                string[] emails = SimplConstants.REPORT_EMAIL.Split(",");
                foreach (string email in emails)
                {
                    _emailSender.SendEmailWithFileAsync(email, "訂單與明細的金額不符合的資料", "訂單與明細的金額不符合的資料", data, "訂單與明細的金額不符合_" + timeNo + ".xlsx", "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", false);
                }
                //string email = "ray.chi@ebti.com.tw";
                //_emailSender.SendEmailWithFileAsync(email, "訂單與明細的金額不符合的資料", "訂單與明細的金額不符合的資料", data, "訂單與明細的金額不符合_" + timeNo + ".xlsx", "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", false);
                return Json(resultList);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "查詢訂單與明細的點數/自費/總金額不符合的資料發生錯誤");
                return BadRequest();
            }
        }

        /// <summary>
        /// 查詢訂單應開立而未開立發票的資料
        /// </summary>
        /// <param name="ApiToken"></param>
        /// <returns></returns>
        [HttpPost("query/queryOrderNoInvoice")]
        public IActionResult QueryOrderNoInvoiceReport()
        {
            _logger.LogInformation($"開始查詢訂單應開立而未開立發票的資料");
            try
            {
                var resultList = _reportService.QueryOrderNoInvoiceReport();
                byte[] data = new ExcelUtil().ExportExcel("訂單應開立而未開立發票的資料", "訂單應開立而未開立發票的資料"
                     , new string[] { "訂單來源", "POSTORENO", "成立日期", "訂單狀態", "個人代碼", "手機號碼", "訂單自費", "付款方式", "發票金額" }
                     , new string[] { "OrderSource", "PosStoreNo", "CreatedOn", "OrderStatus", "MilitaryNumber", "PhoneNumber", "TotalPayment", "PaymentMethod", "InvoiceAmount"}
                , resultList);
                //測試用寄信
                DateTime now = DateTime.Now;
                string timeNo = now.ToString("yyyyMMddHHmmss");
                string[] emails = SimplConstants.REPORT_EMAIL.Split(",");
                foreach (string email in emails)
                {
                    _emailSender.SendEmailWithFileAsync(email, "訂單應開立而未開立發票的資料", "訂單應開立而未開立發票的資料", data, "訂單應開立而未開立發票_" + timeNo + ".xlsx", "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", false);
                }
                //string email = "ray.chi@ebti.com.tw";
                //_emailSender.SendEmailWithFileAsync(email, "訂單應開立而未開立發票的資料", "訂單應開立而未開立發票的資料", data, "訂單應開立而未開立發票_" + timeNo + ".xlsx", "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", false);
                return Json(resultList);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "查詢訂單應開立而未開立發票的資料發生錯誤");
                return BadRequest();
            }
        }

        /// <summary>
        /// 查詢銷售/退貨單報表
        /// </summary>
        /// <param name="ApiToken"></param>
        /// <returns></returns>
        [HttpPost("query/querySalesAndReturnOrder")]
        public IActionResult QuerySalesAndReturnOrderReport()
        {
            _logger.LogInformation($"開始查詢銷售/退貨單報表");
            try
            {
                var resultList = _reportService.QuerySalesAndReturnOrderReport();
                byte[] data = new ExcelUtil().ExportExcel("銷售退貨單報表", "銷售退貨單報表"
                     , new string[] { "EC銷貨訂單總數", "EC總公費點數", "EC總自費金額", "EC銷貨訂單總金額(自費+公費)", "EC銷售商品總數"
                                     ,"EC退貨訂單總數", "EC總公費點數", "EC總自費金額", "EC退貨訂單總金額(自費+公費)", "EC退貨商品總數"
                                     ,"POS銷貨訂單總數", "POS總公費點數", "POS總自費金額", "POS銷貨訂單總金額(自費+公費)", "POS銷售商品總數"
                                     ,"POS退貨訂單總數", "POS總公費點數", "POS總自費金額", "POS退貨訂單總金額(自費+公費)", "POS退貨商品總數"}
                     , new string[] { "EC_Sale_Order_Count", "EC_Sale_Order_TotalMilitaryPoints", "EC_Sale_Order_TotalPayment", "EC_Sale_Order_TotalAmount", "EC_Sale_Order_DetailsCount"
                                     ,"EC_Return_Order_Count", "EC_Return_Order_TotalMilitaryPoints", "EC_Return_Order_TotalPayment", "EC_Return_Order_TotalAmount", "EC_Return_Order_DetailsCount"
                                     ,"POS_Sale_Order_Count", "POS_Sale_Order_TotalMilitaryPoints", "POS_Sale_Order_TotalPayment", "POS_Sale_Order_TotalAmount", "POS_Sale_Order_DetailsCount"
                                     ,"POS_Return_Order_Count", "POS_Return_Order_TotalMilitaryPoints", "POS_Return_Order_TotalPayment", "POS_Return_Order_TotalAmount", "POS_Return_Order_DetailsCount"}
                , resultList);
                //測試用寄信
                DateTime now = DateTime.Now;
                string timeNo = now.ToString("yyyyMMddHHmmss");
                string[] emails = SimplConstants.REPORT_EMAIL.Split(",");
                foreach (string email in emails)
                {
                    _emailSender.SendEmailWithFileAsync(email, "銷售退貨單報表", "銷售退貨單報表", data, "銷售退貨單報表_" + timeNo + ".xlsx", "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", false);
                }
                //_emailSender.SendEmailWithFileAsync(SimplConstants.REPORT_EMAIL, "test", "test", data, "未退貨取消訂單的品項_" + DateTime.Now.ToString("yyyyMMddHHmmss") + ".xlsx", "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", false);
                return Json(resultList);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "查詢銷售/退貨單報表發生錯誤");
                return BadRequest();
            }
        }
        [HttpPost("query/DLPointsError")]
        public IActionResult DLPointsError()
        {
            _logger.LogInformation($"開始查詢點數異常");
            try
            {
                var resultList = _reportService.QueryUserPaymentReport();

                // 生成 Excel 資料
                byte[] data = new ExcelUtil().ExportExcel("點數異常", "點數異常"
                    , new string[] { "會員ID", "總共付款", "總共點數", "訂單總金額", "會員現有點數", "總共點數+會員現有點數" }
                    , new string[] { "UserId", "TotalPayment", "TotalMilitaryPoints", "TotalProductAmount", "AvailableMilitaryPoints", "TotalMilitaryPointsAndAvailableMilitaryPoints" }
                    , resultList);                         

                // 提供 Excel 文件給使用者下載
                return File(data, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "點數異常報表.xlsx");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "查詢點數異常發生錯誤");
                return BadRequest();
            }
        }
        [HttpPost("query/DLRegisterUser")]
        public IActionResult DLTotalRegisterUserReport()
        {
            _logger.LogInformation($"開始查詢註冊會員數");
            try
            {
                var resultList = _reportService.QueryTotalRegisterUserReport();
                byte[] data = new ExcelUtil().ExportExcel("查詢註冊會員數", "查詢註冊會員數"
                     , new string[] { "會員總數", "註冊會員總數" }
                     , new string[] { "TotalUser", "TotalRegisterUser" }
                , resultList);
               
                return File(data, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "查詢註冊會員數" + DateTime.Now.ToString("yyyyMMddHHmmss") + ".xlsx");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "查詢註冊會員數發生錯誤");
                return BadRequest();
            }
        }
        [HttpPost("query/DLNotCancelOrder")]
        public IActionResult DLyNotCancelOrderReport()
        {
            _logger.LogInformation($"開始查詢未退貨/取消訂單總數");
            try
            {
                var resultList = _reportService.QueryNotCancelOrderReport();
                byte[] data = new ExcelUtil().ExportExcel("未退貨取消訂單總數", "未退貨取消訂單總數"
                     , new string[] { "未退貨/取消訂單總數", "總花費公費點數", "總花費自費金額", "總訂單金額(自費+公費)" }
                     , new string[] { "TotalOrders", "TotalMilitaryPoints", "TotalPayment", "TotalProductAmount" }
                , resultList);
                
                return File(data, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "查詢未退貨/取消訂單總數" + DateTime.Now.ToString("yyyyMMddHHmmss") + ".xlsx");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "查詢未退貨/取消訂單總數發生錯誤");
                return BadRequest();
            }
        }
        [HttpPost("query/DLNotCancelOrderProductDetail")]
        public IActionResult DLNotCancelOrderProductDetailReport()
        {
            _logger.LogInformation($"開始查詢未退貨/取消訂單的品項總數");
            try
            {
                var resultList = _reportService.QueryNotCancelOrderProductDetailReport();
                byte[] data = new ExcelUtil().ExportExcel("未退貨取消訂單的品項總數", "未退貨取消訂單的品項總數總數"
                     , new string[] { "商品編號", "品項總數" }
                     , new string[] { "ProductBarCode", "TotalCount" }
                , resultList);
                
                return File(data, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "未退貨取消訂單的品項總數" + DateTime.Now.ToString("yyyyMMddHHmmss") + ".xlsx");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "查詢未退貨/取消訂單的品項總數發生錯誤");
                return BadRequest();
            }
        }
        [HttpPost("query/DLOrderComparePayment")]
        public IActionResult DLOrderComparePayment()
        {
            _logger.LogInformation($"開始查詢訂單與明細的點數/自費/總金額不符合的資料");
            try
            {
                var resultList = _reportService.QueryOrderComparePaymentReport();
                byte[] data = new ExcelUtil().ExportExcel("訂單與明細的金額不符合的資料", "訂單與明細的金額不符合的資料"
                     , new string[] { "訂單來源", "POSTORENO", "成立日期", "訂單狀態", "個人代碼", "手機號碼", "訂單點數", "訂單自費", "訂單總金額", "明細點數", "明細自費", "明細總金額" }
                     , new string[] { "OrderSource", "PosStoreNo", "CreatedOn", "OrderStatus", "MilitaryNumber", "PhoneNumber", "TotalMilitaryPoints", "TotalPayment", "TotalProductAmount", "DetailTotalMilitaryPoints", "DetailTotalPayment", "DetailTotalPrice" }
                , resultList);
                
                return File(data, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "訂單與明細的金額不符合的資料" + DateTime.Now.ToString("yyyyMMddHHmmss") + ".xlsx");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "查詢訂單與明細的點數/自費/總金額不符合的資料發生錯誤");
                return BadRequest();
            }
        }
        [HttpPost("query/DLOrderNoInvoice")]
        public IActionResult DLOrderNoInvoice()
        {
            _logger.LogInformation($"開始查詢訂單應開立而未開立發票的資料");
            try
            {
                var resultList = _reportService.QueryOrderNoInvoiceReport();
                byte[] data = new ExcelUtil().ExportExcel("訂單應開立而未開立發票的資料", "訂單應開立而未開立發票的資料"
                     , new string[] { "訂單來源", "POSTORENO", "成立日期", "訂單狀態", "個人代碼", "手機號碼", "訂單自費", "付款方式", "發票金額" }
                     , new string[] { "OrderSource", "PosStoreNo", "CreatedOn", "OrderStatus", "MilitaryNumber", "PhoneNumber", "TotalPayment", "PaymentMethod", "InvoiceAmount" }
                , resultList);
                
                return File(data, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "訂單應開立而未開立發票的資料" + DateTime.Now.ToString("yyyyMMddHHmmss") + ".xlsx");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "查詢訂單應開立而未開立發票的資料發生錯誤");
                return BadRequest();
            }
        }
        [HttpPost("query/DLSalesAndReturnOrderReport")]
        public IActionResult DLSalesAndReturnOrderReport()
        {
            _logger.LogInformation($"開始查詢銷售/退貨單報表");
            try
            {
                var resultList = _reportService.QuerySalesAndReturnOrderReport();
                byte[] data = new ExcelUtil().ExportExcel("銷售退貨單報表", "銷售退貨單報表"
                     , new string[] { "EC銷貨訂單總數", "EC總公費點數", "EC總自費金額", "EC銷貨訂單總金額(自費+公費)", "EC銷售商品總數"
                                     ,"EC退貨訂單總數", "EC總公費點數", "EC總自費金額", "EC退貨訂單總金額(自費+公費)", "EC退貨商品總數"
                                     ,"POS銷貨訂單總數", "POS總公費點數", "POS總自費金額", "POS銷貨訂單總金額(自費+公費)", "POS銷售商品總數"
                                     ,"POS退貨訂單總數", "POS總公費點數", "POS總自費金額", "POS退貨訂單總金額(自費+公費)", "POS退貨商品總數"}
                     , new string[] { "EC_Sale_Order_Count", "EC_Sale_Order_TotalMilitaryPoints", "EC_Sale_Order_TotalPayment", "EC_Sale_Order_TotalAmount", "EC_Sale_Order_DetailsCount"
                                     ,"EC_Return_Order_Count", "EC_Return_Order_TotalMilitaryPoints", "EC_Return_Order_TotalPayment", "EC_Return_Order_TotalAmount", "EC_Return_Order_DetailsCount"
                                     ,"POS_Sale_Order_Count", "POS_Sale_Order_TotalMilitaryPoints", "POS_Sale_Order_TotalPayment", "POS_Sale_Order_TotalAmount", "POS_Sale_Order_DetailsCount"
                                     ,"POS_Return_Order_Count", "POS_Return_Order_TotalMilitaryPoints", "POS_Return_Order_TotalPayment", "POS_Return_Order_TotalAmount", "POS_Return_Order_DetailsCount"}
                , resultList);
               
                return File(data, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "銷售退貨單報表" + DateTime.Now.ToString("yyyyMMddHHmmss") + ".xlsx");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "查詢銷售/退貨單報表發生錯誤");
                return BadRequest();
            }
        }
    }
}
