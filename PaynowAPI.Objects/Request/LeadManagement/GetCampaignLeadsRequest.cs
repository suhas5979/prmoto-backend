using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Request.LeadManagement
{
    public class GetCampaignLeadsRequest
    {
        public string userid { get; set; }
        public string campaignId { get; set; }
        public List<string> status { get; set; }
    }
}
