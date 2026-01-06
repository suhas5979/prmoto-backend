using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Request.FlightsReq
{
   public class FlightTicketRequest
    {
        
        public string PreferredCurrency { get; set; }
        [Required]
        public string ResultIndex { get; set; }
        
        public string AgentReferenceNo { get; set; }
        [Required]
        public List<Passenger> Passengers { get; set; }
        [Required]
        public string EndUserIp { get; set; }
        [Required]
        public string TokenId { get; set; }
        [Required]
        public string TraceId { get; set; }
    }

    public class Passenger
    {
        [Required]
        public string Title { get; set; }
        [Required]
        public string FirstName { get; set; }
        [Required]
        public string LastName { get; set; }
        [Required]
        public int PaxType { get; set; }
        public DateTime DateOfBirth { get; set; }
        [Required]
        public int Gender { get; set; }
        public string PassportNo { get; set; }
        public DateTime PassportExpiry { get; set; }
        [Required]
        public string AddressLine1 { get; set; }
        public string AddressLine2 { get; set; }
        public Fare Fare { get; set; }
        [Required]
        public string City { get; set; }
        [Required]
        public string CountryCode { get; set; }
        [Required]
        public string CountryName { get; set; }
        [Required]
        public string Nationality { get; set; }
        [Required]
        public string ContactNo { get; set; }
        [Required]
        public string Email { get; set; }
        [Required]
        public bool IsLeadPax { get; set; }
        public string FFAirlineCode { get; set; }
        public string FFNumber { get; set; }
        public List<Baggage> Baggage { get; set; }
        public List<Mealdynamic> MealDynamic { get; set; }
        public List<Seatdynamic> SeatDynamic { get; set; }
        
        public string GSTCompanyAddress { get; set; }
        
        public string GSTCompanyContactNumber { get; set; }
        
        public string GSTCompanyName { get; set; }
       
        public string GSTNumber { get; set; }
       
        public string GSTCompanyEmail { get; set; }
    }

    public class Fare
    {
        [Required]
        public decimal BaseFare { get; set; }
        [Required]
        public decimal Tax { get; set; }
        [Required]
        public decimal YQTax { get; set; }
        [Required]
        public decimal AdditionalTxnFeePub { get; set; }
        [Required]
        public decimal AdditionalTxnFeeOfrd { get; set; }
        [Required]
        public decimal OtherCharges { get; set; }
    }

    public class Baggage
    {
        public string AirlineCode { get; set; }
        public string FlightNumber { get; set; }
        [Required]
        public int WayType { get; set; }
        [Required]
        public string Code { get; set; }
        [Required]
        public int Description { get; set; }
        [Required]
        public decimal Weight { get; set; }
        [Required]
        public string Currency { get; set; }
        [Required]
        public decimal Price { get; set; }
        [Required]
        public string Origin { get; set; }
        [Required]
        public string Destination { get; set; }
    }

    public class Mealdynamic
    {
        public string AirlineCode { get; set; }
        public string FlightNumber { get; set; }
        [Required]
        public int WayType { get; set; }
        [Required]
        public string Code { get; set; }
        [Required]
        public int Description { get; set; }
       
        public string AirlineDescription { get; set; }
        [Required]
        public int Quantity { get; set; }
        [Required]
        public string Currency { get; set; }
        [Required]
        public int Price { get; set; }
        [Required]
        public string Origin { get; set; }
        [Required]
        public string Destination { get; set; }
    }

    public class Seatdynamic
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
        public object SeatNo { get; set; }
        public int SeatType { get; set; }
        public int SeatWayType { get; set; }
        public int Compartment { get; set; }
        public int Deck { get; set; }
        public string Currency { get; set; }
        public decimal Price { get; set; }
    }

}



