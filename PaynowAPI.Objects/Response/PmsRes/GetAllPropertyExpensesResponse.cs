using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.PmsRes
{
    public class GetAllPropertyExpensesResponse
    {

        public string status { get; set; }
        public string msg { get; set; }
        public List<GetAllPropertyExpensesItem> data { get; set; }

    }
    public class GetAllPropertyExpensesItem
    {
        [Key]
        public string pk_expense_id { get; set; }
        public string fk_property_id { get; set; }
        public string fk_tower_id { get; set; }
        public string expense_category { get; set; }
        public string expense_amount { get; set; }
        public string expense_indate { get; set; }
        public string expense_due_date { get; set; }
        public string expense_pay_date { get; set; }
        public string expense_description { get; set; }
        public string expense_status { get; set; }
        public string property_name { get; set; }

    }
}
