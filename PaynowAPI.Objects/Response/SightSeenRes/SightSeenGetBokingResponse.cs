using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Response.SightSeenRes
{
  //  public class SightSeenGetBokingResponse
   // {
        public class Error5
        {
            public int ErrorCode { get; set; }
            public string ErrorMessage { get; set; }
        }

        public class GST5
        {
            public int CGSTAmount { get; set; }
            public double CGSTRate { get; set; }
            public int CessAmount { get; set; }
            public double CessRate { get; set; }
            public int IGSTAmount { get; set; }
            public double IGSTRate { get; set; }
            public int SGSTAmount { get; set; }
            public double SGSTRate { get; set; }
            public int TaxableAmount { get; set; }
        }

        public class Price5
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
            public GST5 GST { get; set; }
        }

        public class SightseeingCancellationPolicy5
        {
            public int Charge { get; set; }
            public int ChargeType { get; set; }
            public string Currency { get; set; }
            public DateTime FromDate { get; set; }
            public DateTime ToDate { get; set; }
        }

        public class Sightseeing1
        {
            public string CityCode { get; set; }
            public string CityName { get; set; }
            public string SightseeingCode { get; set; }
            public string SightseeingName { get; set; }
            public DateTime SightseeingDate { get; set; }
            public string TourLanguage { get; set; }
            public int NumOfPax { get; set; }
            public int AdultCount { get; set; }
            public int ChildCount { get; set; }
            public Price5 Price { get; set; }
            public DateTime LastCancellationDate { get; set; }
            public object SupplierPrice { get; set; }
            public List<SightseeingCancellationPolicy5> SightseeingCancellationPolicy { get; set; }
            public string CancellationPolicy { get; set; }
        }

        public class Passenger1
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
            public object PassportNo { get; set; }
            public int PaxId { get; set; }
            public int PaxType { get; set; }
            public string Title { get; set; }
        }

        public class BookingHistory1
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

        public class SightseeingContactInfo
        {
        }

        public class Itinerary5
        {
            public object HotelCode { get; set; }
            public bool IsCorporate { get; set; }
            public List<Sightseeing1> Sightseeings { get; set; }
            public int BookingId { get; set; }
            public string ConfirmationNo { get; set; }
            public string BookingRefNo { get; set; }
            public bool IsDomestic { get; set; }
            public string CityCode { get; set; }
            public string CityName { get; set; }
            public string SightseeingCode { get; set; }
            public string SightseeingName { get; set; }
            public DateTime SightseeingDate { get; set; }
            public int NumOfPax { get; set; }
            public int AdultCount { get; set; }
            public int ChildCount { get; set; }
            public string GuestNationality { get; set; }
            public List<string> PaxNames { get; set; }
            public Price5 Price { get; set; }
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
            public List<Passenger1> Passenger { get; set; }
            public bool VoucherStatus { get; set; }
            public string VoucherURL { get; set; }
            public List<BookingHistory1> BookingHistory { get; set; }
            public SightseeingContactInfo SightseeingContactInfo { get; set; }
        }

        public class Response5
        {
            public Error5 Error { get; set; }
            public Itinerary5 Itinerary { get; set; }
            public int ResponseStatus { get; set; }
            public string TraceId { get; set; }
        }

        public class SightSeenGetBokingResponse
        {
            public Response5 Response { get; set; }
        }

    }




