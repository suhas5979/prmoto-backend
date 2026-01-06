using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.Admin
{
    public class GetDashboardAnalyticsResponse
    {
    }

    public class GetDashboardAnalytics1Response
    {
        public long sentOnNetwork { get; set; }
        public long interested { get; set; }
        public long notInterested { get; set; }
        public long totalSent { get; set; }
        public long totalDelivered { get; set; }
        public long totalRead { get; set; }
        public long totalReplied { get; set; }
        public long totalFailed { get; set; }
        public double totalAmoutSpent { get; set; }
        public double totalQuote { get; set; }
    }

    public class GetDashboardAnalyticsSPResponse
    {
        [Key]
        public string id { get; set; }
        public string status { get; set; }
        public string total { get; set; }
        public string totalMessageQuate { get; set; }
    }
}
