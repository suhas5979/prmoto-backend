using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Request.Doordash
{

    public class CreateStoreRequest
    {
        public string userid { get; set; }
        public string phoneNumber { get; set; }
        public string storeName { get; set; }
        public string storeAddress { get; set; }
    }

    public class FetchStoreRequest
    {
        public string userid { get; set; }
    }
    public class FetchStoreListRequest
    {
        public string userid { get; set; }
    }
    public class CreateStoreAPIRequest
    {
        public string external_store_id { get; set; }
        public string name { get; set; }
        public string phone_number { get; set; }
        public string address { get; set; }
    }
}
