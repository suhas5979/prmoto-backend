using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Request.Campaign
{
    public class ChangeCampaignStatusRequest
    {
        public string userid { get; set; }
        public string secret { get; set; }
        public string campaignId { get; set; }
        public string status { get; set; }
    }
}
