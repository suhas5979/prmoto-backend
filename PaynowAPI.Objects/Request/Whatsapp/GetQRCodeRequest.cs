using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Request.Whatsapp
{
    public class GetQRCodeRequest
    {
        public string userid { get; set; }
        public string secret { get; set; }
        public string message { get; set; }
    }

    public class GetQRCodeAPIRequest
    {
        public string prefilled_message { get; set; }
        public string generate_qr_image { get; set; }
    }


}
