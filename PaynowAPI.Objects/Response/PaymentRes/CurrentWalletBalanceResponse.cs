
using Newtonsoft.Json;
using System.ComponentModel.DataAnnotations;

namespace PaynowAPI.Objects.Response.PaymentRes
{
    public class CurrentWalletBalanceResponse
    {
        [JsonProperty(PropertyName = "StatusCode")]
        public int StatusCode { get; set; }
        [JsonProperty(PropertyName = "Message")]
        public string Message { get; set; }
        [JsonProperty(PropertyName = "Transactions")]
        public CurrentWalletBalanceItem2 Transactions { get; set; }
    }
    public class CurrentWalletBalanceItem
    {
        [Key]
        public string Id { get; set; }
        public string Message { get; set; }
        public float wl_balance { get; set; }
    }

    public class CurrentWalletBalanceItem2
    {
        [JsonProperty(PropertyName = "MainBalance")]
        public float MainBalance { get; set; }
    }
}
