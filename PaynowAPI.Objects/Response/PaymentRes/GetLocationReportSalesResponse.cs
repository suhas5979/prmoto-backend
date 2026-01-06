using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.PaymentRes
{

    public class GetLocationReportSalesResponse
    {
        public string status { get; set; }
        public string msg { get; set; }
        public List<GetLocationReportSalesItem> data { get; set; }

    }
    public class GetLocationReportSalesItem
    {
        // pk_track_id  date                 latitude   longitude  type       user_name          user_code  user_mobile
        [Key]
        public string pk_track_id { get; set; }
        public string date { get; set; }
        public string latitude { get; set; }
        public string longitude { get; set; }
        public string type { get; set; }
        public string user_name { get; set; }
        public string user_code { get; set; }
        public string user_mobile { get; set; }

    }
}
