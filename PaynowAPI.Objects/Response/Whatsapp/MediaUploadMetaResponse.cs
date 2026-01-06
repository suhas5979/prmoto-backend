using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Response.Whatsapp
{
    public class MediaUploadMetaResponse
    {
        public string id { get; set; }
    }

    public class MediaUploadToStorageResponse
    {
        public string responseCode { get; set; }
        public string responseMessage { get; set; }
        public string mediaName { get; set; }
        public string mediaUrl { get; set; }
        public List<object> errors { get; set; }
    }
}
