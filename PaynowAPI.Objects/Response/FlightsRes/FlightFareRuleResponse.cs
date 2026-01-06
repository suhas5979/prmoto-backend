using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Response.FlightsRes
{
  public  class FlightFareRuleResponse
    {
        public Response5 Response { get; set; }
    }

    public class Response5
    {
        public Error5 Error { get; set; }
        public Farerule3[] FareRules { get; set; }
        public int ResponseStatus { get; set; }
        public string TraceId { get; set; }
    }

    public class Error5
    {
        public int ErrorCode { get; set; }
        public string ErrorMessage { get; set; }
    }

    public class Farerule3
    {
        public string Airline { get; set; }
        public DateTime DepartureTime { get; set; }
        public string Destination { get; set; }
        public string FareBasisCode { get; set; }
        public object FareRestriction { get; set; }
        public string FareRuleDetail { get; set; }
        public int FlightId { get; set; }
        public string Origin { get; set; }
        public DateTime ReturnDate { get; set; }
    }

}



