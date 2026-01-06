using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Response.Email
{
    public class SendEmailResponse
    {
        public string ResponseCode { get; set; }
        public string ResponseMessage { get; set; }
        public object Response { get; set; }
    }

    public class SendEmailResponse2
    {
        public string ResponseCode { get; set; }
        public string ResponseMessage { get; set; }
        public object Data { get; set; }
    }
}
