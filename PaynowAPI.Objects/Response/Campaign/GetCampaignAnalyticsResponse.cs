using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.Campaign
{
    public class GetCampaignAnalyticsResponse
    {
        /*
         long totalSent = 0, totalDelivered = 0, totalRead = 0, totalReplied = 0, totalFailed = 0;
         double totalAmoutSpent = 0, costPerDelivered = 0, costPerButtonClicked = 0;
         * */

        public long totalSent { get; set; }
        public long totalDelivered { get; set; }
        public long totalRead { get; set; }
        public long totalReplied { get; set; }
        public long totalFailed { get; set; }
        public double totalAmoutSpent { get; set; }
        public double costPerDelivered { get; set; }
        public double costPerButtonClicked { get; set; }
    }

    public class GetCampaignAnalyticsSPResponse
    {
        [Key]
        public string id { get; set; }
        public string total { get; set; }
        public string status { get; set; }
    }

    public class GetCampaignAnalyticsSPResponse2
    {
        [Key]
        public string id { get; set; }
        public string total { get; set; }
        public string status { get; set; }
    }
}
