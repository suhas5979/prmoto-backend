using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.PaymentRes
{

    public class AdminODRequestDocumentUploadResponse
    {
        public string status { get; set; }
        public string msg { get; set; }
        public AdminODRequestDocumentUploadItem data { get; set; }
    }
    public class AdminODRequestDocumentUploadItem
    {
        // dsr_date             state           zone_name    prospect_business_name  contact_person_name  contact_person_mobile   latitude  longitude
        [Key]
        public string Id { get; set; }
        public string Message { get; set; }


    }

}
