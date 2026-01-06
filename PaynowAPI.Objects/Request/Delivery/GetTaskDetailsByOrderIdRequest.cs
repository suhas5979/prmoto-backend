using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Request.Delivery
{
    public class GetTaskDetailsByOrderIdRequest
    {
        public string orderId { get; set; }
    }

    public class ChangeTaskStatusPackkyRequest
    {
        public string taskId { get; set; }
        public string status { get; set; }
        public string driverId { get; set; }
    }
}
