using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using SimplCommerce.Infrastructure.Data;
using SimplCommerce.Module.Core.Models;
using SimplCommerce.Module.Core.Services;
using SimplCommerce.Module.Orders.Areas.Orders.ViewModels;
using SimplCommerce.Module.Orders.Models;
using static Org.BouncyCastle.Bcpg.Attr.ImageAttrib;

namespace SimplCommerce.Module.Core.Areas.Core.Controllers
{
    [Area("Core")]
    [Route("api/public/invoice")]
    public class InvoiceApiPublicController : Controller
    {
        private readonly IInvoiceService _invoiceService;
        private readonly IRepository<Order> _orderRepo;
        private readonly IRepository<OrderProductDetail> _orderProductDetailRepo;
        private readonly IRepository<User> _userRepo;
        private readonly ILogger _logger;

        public InvoiceApiPublicController( ILoggerFactory loggerFactory, IInvoiceService invoiceService, IRepository<OrderProductDetail> orderProductDetailRepo, IRepository<Order> orderRepo, IRepository<User> userRepo)
        {
            _invoiceService = invoiceService;
            _logger = loggerFactory.CreateLogger<InvoiceApiPublicController>();
            _orderProductDetailRepo = orderProductDetailRepo;
            _orderRepo = orderRepo;
            _userRepo = userRepo;
        }

        /// <summary>
        /// 檢查統一編號
        /// </summary>
        /// <param name="UnifiedBusinessNo"></param>
        /// <returns></returns>
        [HttpGet("CheckUnifiedBusinessNo")]
        public async Task<IActionResult> CheckUB(string UnifiedBusinessNo)
        {
            string execDesc = "檢查統一編號";
            _logger.LogInformation($"{execDesc}開始, UnifiedBusinessNo:{UnifiedBusinessNo}");
            try
            {
                bool success = true;
                string message = "";
                var res = new Dictionary<string, object>();
                int n;
                bool check = int.TryParse(UnifiedBusinessNo, out n);
                if (!string.IsNullOrEmpty(UnifiedBusinessNo) && check && UnifiedBusinessNo.Length == 8)
                {
                    var result = await _invoiceService.GetCompanyNameByTaxID(UnifiedBusinessNo);
                    if (result.success)
                    {
                        message = $"統一編號：{UnifiedBusinessNo}，公司名稱：{result.message}";
                    }
                    else
                    {
                        success = false;
                        message = $"統一編號：{UnifiedBusinessNo}查詢失敗，{result.message}";
                    }
                }
                else
                {
                    success = false;
                    message = "統一編號應為8個字元，由數字【0-9】組成，請重新輸入。";
                }
                
                res.Add("success", success);
                res.Add("message", message);
                return Json(res);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "CheckUnifiedBusinessNo has error.");
                return BadRequest();
            }
        }

        /// <summary>
        /// 檢查手機載具條碼
        /// </summary>
        /// <param name="Barcode"></param>
        /// <returns></returns>
        [HttpGet("CheckBarcode")]
        public async Task<IActionResult> CheckBC(string Barcode)
        {
            string execDesc = "檢查手機載具條碼";
            _logger.LogInformation($"{execDesc}開始, Barcode:{Barcode}");
            Barcode = Barcode.Replace("@PlusSign@", "+");
            _logger.LogInformation($"{execDesc}CheckPoint, Barcode:{Barcode}");
            try
            {
                bool success = true;
                string message = "";
                var res = new Dictionary<string, object>();
                if (!string.IsNullOrEmpty(Barcode) && Barcode.StartsWith("/") && Barcode.Length == 8)
                {
                    var result = await _invoiceService.CheckBarcode(Barcode);
                    if (result.success)
                    {
                       message = $"手機條碼：{Barcode}存在。";
                       
                    }
                    else
                    {
                        success = false;
                        message = $"手機條碼：{Barcode}查詢失敗，{result.message}，請聯繫客服";
                        
                    }
                }
                else
                {
                    success = false;
                    message = "手機條碼應為8個字元，第1碼為『/』; 其餘7碼則由數字【0-9】、大寫英文【A-Z】與特殊符號【+】【-】【.】組成，請重新輸入。";
                }
                
                res.Add("success", success);
                res.Add("message", message);
                return Json(res);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "CheckBarcode has error.");
                return BadRequest();
            }
        }

        /// <summary>
        /// 開立發票
        /// </summary>
        /// <param name="Barcode"></param>
        /// <returns></returns>
        //[HttpGet("TEST")]
        //public async Task<IActionResult> TEST( long id , long userId)
        //{
        //    try
        //    {
        //        bool success = true;
        //        string message = "";
        //        var res = new Dictionary<string, object>();
        //        var o = _orderRepo.Query().Where(x => x.Id == id).FirstOrDefault();
        //        var list = _orderProductDetailRepo.Query().Where(x => x.OrderId == id).ToList();
        //        var u = _userRepo.Query().Where(x => x.Id == userId).FirstOrDefault();
        //        var result = await _invoiceService.SendInvoice(o, list, u);
        //        if (result.Success)
        //        {
        //            message = $"發票開立成功，發票號碼為{result.Value}";
        //        }
        //        else
        //        {
        //            success = false;
        //            message = $"發票開立失敗，發票號碼為{result.Value}";
        //        }

        //        res.Add("success", success);
        //        res.Add("message", message);
        //        return Json(res);
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex, "TEST has error.");
        //        return BadRequest();
        //    }
        //}

        /// <summary>
        /// 作廢發票
        /// </summary>
        /// <param name="Barcode"></param>
        /// <returns></returns>
        //[HttpGet("TEST2")]
        //public async Task<IActionResult> TEST2(long id, string reason)
        //{
        //    try
        //    {
        //        bool success = true;
        //        string message = "";
        //        var res = new Dictionary<string, object>();
        //        var o = _orderRepo.Query().Where(x => x.Id == id).FirstOrDefault();
        //        var list = _orderProductDetailRepo.Query().Where(x => x.OrderId == id).ToList();
        //        var result = await _invoiceService.InvalidInvoice(o, reason);
        //        if (result.Success)
        //        {
        //            message = $"作廢發票成功，發票號碼為{result.Value}";
        //        }
        //        else
        //        {
        //            success = false;
        //            message = $"作廢發票失敗，發票號碼為{result.Value}";
        //        }

        //        res.Add("success", success);
        //        res.Add("message", message);
        //        return Json(res);
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex, "TEST2 has error.");
        //        return BadRequest();
        //    }
        //}

        /// <summary>
        /// 發票折讓結果通知
        /// </summary>
        /// <param name="ResultData"></param>
        /// <returns></returns>
        [HttpPost("allowanceresult")]
        public async Task<IActionResult> AllowanceResult([FromForm] string ResultData)
        {
            try
            {
                _logger.LogInformation("AllowanceResult, data:{ResultData}", ResultData);
                var result = await _invoiceService.AllowanceResult(ResultData);
                if (result.ContainsKey("Success"))
                {
                    bool success = (bool)result["Success"];
                    if (success)
                    {
                        return Ok("1|OK");
                    }
                    else
                    {
                        return Ok("0|Fail");
                    }
                }
                else
                {
                    return Ok("0|Fail");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "AllowanceResult has error.");
                return Ok("0|Fail");
            }
        }

        ///// <summary>
        ///// 人工回傳-發票
        ///// </summary>
        ///// <returns></returns>
        //[HttpPost("returninvoice")]
        //public async Task<IActionResult> ReturnInvoice([FromBody]InvoiceReturn form)
        //{
        //    try
        //    {
        //        // 類型 : 1-開立發票 ; 2- 作廢發票 ; 3- 已開立折讓; 4- 已折讓
        //        bool success = false;
        //        string message = "";
        //        var res = new Dictionary<string, object>();
        //        if (form != null)
        //        {
        //            var o = _orderRepo.Query().Where(x => x.OrderNo == form.OrderNo).FirstOrDefault();
        //            if ( o != null)
        //            {
        //                if ()
        //            }
        //            else
        //            {
        //                message = "查詢不到訂單";
        //            }
        //        }

        //        res.Add("success", success);
        //        res.Add("message", message);
        //        return Json(res);
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex, "查詢後台點數異動紀錄列表發生錯誤");
        //        return BadRequest();
        //    }
        //}
    }
}
