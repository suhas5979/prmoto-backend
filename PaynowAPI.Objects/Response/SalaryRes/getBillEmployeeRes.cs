using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.SalaryRes
{

    public class getBillEmployeeRes
    {
        public string status { get; set; }
        public string msg { get; set; }
        public List<BillList> data { get; set; }
    }
    public class BillList
    {
        [Key]
        public string id { get; set; }
        public string firmid { get; set; }
        public string service_name { get; set; }
        public string provider_name { get; set; }
        public string consumer_id { get; set; }
        public string bill_amount { get; set; }
        public string bill_month { get; set; }

    }
}
