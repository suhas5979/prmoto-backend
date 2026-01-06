using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Response.Whatsapp
{
    class FlowDataResponse
    {
    }
    public class ResponseJson {
        [JsonProperty("question1RadioButtons")]
        public string Question1RadioButtons { get; set; }

        [JsonProperty("question2RadioButtons")] 
        public string Question2RadioButtons { get; set; }

        [JsonProperty("question3RadioButtons")] 
        public string Question3RadioButtons { get; set; }

        [JsonProperty("flow_token")] 
        public string FlowToken { get; set; } 
    }
}
