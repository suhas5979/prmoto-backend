using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Request.PmsReq
{
    public class AddPropertyTowerRequest
    {
        [Key]
        public string parentid { get; set; }
        public string ownerId { get; set; }
        public string name { get; set; }
        public string address { get; set; }
        public string city { get; set; }
        public string district { get; set; }
        public string state { get; set; }
        public string country { get; set; }
        public string pincode { get; set; }
        public string type { get; set; }
        public string billerid { get; set; }
        public string regno { get; set; }
        public string gstno { get; set; }
        public string date { get; set; }
        public string contactName { get; set; }
        public string contactNo { get; set; }
        public string contactInfo { get; set; }
        public string property_image { get; set; }
        
    }
}