using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.SalesRes
{

    public class SalesAppUserReportResponse
    {
        public string status { get; set; }
        public string msg { get; set; }
        public SalesAppUserReportItem data { get; set; }
    }
    public class SalesAppUserReportItem
    {
        // dmt  dmt_express      pg       aeps_cw   aeps_ap  aeps_settlement  pg_settlement  bbps_online  bbps_offline
        // qr  total_onboarding  total_active  total_inactive  total_visit  total_kyc_approved  total_kyc_rejected  total_kyc_pending
        [Key]
        public string dmt { get; set; }
        public string dmt_express { get; set; }
        public string pg { get; set; }
        public string aeps_cw { get; set; }
        public string aeps_ap { get; set; }
        public string aeps_settlement { get; set; }
        public string pg_settlement { get; set; }
        public string bbps_online { get; set; }
        public string bbps_offline { get; set; }
        public string qr { get; set; }
        public string credit_card { get; set; }
        public string ms { get; set; }
        public string total_onboarding { get; set; }
        public string total_active { get; set; }
        public string total_inactive { get; set; }
        public string total_visit { get; set; }
        public string total_kyc_approved { get; set; }
        public string total_kyc_rejected { get; set; }
        public string total_kyc_pending { get; set; }
    }
}
