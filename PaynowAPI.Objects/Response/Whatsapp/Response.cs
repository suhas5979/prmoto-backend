using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace PaynowAPI.Objects.Response.Whatsapp
{
    public class Response
    {
        [JsonPropertyName("ResponseCode")]
        public string ResponseCode { get; set; }
        [JsonPropertyName("ResponseMessage")]
        public string ResponseMessage { get; set; }
        [JsonPropertyName("Data")]
        public object Data { get; set; }
    }
}
