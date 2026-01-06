using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.PmsRes
{

    public class GetAllPropertyExpenseCategoriesResponse
    {

        public string status { get; set; }
        public string msg { get; set; }
        public List<GetAllPropertyExpenseCategoriesItem> data { get; set; }

    }
    public class GetAllPropertyExpenseCategoriesItem
    {
        // pk_expense_category_id  category_name  category_description  category_indate      status
        [Key]
        public string pk_expense_category_id { get; set; }
        public string category_name { get; set; }
        public string category_description { get; set; }
        public string category_indate { get; set; }
        public string status { get; set; }

    }
}
