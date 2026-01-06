using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Response.HotelRes
{
   public class GetDestinationSearchStaticDataModel
    {
        public string TraceId { get; set; }
        public string TokenId { get; set; }
        public int Status { get; set; }
        public Error Error { get; set; }
        public List<Destination> Destinations { get; set; }
    }


    public class Destination
    {
        public string CityName { get; set; }
        public string CountryCode { get; set; }
        public string CountryName { get; set; }
        public int DestinationId { get; set; }
        public string StateProvince { get; set; }
        public int Type { get; set; }

    }
    public class Error
    {
        public int ErrorCode { get; set; }
        public string ErrorMessage { get; set; }
    }
}
