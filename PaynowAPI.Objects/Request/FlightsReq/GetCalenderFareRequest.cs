using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Request.FlightsReq
{
   public class GetCalenderFareRequest
    {
        [Required]
        public string JourneyType { get; set; }
        [Required]
        public string EndUserIp { get; set; }
        [Required]
        public string TokenId { get; set; }
        public object PreferredAirlines { get; set; }
        [Required]
        public List<Segment22> Segments { get; set; }
        public object Sources { get; set; }
    }
    public class Segment22
    {
        [Required]
        public string Origin { get; set; }
        [Required]
        public string Destination { get; set; }
        [Required]
        public string FlightCabinClass { get; set; }
        [Required]
        public DateTime PreferredDepartureTime { get; set; }
    }

}
