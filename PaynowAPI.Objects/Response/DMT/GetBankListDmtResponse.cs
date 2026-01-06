using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.DMT
{
    public class GetBankListDmtResponse
    {
        public string status { get; set; }
        public string msg { get; set; }
        public List<GetBankListDmtItem> data { get; set; }
    }
    public class GetBankListDmtItem
    {
        // id  bank_name   bank_code  bank_id  neft_support  bank_ifsc     bankid  Extra 
        [Key]
        public string id { get; set; }
        public string bank_name { get; set; }
        public string bank_code { get; set; }
        public string bank_id { get; set; }
        public string neft_support { get; set; }
        public string bank_ifsc { get; set; }
        public string bankid { get; set; }
        public string Extra { get; set; }
    }
}
