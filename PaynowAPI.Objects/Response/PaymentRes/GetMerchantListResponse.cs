using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.PaymentRes
{
    public class GetMerchantListResponse
    {

        public string status { get; set; }
        public string msg { get; set; }
        public List<GetMerchantListItem> data { get; set; }

    }
    public class GetMerchantListItem
    {
        // id  merchant_name      merchant_mobile  merchant_status 
        [Key]
       
        public string id { get; set; }
        public string merchant_name { get; set; }
        public string merchant_mobile { get; set; }
        public string merchant_status { get; set; }

    }

}
