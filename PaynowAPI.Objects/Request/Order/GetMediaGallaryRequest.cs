using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Request.Order
{
    public class GetMediaGallaryRequest
    {
        public string userid { get; set; }
        public string directory { get; set; }
    }

    public class GetOrderReceiptDetailsRequest
    {
        public string orderid { get; set; }
        public string platform { get; set; }
    }

    public class InsertImageGalleryRequest
    {
        public string userId { get; set; }
        public string fileName { get; set; }
        public string fileCode { get; set; }
        public string parentId { get; set; }
        public string fileUrl { get; set; }
        public string fileType { get; set; }
    }



    public class UpdateImageGalleryRequest
    {
        public string userId { get; set; }
        public string fileCode { get; set; }
    }
}
