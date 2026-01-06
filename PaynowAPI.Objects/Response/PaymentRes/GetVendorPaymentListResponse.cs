using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.PaymentRes
{

    public class GetVendorPaymentListResponse
    {
        public string status { get; set; }
        public string msg { get; set; }
        public List<GetVendorPaymentListItem> data { get; set; }

    }
    public class GetVendorPaymentListItem
    {
        // id  fk_tarrif_id  fk_service_id  tariff_name  tariff_alias  service_type  tariff_indate        status  tariff_insert_date 

        [Key]
        public string rch_transaction_id { get; set; }
        public string fk_provider_id { get; set; }
        public string image { get; set; }
        public string rch_service { get; set; }
        public string rch_mobile { get; set; }
        public decimal rch_amount { get; set; }
        public string rch_status_desc { get; set; }        
        public string rch_indate { get; set; }
        public string rch_after_balance { get; set; }
        public string Description { get; set; }
        public string dmt_comission { get; set; }
        public string dmt_refund { get; set; }
        public string Bankid { get; set; }
        public string tid { get; set; }
        public string rch_com_retailer { get; set; }
        public string tds_retailer { get; set; }
        public string utrno { get; set; }
        public string remitterno { get; set; }
        public string benfname { get; set; }

    }

}
