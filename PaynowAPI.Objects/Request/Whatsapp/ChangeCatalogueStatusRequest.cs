using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Request.Whatsapp
{
    public class ChangeCatalogueStatusRequest
    {
        public string userid { get; set; }
        public string secret { get; set; }
        public string status { get; set; }
    }
}
