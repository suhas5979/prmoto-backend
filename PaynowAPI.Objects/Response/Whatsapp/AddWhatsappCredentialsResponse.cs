using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Response.Whatsapp
{
    public class AddWhatsappCredentialsResponse
    {
        public string Status { get; set; }
        public string Message { get; set; }
        public object Data { get; set; }

        public class AddWhatsappCredentialsSPResponse
        {
            public string Id { get; set; }
            public string Message { get; set; }
            public string Extra { get; set; }
        }
    }
}
