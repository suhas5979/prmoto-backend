using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.PaymentRes
{
    public class GetRetailerTDSReportResponse
    {

        public string status { get; set; }
        public string msg { get; set; }
        public List<GetRetailerTDSReportItem> data { get; set; }

    }
    public class GetRetailerTDSReportItem
    {
        [Key]
        public string S_No { get; set; }
        public string pk_user_id { get; set; }
        public string uName { get; set; }
        public string Company { get; set; }
        public string Balance { get; set; }
        public string TOTAL_SALE { get; set; }
        public string DMT { get; set; }
        public string DMT_COM { get; set; }
        public string TDS { get; set; }
        public string tdsAmt { get; set; }
        public string Gtotal { get; set; }
        public string RECHARGE { get; set; }
        public string RECHARGE_COM { get; set; }
        public string AEPS { get; set; }
        public string AEPS_COM { get; set; }
        public string BBPS { get; set; }
        public string BBPS_COM { get; set; }

    }
}
