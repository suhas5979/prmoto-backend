using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Request.Whatsapp
{
    public class WhatsappMessagesLogStatusResponse
    {
        public string id { get; set; }
        public string userid { get; set; }
        public string contact { get; set; }
        public string status { get; set; }
        public string indate { get; set; }
        public string category { get; set; }
        public string template_name { get; set; }
    }

    public class WhatsappMessagesLogStatusSPResponse
    {
        public string id { get; set; }
        public string userid { get; set; }
        public string contact { get; set; }
        public string status { get; set; }
        public string indate { get; set; }
        public string category { get; set; }
        public string template_name { get; set; }
    }

    public class GetWhatsappLanguagesSPResponse
    {
        // id  language             language_code  created_on
        [Key]
        public string id { get; set; }
        public string language { get; set; }
        public string language_code { get; set; }
        public string created_on { get; set; }
    }
    public class GetParentWalletSPResponse
    {
        [Key]
        public string id { get; set; }
        public string fk_user_id { get; set; }
        public string wl_balance { get; set; }
        public string lein_amount { get; set; }
        public string created_on { get; set; }
        public string updated_on { get; set; }
    }

    public class WhatsappMessagesLogStatusItemResponse2
    {
        public string id { get; set; }
        public List<WhatsappMessagesLogStatusItemResponse3> logs { get; set; }
        public string category { get; set; }
        public string template_name { get; set; }
    }

    public class WhatsappMessagesLogStatusItemResponse3
    {
        public string id { get; set; }
        public string contact { get; set; }
        public string status { get; set; }
        public string indate { get; set; }
    }

    public class WhatsappMessagesLogStatusItemResponse
    {
        public string id { get; set; }
        public string campaignName { get; set; }
        public string totalSent { get; set; }
        public string totalDelivered { get; set; }
        public string totalRead { get; set; }
        public string totalReplied { get; set; }
        public string totalFailed { get; set; }
        public string sentOnNetwork { get; set; }
        public string interested { get; set; }
        public string failed { get; set; }
        public string totalMessagesShoot { get; set; }
        public string totalAmoutSpent { get; set; }
        public string successRate { get; set; }
        public string costPerMessage { get; set; }
    }
}
