using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Request.FlightsReq
{
  public class FlightSearchRequest
    {
        [Required]
        public string EndUserIp { get; set; }
        [Required]
        public string TokenId { get; set; }
        [Required]
        public string AdultCount { get; set; }
        [Required]
        public string ChildCount { get; set; }
        [Required]
        public string InfantCount { get; set; }     
        public string DirectFlight { get; set; }     
        public string OneStopFlight { get; set; }
        [Required]
        public string JourneyType { get; set; }
        public string[] PreferredAirlines { get; set; }
        [Required]
        public List<Segment> Segments { get; set; }
        public object Sources { get; set; }
    }
    public class Segment
    {
        [Required]
        public string Origin { get; set; }
        [Required]
        public string Destination { get; set; }
        [Required]
        public string FlightCabinClass { get; set; }
        [Required]
        public string PreferredDepartureTime { get; set; }
        [Required]
        public string PreferredArrivalTime { get; set; }
    }
}
    

