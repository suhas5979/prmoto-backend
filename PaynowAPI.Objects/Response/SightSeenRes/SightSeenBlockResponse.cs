using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Response.SightSeenRes
{
  //  public  class SightSeenBlockResponse
   // {
        public class Error2
        {
            public int ErrorCode { get; set; }
            public string ErrorMessage { get; set; }
        }

        public class AgeBand2
        {
            public int AgeBandIndex { get; set; }
            public string BandDescription { get; set; }
            public int BandQuantity { get; set; }
            public bool IsAgeRequired { get; set; }
            public int MaximumCount { get; set; }
            public int MinimumCount { get; set; }
        }

        public class GST2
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

        public class Price2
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
            public GST2 GST { get; set; }
        }

        public class SightseeingCancellationPolicy2
        {
            public int Charge { get; set; }
            public int ChargeType { get; set; }
            public string Currency { get; set; }
            public DateTime FromDate { get; set; }
            public DateTime ToDate { get; set; }
        }

        public class TourPlan1
        {
            public int TourIndex { get; set; }
            public string Confirmation { get; set; }
            public string ConfirmationCode { get; set; }
            public List<AgeBand2> AgeBands { get; set; }
            public Price2 Price { get; set; }
            public List<string> SpecialItem { get; set; }
            public DateTime LastCancellationDate { get; set; }
            public List<SightseeingCancellationPolicy> SightseeingCancellationPolicy { get; set; }
            public string CancellationPolicy { get; set; }
            public string Includes { get; set; }
        }

        //public class ServiceDetail
        //{
        //    public string Code { get; set; }
        //    public bool IsRequired { get; set; }
        //    public string Name { get; set; }
        //}

        public class SightseeingBlockResult
        {
            public int ResultIndex { get; set; }
            public string CityId { get; set; }
            public string CityName { get; set; }
            public string CountryCode { get; set; }
            public DateTime FromDate { get; set; }
            public DateTime ToDate { get; set; }
            public string SightseeingName { get; set; }
            public string SightseeingCode { get; set; }
            public TourPlan1 TourPlan { get; set; }
            public string TourDescription { get; set; }
            public string GuideLines { get; set; }

        }

        public class Response2
        {
            public int ResponseStatus { get; set; }
            public Error Error { get; set; }
            public string TraceId { get; set; }
            public SightseeingBlockResult SightseeingBlockResult { get; set; }
            public bool IsPriceChanged { get; set; }
            public bool IsCancellationPolicyChanged { get; set; }
            public bool IsLeadPaxFullDetailRequired { get; set; }
        }
        public class SightSeenBlockResponse
        {
            public Response2 Response { get; set; }
        }
    }







