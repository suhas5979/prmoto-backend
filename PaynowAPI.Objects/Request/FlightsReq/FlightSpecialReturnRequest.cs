using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Request.FlightsReq
{
  public  class FlightSpecialReturnRequest
    {
        public string EndUserIp { get; set; }
        public string TokenId { get; set; }
        public string AdultCount { get; set; }
        public string ChildCount { get; set; }
        public string InfantCount { get; set; }
        public string DirectFlight { get; set; }
        public string OneStopFlight { get; set; }
        public string JourneyType { get; set; }
        public object PreferredAirlines { get; set; }
        public Segment5[] Segments { get; set; }
        public string[] Sources { get; set; }
    }

    public class Segment5
    {
        public string Origin { get; set; }
        public string Destination { get; set; }
        public string FlightCabinClass { get; set; }
        public string PreferredDepartureTime { get; set; }
        public string PreferredArrivalTime { get; set; }
    }

}


    

