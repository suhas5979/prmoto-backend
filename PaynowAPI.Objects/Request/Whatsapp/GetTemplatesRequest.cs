using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Request.Whatsapp
{
    public class GetTemplatesRequest
    {
        public string userid { get; set; }
        public string secret { get; set; }
    }

    public class GetTemplatesV1Request
    {
        public string userid { get; set; }
        public string phoneNumberId { get; set; }
    }

}
