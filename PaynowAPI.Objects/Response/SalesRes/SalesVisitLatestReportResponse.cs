using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.SalesRes
{

    public class SalesVisitLatestReportResponse
    {
        public string status { get; set; }
        public string msg { get; set; }
        public List<SalesVisitLatestReportItem> data { get; set; }
    }
    public class SalesVisitLatestReportItem
    {
        // dsr_date             state           zone_name    prospect_business_name  contact_person_name  contact_person_mobile   latitude  longitude
        [Key]
        public string dsr_date { get; set; }
        public string state { get; set; }
        public string zone_name { get; set; }
        public string prospect_business_name { get; set; }
        public string contact_person_name { get; set; }
        public string contact_person_mobile { get; set; }
        public string latitude { get; set; }
        public string longitude { get; set; }


    }
}
