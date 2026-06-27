using System.Collections.Generic;
using Newtonsoft.Json;

namespace SimplCommerce.Module.Orders.Areas.Orders.ViewModels
{
    #region LinePayApiRequest Model

    public class LinePayApiRequestForm
    {
        [JsonProperty("amount")]
        public long Amount { get; set; } = 0;

        [JsonProperty("currency")]
        public string Currency { get; set; } = "TWD";

        [JsonProperty("orderId")]
        public string OrderId { get; set; } = string.Empty;

        [JsonProperty("packages")]
        public IEnumerable<LinePayPackage> Packages { get; set; } = new List<LinePayPackage>();

        [JsonProperty("redirectUrls")]
        public RedirectUrls RedirectUrls { get; set; } = new RedirectUrls();
    }

    public class LinePayPackage
    {
        [JsonProperty("id")]
        public string Id { get; set; } = string.Empty;

        [JsonProperty("amount")]
        public long Amount { get; set; } = 0;

        [JsonProperty("name")]
        public string Name { get; set; } = string.Empty;

        [JsonProperty("products")]
        public IEnumerable<LinePayProduct> Products { get; set; } = new List<LinePayProduct>();
    }

    public class LinePayProduct
    {
        [JsonProperty("id")]
        public string Id { get; set; } = string.Empty;

        [JsonProperty("name")]
        public string Name { get; set; } = string.Empty;

        [JsonProperty("quantity")]
        public int Quantity { get; set; } = 0;

        [JsonProperty("price")]
        public long Price { get; set; } = 0;
    }

    public class RedirectUrls
    {
        [JsonProperty("confirmUrl")]
        public string ConfirmUrl { get; set; } = string.Empty;

        [JsonProperty("cancelUrl")]
        public string CancelUrl { get; set; } = string.Empty;
    }

    #endregion LinePayApiRequest Model

    #region LinePayApiResponse Model

    public class LinePayApiResponse
    {
        [JsonProperty("returnCode")]
        public string ReturnCode { get; set; }

        [JsonProperty("returnMessage")]
        public string ReturnMessage { get; set; }

        [JsonProperty("info")]
        public LinePayInfo Info { get; set; }
    }

    public class LinePayInfo
    {
        [JsonProperty("paymentUrl")]
        public LinePayPaymentUrl PaymentUrl { get; set; }

        [JsonProperty("transactionId")]
        public long TransactionId { get; set; }

        [JsonProperty("paymentAccessToken")]
        public string PaymentAccessToken { get; set; }
    }

    public class LinePayPaymentUrl
    {
        [JsonProperty("web")]
        public string Web { get; set; }

        [JsonProperty("app")]
        public string App { get; set; }
    }

    #endregion LinePayApiResponse Model
}
