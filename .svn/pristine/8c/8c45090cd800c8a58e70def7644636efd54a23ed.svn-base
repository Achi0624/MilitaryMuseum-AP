using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using SimplCommerce.Module.Core.Areas.Core.ViewModels;
using SimplCommerce.Module.Core.Services;
using SimplCommerce.Module.Core.Services.Util;

namespace SimplCommerce.Module.Core.Areas.Core.Controllers
{
    [Area("Core")]
    [Route("MilitaryPoints")]
    public class MilitaryPointsController : Controller
    {
        private readonly ILogger _logger;
        private readonly IEmailSender _iEmailSender;
        private readonly IMilitaryPointsService _MilitaryPointsService;

        public MilitaryPointsController(ILoggerFactory loggerFactory
            , IMilitaryPointsService MilitaryPointsService
            , IEmailSender iEmailSender)
        {
            _logger = loggerFactory.CreateLogger<MilitaryPointsController>();
            _MilitaryPointsService = MilitaryPointsService;
            _iEmailSender = iEmailSender;
        }

        /// <summary>
        /// 任官發放點數:異動List-ExportExcel
        /// </summary>
        /// <param name="form"></param>
        /// <returns></returns>
        [HttpPost("ec-MilitaryPointsModifyList")]
        public async Task<IActionResult> GetMilitaryPointsModifyList()
        {
            string ResponseMsg = "";
            var res = new Dictionary<string, object>();
            try
            {
                DailyUpdateMilitaryPointsForm result = new DailyUpdateMilitaryPointsForm();
                List<Dictionary<string, object>> dataList = new List<Dictionary<string, object>>();
                string type = "任官發放點數:異動List";
                
                dataList =  _MilitaryPointsService.GetMilitaryPointsList();
                if (dataList == null)
                {
                    res.Add("ResponseMsg", "任官發放點數:異動List-ExportExcel失敗，無資料!");
                    res.Add("ResponseCode", 701);
                    return Json(res);
                }

                byte[] data = new ExcelUtil().ExportExcel("sheet", $"{type}"
                     , new string[] { "客戶編號", "點數所屬年度", "異動時間", "異動來源", "是否增加", "異動[公費點數]" }
                     , new string[] { "CustomerNo", "PointsYear", "AdjustmentTime", "AdjustmentSource", "IsAdd", "AdjustmentPoints" }
                , dataList);

                await _iEmailSender.SendEmailWithFileAsync("jay.chen@ebti.com.tw", "任官發放點數:異動List-ExportExcel", "任官發放點數:異動List-ExportExcel", data, $"{type}_" + DateTime.Now.ToString("yyyyMMddHHmmss") + ".xlsx", "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", false);

                return File(data, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"{type}_" + DateTime.Now.ToString("yyyyMMddHHmmss") + ".xlsx");

                //res.Add("ResponseMsg", "任官發放點數:異動List-ExportExcel成功");
                //res.Add("ResponseCode", 200);
                //return Json(res);
            }
            catch (Exception ex)
            {
                /// 任官發放點數
                _logger.LogError(ex, "任官發放點數:異動List-ExportExcel發生錯誤");
                return BadRequest();
            }
        }


        /// <summary>
        /// 軍人帳號資料Excel匯入
        /// </summary>
        /// <param name="form"></param>
        /// <returns></returns>
        [HttpPost("ec-MilitaryMemberData")]
        public async Task<IActionResult> ImportMilitaryMemberData(string fileInfo)
        {
            string ResponseMsg = "";
            var res = new Dictionary<string, object>();
            try
            {
                DailyUpdateMilitaryPointsForm result = new DailyUpdateMilitaryPointsForm();
                if (!string.IsNullOrEmpty(fileInfo)) { 
                    result = _MilitaryPointsService.ImMilitaryMemberData(fileInfo);
                }
                return Json(result);
            }
            catch (Exception ex)
            {
                /// 任官發放點數
                _logger.LogError(ex, "更新任官發放點數年初發生錯誤");
                return BadRequest();
            }
        }

        /// <summary>
        ///  軍校生點數補發
        /// </summary>
        /// <returns></returns>
        [HttpGet("cadet-military-points-calculate")]
        public async Task<IActionResult> UpdateMilitaryPointsDaily()
        {
            if (!IsAuth()) { return Forbid(); }

            DateTime currentDate = DateTime.Now;
            bool isFirstDayOfAugust = currentDate.Month == 8 && currentDate.Day == 1;
            string execDesc = $"軍校生點數發放計算";
            try
            {
                _logger.LogInformation($"{execDesc}開始，是否為8月1日:{isFirstDayOfAugust}");
                DailyUpdateMilitaryPointsForm result = await _MilitaryPointsService.CadetMilitaryPointsCalculate(isFirstDayOfAugust);
                _logger.LogInformation($"{execDesc}結束，result:{JsonConvert.SerializeObject(result, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
                return Json(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"{execDesc}發生錯誤");
                return BadRequest();
            }
        }

        private bool IsAuth()
        {
            _logger.LogDebug("remoteIpAddress: {remoteIpAddress}", HttpContext.Connection.RemoteIpAddress);
            return new List<string> { "::1", "localhost", "127.0.0.1" }.Contains(HttpContext.Connection.RemoteIpAddress?.ToString() ?? string.Empty);
        }
    }
}
