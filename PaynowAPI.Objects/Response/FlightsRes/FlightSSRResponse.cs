using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Response.FlightsRes
{

    public class FlightSSRResponse
    {
        public Response44 Response { get; set; }
    }

    public class Response44
    {
        public int ResponseStatus { get; set; }
        public Error44 Error { get; set; }
        public string TraceId { get; set; }
        public Baggage[][] Baggage { get; set; }
        public Mealdynamic[][] MealDynamic { get; set; }
        public Seatdynamic[] SeatDynamic { get; set; }
    }

    public class Error44
    {
        public int ErrorCode { get; set; }
        public string ErrorMessage { get; set; }
    }

    public class Baggage
    {
        public string AirlineCode { get; set; }
        public string FlightNumber { get; set; }
        public int WayType { get; set; }
        public string Code { get; set; }
        public int Description { get; set; }
        public int Weight { get; set; }
        public string Currency { get; set; }
        public int Price { get; set; }
        public string Origin { get; set; }
        public string Destination { get; set; }
    }

    public class Mealdynamic
    {
        public string AirlineCode { get; set; }
        public string FlightNumber { get; set; }
        public int WayType { get; set; }
        public string Code { get; set; }
        public int Description { get; set; }
        public string AirlineDescription { get; set; }
        public int Quantity { get; set; }
        public string Currency { get; set; }
        public int Price { get; set; }
        public string Origin { get; set; }
        public string Destination { get; set; }
    }

    public class Seatdynamic
    {
        public Segmentseat[] SegmentSeat { get; set; }
    }

    public class Segmentseat
    {
        public Rowseat[] RowSeats { get; set; }
    }

    public class Rowseat
    {
        public Seat[] Seats { get; set; }
    }

    public class Seat
    {
        public string AirlineCode { get; set; }
        public string FlightNumber { get; set; }
        public string CraftType { get; set; }
        public string Origin { get; set; }
        public string Destination { get; set; }
        public int AvailablityType { get; set; }
        public int Description { get; set; }
        public string Code { get; set; }
        public string RowNo { get; set; }
        public string SeatNo { get; set; }
        public int SeatType { get; set; }
        public int SeatWayType { get; set; }
        public int Compartment { get; set; }
        public int Deck { get; set; }
        public string Currency { get; set; }
        public int Price { get; set; }
    }
}