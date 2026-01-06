using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Request.Campaign
{
    public class EditCampaignRequest
    {
        public string campaignId { get; set; }
        public string userid { get; set; }
        public string campaignName { get; set; }
        public string startTime { get; set; }
        public string endTime { get; set; }
        public string interval { get; set; }
        public string channel { get; set; }
        public List<CampaignMember> members { get; set; }
        public List<string> headerParams { get; set; }
        public List<string> bodyParams { get; set; }
        public string template { get; set; }
        public string status { get; set; }
    }
}
