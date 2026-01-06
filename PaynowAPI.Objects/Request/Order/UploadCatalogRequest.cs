using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Request.Order
{
    public class UploadCatalogRequest
    {
        public string catalogueUrl { get; set; }
        public string userid { get; set; }
        public string secret { get; set; }
        public string catalogueId { get; set; }
        public string catalogueName { get; set; }
    }
}
