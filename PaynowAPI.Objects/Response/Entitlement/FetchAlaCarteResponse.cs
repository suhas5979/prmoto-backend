using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.Entitlement
{
    public class FetchAlaCarteResponse
    {
    }

    public class FetchAlaCarteItemSp2Response
    {
        [Key]
        public string id { get; set; }
        public string add_on_module_name { get; set; }
        public string pk_add_on_module_id { get; set; }
        public string module_name { get; set; }
        public string module_price { get; set; }
        public List<FetchAlaCarteItemSp3Response> services { get; set; }
    }

    public class FetchAlaCarteItemSp3Response
    {
        [Key]
        public string id { get; set; }
        public string service_code { get; set; }
        public string service_name { get; set; }
    }

    public class FetchAlaCarteItemSpResponse
    {
        [Key]
        public string id { get; set; }
        public string add_on_module_name { get; set; }
        public string pk_add_on_module_id { get; set; }
        public string module_name { get; set; }
        public string module_price { get; set; }
        public string service_code { get; set; }
        public string service_name { get; set; }
    }
}
