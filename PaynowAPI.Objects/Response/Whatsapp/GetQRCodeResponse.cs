using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Response.Whatsapp
{
    class GetQRCodeResponse
    {
    }
    public class GetQRCodeAPIResponse
    {
        public string code { get; set; }
        public string prefilled_message { get; set; }
        public string deep_link_url { get; set; }
        public string qr_image_url { get; set; }
    }
}
