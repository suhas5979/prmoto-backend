using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.PaymentRes
{
    public class GetAllTariffPlansAdminResponse
    {
        public string status { get; set; }
        public string msg { get; set; }
        public List<GetAllTariffPlansAdminItem> data { get; set; }

    }
    public class GetAllTariffPlansAdminItem
    {
        // id  fk_tarrif_id  fk_service_id  tariff_name  tariff_alias  service_type  tariff_indate        status  tariff_insert_date 

        [Key]
        public string id { get; set; }
        public string fk_tarrif_id { get; set; }
        public string fk_service_id { get; set; }
        public string tariff_name { get; set; }
        public string tariff_alias { get; set; }
        public string service_type { get; set; }
        public string tariff_indate { get; set; }
        public string status { get; set; }
        public string tariff_insert_date { get; set; }
        public string pay_in_charges { get; set; }
        public string pay_out_charges { get; set; }

    }
}
