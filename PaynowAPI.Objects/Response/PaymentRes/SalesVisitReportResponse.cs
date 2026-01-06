using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.PaymentRes
{
    public class SalesVisitReportResponse
    {

        public string status { get; set; }
        public string msg { get; set; }
        public List<SalesVisitReportItem> data { get; set; }

    }
    public class SalesVisitReportItem
    {
        [Key]
        public string pk_sales_visit_id { get; set; }
        public string fk_user_id { get; set; }
        public string dsr_date { get; set; }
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
        public string user_name { get; set; }
        public string user_code { get; set; }
        public string user_mobile { get; set; }

    }
}
