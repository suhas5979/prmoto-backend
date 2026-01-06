using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.Admin
{
    public class GetAllClientListResponse
    {
    }

    public class GetAllClientListSPResponse
    {
        [Key]
        public string id { get; set; }
        public string us_code { get; set; }
        public string us_loginid { get; set; }
        public string us_email { get; set; }
        public string us_name { get; set; }
        public string us_status { get; set; }
        public string us_last_login { get; set; }
        public string organization_name { get; set; }
        public string qr_code { get; set; }
        public string deep_link { get; set; }
        public string balance { get; set; }
        public string totalCampaigns { get; set; }
        public string totalTemplates { get; set; }

    }
}
