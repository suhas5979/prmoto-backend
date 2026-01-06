using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Response.SightSeenRes
{
  // public class SightSeenGetResponse
   // {
        public class Error1
        {
            public int ErrorCode { get; set; }
            public string ErrorMessage { get; set; }
        }

        public class AgeBand
        {
            public int AgeBandIndex { get; set; }
            public string BandDescription { get; set; }
            public bool IsAgeRequired { get; set; }
            public int MaximumCount { get; set; }
            public int MinimumCount { get; set; }
            public int? MinAge { get; set; }
            public int? MaxAge { get; set; }
        }

        public class GST1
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

        public class Price1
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
            public GST1 GST { get; set; }
        }

        public class SightseeingCancellationPolicy
        {
            public int Charge { get; set; }
            public int ChargeType { get; set; }
            public string Currency { get; set; }
            public DateTime FromDate { get; set; }
            public DateTime ToDate { get; set; }
        }

        public class TourPlan
        {
            public int TourIndex { get; set; }
            public string Confirmation { get; set; }
            public string ConfirmationCode { get; set; }
            public List<AgeBand> AgeBands { get; set; }
            public Price1 Price { get; set; }
            public List<string> SpecialItem { get; set; }
            public DateTime LastCancellationDate { get; set; }
            public List<SightseeingCancellationPolicy> SightseeingCancellationPolicy { get; set; }
            public string Includes { get; set; }
        }

        public class SightseeingSearchResult1
        {
            public int ResultIndex { get; set; }
            public string CityId { get; set; }
            public string CityName { get; set; }
            public string CountryCode { get; set; }
            public DateTime FromDate { get; set; }
            public DateTime ToDate { get; set; }
            public string SightseeingName { get; set; }
            public string SightseeingCode { get; set; }
            public string TourSummary { get; set; }
            public List<string> ImageList { get; set; }
            public List<TourPlan> TourPlan { get; set; }
            public int Source { get; set; }
            public string TourDescription { get; set; }
        }

        public class Response1
        {
            public int ResponseStatus { get; set; }
            public Error1 Error { get; set; }
            public string TraceId { get; set; }
            public SightseeingSearchResult1 SightseeingSearchResult { get; set; }
        }

        public class SightSeenGetResponse
        {
            public Response1 Response { get; set; }
        }

    }




