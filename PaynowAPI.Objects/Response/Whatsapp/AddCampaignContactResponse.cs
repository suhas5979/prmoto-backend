using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.Whatsapp
{
    public class AddCampaignContactResponse
    {
        public string Id { get; set; }
        public string Message { get; set; }
        public string Extra { get; set; }
    }

    public class AddCampaignContactSPResponse
    {
        public string Id { get; set; }
        public string Message { get; set; }
        [Key]
        public string Extra { get; set; }
    }

    public class InsertCampaignAnalyticsSPResponse
    {
        public string Id { get; set; }
        public string Message { get; set; }
        [Key]
        public string Extra { get; set; }
    }

    public class GetCampaignAnalyticsSPResponse
    {
        // read  accepted  delivered    sent  responded  failed  
        public string read { get; set; }
        public string accepted { get; set; }
        public string delivered { get; set; }
        public string sent { get; set; }
        public string responded { get; set; }
        public string failed { get; set; }
    }

    public class GetCampaignAnalyticsV1SPResponse
    {
        // read  accepted  delivered    sent  responded  failed  
        [Key]
        public string read { get; set; }
        public string accepted { get; set; }
        public string delivered { get; set; }
        public string sent { get; set; }
        public string responded { get; set; }
        public string failed { get; set; }
    }

    public class UpdateDeliveryTypeSPResponse
    {
        public string Id { get; set; }
        public string Message { get; set; }
        [Key]
        public string Extra { get; set; }
    }

    public class UpdateCarNumberSPResponse
    {
        public string Id { get; set; }
        public string Message { get; set; }
        [Key]
        public string Extra { get; set; }
    }

    public class CheckOrderingStatusSPResponse
    {
        public string Id { get; set; }
        public string Message { get; set; }
        [Key]
        public string Extra { get; set; }
    }

    public class GetAllQueuedWAMessagesSPResponse
    {
        [Key]
        public string id { get; set; }
        public string mobile { get; set; }
        public string message { get; set; }
        public string created_on { get; set; }
        public string app_id { get; set; }
        public string phone_no_id { get; set; }
        public string business_acc_id { get; set; }
        public string token { get; set; }
    }
}
