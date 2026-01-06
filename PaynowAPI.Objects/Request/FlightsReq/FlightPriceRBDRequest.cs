using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Request.FlightsReq
{
   public class FlightPriceRBDRequest
    {
        [Required]
        public string AdultCount { get; set; }
        [Required]
        public string ChildCount { get; set; }
        [Required]
        public string InfantCount { get; set; }
        [Required]
        public string EndUserIp { get; set; }
        [Required]
        public string TokenId { get; set; }
        [Required]
        public string TraceId { get; set; }
        [Required]
        public Airsearchresult[] AirSearchResult { get; set; }
    }

    public class Airsearchresult
    {
        [Required]
        public string ResultIndex { get; set; }
        [Required]
        public int Source { get; set; }
        [Required]
        public bool IsLCC { get; set; }
        [Required]
        public bool IsRefundable { get; set; }
        [Required]
        public string AirlineRemark { get; set; }
        [Required]
        public Segment90[][] Segments { get; set; }
    }

    public class Segment90
    {
        [Required]
        public int TripIndicator { get; set; }
        [Required]
        public int SegmentIndicator { get; set; }
        [Required]
        public Airline Airline { get; set; }
    }

    public class Airline
    {
        public string AirlineCode { get; set; }
        public string AirlineName { get; set; }
        [Required]
        public string FlightNumber { get; set; }
        [Required]
        public string FareClass { get; set; }
        [Required]
        public string OperatingCarrier { get; set; }
    }
}

    

