using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Response.SightSeenRes
{
  //  public class SightSeenBookResponse
   // {
        public class Error4
        {
            public int ErrorCode { get; set; }
            public string ErrorMessage { get; set; }
        }

        public class GST4
        {
            public int CGSTAmount { get; set; }
            public int CGSTRate { get; set; }
            public int CessAmount { get; set; }
            public double CessRate { get; set; }
            public int IGSTAmount { get; set; }
            public int IGSTRate { get; set; }
            public int SGSTAmount { get; set; }
            public int SGSTRate { get; set; }
            public int TaxableAmount { get; set; }
        }

        public class Price4
        {
            public string CurrencyCode { get; set; }
            public double BasePrice { get; set; }
            public int Tax { get; set; }
            public int OtherCharges { get; set; }
            public int Discount { get; set; }
            public double PublishedPrice { get; set; }
            public double PublishedPriceRoundedOff { get; set; }
            public double OfferedPrice { get; set; }
            public double OfferedPriceRoundedOff { get; set; }
            public double AgentCommission { get; set; }
            public int AgentMarkUp { get; set; }
            public int ServiceTax { get; set; }
            public double TDS { get; set; }
            public int TotalGSTAmount { get; set; }
            public GST4 GST { get; set; }
        }

        public class SightseeingCancellationPolicy4
        {
            public int Charge { get; set; }
            public int ChargeType { get; set; }
            public string Currency { get; set; }
            public DateTime FromDate { get; set; }
            public DateTime ToDate { get; set; }
        }

        public class Sightseeing
        {
            public string CityCode { get; set; }
            public string CityName { get; set; }
            public string SightseeingCode { get; set; }
            public string SightseeingName { get; set; }
            public DateTime SightseeingDate { get; set; }
            public string Description { get; set; }
            public int NumOfPax { get; set; }
            public int AdultCount { get; set; }
            public int ChildCount { get; set; }
            public Price Price { get; set; }
            public DateTime LastCancellationDate { get; set; }
            public object SupplierPrice { get; set; }
            public List<SightseeingCancellationPolicy4> SightseeingCancellationPolicy { get; set; }
            public string CancellationPolicy { get; set; }
        }

        public class Passenger
        {
            public int Age { get; set; }
            public string AgeBandDesc { get; set; }
            public string ContactNo { get; set; }
            public DateTime DateOfBirth { get; set; }
            public string Email { get; set; }
            public string FirstName { get; set; }
            public string LastName { get; set; }
            public bool LeadPassenger { get; set; }
            public string PAN { get; set; }
            public string PassportNo { get; set; }
            public int PaxId { get; set; }
            public int PaxType { get; set; }
            public string Title { get; set; }
        }

        public class BookingHistory
        {
            public int CreatedBy { get; set; }
            public string CreatedByName { get; set; }
            public DateTime CreatedOn { get; set; }
            public int EventCategory { get; set; }
            public int LastModifiedBy { get; set; }
            public string LastModifiedByName { get; set; }
            public DateTime LastModifiedOn { get; set; }
            public string Remarks { get; set; }
        }

        public class Itinerary
        {
            public object HotelCode { get; set; }
            public bool IsCorporate { get; set; }
            public List<Sightseeing> Sightseeings { get; set; }
            public int BookingId { get; set; }
            public string ConfirmationNo { get; set; }
            public string BookingRefNo { get; set; }
            public bool IsDomestic { get; set; }
            public string CityCode { get; set; }
            public string CityName { get; set; }
            public string SightseeingCode { get; set; }
            public string SightseeingName { get; set; }
            public DateTime SightseeingDate { get; set; }
            public List<string> SpecialItem { get; set; }
            public string Description { get; set; }
            public string SightseeingNorms { get; set; }
            public int NumOfPax { get; set; }
            public int AdultCount { get; set; }
            public int ChildCount { get; set; }
            public string GuestNationality { get; set; }
            public List<string> PaxNames { get; set; }
            public Price4 Price { get; set; }
            public DateTime LastCancellationDate { get; set; }
            public List<SightseeingCancellationPolicy> SightseeingCancellationPolicy { get; set; }
            public string CancellationPolicy { get; set; }
            public object GSTIN { get; set; }
            public string InvoiceNumber { get; set; }
            public DateTime InvoiceCreatedOn { get; set; }
            public int InvoiceCreatedBy { get; set; }
            public DateTime CreatedOn { get; set; }
            public string InvoiceCreatedByName { get; set; }
            public int InvoiceLastModifiedBy { get; set; }
            public string InvoiceLastModifiedByName { get; set; }
            public List<string> Remark { get; set; }
            public int BookingStatus { get; set; }
            public List<Passenger> Passenger { get; set; }
            public bool VoucherStatus { get; set; }
            public List<BookingHistory> BookingHistory { get; set; }
        }

        public class Response4
        {
            public int ResponseStatus { get; set; }
            public Error4 Error { get; set; }
            public string TraceId { get; set; }
            public bool IsPriceChanged { get; set; }
            public bool IsCancellationPolicyChanged { get; set; }
            public Itinerary Itinerary { get; set; }
        }

        public class SightSeenBookResponse
        {
            public Response4 Response { get; set; }
        }
    }




