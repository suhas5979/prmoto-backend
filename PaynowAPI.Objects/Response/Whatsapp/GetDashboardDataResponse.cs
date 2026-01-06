using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.Whatsapp
{
    public class GetDashboardDataResponse
    {

    }

    public class GetDashboardDataSPResponse
    {
        // total_requests  sent_to_network  not_sent_to_network  delivery_error  delivered  system_error  total_messages_left  total_campaign
        // running_campaign  total_contacts  total_orders  orders_delivered  order_inprocess
        [Key]
        public string total_requests { get; set; }
        public string sent_to_network { get; set; }
        public string not_sent_to_network { get; set; }
        public string delivery_error { get; set; }
        public string delivered { get; set; }
        public string system_error { get; set; }
        public string total_messages_left { get; set; }
        public string total_campaign { get; set; }
        public string running_campaign { get; set; }
        public string total_contacts { get; set; }
        public string total_orders { get; set; }
        public string orders_delivered { get; set; }
        public string order_inprocess { get; set; }

    }
}
