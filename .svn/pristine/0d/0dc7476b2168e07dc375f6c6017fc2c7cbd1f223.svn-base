using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using SimplCommerce.Infrastructure.Data;
using SimplCommerce.Module.Core.Extensions;
using SimplCommerce.Module.Core.Models;
using SimplCommerce.Module.Core.Services;
using SimplCommerce.Module.Member.Areas.Member.ViewModels;
using SimplCommerce.Module.Member.Services;

namespace SimplCommerce.Module.Member.Areas.Member.Controllers
{
    [Area("Member")]
    [Route("api/public/member/experience")]
    public class UserExperienceController : Controller
    {
        private readonly IMemberService _menberservice;
        private readonly IUserExperienceService _userExperienceservice;
        private readonly ICaptchaService _captchaService;
        private readonly ILogger _logger;

        public UserExperienceController
            (
                IMemberService menberservice,
                IUserExperienceService userExperienceservice,
                ICaptchaService captchaService,
                ILoggerFactory loggerFactory
            )
        {
            _menberservice = menberservice;
            _userExperienceservice = userExperienceservice;
            _captchaService = captchaService;
            _logger = loggerFactory.CreateLogger<UserExperienceController>();

        }

        /// <summary>
        /// 查詢使用者體驗
        /// </summary>
        /// <param name="form"></param>
        /// <returns></returns>
        [HttpPost("query")]
        public async Task<IActionResult> Query([FromBody] UserExperienceQueryForm form)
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

            var result = await _userExperienceservice.Query(form, u.User.Id);
            if (result.Code == 200)
            {
                success = true;
                message = "查詢成功";
                res.Add("data", result.data);
            }
            else
            {
                success = false;
                message = "查詢失敗";
            }
            res.Add("success", success);
            res.Add("message", message);
            return Json(res);
        }

        /// <summary>
        /// 儲存使用者體驗
        /// </summary>
        /// <param name="form"></param>
        /// <returns></returns>
        [HttpPost("Save")]
        public async Task<IActionResult> Save([FromBody] UserExperienceSaveForm form)
        {
            var res = new Dictionary<string, object>();
            bool success = false;
            string message = "";

            if (!_captchaService.VerifyCheckCode(form.SessId, CaptchaService.TYPE_USER_ADD, form.CheckCode))
            {
                return Json(new Dictionary<string, object>()
                    {
                        { "success", false },
                        { "message", "圖形驗證碼輸入錯誤。" }
                    });
            }

            var u = _menberservice.GetUser(form.ApiToken);
            if (u == null || !u.Success || u.User == null)
            {
                message = SimplConstants.NO_USER_MESSAGE;
                res.Add("success", success);
                res.Add("message", message);
                return Json(res);
            }

            if (form.UserExperienceType.Equals(SimplConstants.USER_EXPERIENCE_PC) && form.PC_Id == null )
            {
                message = "請選擇門市。";
                res.Add("success", success);
                res.Add("message", message);
                return Json(res);
            }

            var s = await _userExperienceservice.Save(form, u.User);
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

        /// <summary>
        /// 後台-查詢使用者體驗
        /// </summary>
        /// <param name="form"></param>
        /// <returns></returns>
        [HttpPost("bg/query")]
        public async Task<IActionResult> QueryByBg([FromBody] UserExperienceQueryByBgForm form)
        {
            var result = await _userExperienceservice.QueryByBg(form);
            return Json(result);
        }

        /// <summary>
        /// 後台-查詢門市體驗統計
        /// </summary>
        /// <param name="form"></param>
        /// <returns></returns>
        [HttpPost("bg/queryReport")]
        public async Task<IActionResult> QueryByReport([FromBody] UserExperienceQueryByReportForm form)
        {
            var result = await _userExperienceservice.QueryByReport(form);
            return Json(result);
        }

        [HttpPost("bg/export")]
        public async Task<IActionResult> BgExport([FromBody] UserExperienceQueryByBgForm form)
        {
            try
            {
                form.CurrentPage = 0;
                var result = await _userExperienceservice.QueryByBg(form);
                if (result.data != null && result.data.Count > 0)
                {
                    var workbook = _userExperienceservice.BgExportAPP(result.data);
                    var excelDatas = new MemoryStream();
                    workbook.Write(excelDatas);

                    return File(excelDatas.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "APP體驗意見匯出.xlsx");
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
                _logger.LogError(ex, "APP體驗意見匯出發生錯誤");
                return BadRequest();
            }
        }

        [HttpPost("bg/exportpc")]
        public async Task<IActionResult> BgExportPc([FromBody] UserExperienceQueryByBgForm form)
        {
            try
            {
                form.CurrentPage = 0;
                var result = await _userExperienceservice.QueryByBg(form);
                if (result.data != null && result.data.Count > 0)
                {
                    var workbook = _userExperienceservice.BgExportPc(result.data);
                    var excelDatas = new MemoryStream();
                    workbook.Write(excelDatas);

                    return File(excelDatas.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "門市體驗意見匯出.xlsx");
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
                _logger.LogError(ex, "門市體驗意見匯出發生錯誤");
                return BadRequest();
            }
        }
        [HttpPost("bg/exportReport")]
        public async Task<IActionResult> BgExportReport([FromBody] UserExperienceQueryByReportForm form)
        {
            try
            {
                form.CurrentPage = 0;
                var result = await _userExperienceservice.QueryByReport(form);
                if (result.data != null && result.data.Count > 0)
                {
                    var workbook = _userExperienceservice.BgExportPcReport(result.data);
                    var excelDatas = new MemoryStream();
                    workbook.Write(excelDatas);

                    return File(excelDatas.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "門市體驗統計匯出.xlsx");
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
                _logger.LogError(ex, "門市體驗統計匯出發生錯誤");
                return BadRequest();
            }
        }
    }
}
