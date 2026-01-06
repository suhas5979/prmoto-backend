using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Request.Campaign
{
    public class GetCampaignAnalyticsRequest
    {
        public string userid { get; set; }
        public string campaignId { get; set; }
        public string interval { get; set; }
    }
}
