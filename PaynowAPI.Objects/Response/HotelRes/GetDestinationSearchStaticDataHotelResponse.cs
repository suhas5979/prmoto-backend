using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Response.HotelRes
{
   public class GetDestinationSearchStaticDataHotelResponse
    {
        public string TraceId { get; set; }
        public string TokenId { get; set; }
        public int Status { get; set; }
        public Error2 Error { get; set; }
        public List<Destination1> Destinations { get; set; }
    }
    public class Destination1
    {
        public string CityName { get; set; }
        public string CountryCode { get; set; }
        public string CountryName { get; set; }
        public int DestinationId { get; set; }
        public string HotelName { get; set; }
        public string StateProvince { get; set; }
        public int Type { get; set; }
    }


    public class Error2
    {
        public int ErrorCode { get; set; }
        public string ErrorMessage { get; set; }
    }
}
