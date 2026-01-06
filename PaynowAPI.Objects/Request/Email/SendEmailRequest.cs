using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Request.Email
{
    public class SendEmailRequest
    {
        public string email { get; set; }
        public string to { get; set; }
        public string subject { get; set; }
        public string body { get; set; }
    }
}
