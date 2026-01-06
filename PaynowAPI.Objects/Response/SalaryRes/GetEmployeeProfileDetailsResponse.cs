using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.SalaryRes
{
    
    public class GetEmployeeProfileDetailsResponse
    {
        [Key]
        public string status { get; set; }
        public string msg { get; set; }
        public List<ProfileDetails> data { get; set; }
    }
    public class ProfileDetails
    {
        [Key]
        public string empid { get; set; }
        public string employee_name { get; set; }
        public string mobile { get; set; }
        public string empcode { get; set; }
        public string designation { get; set; }
        public string department { get; set; }
        public string emptype { get; set; }
        public string address { get; set; }
        public string email { get; set; }
        public string dob { get; set; }
        public string joiningdate { get; set; }
        public string bankname { get; set; }
        public string bankifsc { get; set; }
        public string bankaccno { get; set; }
        public string basicpay { get; set; }
        public string hra { get; set; }
        public string travel_allowance { get; set; }
        public string medical_allowance { get; set; }
        public string totalsalary { get; set; }

    }
}
