using PaynowAPI.Objects.Request.Whatsapp;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.Whatsapp
{
    public class GetBillingDataResponse
    {
        public string totalCost { get; set; }
        public string successRate { get; set; }
        public string totalMessages { get; set; }
        public string averageCost { get; set; }
        public string activeCampaigns { get; set; }
        public List<WhatsappMessagesLogStatusItemResponse> campaignWise { get; set; }
    }

    public class GetBillingDataAdminResponse
    {
        public string totalCost { get; set; }
        public string successRate { get; set; }
        public string totalMessages { get; set; }
        public string averageCost { get; set; }
        public string activeCampaigns { get; set; }
        public List<WhatsappMessagesLogStatusItemResponse> campaignWise { get; set; }
        public List<WhatsappAnalyticsMetaDataPoint2> dayWise { get; set; }
    }

    public class GetBillingDataCampaignWise
    {
        public string amountSpent { get; set; }
        public string campaignName { get; set; }
        public string messagesSent { get; set; }
        public string messagesDelivered { get; set; }
        public string messagesRead { get; set; }
        public string replies { get; set; }
    }

    public class GetBillingLedgerDataItem
    {
        [Key]
        public string id { get; set; }
        public string transactionDate { get; set; }
        public string transactionStatus { get; set; }
        public string narraton { get; set; }
        public string transactionAmount { get; set; }
        public string transactionType { get; set; }
        public string remarks { get; set; }
        public string openingBalance { get; set; }
        public string closingBalance { get; set; }
    }

}
