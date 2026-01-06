using Newtonsoft.Json;
using PaynowAPI.Objects.Request.Campaign;
using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Response.Campaign
{
    public class GetCampignsResponse
    {
    }

    public class GetCampignsItem
    {
        public string id { get; set; }
        public string userid { get; set; }
        public string campaign_name { get; set; }
        public string campaign_alias { get; set; }
        public string campaign_start { get; set; }
        public string campaign_end { get; set; }
        public string campaign_interval { get; set; }
        public string channel { get; set; }
        public string members { get; set; }
        public string template_id { get; set; }
        public string indate { get; set; }
        public string status { get; set; }
        public string update { get; set; }
        public string header_params { get; set; }
        public string body_params { get; set; }
        public string language_code { get; set; }
        public string template_meta_id { get; set; }
        public string purpose { get; set; }
        public string submission { get; set; }
        public string template_category { get; set; }
        public string estimatedCost { get; set; }

        public GetCampignsItem2 toCampaignResponse()
        {
            return new GetCampignsItem2
            {
                campaign_start = this.campaign_start,
                campaign_name = this.campaign_name,
                campaign_interval = this.campaign_interval,
                campaign_end = this.campaign_end,
                campaign_alias = this.campaign_alias,
                channel = this.channel,
                id = this.id,
                indate = this.indate,
                members = JsonConvert.DeserializeObject<List<CampaignMember>>(this.members),
                headerParams = JsonConvert.DeserializeObject<List<string>>(this.header_params),
                bodyParams = JsonConvert.DeserializeObject<List<string>>(this.body_params),
                status = this.status,
                template_id = this.template_id,
                update = this.update,
                userid = this.userid,
                estimatedCost = this.estimatedCost,
                template_category = this.template_category
            };
        }

    }

    public class GetCampignsSPItem
    {
        public string id { get; set; }
        public string userid { get; set; }
        public string campaign_name { get; set; }
        public string campaign_alias { get; set; }
        public string campaign_start { get; set; }
        public string campaign_end { get; set; }
        public string campaign_interval { get; set; }
        public string channel { get; set; }
        public string members { get; set; }
        public string template_id { get; set; }
        public string indate { get; set; }
        public string status { get; set; }
        public string update { get; set; }
        public string header_params { get; set; }
        public string body_params { get; set; }
        public string language_code { get; set; }
        public string template_meta_id { get; set; }
        public string purpose { get; set; }
        public string submission { get; set; }
        public string template_category { get; set; }
        public string estimatedCost { get; set; }
        public string version { get; set; }
        public string excel_url { get; set; }
        public string media { get; set; }
        public string format { get; set; }

        public GetCampignsItem2 toCampaignResponse()
        {
            return new GetCampignsItem2
            {
                campaign_start = this.campaign_start,
                campaign_name = this.campaign_name,
                campaign_interval = this.campaign_interval,
                campaign_end = this.campaign_end,
                campaign_alias = this.campaign_alias,
                channel = this.channel,
                id = this.id,
                indate = this.indate,
                members = JsonConvert.DeserializeObject<List<CampaignMember>>(this.members),
                headerParams = JsonConvert.DeserializeObject<List<string>>(this.header_params),
                bodyParams = JsonConvert.DeserializeObject<List<string>>(this.body_params),
                status = this.status,
                template_id = this.template_id,
                update = this.update,
                userid = this.userid,
                estimatedCost = this.estimatedCost,
                template_category = this.template_category,
                format = this.format
            };
        }

    }

    public class GetCampignsItem2
    {
        public string id { get; set; }
        public string userid { get; set; }
        public string campaign_name { get; set; }
        public string campaign_alias { get; set; }
        public string campaign_start { get; set; }
        public string campaign_end { get; set; }
        public string campaign_interval { get; set; }
        public string channel { get; set; }
        public List<CampaignMember> members { get; set; }
        public List<string> headerParams { get; set; }
        public List<string> bodyParams { get; set; }
        public string template_id { get; set; }
        public string indate { get; set; }
        public string status { get; set; }
        public string update { get; set; }
        public string template_category { get; set; }
        public string estimatedCost { get; set; }
        public string format { get; set; }
    }

    public class GetCampignsV1SPItem
    {
        public string id { get; set; }
        public string userid { get; set; }
        public string campaign_name { get; set; }
        public string campaign_alias { get; set; }
        public string campaign_start { get; set; }
        public string campaign_end { get; set; }
        public string campaign_interval { get; set; }
        public string channel { get; set; }
        public string members { get; set; }
        public string template_id { get; set; }
        public string indate { get; set; }
        public string status { get; set; }
        public string update { get; set; }
        public string header_params { get; set; }
        public string body_params { get; set; }
        public string language_code { get; set; }
        public string template_meta_id { get; set; }
        public string purpose { get; set; }
        public string submission { get; set; }
        public string template_category { get; set; }
        public string estimatedCost { get; set; }
        public string read { get; set; }
        public string delivered { get; set; }
        public string accepted { get; set; }
        public string failed { get; set; }
        public string responded { get; set; }
        public string sent { get; set; }
        public string submitted { get; set; }
        public string uploaded { get; set; }
        public string duplicate { get; set; }
        public string excel_url { get; set; }
        public string version { get; set; }

        public GetCampignsV1Item2 toCampaignResponse()
        {
            return new GetCampignsV1Item2
            {
                campaign_start = this.campaign_start,
                campaign_name = this.campaign_name,
                campaign_interval = this.campaign_interval,
                campaign_end = this.campaign_end,
                campaign_alias = this.campaign_alias,
                channel = this.channel,
                id = this.id,
                indate = this.indate,
                members = JsonConvert.DeserializeObject<List<CampaignMember>>(this.members),
                headerParams = JsonConvert.DeserializeObject<List<string>>(this.header_params),
                bodyParams = JsonConvert.DeserializeObject<List<string>>(this.body_params),
                status = this.status,
                template_id = this.template_id,
                update = this.update,
                userid = this.userid,
                estimatedCost = this.estimatedCost,
                template_category = this.template_category,
                read = this.read,
                accepted = this.accepted,
                responded = this.responded,
                delivered = this.delivered,
                failed = this.failed,
                sent = this.sent,
                excel_url = this.excel_url,
                version = this.version,
                submitted = this.submitted,
                uploaded = this.uploaded,
                duplicate = this.duplicate
            };
        }

    }

    public class GetCampignsV1Item2
    {
        public string id { get; set; }
        public string userid { get; set; }
        public string campaign_name { get; set; }
        public string campaign_alias { get; set; }
        public string campaign_start { get; set; }
        public string campaign_end { get; set; }
        public string campaign_interval { get; set; }
        public string channel { get; set; }
        public List<CampaignMember> members { get; set; }
        public List<string> headerParams { get; set; }
        public List<string> bodyParams { get; set; }
        public string template_id { get; set; }
        public string indate { get; set; }
        public string status { get; set; }
        public string update { get; set; }
        public string template_category { get; set; }
        public string estimatedCost { get; set; }
        public string read { get; set; }
        public string delivered { get; set; }
        public string accepted { get; set; }
        public string failed { get; set; }
        public string responded { get; set; }
        public string sent { get; set; }
        public string excel_url { get; set; }
        public string version { get; set; }
        public string submitted { get; set; }
        public string uploaded { get; set; }
        public string duplicate { get; set; }
    }

    public class GetTodaysCampignsSPItem
    {
        public string id { get; set; }
    }

    public class GetCampignsSuperAdminV1SPItem
    {
        public string id { get; set; }
        public string userid { get; set; }
        public string campaign_name { get; set; }
        public string campaign_alias { get; set; }
        public string campaign_start { get; set; }
        public string campaign_end { get; set; }
        public string campaign_interval { get; set; }
        public string channel { get; set; }
        public string members { get; set; }
        public string template_id { get; set; }
        public string indate { get; set; }
        public string status { get; set; }
        public string update { get; set; }
        public string header_params { get; set; }
        public string body_params { get; set; }
        public string language_code { get; set; }
        public string template_meta_id { get; set; }
        public string purpose { get; set; }
        public string submission { get; set; }
        public string template_category { get; set; }
        public string estimatedCost { get; set; }
        public string read { get; set; }
        public string delivered { get; set; }
        public string accepted { get; set; }
        public string failed { get; set; }
        public string responded { get; set; }
        public string sent { get; set; }
        public string excel_url { get; set; }
        public string version { get; set; }
        public string user_name { get; set; }
        public string business_acc_id { get; set; }
        public string phone_no_id { get; set; }
        public string phone_no { get; set; }

        public GetCampignsSuperAdminV1Item2 toCampaignResponse()
        {
            return new GetCampignsSuperAdminV1Item2
            {
                campaign_start = this.campaign_start,
                campaign_name = this.campaign_name,
                campaign_interval = this.campaign_interval,
                campaign_end = this.campaign_end,
                campaign_alias = this.campaign_alias,
                channel = this.channel,
                id = this.id,
                indate = this.indate,
                members = JsonConvert.DeserializeObject<List<CampaignMember>>(this.members),
                headerParams = JsonConvert.DeserializeObject<List<string>>(this.header_params),
                bodyParams = JsonConvert.DeserializeObject<List<string>>(this.body_params),
                status = this.status,
                template_id = this.template_id,
                update = this.update,
                userid = this.userid,
                estimatedCost = this.estimatedCost,
                template_category = this.template_category,
                read = this.read,
                accepted = this.accepted,
                responded = this.responded,
                delivered = this.delivered,
                failed = this.failed,
                sent = this.sent,
                excel_url = this.excel_url,
                version = this.version,
                user_name = this.user_name,
                business_acc_id = this.business_acc_id,
                phone_no = this.phone_no,
                phone_no_id = this.phone_no_id
            };
        }

    }

    public class GetCampignsSuperAdminV1Item2
    {
        public string id { get; set; }
        public string userid { get; set; }
        public string campaign_name { get; set; }
        public string campaign_alias { get; set; }
        public string campaign_start { get; set; }
        public string campaign_end { get; set; }
        public string campaign_interval { get; set; }
        public string channel { get; set; }
        public List<CampaignMember> members { get; set; }
        public List<string> headerParams { get; set; }
        public List<string> bodyParams { get; set; }
        public string template_id { get; set; }
        public string indate { get; set; }
        public string status { get; set; }
        public string update { get; set; }
        public string template_category { get; set; }
        public string estimatedCost { get; set; }
        public string read { get; set; }
        public string delivered { get; set; }
        public string accepted { get; set; }
        public string failed { get; set; }
        public string responded { get; set; }
        public string sent { get; set; }
        public string excel_url { get; set; }
        public string version { get; set; }
        public string user_name { get; set; }
        public string business_acc_id { get; set; }
        public string phone_no_id { get; set; }
        public string phone_no { get; set; }

    }
}
