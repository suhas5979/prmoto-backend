using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.Whatsapp
{
    public class GetWhatsappAnalyticsResponse
    {

    }

    public class GetWhatsappAnalyticsSPResponse
    {
        //     id  userid  total_chats  open_chats  pending_chats  closed_chats  templates  members  campaign_running 

        [Key]
        public string id { get; set; }
        public string userid { get; set; }
        public string total_chats { get; set; }
        public string open_chats { get; set; }
        public string pending_chats { get; set; }
        public string closed_chats { get; set; }
        public string templates { get; set; }
        public string members { get; set; }
        public string campaign_running { get; set; }
    }


}
