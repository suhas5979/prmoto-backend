using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.Template
{
    class GetTemplateAnalyticsResponse
    {
    }

    public class GetTemplateAnalyticsItemResponse
    {
        [Key]
        public string approved { get; set; }
        public string pending { get; set; }
        public string rejected { get; set; }
        public string total { get; set; }
        public string lastTemplate { get; set; }
    }
}
