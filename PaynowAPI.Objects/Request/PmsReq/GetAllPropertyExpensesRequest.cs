using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Request.PmsReq
{
    public class GetAllPropertyExpensesRequest
    {
            public string propertyId { get; set; }
            public string towerid { get; set; }
    }
}
