using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Response.Campaign
{

    public class GetCampaignAnalyticsMetaResponse
    {
        public List<Datum> data { get; set; }
        public Paging paging { get; set; }
    }
    public class Clicked
    {
        public string type { get; set; }
        public string button_content { get; set; }
        public int count { get; set; }
    }

    public class Cost
    {
        public string type { get; set; }
        public double value { get; set; }
    }

    public class Cursors
    {
        public string before { get; set; }
        public string after { get; set; }
    }

    public class DataPoint
    {
        public string template_id { get; set; }
        public int start { get; set; }
        public int end { get; set; }
        public int sent { get; set; }
        public int delivered { get; set; }
        public int read { get; set; }
        public List<Clicked> clicked { get; set; }
        public List<Cost> cost { get; set; }
    }

    public class Datum
    {
        public string granularity { get; set; }
        public string product_type { get; set; }
        public List<DataPoint> data_points { get; set; }
    }

    public class Paging
    {
        public Cursors cursors { get; set; }
    }

    


}
