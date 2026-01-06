using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.LeadManagement
{
    public class GetCampaignLeadsResponse
    {
    }

    public class GetCampaignLeadsSPResponse
    {
        // contact       status     indate               contact_name  response        template_name
        [Key]
        public string id { get; set; }
        public string contact { get; set; }
        public string status { get; set; }
        public string indate { get; set; }
        public string contact_name { get; set; }
        public string response { get; set; }
        public string template_name { get; set; }
    }
}
