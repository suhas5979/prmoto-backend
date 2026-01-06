using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.PaymentRes
{

    public class UpdateKycReviewDetailsAdminResponse
    {
        public string status { get; set; }
        public string msg { get; set; }
        public UpdateKycReviewDetailsAdminItem data { get; set; }
    }
    public class UpdateKycReviewDetailsAdminItem
    {
        [Key]
        public string Id { get; set; }
        public string Message { get; set; }
        public string Extra { get; set; }
    }
}
