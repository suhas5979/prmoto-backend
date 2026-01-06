using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.DMT
{
    public class SendMoneyDmtResponse
    {
        public string status { get; set; }
        public string msg { get; set; }
        public AksSendMoney.RootObject data { get; set; }
    }
    public class SendMoneyDmtSaveSPResponse
    {
        [Key]
        public string id { get; set; }
        public string result { get; set; }
    }
    public class AksSendMoney
    {
        public class RootObject
        {
            public bool status { get; set; }
            public int response_code { get; set; }
            public string message { get; set; }
            public string tid { get; set; }
            public string rrnid { get; set; }
            public string dates { get; set; }
        }
    }
}
