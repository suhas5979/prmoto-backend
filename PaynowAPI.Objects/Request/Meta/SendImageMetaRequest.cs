using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Request.Meta
{
    public class SendImageMetaRequest
    {
        public string messaging_product { get; set; }
        public string recipient_type { get; set; }
        public string to { get; set; }
        public string type { get; set; }
        public SendImageMetaImage image { get; set; }
    }

    public class SendImageMetaImage
    {
        public string link { get; set; }
        public string caption { get; set; }
    }
}
