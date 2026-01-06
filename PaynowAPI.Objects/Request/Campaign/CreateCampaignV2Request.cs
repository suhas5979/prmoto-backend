using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Request.Campaign
{
    public class CreateCampaignV2Request
    {
        public string userid { get; set; }
        public string campaignName { get; set; }
        public string startTime { get; set; }
        public string endTime { get; set; }
        public string interval { get; set; }
        public string channel { get; set; }
        public string excelUrl { get; set; }
        public string mediaUrl { get; set; }
        public string templateFormat { get; set; }
        public string phoneNumberId { get; set; }
        public string template { get; set; }
        public string template_category { get; set; }
        public string language_code { get; set; }
        public string templateMetaId { get; set; }
        public string purpose { get; set; }
        public string instant { get; set; }
    }

    public class GetCampaignAnalyticsV1Request
    {
        public string userid { get; set; }
        public string campaignId { get; set; }
    }


}
