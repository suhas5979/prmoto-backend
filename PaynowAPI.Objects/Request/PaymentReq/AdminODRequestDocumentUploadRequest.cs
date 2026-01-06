using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Request.PaymentReq
{
    public class AdminODRequestDocumentUploadRequest
    {
        [Required]
        public string userid { get; set; }
        [Required]
        public string agreement_1 { get; set; }
        [Required]
        public string agreement_2 { get; set; }
        [Required]
        public string agreement_3 { get; set; }
        [Required]
        public string cheque { get; set; }
    }
}
