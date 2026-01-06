using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Request.Whatsapp
{
    public class WhatsappAnalyticsMetaResponse
    {
        public List<WhatsappAnalyticsMetaDatum> data { get; set; }
    }
    public class WhatsappAnalyticsMetaDataPoint
    {
        public int start { get; set; }
        public int end { get; set; }
        public int conversation { get; set; }
        public double cost { get; set; }
    }

    public class WhatsappAnalyticsMetaDataPoint2
    {
        public string start { get; set; }
        public string end { get; set; }
        public int conversation { get; set; }
        public double cost { get; set; }
    }

    public class WhatsappAnalyticsMetaDataPoint3
    {
        public string start { get; set; }
        public string end { get; set; }
        public int conversation { get; set; }
        public double cost { get; set; }
        public string template_id { get; set; }
        public int sent { get; set; }
        public int delivered { get; set; }
        public int read { get; set; }
        // public List<Clicked> clicked { get; set; }
        // public List<Cost> cost { get; set; }
    }

    public class WhatsappAnalyticsMetaDatum
    {
        public List<WhatsappAnalyticsMetaDataPoint> data_points { get; set; }
    }


}
