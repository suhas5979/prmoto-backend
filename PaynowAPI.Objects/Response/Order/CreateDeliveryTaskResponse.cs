using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Response.Order
{
    class CreateDeliveryTaskResponse
    {
    }
    public class CreateDeliveryTaskData
    {
        public string distance { get; set; }
        public string estimatedTime { get; set; }
    }

    public class CreateDeliveryTaskPackkyResponse
    {
        public string responseCode { get; set; }
        public string responseMessage { get; set; }
        public CreateDeliveryTaskData data { get; set; }
    }

    public class CreateDeliveryQuoteData
    {
        public string distance { get; set; }
        public string estimatedTime { get; set; }
    }

    public class CreateDeliveryQuoteResponse
    {
        public string responseCode { get; set; }
        public string responseMessage { get; set; }
        public CreateDeliveryQuoteData data { get; set; }
    }
}
