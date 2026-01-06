using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Request.Whatsapp
{
    public class SendVideoRequest
    {
        public string userid { get; set; }
        public string mobile { get; set; }
        public string mediaData { get; set; }
        public string caption { get; set; }
    }

    public class SendMediaRequest
    {
        public string userid { get; set; }
        public string mobile { get; set; }
        public string mediaData { get; set; }
        public string mediaType { get; set; }
        public string message { get; set; }
    }

    public class SendMediaFromLibraryRequest
    {
        public string userid { get; set; }
        public string mobile { get; set; }
        public string mediaId { get; set; }
        public string message { get; set; }
    }

    public class GetUploadedMediaRequest
    {
        public string userid { get; set; }
        public string offset { get; set; }
        public string page { get; set; }

    }

    public class GetUploadedMediaDetailsRequest
    {
        public string userid { get; set; }
        public string mediaId { get; set; }

    }

    public class SendMediaMetaRequest
    {
        public string messaging_product { get; set; }
        public string recipient_type { get; set; }
        public string to { get; set; }
        public string type { get; set; }
        public SendVideoMeta video { get; set; }
        public SendDocumentMeta document { get; set; }
        public SendImageMeta image { get; set; }
    }

    public class SendImageMeta
    {
        public string link { get; set; }
        public string caption { get; set; }
    }

    public class SendVideoMeta
    {
        public string id { get; set; }
        public string caption { get; set; }
    }


    public class SendDocumentMeta
    {
        public string filename { get; set; }
        public string link { get; set; }
    }

}
