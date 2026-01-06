using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Request.Campaign
{
    public class GetCampaignsRequest
    {
        public string userid { get; set; }
        public string campaignName { get; set; }
    }

    public class GetCampaignsV1Request
    {
        public string userid { get; set; }
        public string phoneNumberId { get; set; }
    }
}
