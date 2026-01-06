using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Response.Doordash
{

    public class GetStoreListResponse
    {
        public int result_count { get; set; }
        public List<Result> result { get; set; }
    }
    public class Result
    {
        public string name { get; set; }
        public string external_business_id { get; set; }
        public string external_store_id { get; set; }
        public string phone_number { get; set; }
        public string address { get; set; }
        public string status { get; set; }
        public bool is_test { get; set; }
        public DateTime created_at { get; set; }
        public DateTime last_updated_at { get; set; }
    }


}
