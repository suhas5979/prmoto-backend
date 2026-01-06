using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.PaymentRes
{
    public class GetAllODRequetsDocsResponse
    {
        public string status { get; set; }
        public string msg { get; set; }
        public List<GetAllODRequetsDocsItem> data { get; set; }
    }
    public class GetAllODRequetsDocsItem
    {
        [Key]
        public string agreement_1 { get; set; }
        public string agreement_2 { get; set; }
        public string agreement_3 { get; set; }
        public string cheque { get; set; }
        public string approved_1 { get; set; }
        public string approved_2 { get; set; }
        public string indate { get; set; }
        public string user_code { get; set; }
        public string user_mobile { get; set; }
        public string user_name { get; set; }
    }
}
