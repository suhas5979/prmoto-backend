using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Response.Whatsapp
{
    public class GetCatalogItemsResponse
    {
        public List<GetCatalogItemsAPIResponse.GetCatalogItemsAPIItem> items { get; set; }
        public GetCatalogsAPIResponse.GetCatalogsAPIItem catalog { get; set; }
    }

  

    public class GetCatalogsAPIResponse
    {
        public List<GetCatalogsAPIItem> data { get; set; }
        public GetCatalogItemsAPIResponse.GetCatalogItemsAPIError error { get; set; }

        public class GetCatalogsAPIItem
        {
            public string id { get; set; }
            public string name { get; set; }
        }
    }



    public class GetCatalogItemsAPIResponse
    {
        public List<GetCatalogItemsAPIItem> data { get; set; }
        public Paging paging { get; set; }
        public GetCatalogItemsAPIError error { get; set; }

        public class GetCatalogItemsAPICursors
        {
            public string before { get; set; }
            public string after { get; set; }
        }

        public class GetCatalogItemsAPIItem
        {
            public string id { get; set; }
            public string name { get; set; }
            public string retailer_id { get; set; }
        }

        public class GetCatalogItemsAPIPaging
        {
            public Cursors cursors { get; set; }
            public string next { get; set; }
            public string previous { get; set; }
        }

        public class GetCatalogItemsAPIError
        {
            public string message { get; set; }
            public string type { get; set; }
            public int code { get; set; }
            public int error_subcode { get; set; }
            public string fbtrace_id { get; set; }
        }
    }
}
