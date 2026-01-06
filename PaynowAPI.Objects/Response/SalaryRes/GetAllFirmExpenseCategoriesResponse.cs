using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.SalaryRes
{
    public class GetAllFirmExpenseCategoriesResponse
    {
        [Key]
        public string status { get; set; }
        public string msg { get; set; }
        public List<FirmExpenseCategories> data { get; set; }
    }
    public class FirmExpenseCategories
    {
        [Key]
        public string pk_expense_category_id { get; set; }
        public string category_name { get; set; }
        public string category_discription { get; set; }
        public string category_indate { get; set; }
        public string status { get; set; }


    }
}
