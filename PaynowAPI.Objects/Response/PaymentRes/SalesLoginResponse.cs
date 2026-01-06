using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Response.PaymentRes
{
   public class SalesLoginResponse
    {
        public string status { get; set; }
        public string msg { get; set; }
        public SalesLoginItem data { get; set; }
    }

    public class SalesLoginItem
    {
        public string Id { get; set; }
        public string pk_user_id { get; set; }
        public string us_refer_id { get; set; }
        public string us_code { get; set; }
        public string us_tpin { get; set; }
        public string us_name { get; set; }
        public string us_create_date { get; set; }
        public string us_loginid { get; set; }
        public string us_email { get; set; }
        public string shopname { get; set; }
        public string us_type { get; set; }
        public string distributor { get; set; }
        public string dist_name { get; set; }
        public string dist_number { get; set; }
        public string balance { get; set; }
        public string us_company { get; set; }
        public string IsPassChange { get; set; }
        public string IsUserActive { get; set; }
        public string us_tariff { get; set; }
        public string IsDmtEnable { get; set; }
        public string IsAepsEnable { get; set; }
        public string uStatus { get; set; }
        public string Header { get; set; }
        public string kychead { get; set; }
        public string IsKycApproved { get; set; }
        public string Message { get; set; }
    }
}
