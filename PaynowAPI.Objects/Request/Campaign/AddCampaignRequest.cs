using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Request.Campaign
{
    public class AddCampaignRequest
    {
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
        public string language_code { get; set; }
        public string templateMetaId { get; set; }
        public string purpose { get; set; }
        public string instant { get; set; }
    }

    public class CreateCampaignRequest
    {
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
        public string template_category{ get; set; }
        public string language_code { get; set; }
        public string templateMetaId { get; set; }
        public string purpose { get; set; }
        public string instant { get; set; }
    }



    public class CampaignMember
    {
        public string member_id { get; set; }
        public string name { get; set; }
        public string mobile { get; set; }
    }
}
