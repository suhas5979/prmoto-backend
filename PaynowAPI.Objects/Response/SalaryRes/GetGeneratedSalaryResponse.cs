using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.SalaryRes
{

    public class GetGeneratedSalaryResponse
    {
        [Key]
        public string status { get; set; }
        public string msg { get; set; }
        public List<salaryResponse> data { get; set; }
    }
    public class salaryResponse
    {
        [Key]
        public string name { get; set; }
        public string pk_emp_id { get; set; }
        public string emp_code { get; set; }
        public string department { get; set; }
        public string designation { get; set; }
        public string pay_days { get; set; }
        public string uan { get; set; }
        public string bank_acc_no { get; set; }
        public string bank_name { get; set; }
        public string basic { get; set; }
        public string hra { get; set; }
        public string t_allowance { get; set; }
        public string m_allowance { get; set; }
        public string epf { get; set; }
        public string esic { get; set; }
        public string totalDeductions { get; set; }
        public string totalSalary { get; set; }
        public string mobile { get; set; }
        public string current_month { get; set; }
    }
}
