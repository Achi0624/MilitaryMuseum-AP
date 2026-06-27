using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.DataProtection.XmlEncryption;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Net.Http.Headers;
using Newtonsoft.Json;
using NPOI.OpenXmlFormats.Wordprocessing;
using NPOI.SS.Formula.PTG;
using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.Ocsp;
using SimplCommerce.Infrastructure.Data;
using SimplCommerce.Module.Case.Areas.Case.ViewModels;
using SimplCommerce.Module.Case.Models;
using SimplCommerce.Module.Case.Services;
using SimplCommerce.Module.Catalog.Models;
using SimplCommerce.Module.Core.Areas.Core.ViewModels;
using SimplCommerce.Module.Core.Extensions;
using SimplCommerce.Module.Core.Models;
using SimplCommerce.Module.Core.Services;
using SimplCommerce.Module.Member.Areas.Member.ViewModels;
using SimplCommerce.Module.Member.Models;
using SimplCommerce.Module.Member.Services;
using static SimplCommerce.Module.Case.Services.NoticeService;
using static SimplCommerce.Module.Core.Services.SaleableService;

namespace SimplCommerce.Module.Case.Areas.Case.Controllers
{
    [Area("Case")]
    [Route("exapi")]
    public class NoticeController : Controller
    {
        private readonly IRepository<Core.Models.CaseCategory> _caseCategoryRepository;
        private readonly IRepository<Core.Models.Case> _caseRepository;
        private readonly IRepository<Core.Models.CaseReply> _caseReplyRepository;
        private readonly IRepository<CaseAttachFile> _caseAttachRepository;
        private readonly ICaseCategoryService _caseCategoryservice;
        private readonly ICaseListService _caseListService;
        private readonly ICaseReplyService _caseReplyService;
        private readonly ICaseAttachFileService _attachFileService;
        private readonly IMediaService _mediaService;
        private readonly IMemberService _memberService;
        private readonly INoticeService _NoticeService;
        private readonly IExternalApiService _iExternalApiService;
        private readonly ILogger _logger;
        private readonly IApiLogService _apiLogServiceRepository;
        public NoticeController(
            IRepository<Core.Models.Case> caseRepository,
            IRepository<Core.Models.CaseCategory> caseCategoryRepository,
            IRepository<Core.Models.CaseReply> caseReplyRepository,
            IRepository<CaseAttachFile> caseAttachFileRepository,
            ICaseListService caseListService,
            ICaseCategoryService caseCategoryService,
            ICaseReplyService caseReplyService,
            ICaseAttachFileService attachFileService,          
             IMediaService mediaService,
             IMemberService memberService,
             INoticeService NoticeService,
             ILoggerFactory loggerFactory,
             IExternalApiService iExternalApiService, 
             IApiLogService apiLogServiceRepository)
        {
            _caseRepository = caseRepository;
            _caseCategoryRepository = caseCategoryRepository;
            _caseReplyRepository = caseReplyRepository;
            _caseAttachRepository = caseAttachFileRepository;
            _caseListService = caseListService;
            _caseCategoryservice = caseCategoryService;
            _caseReplyService = caseReplyService;
            _attachFileService = attachFileService;
            _mediaService = mediaService;
            _memberService = memberService;
            _NoticeService = NoticeService;
            _iExternalApiService = iExternalApiService;
            _logger = loggerFactory.CreateLogger<CaseApiPublicController>();
            _apiLogServiceRepository = apiLogServiceRepository;
        }

        /// <summary>
        /// API-43 [生活ERP]客服案件更新通知
        /// </summary>
        /// <param name="form"></param>
        /// <returns></returns>
        [HttpPost("ec-customer-service-reply")]
        public async Task<IActionResult> UpdateSalesableQuantityMovementByErp([FromBody] GetEcCustomerServiceReplyViewModel form)
        {
            string ResponseMsg = "";
            var res = new Dictionary<string, object>();
            string execDesc = "API-43 -[生活ERP]客服案件更新通知";
            _logger.LogInformation($"{execDesc}開始；參數:{JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
            ApiLog apiLog = new ApiLog();
            try
            {
                string reqheader = "";
                string resheader = "";
                foreach (var value in Request.Headers)
                {
                    reqheader = reqheader + value.ToString() + "\n";
                }
                apiLog.ApiId = 43;
                apiLog.RequestIp = Request.HttpContext.Connection.RemoteIpAddress.ToString();
                apiLog.RequestTime = DateTime.Now;
                apiLog.RequestMethod = "Post";
                apiLog.RequestHeader = reqheader;
                apiLog.RequestBody = JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                apiLog.RequestSystem = 2;
                _logger.LogInformation($"{execDesc}開始；參數:{JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");

                JWTVerifyResultViewModel verifyResult = _iExternalApiService.InspectBearerToken(Request.HttpContext);
                if (verifyResult.resultCode != 0 || verifyResult.platformAuth == null)
                {
                    int code = verifyResult.resultCode == -5 ? 992 : 991;
                    string errMsg = verifyResult.resultCode == -5 ? "系統錯誤-非合法來源IP" : "系統錯誤-授權碼認證失敗";
                    ResponseMsg = "Request欄位未依照格式(不允許重複的欄位值重複 or 必傳欄位未傳 or 必填欄位為空或欄位值在定義範圍以外)。";
                    res.Add("ResponseMsg", errMsg);
                    res.Add("ResponseCode", code);

                    apiLog.ResponseStatusCode = code.ToString();
                    apiLog.ResponseBody = JsonConvert.SerializeObject(res, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                    apiLog.ResponseSystem = 2;
                    apiLog.ResponseIp = Response.HttpContext.Connection.RemoteIpAddress.ToString();
                    apiLog.ResponseTime = DateTime.Now;
                    foreach (var value in Response.Headers)
                    {
                        resheader = resheader + value.ToString() + "\n";
                    }
                    apiLog.ResponseHeader = resheader;
                    apiLog.ErrorMessages = errMsg;
                    _apiLogServiceRepository.SaveApiLog(apiLog);
                    _logger.LogInformation($"{execDesc} {errMsg}；參數:{JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
                    return Json(res);
                }

                ResponeEcCustomerServiceReplyViewModel result = new ResponeEcCustomerServiceReplyViewModel();
           
                if (form == null || string.IsNullOrEmpty(form.CsNo) || form.NoticeType <= 0 || string.IsNullOrEmpty(Convert.ToString(form.NoticeTime)))
                {
                    ResponseMsg = "Request欄位未依照格式(不允許重複的欄位值重複 or 必傳欄位未傳 or 必填欄位為空或欄位值在定義範圍以外)。";
                    res.Add("ResponseMsg", ResponseMsg);
                    res.Add("ResponseCode", 994);

                    apiLog.RequestSystem = 2;
                    apiLog.ResponseStatusCode = "994";
                    apiLog.ResponseBody = JsonConvert.SerializeObject(res, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                    apiLog.ResponseSystem = 2;
                    apiLog.ResponseIp = Response.HttpContext.Connection.RemoteIpAddress.ToString();
                    apiLog.ResponseTime = DateTime.Now;
                    foreach (var value in Response.Headers)
                    {
                        resheader = resheader + value.ToString() + "\n";
                    }
                    apiLog.ResponseHeader = resheader;
                    apiLog.ErrorMessages = ResponseMsg;
                    _apiLogServiceRepository.SaveApiLog(apiLog);
                    _logger.LogInformation($"{execDesc} 994；參數:{JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
                    return Json(res);
                }
                else
                {
                    var CaseQuery = _caseRepository.Query().Where(x => x.CsNo == form.CsNo).FirstOrDefault();
                    CaseNoticeForm caseNoticeForm = new CaseNoticeForm();
                    if (CaseQuery != null)
                    {
                        switch (form.NoticeType)
                        {
                            case 1:
                            case 2:
                                CaseQuery.Status = 2;
                                CaseQuery.LatestUpdatedOn = form.NoticeTime;
                                _caseRepository.SaveChanges();

                                Core.Models.CaseReply caseReply = new Core.Models.CaseReply();
                                caseReply.CreatedOn = form.NoticeTime;
                                caseReply.CS_CId = CaseQuery.Id;
                                caseReply.Role = 2;
                                caseReply.Content = form.Content;
                                caseNoticeForm = new CaseNoticeForm
                                {
                                    CsNo = CaseQuery.CsNo,
                                    Class = 2,
                                    IsEmail = true,
                                    IsPush = true,
                                    IsRightNow = true,
                                    IsSms = true,
                                    ScheduledDate = DateTime.Now
                                };

                                if (_memberService.CaseNotice(caseNoticeForm)) 
                                {
                                    _logger.LogInformation("客服案件推播 建立成功");
                                } 
                                else
                                {
                                    _logger.LogWarning("客服案件推播 建立失敗");
                                }

                                _caseReplyRepository.Add(caseReply);
                                await _caseReplyRepository.SaveChangesAsync();
                                break;
                            case 3:
                                CaseQuery.Status = 9;
                                CaseQuery.ClosedOn = form.NoticeTime;
                                CaseQuery.LatestUpdatedOn = form.NoticeTime;

                                _caseRepository.SaveChanges();

                                caseNoticeForm = new CaseNoticeForm
                                {
                                    CsNo = CaseQuery.CsNo,
                                    Class = 3,
                                    IsEmail = true,
                                    IsPush = true,
                                    IsRightNow = true,
                                    IsSms = true,
                                    ScheduledDate = DateTime.Now
                                };

                                if (_memberService.CaseNotice(caseNoticeForm))
                                {
                                    _logger.LogInformation("客服案件推播 建立成功");
                                }
                                else
                                {
                                    _logger.LogWarning("客服案件推播 建立失敗");
                                }
                                break;
                        }

                    }
                    else
                    {
                        result.ResponseCode = 711;
                        result.ResponseMsg = "系統錯誤-案件編號不存在";

                        apiLog.RequestSystem = 2;
                        apiLog.ResponseStatusCode = "711";
                        apiLog.ResponseBody = JsonConvert.SerializeObject(res, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                        apiLog.ResponseSystem = 2;
                        apiLog.ResponseIp = Response.HttpContext.Connection.RemoteIpAddress.ToString();
                        apiLog.ResponseTime = DateTime.Now;
                        foreach (var value in Response.Headers)
                        {
                            resheader = resheader + value.ToString() + "\n";
                        }
                        apiLog.ResponseHeader = resheader;
                        apiLog.ErrorMessages = ResponseMsg;
                        _apiLogServiceRepository.SaveApiLog(apiLog);
                        _logger.LogInformation($"{execDesc} 系統錯誤-案件編號不存在；參數:{JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
                        return Json(result);
                    }
                    result.ResponseCode = 200;
                    apiLog.RequestSystem = 2;
                    apiLog.ResponseStatusCode = "200";
                    apiLog.ResponseBody = JsonConvert.SerializeObject(res, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                    apiLog.ResponseSystem = 2;
                    apiLog.ResponseIp = Response.HttpContext.Connection.RemoteIpAddress.ToString();
                    apiLog.ResponseTime = DateTime.Now;
                    foreach (var value in Response.Headers)
                    {
                        resheader = resheader + value.ToString() + "\n";
                    }
                    apiLog.ResponseHeader = resheader;
                    apiLog.ErrorMessages = ResponseMsg;
                    _apiLogServiceRepository.SaveApiLog(apiLog);
                    _logger.LogInformation($"{execDesc} 成功；參數:{JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
                }
                return Json(result);
            }
            catch (Exception ex)
            {
                apiLog.ResponseSystem = 2;
                apiLog.ResponseIp = Response.HttpContext.Connection.RemoteIpAddress.ToString();
                apiLog.ResponseTime = DateTime.Now;
                string resheader = "";
                foreach (var value in Response.Headers)
                {
                    resheader = resheader + value.ToString() + "\n";
                }
                apiLog.ResponseHeader = resheader;
                apiLog.ErrorMessages = "[生活ERP]客服案件更新通知發生錯誤";
                _apiLogServiceRepository.SaveApiLog(apiLog);
                _logger.LogError($"{execDesc}發生錯誤；參數:{JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
                //_logger.LogError(ex, "[生活ERP]異動[EC平台可銷售量]發生錯誤");
                return BadRequest();
            }
        }



        /// <summary>
        /// API-42 Test [EC平台]客服案件更新通知
        /// 非外部使用，不需要授權碼認證
        /// </summary>
        /// <param name="form"></param>
        /// <returns></returns>
        [HttpPost("ec-customer-service-notice-test-api42")]
        public async Task<IActionResult> GetNoticeReturn([FromBody] GetEcCustomerNoticeViewModel form)
        {
            string ResponseMsg = "";
            var res = new Dictionary<string, object>();
            try
            {
                //判斷參數空值
                if (string.IsNullOrEmpty(Convert.ToString(form.CsNo)) || string.IsNullOrEmpty(Convert.ToString(form.ApiToken)))
                {
                    ResponseMsg = "Request欄位未依照格式(不允許重複的欄位值重複 or 必傳欄位未傳 or 必填欄位為空或欄位值在定義範圍以外)。";
                    res.Add("ResponseMsg", ResponseMsg);
                    res.Add("ResponseCode", 994);
                    _logger.LogWarning($"{ResponseMsg}", new { form });
                    return Json(res);
                }

                try
                {

                    GetExtenalAPI42 api42 = _NoticeService.TestApi42(form);
                    return Json(api42);
                }
                catch (Exception ex)
                {
                    ResponseMsg = "系統錯誤-資料庫無回應";
                    res.Add("ResponseMsg", ResponseMsg);
                    res.Add("ResponseCode", 993);
                    _logger.LogError("錯誤訊息" + ex);
                    _logger.LogError($"{ResponseMsg}", new { form });
                    return Json(res);
                }
            }
            catch (Exception ex)
            {
                if (ex is InvalidCipherTextException || ex is FormatException)
                {
                    _logger.LogError(ex, "取得個人資料發生錯誤，加密內容解密失敗");
                    ResponseMsg = "解密失敗，加密金鑰不正確";
                    res.Add("ResponseMsg", ResponseMsg);
                    res.Add("ResponseCode", 997);
                    return Json(res);
                }
                else
                {
                    _logger.LogError(ex, "Test取得[生活ERP]異動[EC平台可銷售量] 發生錯誤");
                    return BadRequest();
                }
            }
        }
    }
}
