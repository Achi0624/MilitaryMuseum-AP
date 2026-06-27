using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using SimplCommerce.Module.Catalog.Areas.Catalog.ViewModels;
using SimplCommerce.Module.Catalog.Services;
using SimplCommerce.Module.Core.Models;
using SimplCommerce.Module.Member.Services;

namespace SimplCommerce.Module.Core.Areas.Core.Controllers
{
    [Area("Catalog")]
    [Route("api/public/catalog/product/score")]
    public class ProductScoreApiPublicController : Controller
    {
        private readonly IProductScoreService _productScoreService;
        private readonly IMemberService _menberservice;

        public ProductScoreApiPublicController
            (
                IProductScoreService productScoreService,
                IMemberService menberservice
            )
        {
            _productScoreService = productScoreService;
            _menberservice = menberservice;
        }

        /// <summary>
        /// 查詢商品評價
        /// </summary>
        /// <param name="form"></param>
        /// <returns></returns>
        [HttpPost("query")]
        public async Task<IActionResult> Query([FromBody] ProductScoreQueryForm form)
        {
            var res = new Dictionary<string, object>();
            bool success = false;
            string message = "";

            var user = _menberservice.CheckToken(form.ApiToken);
            if (!user.Success)
            {
                success = false;
                message = user.Message;

                res.Add("success", success);
                res.Add("message", message);
                return Json(res);
            }

            var s = await _productScoreService.QueryByPage(form);
            if (s.Code == 200)
            {
                success = true;
                message = "查詢成功";
                res.Add("data", s.Data);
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

        [HttpPost("queryOrderDetail")]
        public async Task<IActionResult> QueryOrderDetail([FromBody] OrderProductDetailQueryForm form)
        {
            var res = new Dictionary<string, object>();
            bool success = false;
            string message = "";
            bool? IsProductScore = null;

            var u = _menberservice.GetUser(form.ApiToken);

            if (u == null || !u.Success || u.User == null)
            {
                message = SimplConstants.NO_USER_MESSAGE;
                res.Add("success", success);
                res.Add("message", message);
                return Json(res);
            }

            if (string.IsNullOrEmpty(form.OrderNo))
            {
                message = "沒有訂單編號。";
                res.Add("success", success);
                res.Add("message", message);
                return Json(res);
            }

            var s = await _productScoreService.QueryOrderDetail(form, u.User.Id);
            if (s.Code == 200)
            {
                success = true;
                message = "查詢成功";
                IsProductScore = s.IsProductScore;
                res.Add("data", s.Data);
            }
            else
            {
                success = false;
                message = s.Message;
            }
            res.Add("success", success);
            res.Add("message", message);
            res.Add("isProductScore", IsProductScore);

            return Json(res);
        }

        [HttpPost("Save")]
        public async Task<IActionResult> Save([FromBody] OrderProductDetailQueryForm form)
        {
            var res = new Dictionary<string, object>();
            bool success = false;
            string message = "";

            var u = _menberservice.GetUser(form.ApiToken);

            if (u == null || !u.Success || u.User == null)
            {
                message = SimplConstants.NO_USER_MESSAGE;
                res.Add("success", success);
                res.Add("message", message);
                return Json(res);
            }

            if (string.IsNullOrEmpty(form.OrderNo))
            {
                message = "沒有訂單編號。";
                res.Add("success", success);
                res.Add("message", message);
                return Json(res);
            }

            var s = await _productScoreService.Save(form, u.User.Id);
            if (s.Code == 200)
            {
                success = true;
                message =s.Message;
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
