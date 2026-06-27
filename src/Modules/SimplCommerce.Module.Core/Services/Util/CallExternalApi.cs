using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Reflection.Metadata;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.CodeAnalysis;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;

namespace SimplCommerce.Module.Core.Services.Util
{
    public class CallExternalApi
    {
        #region Inner Classes
        public class Settings
        {
            private string _UrlPrefix = "https://test1.ppcm.moj/ppcmn/RFID/RFIDWS";

            private int _TimeOutSec = 100;

            public string UrlPrefix
            {
                get => _UrlPrefix;
                set
                {
                    string s = value;
                    if (s.EndsWith("/"))
                    {
                        s = s.TrimEnd('/');
                    }
                    _UrlPrefix = s;
                }
            }

            public int TimeOutSec
            {
                get => _TimeOutSec;
                set
                {
                    _TimeOutSec = value;
                }
            }
        }
        #endregion

        private static readonly HttpClient hc = new HttpClient();
        public Settings settings { get; private set; }
        public string Token { get; internal set; }
        public DateTime LastGetTokenTime { get; internal set; }

        public CallExternalApi(Settings settings)
        {
            this.settings = settings;
        }

        public void Call(Callable callable)
        {
            try
            {
                string url = $"{settings.UrlPrefix}{callable.GetURI()}";
                //System.Diagnostics.Debug.WriteLine($"--- url: {url}");
                StringContent sc = callable.GetRequestBody();
                HttpRequestMessage req = new HttpRequestMessage(HttpMethod.Post, url);
                req.Headers.Accept.Clear();
                req.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                //if (callable.IsUseToken() && !string.IsNullOrEmpty(Token))
                //{
                //    req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", Token);
                //}
                req.Content = sc;
                //hc.Timeout = TimeSpan.FromSeconds(settings.TimeOutSec);

                HttpResponseMessage resp = hc.SendAsync(req).Result;

                if (resp.IsSuccessStatusCode)
                {
                    string json = resp.Content.ReadAsStringAsync().Result;
                    //System.Diagnostics.Debug.WriteLine($"--- json: {json}");
                    callable.SetOutput(this, json);
                }
            }
            catch (Exception e)
            {
                System.Diagnostics.Debug.WriteLine(e);
            }
        }
    }

    /// <summary>
    /// 產生 Token介面
    /// </summary>
    public class GetToken : Callable
    {
        public class InputData
        {
            #region properties
            [JsonProperty("ApiKey")]
            public string ApiKey { get; set; }

            [JsonProperty("Secret")]
            public string Secret { get; set; }
            #endregion
        }

        public class OutputData
        {
            #region properties
            [JsonProperty("ResponseCode")]
            public int ResponseCode { get; set; }

            [JsonProperty("ResponseMsg")]
            public string ResponseMsg { get; set; }

            [JsonProperty("Authorization")]
            public string Authorization { get; set; }

            [JsonProperty("AuthorizationExpiresTime")]
            public DateTime AuthorizationExpiresTime { get; set; }
            #endregion
        }

        public InputData Input { get; set; } = new InputData();
        public OutputData Output { get; private set; }

        protected internal override string GetURI()
        {
            return "/exapi/get-authorization";
        }

        protected internal override object GetInput()
        {
            return Input;
        }

        protected internal override bool IsUseToken()
        {
            return false;
        }

        protected internal override void SetOutput(CallExternalApi callExternalApi, string json)
        {
            Output = JsonConvert.DeserializeObject<OutputData>(json);

            if (Output.ResponseCode == 200)
            {
                callExternalApi.Token = Output.Authorization;
                callExternalApi.LastGetTokenTime = Output.AuthorizationExpiresTime;
            }
        }
    }

    /// <summary>
    /// 呼叫外部平台API範例
    /// </summary>
    public class GetExtenalExample : Callable
    {
        /// <summary>
        /// 呼叫所需參數
        /// </summary>
        public class InputData
        {
            #region properties
            public string ParameterA { get; set; } = "";
            #endregion
        }

        /// <summary>
        /// 回應參數物件
        /// </summary>
        public class OutputData
        {
            #region properties
            public int ResponseCode { get; set; }

            public string ResponseMsg { get; set; }

            public List<OutputDataItem> ItemList { get; set; } = new List<OutputDataItem>();
            #endregion
        }

        /// <summary>
        /// 若回應有物件列表，可宣告其他物件來承接
        /// </summary>
        public class OutputDataItem
        {
            public string ItemParameterA { get; set; }
            public string ItemParameterB { get; set; }
        }

        public InputData Input { get; set; } = new InputData();
        public OutputData Output { get; private set; }

        /// <summary>
        /// 呼叫外部平台API的URI
        /// </summary>
        /// <returns>URI</returns>
        protected internal override string GetURI()
        {
            return "/exapi/get-pos-sale-order-permission";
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
            foreach (var item in Output.ItemList)
            {
                //TODO
            }
        }
    }

    #region 共用方法
    public abstract class Callable
    {
        abstract protected internal string GetURI();
        abstract protected internal object GetInput();
        abstract protected internal void SetOutput(CallExternalApi callExternalApi, string json);
        
        protected internal virtual bool IsUseToken()
        {
            return true;
        }

        protected internal StringContent GetRequestBody()
        {
            return new StringContent(JsonConvert.SerializeObject(GetInput()), Encoding.UTF8, "application/json");
        }
    }
    #endregion
}
