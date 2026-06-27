using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using SimplCommerce.Infrastructure.Data;
using SimplCommerce.Module.Core.Areas.Core.Controllers;
using SimplCommerce.Module.Core.Areas.Core.ViewModels;
using SimplCommerce.Module.Core.Models;
using SimplCommerce.Module.Core.Services.Util;
using SimplCommerce.Module.Member.Models;
using SimplCommerce.Module.Orders.Models;

namespace SimplCommerce.Module.Core.Services
{
    public class EcSaleOrderService : ERPApiService, IEcSaleOrderService
    {
        
        private readonly ILogger _logger;
        private readonly IApiLogService _apiLogService;

        public EcSaleOrderService(ILoggerFactory loggerFactory, IConfiguration config, IApiLogService apiLogService) : base(loggerFactory, config)
        {
            _logger = loggerFactory.CreateLogger<ExternalApiController>();
            _apiLogService = apiLogService;
        }


        #region API-16
        public class GetExtenalAPI16 : Callable
        {
            /// <summary>
            /// 呼叫所需參數
            /// </summary>
            public class InputData
            {
                #region properties
                public string EcOrderNo { get; set; }

                public DateTimeOffset OrderTime { get; set; }

                public int OrderType { get; set; }

                public string MeasurementsStoreNo { get; set; }
                public DateTime? ReservationTime { get; set; }

                //public DateTime? MeasurementsTime { get; set; }

                public string OrderNote { get; set; }

                public decimal TotalPayment { get; set; }

                public decimal TotalMilitaryPoints { get; set; }

                public decimal TotalProductAmount { get; set; }

                public decimal ShippingFeeOriginalPrice { get; set; }

                public decimal ShippingFeeDiscountPrice { get; set; }

                public decimal ShippingFee { get; set; }

                public int? PaymentMethod { get; set; }

                public DateTime? PaymentTime { get; set; }

                public string CreditCardInstallmentTerm { get; set; }

                public string CreditCardFirst6Digits { get; set; }

                public string CreditCardLast4Digits { get; set; }

                public string CreditCardInstitution { get; set; }

                public string InvoiceNo { get; set; }

                public decimal? InvoiceAmount { get; set; }

                public int? InvoiceType { get; set; }

                public DateTime? InvoiceTime { get; set; }

                public string InvoiceUniformNumbers { get; set; }

                public string InvoiceTitle { get; set; }

                public string InvoiceMobileCarrierNumber { get; set; }

                public string InvoiceDonate { get; set; }

                public string MilitaryNumber { get; set; }
                public string Nickname { get; set; }

                public int ShippingMethod { get; set; }

                public string StoreNo { get; set; }

                public string ReceiverName { get; set; }

                public string ReceiverMobile { get; set; }

                public string ReceiverAddress { get; set; }

                public bool? ReceiverAddressIsElevator { get; set; }

                public List<EcSaleOrderProductDetail> EcOrderProductDetailList { get; set; }

                public DateTime? PreOrderShippingDate { get; set; }

                public decimal TotalDiscountPrice { get; set; }

                public int TotalBonus { get; set; }

                public decimal TotalBonusDiscountPrice { get; set; }

                public decimal TotalVoucherDiscountPrice {  get; set; }

                //public string CustomerOrderNote { get; set; }

                //public Object MeasurementsData { get; set; }
                #endregion
            }

            /// <summary>
            /// 回應參數物件
            /// </summary>
            public class OutputData
            {
                #region properties
                public int ResponseCode { get; set; }

                public string EcOrderNo { get; set; }
                #endregion
            }

            /// <summary>
            /// 若回應有物件列表，可宣告其他物件來承接
            /// </summary>
            //public class EcSaleOrderProductDetail
            //{
            //    public long OrderDetailNo { get; set; }

            //    public string ProductBarCode { get; set; }

            //    public string ProductName { get; set; }

            //    public decimal SalePrice { get; set; }

            //    public int SaleQuantity { get; set; }

            //    public decimal DetailTotalPrice { get; set; }

            //    public decimal DetailTotalPayment { get; set; }

            //    public decimal DetailTotalMilitaryPoints { get; set; }

            //    public string MeasurementsNote { get; set; }
            //}

            public InputData Input { get; set; } = new InputData();
            public OutputData Output { get; private set; }

            /// <summary>
            /// 呼叫外部平台API的URI
            /// </summary>
            /// <returns>URI</returns>
            protected internal override string GetURI()
            {
                return SimplConstants.ERP_API_16;
            }

            protected internal override object GetInput()
            {
                return Input;
            }

            /// <summary>
            /// 若有需要特別轉換，可Override SetOutput方法 example
            /// </summary>
            /// <param name="externalApi"></param>
            /// <param name="json"></param>
            protected internal override void SetOutput(CallExternalApi externalApi, string json)
            {
                Output = JsonConvert.DeserializeObject<OutputData>(json);
                //foreach (var item in Output.ItemList)
                //{
                //    //TODO
                //}
            }
        }

        public GetExtenalAPI16 GetAPI16(string apiKey, string secret, EcSaleOrderRequest req)
        {
            string execDesc = "呼叫外部API[[EC平台銷售訂單]成立]";
            _logger.LogInformation($"{execDesc}開始；參數:{JsonConvert.SerializeObject(req, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
            try
            {
                GetExtenalAPI16 o = new GetExtenalAPI16();
                o.Input.EcOrderNo = req.EcOrderNo;
                o.Input.OrderTime = req.OrderTime;
                o.Input.OrderType = req.OrderType;
                o.Input.MeasurementsStoreNo = req.MeasurementsStoreNo;
                o.Input.ReservationTime = req.ReservationTime;
                //o.Input.MeasurementsTime = req.MeasurementsTime;
                o.Input.OrderNote = req.OrderNote;
                o.Input.TotalPayment = req.TotalPayment;
                o.Input.TotalMilitaryPoints = req.TotalMilitaryPoints;
                o.Input.TotalProductAmount = req.TotalProductAmount;
                o.Input.ShippingFeeOriginalPrice = req.ShippingFeeOriginalPrice;
                o.Input.ShippingFeeDiscountPrice = req.ShippingFeeDiscountPrice;
                o.Input.ShippingFee = req.ShippingFee;
                o.Input.PaymentMethod = req.PaymentMethod;
                o.Input.PaymentTime = req.PaymentTime;
                o.Input.CreditCardInstallmentTerm = req.CreditCardInstallmentTerm;
                o.Input.CreditCardFirst6Digits = req.CreditCardFirst6Digits;
                o.Input.CreditCardLast4Digits = req.CreditCardLast4Digits;
                o.Input.CreditCardInstitution = req.CreditCardInstitution;
                o.Input.InvoiceNo = req.InvoiceNo;
                o.Input.InvoiceAmount = req.InvoiceAmount;
                o.Input.InvoiceType = req.InvoiceType;
                o.Input.InvoiceTime = req.InvoiceTime;
                o.Input.InvoiceUniformNumbers = req.InvoiceUniformNumbers;
                o.Input.InvoiceTitle = req.InvoiceTitle;
                o.Input.InvoiceMobileCarrierNumber = req.InvoiceMobileCarrierNumber;
                o.Input.InvoiceDonate = req.InvoiceDonate;
                o.Input.MilitaryNumber = req.MilitaryNumber;
                o.Input.Nickname = req.Nickname;
                o.Input.ShippingMethod = req.ShippingMethod;
                o.Input.StoreNo = req.StoreNo;
                o.Input.ReceiverName = req.ReceiverName;
                o.Input.ReceiverMobile = req.ReceiverMobile;
                o.Input.ReceiverAddress = req.ReceiverAddress;
                o.Input.ReceiverAddressIsElevator = req.ReceiverAddressIsElevator;
                o.Input.EcOrderProductDetailList = req.EcOrderProductDetailList;
                o.Input.PreOrderShippingDate = req.PreOrderShippingDate;
                o.Input.TotalBonus = req.TotalBonus;
                o.Input.TotalBonusDiscountPrice = req.TotalBonusDiscountPrice;
                o.Input.TotalDiscountPrice = req.TotalDiscountPrice;
                //o.Input.TotalVoucherDiscountPrice = req.TotalVoucherDiscountPrice;
                //o.Input.CustomerOrderNote = req.CustomerOrderNote;
                _logger.LogInformation($"{execDesc}:請求，參數: {JsonConvert.SerializeObject(o.Input, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");

                ApiLog apiLog = new ApiLog();
                apiLog.ApiId = 16;
                apiLog.RequestIp = "127.0.0.1";
                apiLog.RequestTime = DateTime.Now;
                apiLog.RequestMethod = "Post";
                apiLog.RequestHeader = "";
                apiLog.RequestBody = JsonConvert.SerializeObject(req, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                apiLog.RequestSystem = 1;

                int count = 1;
                bool success = false;
                Call(apiKey, secret, o, 120);
                //Task execTask = Task.Factory.StartNew(async () => {
                //    while (count < 5 && !success)
                //    {
                //        try
                //        {
                //            await Task.Run(() => Call(apiKey, secret, o, 120));
                //            if (o.Output != null)
                //            {
                //                if (o.Output.ResponseCode == 200 || o.Output.ResponseCode == 702)
                //                {
                //                    success = true;
                //                }
                //            }
                //            count++;
                //        }
                //        catch (Exception ex)
                //        {
                //            _logger.LogError(ex, "Create Order has exception");
                //            count++;
                //        }
                //    }
                //});

                _logger.LogInformation($"{execDesc}:回應，參數:{JsonConvert.SerializeObject(o.Output, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");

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
                        apiLog.ErrorMessages = "資料重複傳送-相同[EC平台銷售訂單]成立資訊重複傳送";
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
                //始終都沒收到回應的狀況
                //if (count == 5 && success == false) 
                //{
                //    if (o.Output != null)
                //    {
                //        o.Output.ResponseCode = 996;
                //        o.Output.EcOrderNo = req.EcOrderNo;
                //    }
                //}

                return o;
            }
            catch (Exception e)
            {
                _logger.LogError(e, "呼叫外部API發生錯誤");
                return null;
            }
        }
        #endregion
    }
}
