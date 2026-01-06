using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Request.Whatsapp
{
    public class GetTemplateDetailsRequest
    {
        public string userid { get; set; }
        public string secret { get; set; }
        public string templateId { get; set; }
    }
}
