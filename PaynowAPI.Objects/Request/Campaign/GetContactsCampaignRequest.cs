using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Request.Campaign
{
    public class GetContactsCampaignRequest
    {
        public string userid { get; set; }
    }

    public class GetContactsCampaignV1Request
    {
        public string userid { get; set; }
        public string pageIndex { get; set; }
        public string recordPerPage { get; set; }
    }

    public class GetCampaignAnalyticsV11Request
    {
        public string userid { get; set; }
        public string interval { get; set; }
    }
}
