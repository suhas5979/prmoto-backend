using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Request.Campaign
{
    public class GetCampaignAnalyticsByIdRequest
    {
        public string userid { get; set; }
        public string secret { get; set; }
        public string metaTemplateId { get; set; }
    }
}
