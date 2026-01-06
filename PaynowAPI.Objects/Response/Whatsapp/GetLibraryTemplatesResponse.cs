using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.Whatsapp
{
    public class GetLibraryTemplatesResponse
    {
        [Key]
        public string id { get; set; }
        public string message { get; set; }
        public string status { get; set; }
        public string event_type { get; set; }
        public string template_type { get; set; }
    }


    public class SaveTemplateSPResponse
    {
        [Key]
        public string Id { get; set; }
        public string Message { get; set; }
        public string Extra { get; set; }
    }


}
