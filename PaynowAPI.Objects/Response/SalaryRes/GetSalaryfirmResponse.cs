using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.SalaryRes
{
    public class GetSalaryfirmResponse
    {
        [Key]
        public string status { get; set; }
        public string msg { get; set; }
        public List<firmlist> data { get; set; }
    }
    public class firmlist
    {
        [Key]
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Mobile { get; set; }
        public string EmailId { get; set; }
        public string Address { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public string Country { get; set; }
        public string FirmType { get; set; }
        public string CompanyName { get; set; }
        public string buisnessnature { get; set; }

    }
}
