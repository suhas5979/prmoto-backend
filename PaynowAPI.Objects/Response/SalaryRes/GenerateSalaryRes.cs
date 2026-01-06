using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.SalaryRes
{
    public class GenerateSalaryRes
    {
        public string status { get; set; }
        public string msg { get; set; }
        public List<generateSalaryRes> data { get; set; }

    }

    public class generateSalaryRes
    {
        [Key]
        public string EmployeeID { get; set; }
        public string EmployeeName { get; set; }
        public string TotalSickLeave { get; set; }
        public string TotalPaidLeave { get; set; }
        public string WorkingDays { get; set; }
        public string AbsentDays { get; set; }
        public string TotalPresentDays { get; set; }
        public string TotalAbsentDays { get; set; }
        public string TotalSalaryCalculated { get; set; }
        public string GrossSalary { get; set; }
        public string PF_Deduction { get; set; }
    }
}
