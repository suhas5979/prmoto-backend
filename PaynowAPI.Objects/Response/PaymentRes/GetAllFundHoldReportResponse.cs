using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.PaymentRes
{

    public class GetAllFundHoldReportResponse
    {
        public string status { get; set; }
        public string msg { get; set; }
        public List<GetAllFundHoldReportItem> data { get; set; }
    }

    public class GetAllFundHoldReportItem
    {
        //  id    rch_amount  rch_indate           rch_insert_date      status  duration  rch_transaction_id  user_code  user_name                 user_mobile

        [Key]
        public string id { get; set; }
        public string rch_amount { get; set; }
        public string rch_indate { get; set; }
        public string rch_insert_date { get; set; }
        public string status { get; set; }
        public string duration { get; set; }
        public string rch_transaction_id { get; set; }
        public string user_code { get; set; }
        public string user_name { get; set; }
        public string user_mobile { get; set; }


    }
}
