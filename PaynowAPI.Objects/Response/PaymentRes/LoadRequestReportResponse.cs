using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.PaymentRes
{
    public class LoadRequestReportResponse
    {
        public string status { get; set; }
        public string msg { get; set; }
        public List<LoadRequestReportItem> data { get; set; }
    }

    public class LoadRequestReportItem
    {
        public string user_name { get; set; }
        public string user_mobile { get; set; }
        public string user_code { get; set; }
        [Key]
        public string load_id { get; set; }
        public string load_status { get; set; }
        public string load_type { get; set; }
        public string load_amount { get; set; }
        public string load_remark { get; set; }
        public string load_indate { get; set; }
        public string load_update { get; set; }
        public string load_update_remark { get; set; }
        public string load_paymode { get; set; }
        public string pay_slip { get; set; }
        public string load_utrno { get; set; }
        public string load_bank { get; set; }
        public string extra { get; set; }
    }
}
