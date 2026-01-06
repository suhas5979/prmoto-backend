using PaynowAPI.Objects.Response.Transactions;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.Admin
{
    public class GetAllPayoutsAnalyticsAdminResponse
    {
        public GetAllPayoutsAnalyticsAdminSPResponse analytics { get; set; }
        public List<GetAllPayoutsAdminSPResponse> report { get; set; }
    }

    public class GetAllPayoutsAnalyticsAdminSPResponse
    {
        //     id  success_amount  failed_amount  pending_amount  rejected_amount  refunded_amount  success_count  failed_count  pending_count  rejected_count  refunded_count 
        [Key]
        public string id { get; set; }
        public string success_amount { get; set; }
        public string failed_amount { get; set; }
        public string pending_amount { get; set; }
        public string rejected_amount { get; set; }
        public string refunded_amount { get; set; }
        public string success_count { get; set; }
        public string failed_count { get; set; }
        public string pending_count { get; set; }
        public string rejected_count { get; set; }
        public string refunded_count { get; set; }
    }
}
