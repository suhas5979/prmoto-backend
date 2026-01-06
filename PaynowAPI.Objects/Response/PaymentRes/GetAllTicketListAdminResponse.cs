using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.PaymentRes
{
    public class GetAllTicketListAdminResponse
    {
        public string status { get; set; }
        public string msg { get; set; }
        public List<GetAllTicketListAdminItem> data { get; set; }
    }
    public class GetAllTicketListAdminItem
    {
        [Key]
        public string Id { get; set; }
        public string tkt_id { get; set; }
        public string tkt_trans_id { get; set; }
        public string tkt_type { get; set; }
        public string tkt_title { get; set; }
        public string tkt_desc { get; set; }
        public string tkt_status { get; set; }
        public string ticket_id { get; set; }
        public string tkt_open_date { get; set; }
        public string tkt_close_date { get; set; }
        public string tkt_assign_to { get; set; }
        public string tkt_reply_by { get; set; }
        public string tkt_adminlast_reply { get; set; }
        public string tkt_lastdate { get; set; }
        public string ticket_date { get; set; }
        public string attachment { get; set; }
        public string device { get; set; }
        public string user_code { get; set; }
        public string user_mobile { get; set; }
        public string user_name { get; set; }
        public string sales_user_code { get; set; }
        public string sales_user_mobile { get; set; }
        public string sales_user_name { get; set; }
    }
}
