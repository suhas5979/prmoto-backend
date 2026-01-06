using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Request.Whatsapp
{
    public class UploadMediaRequest
    {
        public string userid { get; set; }
        public string mediaType { get; set; }
        public string mediaData { get; set; }
    }

    public class UploadMediaToStorageRequest
    {
        public string userid { get; set; }
        public string type { get; set; }
        public string media_data { get; set; }
    }
}
