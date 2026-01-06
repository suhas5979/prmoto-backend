using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.PaymentRes
{
    public class GetAllEmployeeSalaryRecordsResponse
    {

        public string status { get; set; }
        public string msg { get; set; }
        public List<GetAllEmployeeSalaryRecordsItem> data { get; set; }

    }
    public class GetAllEmployeeSalaryRecordsItem
    {

        //  id  month    insert_date                amount  status  employee_mobile  employee_name  acc_no            ifsc_code  
        [Key]

        public string id { get; set; }
        public string month { get; set; }
        public string insert_date { get; set; }
        public string amount { get; set; }
        public string status { get; set; }
        public string employee_mobile { get; set; }
        public string employee_name { get; set; }
        public string acc_no { get; set; }
        public string ifsc_code { get; set; }
        public string category { get; set; }
        public string pf { get; set; }

    }
}
