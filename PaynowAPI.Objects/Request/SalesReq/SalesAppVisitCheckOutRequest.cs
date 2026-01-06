using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Request.SalesReq
{

    public class SalesAppVisitCheckOutRequest
    {
        public string userid { get; set; }
        public string state { get; set; }
        public string zone_name { get; set; }
        public string prospect_business_name { get; set; }
        public string contact_person_name { get; set; }
        public string contact_person_mobile { get; set; }
        public string business_nature { get; set; }
        public string prospect_status { get; set; }
        public string email_id { get; set; }
        public string present_business_nature { get; set; }
        public string mbnk_interested { get; set; }
        public string mbnk_interested_prospect { get; set; }
        public string upfront_payment_due { get; set; }
        public string lead_follow_update { get; set; }
        public string remarks { get; set; }
        public string prospect_outlet_pic { get; set; }
        public string mbnk_demo { get; set; }
        public string latitude { get; set; }
        public string longitude { get; set; }

    }
}
