using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.Template
{
    public class GetLibraryTemplatesSPResponse
    {
        [Key]
        public string id { get; set; }
        public string template_body { get; set; }
        public string template_image { get; set; }
        public string template_type { get; set; }        
        public string language { get; set; }
        public string created_on { get; set; }
        public string status { get; set; }
    }
}
