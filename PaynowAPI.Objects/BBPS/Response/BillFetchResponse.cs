using Newtonsoft.Json;
using PaynowAPI.Objects.BBPS.Request;
using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.BBPS.Response
{
    public  class BillFetchResponse
    {
        public class BillFetch
        {
            public string respCode { get; set; }
            public string status { get; set; }
            public Response response { get; set; }
        }

        public class Response
        {
            public int chId { get; set; }
            public string refId { get; set; }
            public string responseCode { get; set; }
            public string responseReason { get; set; }
            public string complianceReason { get; set; }
            public string complianceRespCd { get; set; }

            [JsonProperty(PropertyName = "billDetails")]
            //[JsonConverter(typeof(StringNullToNullConverter))]
            public Billdetails billDetails { get; set; }

            [JsonProperty(PropertyName = "billerResponse")]
            //[JsonConverter(typeof(StringNullToNullConverter))]
            public Billerresponse billerResponse { get; set; }
            public string additionalInfo { get; set; }
            public DateTime txnDateTime { get; set; }
            public bool cbs { get; set; }
            public bool citrus { get; set; }
        }

        public class Billerresponse
        {
            public string customerName { get; set; }
            public string amount { get; set; }
            public object[] billTags { get; set; }
        }
    }
}
