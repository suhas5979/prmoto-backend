using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Response.FlightsRes
{
   public class FlightPriceRBDResponse
    {
        public Response02 Response { get; set; }
    }

    public class Response02
    {
        public int ResponseStatus { get; set; }
        public Error02 Error { get; set; }
        public string TraceId { get; set; }
        public string Origin { get; set; }
        public string Destination { get; set; }
        public bool IsPriceChange { get; set; }
        public bool IsPriced { get; set; }
        public Result02[][] Results { get; set; }
    }

    public class Error02
    {
        public int ErrorCode { get; set; }
        public string ErrorMessage { get; set; }
    }

    public class Result02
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
        public Fare02 Fare { get; set; }
        public Farebreakdown02[] FareBreakdown { get; set; }
        public Segment02[][] Segments { get; set; }
        public string LastTicketDate { get; set; }
        public object TicketAdvisory { get; set; }
        public Farerule02[] FareRules { get; set; }
        public string AirlineCode { get; set; }
        public string ValidatingAirline { get; set; }
        public Fareclassification02 FareClassification { get; set; }
    }

    public class Fare02
    {
        public string Currency { get; set; }
        public int BaseFare { get; set; }
        public int Tax { get; set; }
        public Taxbreakup02[] TaxBreakup { get; set; }
        public int YQTax { get; set; }
        public int AdditionalTxnFeeOfrd { get; set; }
        public int AdditionalTxnFeePub { get; set; }
        public int PGCharge { get; set; }
        public float OtherCharges { get; set; }
        public Chargebu02[] ChargeBU { get; set; }
        public int Discount { get; set; }
        public int PublishedFare { get; set; }
        public float CommissionEarned { get; set; }
        public int PLBEarned { get; set; }
        public int IncentiveEarned { get; set; }
        public float OfferedFare { get; set; }
        public float TdsOnCommission { get; set; }
        public int TdsOnPLB { get; set; }
        public int TdsOnIncentive { get; set; }
        public int ServiceFee { get; set; }
        public int TotalBaggageCharges { get; set; }
        public int TotalMealCharges { get; set; }
        public int TotalSeatCharges { get; set; }
        public int TotalSpecialServiceCharges { get; set; }
    }

    public class Taxbreakup02
    {
        public string key { get; set; }
        public int value { get; set; }
    }

    public class Chargebu02
    {
        public string key { get; set; }
        public float value { get; set; }
    }

    public class Fareclassification02
    {
        public string Color { get; set; }
        public string Type { get; set; }
    }

    public class Farebreakdown02
    {
        public string Currency { get; set; }
        public int PassengerType { get; set; }
        public int PassengerCount { get; set; }
        public int BaseFare { get; set; }
        public int Tax { get; set; }
        public Taxbreakup102[] TaxBreakUp { get; set; }
        public int YQTax { get; set; }
        public int AdditionalTxnFeeOfrd { get; set; }
        public int AdditionalTxnFeePub { get; set; }
        public int PGCharge { get; set; }
        public int SupplierReissueCharges { get; set; }
    }

    public class Taxbreakup102
    {
        public string key { get; set; }
        public int value { get; set; }
    }

    public class Segment02
    {
        public object Baggage { get; set; }
        public object CabinBaggage { get; set; }
        public int CabinClass { get; set; }
        public int TripIndicator { get; set; }
        public int SegmentIndicator { get; set; }
        public Airline02 Airline { get; set; }
        public Origin02 Origin { get; set; }
        public Destination02 Destination { get; set; }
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

    public class Airline02
    {
        public string AirlineCode { get; set; }
        public string AirlineName { get; set; }
        public string FlightNumber { get; set; }
        public string FareClass { get; set; }
        public string OperatingCarrier { get; set; }
    }

    public class Origin02
    {
        public Airport02 Airport { get; set; }
        public DateTime DepTime { get; set; }
    }

    public class Airport02
    {
        public string AirportCode { get; set; }
        public string AirportName { get; set; }
        public string Terminal { get; set; }
        public string CityCode { get; set; }
        public string CityName { get; set; }
        public string CountryCode { get; set; }
        public string CountryName { get; set; }
    }

    public class Destination02
    {
        public Airport102 Airport { get; set; }
        public DateTime ArrTime { get; set; }
    }

    public class Airport102
    {
        public string AirportCode { get; set; }
        public string AirportName { get; set; }
        public string Terminal { get; set; }
        public string CityCode { get; set; }
        public string CityName { get; set; }
        public string CountryCode { get; set; }
        public string CountryName { get; set; }
    }

    public class Farerule02
    {
        public string Origin { get; set; }
        public string Destination { get; set; }
        public string Airline { get; set; }
        public string FareBasisCode { get; set; }
        public object FareRuleDetail { get; set; }
        public object FareRestriction { get; set; }
    }
}


