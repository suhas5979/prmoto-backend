using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.SalaryRes
{

    public class FetchSalaryRecordEmployeeResponse
    {
        [Key]
        public string status { get; set; }
        public string msg { get; set; }
        public List<FetchSalaryRecordEmployee> data { get; set; }
    }
    public class FetchSalaryRecordEmployee
    {
        [Key]
        public string employeename { get; set; }
        public string designation { get; set; }
        public string department { get; set; }
        public string bankname { get; set; }
        public string bankifsc { get; set; }
        public string bankaccno { get; set; }
        public string joiningdate { get; set; }
        public string uanno { get; set; }
        public string basicpay { get; set; }
        public string hra { get; set; }
        public string travel_allowance { get; set; }
        public string medical_allowance { get; set; }
        public string pf { get; set; }
        public string internet_allowance { get; set; }
        public string esic { get; set; }
        public string tds { get; set; }
        public string totalsalary { get; set; }
        public string total_present { get; set; }
        public string total_absent { get; set; }
        public string salary_amount { get; set; }
        public string month { get; set; }
        public string category { get; set; }
        public string status { get; set; }
        public string indate { get; set; }
        public string update_date { get; set; }


    }
}
