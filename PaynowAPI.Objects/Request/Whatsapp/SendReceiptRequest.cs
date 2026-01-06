using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Request.Whatsapp
{
    public class SendReceiptRequest
    {
        public string userid { get; set; }
        public string secret { get; set; }
        public string order_id { get; set; }
        public string image_data { get; set; }
        public string type { get; set; }
    }

    public class UploadReceiptRequest
    {
        public string userid { get; set; }
        public string order_id { get; set; }
        public string image_data { get; set; }
        public string type { get; set; }
    }
}
