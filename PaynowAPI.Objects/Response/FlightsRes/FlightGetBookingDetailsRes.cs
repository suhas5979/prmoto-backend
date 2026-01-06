using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Response.FlightsRes
{
  public  class FlightGetBookingDetailsRes
    {
        public Response55 Response { get; set; }
    }

    public class Response55
    {
        public Error55 Error { get; set; }
        public int ResponseStatus { get; set; }
        public string TraceId { get; set; }
        public Flightitinerary55 FlightItinerary { get; set; }
    }

    public class Error55
    {
        public int ErrorCode { get; set; }
        public string ErrorMessage { get; set; }
    }

    public class Flightitinerary55
    {
        public string AgentRemarks { get; set; }
        public object CommentDetails { get; set; }
        public string IssuancePcc { get; set; }
        public int JourneyType { get; set; }
        public int TripIndicator { get; set; }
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
        public Fare55 Fare { get; set; }
        public object CreditNoteCreatedOn { get; set; }
        public Passenger55[] Passenger { get; set; }
        public object CancellationCharges { get; set; }
        public Segment55[] Segments { get; set; }
        public Farerule55[] FareRules { get; set; }
        public object[] MiniFareRules { get; set; }
        public Penaltycharges55 PenaltyCharges { get; set; }
        public int Status { get; set; }
        public Invoice[] Invoice { get; set; }
        public int InvoiceAmount { get; set; }
        public string InvoiceNo { get; set; }
        public int InvoiceStatus { get; set; }
        public DateTime InvoiceCreatedOn { get; set; }
        public string Remarks { get; set; }
        public bool IsWebCheckInAllowed { get; set; }
    }

    public class Fare55
    {
        public string Currency { get; set; }
        public int BaseFare { get; set; }
        public int Tax { get; set; }
        public Taxbreakup55[] TaxBreakup { get; set; }
        public int YQTax { get; set; }
        public int AdditionalTxnFeeOfrd { get; set; }
        public int AdditionalTxnFeePub { get; set; }
        public int PGCharge { get; set; }
        public int OtherCharges { get; set; }
        public Chargebu55[] ChargeBU { get; set; }
        public int Discount { get; set; }
        public int PublishedFare { get; set; }
        public int CommissionEarned { get; set; }
        public int PLBEarned { get; set; }
        public int IncentiveEarned { get; set; }
        public int OfferedFare { get; set; }
        public int TdsOnCommission { get; set; }
        public int TdsOnPLB { get; set; }
        public int TdsOnIncentive { get; set; }
        public int ServiceFee { get; set; }
        public int TotalBaggageCharges { get; set; }
        public int TotalMealCharges { get; set; }
        public int TotalSeatCharges { get; set; }
        public int TotalSpecialServiceCharges { get; set; }
    }

    public class Taxbreakup55
    {
        public string key { get; set; }
        public int value { get; set; }
    }

    public class Chargebu55
    {
        public string key { get; set; }
        public int value { get; set; }
    }

    public class Penaltycharges55
    {
        public string ReissueCharge { get; set; }
        public string CancellationCharge { get; set; }
    }

    public class Passenger55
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
        public string AddressLine1 { get; set; }
        public Fare155 Fare { get; set; }
        public string City { get; set; }
        public string CountryCode { get; set; }
        public string Nationality { get; set; }
        public string ContactNo { get; set; }
        public string Email { get; set; }
        public bool IsLeadPax { get; set; }
        public object FFAirlineCode { get; set; }
        public object FFNumber { get; set; }
        public Baggage55[] Baggage { get; set; }
        public Mealdynamic55[] MealDynamic { get; set; }
        public Seatdynamic55[] SeatDynamic { get; set; }
        public Ssr55[] Ssr { get; set; }
        public Ticket55 Ticket { get; set; }
        public Segmentadditionalinfo55[] SegmentAdditionalInfo { get; set; }
    }

    public class Fare155
    {
        public string Currency { get; set; }
        public int BaseFare { get; set; }
        public int Tax { get; set; }
        public Taxbreakup155[] TaxBreakup { get; set; }
        public int YQTax { get; set; }
        public int AdditionalTxnFeeOfrd { get; set; }
        public int AdditionalTxnFeePub { get; set; }
        public int PGCharge { get; set; }
        public int OtherCharges { get; set; }
        public Chargebu155[] ChargeBU { get; set; }
        public int Discount { get; set; }
        public int PublishedFare { get; set; }
        public int CommissionEarned { get; set; }
        public int PLBEarned { get; set; }
        public int IncentiveEarned { get; set; }
        public int OfferedFare { get; set; }
        public int TdsOnCommission { get; set; }
        public int TdsOnPLB { get; set; }
        public int TdsOnIncentive { get; set; }
        public int ServiceFee { get; set; }
        public int TotalBaggageCharges { get; set; }
        public int TotalMealCharges { get; set; }
        public int TotalSeatCharges { get; set; }
        public int TotalSpecialServiceCharges { get; set; }
    }

    public class Taxbreakup155
    {
        public string key { get; set; }
        public int value { get; set; }
    }

    public class Chargebu155
    {
        public string key { get; set; }
        public int value { get; set; }
    }

    public class Ticket55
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

    public class Baggage55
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
        public string Text { get; set; }
    }

    public class Mealdynamic55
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

    public class Seatdynamic55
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

    public class Ssr55
    {
        public string Detail { get; set; }
        public string SsrCode { get; set; }
        public object SsrStatus { get; set; }
        public int Status { get; set; }
    }

    public class Segmentadditionalinfo55
    {
        public string FareBasis { get; set; }
        public string NVA { get; set; }
        public string NVB { get; set; }
        public string Baggage { get; set; }
        public string Meal { get; set; }
        public string Seat { get; set; }
        public string SpecialService { get; set; }
    }

    public class Segment55
    {
        public object Baggage { get; set; }
        public object CabinBaggage { get; set; }
        public int CabinClass { get; set; }
        public int TripIndicator { get; set; }
        public int SegmentIndicator { get; set; }
        public Airline55 Airline { get; set; }
        public string AirlinePNR { get; set; }
        public Origin55 Origin { get; set; }
        public Destination55 Destination { get; set; }
        public int Duration { get; set; }
        public int GroundTime { get; set; }
        public int Mile { get; set; }
        public bool StopOver { get; set; }
        public string FlightInfoIndex { get; set; }
        public string StopPoint { get; set; }
        public object StopPointArrivalTime { get; set; }
        public object StopPointDepartureTime { get; set; }
        public string Craft { get; set; }
        public object Remark { get; set; }
        public bool IsETicketEligible { get; set; }
        public string FlightStatus { get; set; }
        public string Status { get; set; }
    }

    public class Airline55
    {
        public string AirlineCode { get; set; }
        public string AirlineName { get; set; }
        public string FlightNumber { get; set; }
        public string FareClass { get; set; }
        public string OperatingCarrier { get; set; }
    }

    public class Origin55
    {
        public Airport55 Airport { get; set; }
        public DateTime DepTime { get; set; }
    }

    public class Airport55
    {
        public string AirportCode { get; set; }
        public string AirportName { get; set; }
        public string Terminal { get; set; }
        public string CityCode { get; set; }
        public string CityName { get; set; }
        public string CountryCode { get; set; }
        public string CountryName { get; set; }
    }

    public class Destination55
    {
        public Airport155 Airport { get; set; }
        public DateTime ArrTime { get; set; }
    }

    public class Airport155
    {
        public string AirportCode { get; set; }
        public string AirportName { get; set; }
        public string Terminal { get; set; }
        public string CityCode { get; set; }
        public string CityName { get; set; }
        public string CountryCode { get; set; }
        public string CountryName { get; set; }
    }

    public class Farerule55
    {
        public string Origin { get; set; }
        public string Destination { get; set; }
        public string Airline { get; set; }
        public string FareBasisCode { get; set; }
        public string FareRuleDetail { get; set; }
        public string FareRestriction { get; set; }
        public string FareFamilyCode { get; set; }
        public string FareRuleIndex { get; set; }
    }

    public class Invoice
    {
        public object CreditNoteGSTIN { get; set; }
        public object GSTIN { get; set; }
        public DateTime InvoiceCreatedOn { get; set; }
        public int InvoiceId { get; set; }
        public string InvoiceNo { get; set; }
        public int InvoiceAmount { get; set; }
        public string Remarks { get; set; }
        public int InvoiceStatus { get; set; }
    }

}


