using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Request.Admin
{
    public class AllClientsCatalogueOrdersRequest
    {
        public string adminId { get; set; }
        public string userid { get; set; }
        public List<string> statuses { get; set; }
        public string fromdate { get; set; }
        public string todate { get; set; }
        public string latitude { get; set; }
        public string longitude { get; set; }
    }
}
