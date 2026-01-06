using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.PaymentRes
{
    public class PgUserLoginResponse
    {
        public string status { get; set; }
        public string msg { get; set; }
        public PgUserLoginItem data { get; set; }
    }
    public class PgUserLoginItem
    {
        [Key]
        // pk_user_id us_loginid  us_name us_type  us_code Id      Message Extra
        public string Id { get; set; }
        public string Message { get; set; }
        public string Extra { get; set; }
        public string pk_user_id { get; set; }
        public string us_loginid { get; set; }
        public string us_name { get; set; }
        public string us_type { get; set; }
        public string us_code { get; set; }
    }
}
