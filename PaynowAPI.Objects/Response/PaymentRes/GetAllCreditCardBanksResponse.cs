using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.PaymentRes
{
    public class GetAllCreditCardBanksResponse
    {
        public string status { get; set; }
        public string msg { get; set; }
        public List<GetAllCreditCardBanksItem> data { get; set; }
    }
    public class GetAllCreditCardBanksItem
    {
        // id  bank_name                ifsc_code    status   charges
        [Key]
        public string id { get; set; }
        public string bank_name { get; set; }
        public string ifsc_code { get; set; }
        public string status { get; set; }
        public string charges { get; set; }
    }
}
