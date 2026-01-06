using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Response.FlightsRes
{
    // public class FlightUpdateResponse

    public class FlightUpdateResponse
    {
        public Response8 Response { get; set; }
    }
    public class Response8
    {
        public int ResponseStatus { get; set; }
        public Error8 Error { get; set; }
        public string TraceId { get; set; }
        public string Origin { get; set; }
        public string Destination { get; set; }
        public Searchresult[] SearchResults { get; set; }
    }

    public class Error8
    {
        public int ErrorCode { get; set; }
        public string ErrorMessage { get; set; }
    }

    public class Searchresult
    {
        public string AirlineCode { get; set; }
        public string AirlineName { get; set; }
        public DateTime DepartureDate { get; set; }
        public float Fare { get; set; }
        public int BaseFare { get; set; }
        public int Tax { get; set; }
        public float OtherCharges { get; set; }
        public int FuelSurcharge { get; set; }
    }
}
