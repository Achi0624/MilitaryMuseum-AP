using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using SimplCommerce.Infrastructure;
using SimplCommerce.Infrastructure.Data;
using SimplCommerce.Module.Case.Areas.Case.ViewModels;
using SimplCommerce.Module.Catalog.Models;
using SimplCommerce.Module.Core.Areas.Core.Controllers;
using SimplCommerce.Module.Core.Areas.Core.ViewModels;
using SimplCommerce.Module.Core.Models;
using SimplCommerce.Module.Core.Services;
using SimplCommerce.Module.Core.Services.Util;
using SimplCommerce.Module.Member.Models;
//using SimplCommerce.Module.Orders.Models;
using SimplCommerce.Module.Member.Services;
using static SimplCommerce.Module.Core.Services.EcOrderReturnService;
using static SimplCommerce.Module.Core.Services.SaleableService;

namespace SimplCommerce.Module.Case.Services
{
    public class NoticeService : ERPApiService, INoticeService
    {

        private readonly ILogger _logger;
        private readonly IMemberService _memberService;
        private readonly IRepository<Core.Models.Case> _CaseRepository;
        private readonly IRepository<CaseCategory> _CaseCategoryRepository;
        private readonly IRepository<CaseReply> _CaseReplyRepository;

        private readonly IApiLogService _apiLogService;


        public NoticeService(ILoggerFactory loggerFactory, IConfiguration config
            , IMemberService memberService
            , IRepository<Core.Models.Case> CaseRepository
            , IRepository<Core.Models.CaseCategory> CaseCategoryRepository
            , IRepository<Core.Models.CaseReply> CaseReplyRepository
            , IRepository<SystemValue> systemValueRepository, IApiLogService apiLogService) : base(loggerFactory, config)
        {
            _logger = loggerFactory.CreateLogger<ExternalApiController>();
            _memberService = memberService;
            _CaseRepository = CaseRepository;
            _CaseCategoryRepository = CaseCategoryRepository;
            _CaseReplyRepository = CaseReplyRepository;
            _apiLogService = apiLogService;
        }


        #region API-42
        public class GetExtenalAPI42 : Callable
        {
            /// <summary>
            /// 呼叫所需參數
            /// </summary>
            public class InputData
            {
                #region properties
                public string? CsNo { get; set; }
                public int NoticeType { get; set; }
                public long ReplyId { get; set; }
                public DateTime NoticeTime { get; set; }
                public int CsType { get; set; }
                public string? CsName { get; set; }
                public string? RelatedOrderNo { get; set; }
                public string? Content { get; set; }
                public string? MilitaryNumber { get; set; }
                public string? PhoneNumber { get; set; }
                public string? Nickname { get; set; }
                #endregion
            }

            /// <summary>
            /// 回應參數物件
            /// </summary>
            public class OutputData
            {
                #region properties
                public int ResponseCode { get; set; }

                #endregion
            }

            public InputData Input { get; set; } = new InputData();
            public OutputData Output { get; set; } = new OutputData();

            /// <summary>
            /// 呼叫外部平台API的URI
            /// </summary>
            /// <returns>URI</returns>
            protected override string GetURI()
            {
                return SimplConstants.ERP_API_42;
            }

            protected override object GetInput()
            {
                return Input;
            }

            /// <summary>
            /// 若有需要特別轉換，可Override SetOutput方法 
            /// </summary>
            /// <param name="externalApi"></param>
            /// <param name="json"></param>
            protected override void SetOutput(CallExternalApi externalApi, string json)
            {
                Output = JsonConvert.DeserializeObject<OutputData>(json);
            }
        }

        public GetExtenalAPI42 GetAPI42(string apiKey, string secret, GetEcCustomerNoticeViewModel form)
        {

            string execDesc = "呼叫外部API[EC平台]客服案件更新通知";
            _logger.LogInformation($"{execDesc}開始；參數:{JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
            GetExtenalAPI42 o = new GetExtenalAPI42();
            try
            {
                ApiLog apiLog = new ApiLog();
                apiLog.ApiId = 42;
                apiLog.RequestIp = "127.0.0.1";
                apiLog.RequestTime = DateTime.Now;
                apiLog.RequestMethod = "Post";
                apiLog.RequestHeader = "";
                apiLog.RequestBody = JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                apiLog.RequestSystem = 1;

                if (string.IsNullOrEmpty(form.ApiToken))
                {
                    //message = "找不到使用者。";
                    //o.Output.ResponseCode = 991;
                    return o;
                }
                var u = _memberService.GetUser(form.ApiToken);

                if (u.User == null)
                {
                    //message = "找不到使用者。";                    
                    //o.Output.ResponseCode = 991;
                    return o;
                }

                if (string.IsNullOrEmpty(form.CsNo) || form.NoticeType <= 0 || form.ReplyId <= 0)
                {
                    //o.Output.ResponseCode = 701;
                    return o;
                }
                else
                {
                    o.Input.CsNo = form.CsNo;
                    o.Input.NoticeType = form.NoticeType;
                    o.Input.ReplyId = form.ReplyId;
                    var CaseQuery = _CaseRepository.Query().Where(x => x.CsNo == form.CsNo).FirstOrDefault();
                    if (CaseQuery != null)
                    {
                        switch (form.NoticeType)
                        {
                            case 1:
                            case 2:
                                var CaseReplyQuery = _CaseReplyRepository.Query().Where(x => x.CS_CId == CaseQuery.Id && x.Role == 1 && x.Id == form.ReplyId).FirstOrDefault();
                                if (CaseReplyQuery != null)
                                {
                                    o.Input.NoticeTime = Convert.ToDateTime(CaseReplyQuery.CreatedOn);
                                    o.Input.Content = CaseReplyQuery.Content;
                                }
                                else
                                {
                                    //o.Output.ResponseCode = 701;
                                    return o;
                                }
                                break;
                            case 3:
                                o.Input.NoticeTime = Convert.ToDateTime(CaseQuery.ClosedOn);
                                o.Input.Content = "";
                                break;
                        }

                        var CaseCategoryQuery = _CaseCategoryRepository.Query().Where(x => x.Id == CaseQuery.CS_CCId).FirstOrDefault();
                        if (CaseCategoryQuery != null)
                        {
                            o.Input.CsType = CaseCategoryQuery.CsType;
                            o.Input.CsName = CaseCategoryQuery.Name;
                        }
                        else
                        {
                            //o.Output.ResponseCode = 701;
                            return o;
                        }
                        o.Input.RelatedOrderNo = CaseQuery.RelatedOrderNo;
                        o.Input.MilitaryNumber = u.User.MilitaryNumber != null ? u.User.MilitaryNumber : "";
                        string PhoneNumber = EncryptionTool.EncryptWithPlatformAuth(apiKey, secret, u.User.PhoneNumber);
                        o.Input.PhoneNumber = PhoneNumber;
                        o.Input.Nickname = u.User.Nickname != null ? u.User.Nickname : "";
                        //o.Output.ResponseCode = 200;
                    }
                    else
                    {
                        //o.Output.ResponseCode = 701;
                    }
                }
                _logger.LogInformation($"{execDesc}請求，參數:{JsonConvert.SerializeObject(o.Input, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
                Call(apiKey, secret, o);
                _logger.LogInformation($"{execDesc}回應，參數:{JsonConvert.SerializeObject(o.Output, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
                apiLog.ResponseHeader = "";
                apiLog.ResponseStatusCode = o.Output?.ResponseCode.ToString();
                apiLog.ResponseBody = o.Output == null ? "" : JsonConvert.SerializeObject(o.Output, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                apiLog.ResponseSystem = 2;
                apiLog.ResponseIp = "";
                apiLog.ResponseTime = DateTime.Now;

                if (o.Output != null)
                {
                    if (o.Output.ResponseCode == 702)
                    {
                        apiLog.ErrorMessages = "資料重複傳送-相同[EC平台銷售訂單]付款資訊重複傳送";
                    }
                    if (o.Output.ResponseCode == 991)
                    {
                        apiLog.ErrorMessages = "系統錯誤-授權碼認證失敗";
                    }
                    if (o.Output.ResponseCode == 992)
                    {
                        apiLog.ErrorMessages = "系統錯誤-非合法來源IP";
                    }
                    if (o.Output.ResponseCode == 993)
                    {
                        apiLog.ErrorMessages = "系統錯誤-資料庫無回應";
                    }
                    if (o.Output.ResponseCode == 994)
                    {
                        apiLog.ErrorMessages = "Request欄位未依照格式(不允許重複的欄位值重複 or 必傳欄位未傳 or 必填欄位為空或欄位值在定義範圍以外";
                    }
                }
                else
                {
                    apiLog.ErrorMessages = "Response為null";
                }

                _apiLogService.SaveApiLog(apiLog);

                return o;
            }
            catch (Exception e)
            {
                _logger.LogError(e, "呼叫外部API[EC平台]客服案件更新通知發生錯誤");
                //o.Output.ResponseCode = 993;
                return o;
            }
        }
        #endregion



        #region 測試用方法
        public GetExtenalAPI42 TestApi42(GetEcCustomerNoticeViewModel form)
        {
            GetExtenalAPI42 api42 = GetAPI42(SimplConstants.EC_API_KEY, SimplConstants.EC_SECRET, form);
            return api42;
        }
        #endregion
    }
}
