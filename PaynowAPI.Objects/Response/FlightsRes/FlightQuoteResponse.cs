using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Response.FlightsRes
{
  public  class FlightQuoteResponse
    {
        public Response22 Response { get; set; }
    }

    public class Response22
    {
        public Error22 Error { get; set; }
        public object FlightDetailChangeInfo { get; set; }
        public bool IsPriceChanged { get; set; }
        public int ResponseStatus { get; set; }
        public Results22 Results { get; set; }
        public string TraceId { get; set; }
    }

    public class Error22
    {
        public int ErrorCode { get; set; }
        public string ErrorMessage { get; set; }
    }

    public class Results22
    {
        public bool IsHoldAllowedWithSSR { get; set; }
        public string ResultIndex { get; set; }
        public int Source { get; set; }
        public bool IsLCC { get; set; }
        public bool IsRefundable { get; set; }
        public bool IsPanRequiredAtBook { get; set; }
        public bool IsPanRequiredAtTicket { get; set; }
        public bool IsPassportRequiredAtBook { get; set; }
        public bool IsPassportRequiredAtTicket { get; set; }
        public bool GSTAllowed { get; set; }
        public bool IsCouponAppilcable { get; set; }
        public bool IsGSTMandatory { get; set; }
        public string AirlineRemark { get; set; }
        public string ResultFareType { get; set; }
        public Fare22 Fare { get; set; }
        public Farebreakdown22[] FareBreakdown { get; set; }
        public Segment22[][] Segments { get; set; }
        public object LastTicketDate { get; set; }
        public object TicketAdvisory { get; set; }
        public Farerule22[] FareRules { get; set; }
        public string AirlineCode { get; set; }
        public string ValidatingAirline { get; set; }
    }

    public class Fare22
    {
        public string Currency { get; set; }
        public int BaseFare { get; set; }
        public int Tax { get; set; }
        public Taxbreakup22[] TaxBreakup { get; set; }
        public int YQTax { get; set; }
        public int AdditionalTxnFeeOfrd { get; set; }
        public int AdditionalTxnFeePub { get; set; }
        public int PGCharge { get; set; }
        public float OtherCharges { get; set; }
        public Chargebu22[] ChargeBU { get; set; }
        public int Discount { get; set; }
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

    public class Taxbreakup22
    {
        public string key { get; set; }
        public int value { get; set; }
    }

    public class Chargebu22
    {
        public string key { get; set; }
        public float value { get; set; }
    }

    public class Farebreakdown22
    {
        public string Currency { get; set; }
        public int PassengerType { get; set; }
        public int PassengerCount { get; set; }
        public int BaseFare { get; set; }
        public int Tax { get; set; }
        public Taxbreakup122[] TaxBreakUp { get; set; }
        public int YQTax { get; set; }
        public int AdditionalTxnFeeOfrd { get; set; }
        public int AdditionalTxnFeePub { get; set; }
        public int PGCharge { get; set; }
        public int SupplierReissueCharges { get; set; }
    }

    public class Taxbreakup122
    {
        public string key { get; set; }
        public int value { get; set; }
    }

    public class Segment22
    {
        public string Baggage { get; set; }
        public string CabinBaggage { get; set; }
        public int CabinClass { get; set; }
        public int TripIndicator { get; set; }
        public int SegmentIndicator { get; set; }
        public Airline22 Airline { get; set; }
        public Origin22 Origin { get; set; }
        public Destination22 Destination { get; set; }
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

    public class Airline22
    {
        public string AirlineCode { get; set; }
        public string AirlineName { get; set; }
        public string FlightNumber { get; set; }
        public string FareClass { get; set; }
        public string OperatingCarrier { get; set; }
    }

    public class Origin22
    {
        public Airport22 Airport { get; set; }
        public DateTime DepTime { get; set; }
    }

    public class Airport22
    {
        public string AirportCode { get; set; }
        public string AirportName { get; set; }
        public string Terminal { get; set; }
        public string CityCode { get; set; }
        public string CityName { get; set; }
        public string CountryCode { get; set; }
        public string CountryName { get; set; }
    }

    public class Destination22
    {
        public Airport122 Airport { get; set; }
        public DateTime ArrTime { get; set; }
    }

    public class Airport122
    {
        public string AirportCode { get; set; }
        public string AirportName { get; set; }
        public string Terminal { get; set; }
        public string CityCode { get; set; }
        public string CityName { get; set; }
        public string CountryCode { get; set; }
        public string CountryName { get; set; }
    }

    public class Farerule22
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
}

