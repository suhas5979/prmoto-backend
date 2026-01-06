using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Response.FlightsRes
{
   public class FlightTicketResponse
    {
        public Response77 Response { get; set; }
    }

    public class Response77
    {
        public bool B2B2BStatus { get; set; }
        public Error77 Error { get; set; }
        public int ResponseStatus { get; set; }
        public string TraceId { get; set; }
        public Response177 Response { get; set; }
    }

    public class Error77
    {
        public int ErrorCode { get; set; }
        public string ErrorMessage { get; set; }
    }

    public class Response177
    {
        public string PNR { get; set; }
        public int BookingId { get; set; }
        public bool SSRDenied { get; set; }
        public object SSRMessage { get; set; }
        public int Status { get; set; }
        public bool IsPriceChanged { get; set; }
        public bool IsTimeChanged { get; set; }
        public Flightitinerary77 FlightItinerary { get; set; }
        public int TicketStatus { get; set; }
    }

    public class Flightitinerary77
    {
        public object CommentDetails { get; set; }
        public bool IsAutoReissuanceAllowed { get; set; }
        public string IssuancePcc { get; set; }
        public int JourneyType { get; set; }
        public int TripIndicator { get; set; }
        public bool BookingAllowedForRoamer { get; set; }
        public int BookingId { get; set; }
        public bool IsCouponAppilcable { get; set; }
        public bool IsManual { get; set; }
        public string PNR { get; set; }
        public string AgentReferenceNo { get; set; }
        public bool IsDomestic { get; set; }
        public string ResultFareType { get; set; }
        public int Source { get; set; }
        public string Origin { get; set; }
        public string Destination { get; set; }
        public string AirlineCode { get; set; }
        public DateTime LastTicketDate { get; set; }
        public string ValidatingAirlineCode { get; set; }
        public string AirlineRemark { get; set; }
        public string AirlineTollFreeNo { get; set; }
        public bool IsLCC { get; set; }
        public bool NonRefundable { get; set; }
        public string FareType { get; set; }
        public object CreditNoteNo { get; set; }
        public Fare77 Fare { get; set; }
        public object CreditNoteCreatedOn { get; set; }
        public Passenger77[] Passenger { get; set; }
        public object CancellationCharges { get; set; }
        public Segment77[] Segments { get; set; }
        public Farerule77[] FareRules { get; set; }
        public Penaltycharges77 PenaltyCharges { get; set; }
        public int Status { get; set; }
        public Invoice77[] Invoice { get; set; }
        public float InvoiceAmount { get; set; }
        public string InvoiceNo { get; set; }
        public int InvoiceStatus { get; set; }
        public DateTime InvoiceCreatedOn { get; set; }
        public string Remarks { get; set; }
        public bool IsWebCheckInAllowed { get; set; }
    }

    public class Fare77
    {
        public string Currency { get; set; }
        public int BaseFare { get; set; }
        public int Tax { get; set; }
        public Taxbreakup77[] TaxBreakup { get; set; }
        public int YQTax { get; set; }
        public int AdditionalTxnFeeOfrd { get; set; }
        public int AdditionalTxnFeePub { get; set; }
        public int PGCharge { get; set; }
        public float OtherCharges { get; set; }
        public Chargebu77[] ChargeBU { get; set; }
        public float Discount { get; set; }
        public int PublishedFare { get; set; }
        public int CommissionEarned { get; set; }
        public int PLBEarned { get; set; }
        public int IncentiveEarned { get; set; }
        public float OfferedFare { get; set; }
        public int TdsOnCommission { get; set; }
        public int TdsOnPLB { get; set; }
        public int TdsOnIncentive { get; set; }
        public int ServiceFee { get; set; }
        public int TotalBaggageCharges { get; set; }
        public int TotalMealCharges { get; set; }
        public int TotalSeatCharges { get; set; }
        public int TotalSpecialServiceCharges { get; set; }
    }

    public class Taxbreakup77
    {
        public string key { get; set; }
        public float value { get; set; }
    }

    public class Chargebu77
    {
        public string key { get; set; }
        public float value { get; set; }
    }

    public class Penaltycharges77
    {
    }

    public class Passenger77
    {
        public object DocumentDetails { get; set; }
        public int PaxId { get; set; }
        public string Title { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public int PaxType { get; set; }
        public DateTime DateOfBirth { get; set; }
        public int Gender { get; set; }
        public bool IsPANRequired { get; set; }
        public bool IsPassportRequired { get; set; }
        public string PAN { get; set; }
        public string PassportNo { get; set; }
        public DateTime PassportExpiry { get; set; }
        public string AddressLine1 { get; set; }
        public Fare177 Fare { get; set; }
        public string City { get; set; }
        public string CountryCode { get; set; }
        public string CountryName { get; set; }
        public string Nationality { get; set; }
        public string ContactNo { get; set; }
        public string Email { get; set; }
        public bool IsLeadPax { get; set; }
        public string FFAirlineCode { get; set; }
        public string FFNumber { get; set; }
        public Baggage77[] Baggage { get; set; }
        public Mealdynamic77[] MealDynamic { get; set; }
        public Seatdynamic77[] SeatDynamic { get; set; }
        public object[] Ssr { get; set; }
        public Ticket77 Ticket { get; set; }
        public string GSTCompanyAddress { get; set; }
        public string GSTCompanyContactNumber { get; set; }
        public string GSTCompanyEmail { get; set; }
        public string GSTCompanyName { get; set; }
        public string GSTNumber { get; set; }
        public Segmentadditionalinfo77[] SegmentAdditionalInfo { get; set; }
    }

    public class Fare177
    {
        public string Currency { get; set; }
        public int BaseFare { get; set; }
        public int Tax { get; set; }
        public Taxbreakup177[] TaxBreakup { get; set; }
        public int YQTax { get; set; }
        public int AdditionalTxnFeeOfrd { get; set; }
        public int AdditionalTxnFeePub { get; set; }
        public int PGCharge { get; set; }
        public float OtherCharges { get; set; }
        public Chargebu177[] ChargeBU { get; set; }
        public float Discount { get; set; }
        public int PublishedFare { get; set; }
        public int CommissionEarned { get; set; }
        public int PLBEarned { get; set; }
        public int IncentiveEarned { get; set; }
        public float OfferedFare { get; set; }
        public int TdsOnCommission { get; set; }
        public int TdsOnPLB { get; set; }
        public int TdsOnIncentive { get; set; }
        public int ServiceFee { get; set; }
        public int TotalBaggageCharges { get; set; }
        public int TotalMealCharges { get; set; }
        public int TotalSeatCharges { get; set; }
        public int TotalSpecialServiceCharges { get; set; }
    }

    public class Taxbreakup177
    {
        public string key { get; set; }
        public float value { get; set; }
    }

    public class Chargebu177
    {
        public string key { get; set; }
        public float value { get; set; }
    }

    public class Ticket77
    {
        public int TicketId { get; set; }
        public string TicketNumber { get; set; }
        public DateTime IssueDate { get; set; }
        public string ValidatingAirline { get; set; }
        public string Remarks { get; set; }
        public string ServiceFeeDisplayType { get; set; }
        public string Status { get; set; }
        public string ConjunctionNumber { get; set; }
        public string TicketType { get; set; }
    }

    public class Baggage77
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

    public class Mealdynamic77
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

    public class Seatdynamic77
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
        public int Price { get; set; }
    }

    public class Segmentadditionalinfo77
    {
        public string FareBasis { get; set; }
        public string NVA { get; set; }
        public string NVB { get; set; }
        public string Baggage { get; set; }
        public string Meal { get; set; }
        public string Seat { get; set; }
        public string SpecialService { get; set; }
    }

    public class Segment77
    {
        public string Baggage { get; set; }
        public string CabinBaggage { get; set; }
        public int CabinClass { get; set; }
        public int TripIndicator { get; set; }
        public int SegmentIndicator { get; set; }
        public Airline77 Airline { get; set; }
        public string AirlinePNR { get; set; }
        public Origin77 Origin { get; set; }
        public Destination77 Destination { get; set; }
        public int Duration { get; set; }
        public int GroundTime { get; set; }
        public int Mile { get; set; }
        public bool StopOver { get; set; }
        public string FlightInfoIndex { get; set; }
        public string StopPoint { get; set; }
        public DateTime StopPointArrivalTime { get; set; }
        public DateTime StopPointDepartureTime { get; set; }
        public string Craft { get; set; }
        public object Remark { get; set; }
        public bool IsETicketEligible { get; set; }
        public string FlightStatus { get; set; }
        public string Status { get; set; }
    }

    public class Airline77
    {
        public string AirlineCode { get; set; }
        public string AirlineName { get; set; }
        public string FlightNumber { get; set; }
        public string FareClass { get; set; }
        public string OperatingCarrier { get; set; }
    }

    public class Origin77
    {
        public Airport77 Airport { get; set; }
        public DateTime DepTime { get; set; }
    }

    public class Airport77
    {
        public string AirportCode { get; set; }
        public string AirportName { get; set; }
        public string Terminal { get; set; }
        public string CityCode { get; set; }
        public string CityName { get; set; }
        public string CountryCode { get; set; }
        public string CountryName { get; set; }
    }

    public class Destination77
    {
        public Airport177 Airport { get; set; }
        public DateTime ArrTime { get; set; }
    }

    public class Airport177
    {
        public string AirportCode { get; set; }
        public string AirportName { get; set; }
        public string Terminal { get; set; }
        public string CityCode { get; set; }
        public string CityName { get; set; }
        public string CountryCode { get; set; }
        public string CountryName { get; set; }
    }

    public class Farerule77
    {
        public string Origin { get; set; }
        public string Destination { get; set; }
        public string Airline { get; set; }
        public string FareBasisCode { get; set; }
        public string FareRuleDetail { get; set; }
        public object FareRestriction { get; set; }
    }

    public class Invoice77
    {
        public object CreditNoteGSTIN { get; set; }
        public object GSTIN { get; set; }
        public DateTime InvoiceCreatedOn { get; set; }
        public int InvoiceId { get; set; }
        public string InvoiceNo { get; set; }
        public float InvoiceAmount { get; set; }
        public string Remarks { get; set; }
        public int InvoiceStatus { get; set; }
    }
}

