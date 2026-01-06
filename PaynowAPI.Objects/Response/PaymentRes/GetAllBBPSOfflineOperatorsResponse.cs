using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.PaymentRes
{
    public class GetAllBBPSOfflineOperatorsCustomerParam
    {
        public string paramName { get; set; }
    }

    public class GetAllBBPSOfflineOperatorsItem
    {
        public string code { get; set; }
        public string biller_type { get; set; }
        public string biller_name { get; set; }
        public string category_id { get; set; }
        public string category_name { get; set; }
        public string images { get; set; }
        public List<GetAllBBPSOfflineOperatorsCustomerParam> customerParam { get; set; }
        public string fetchtype { get; set; }
    }

    public class GetAllBBPSOfflineOperatorsResponse
    {
        public string responseCode { get; set; }
        public string responseMsg { get; set; }
        public List<GetAllBBPSOfflineOperatorsItem> data { get; set; }
    }

    public class GetAllBBPSOfflineOperatorsSPItem
    {
        [Key]
        public string id { get; set; }
        public string code { get; set; }
        public string biller_type { get; set; }
        public string biller_name { get; set; }
        public string category_id { get; set; }
        public string category_name { get; set; }
        public string images { get; set; }
        public string customerParam { get; set; }
        public string fetchtype { get; set; }
    }
}
