using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Response.FlightsRes
{
    public class GetCalenderFareResponse
    {
        public Response7 Response { get; set; }
    }

    public class Response7
    {
        public int ResponseStatus { get; set; }
        public Error7 Error { get; set; }
        public string TraceId { get; set; }
        public string Origin { get; set; }
        public string Destination { get; set; }
        public Searchresult7[] SearchResults { get; set; }
    }

    public class Error7
    {
        public int ErrorCode { get; set; }
        public string ErrorMessage { get; set; }
    }

    public class Searchresult7
    {
        public string AirlineCode { get; set; }
        public string AirlineName { get; set; }
        public DateTime DepartureDate { get; set; }
        public bool IsLowestFareOfMonth { get; set; }
        public float Fare { get; set; }
        public float BaseFare { get; set; }
        public float Tax { get; set; }
        public float OtherCharges { get; set; }
        public float FuelSurcharge { get; set; }
    }
}
