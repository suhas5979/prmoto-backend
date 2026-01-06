using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Response.HotelRes
{
  public class GetHotelRoomResponse
    {
        public GetHotelRoomResult GetHotelRoomResult { get; set; }

    }
    public class Error8
    {
        public int ErrorCode { get; set; }
        public string ErrorMessage { get; set; }
    }
    public class DayRate3
    {
        public double Amount { get; set; }
        public DateTime Date { get; set; }
    }
    public class GST3
    {
        public double CGSTAmount { get; set; }
        public int CGSTRate { get; set; }
        public double CessAmount { get; set; }
        public double CessRate { get; set; }
        public double IGSTAmount { get; set; }
        public int IGSTRate { get; set; }
        public double SGSTAmount { get; set; }
        public int SGSTRate { get; set; }
        public double TaxableAmount { get; set; }
    }
    public class Price3
    {
        public string CurrencyCode { get; set; }
        public double RoomPrice { get; set; }
        public double Tax { get; set; }
        public double ExtraGuestCharge { get; set; }
        public double ChildCharge { get; set; }
        public double OtherCharges { get; set; }
        public double Discount { get; set; }
        public double PublishedPrice { get; set; }
        public int PublishedPriceRoundedOff { get; set; }
        public double OfferedPrice { get; set; }
        public int OfferedPriceRoundedOff { get; set; }
        public double AgentCommission { get; set; }
        public double AgentMarkUp { get; set; }
        public double ServiceTax { get; set; }
        public double TCS { get; set; }
        public double TDS { get; set; }
        public int ServiceCharge { get; set; }
        public double TotalGSTAmount { get; set; }
        public GST3 GST { get; set; }
    }
    public class CancellationPolicy3
    {
        public int Charge { get; set; }
        public int ChargeType { get; set; }
        public string Currency { get; set; }
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
    }
    public class HotelRoomsDetail3
    {
        public string AvailabilityType { get; set; }
        public int ChildCount { get; set; }
        public bool RequireAllPaxDetails { get; set; }
        public int RoomId { get; set; }
        public int RoomStatus { get; set; }
        public int RoomIndex { get; set; }
        public string RoomTypeCode { get; set; }
        public string RoomDescription { get; set; }
        public string RoomTypeName { get; set; }
        public string RatePlanCode { get; set; }
        public int RatePlan { get; set; }
        public string RatePlanName { get; set; }
        public string InfoSource { get; set; }
        public string SequenceNo { get; set; }
        public List<DayRate3> DayRates { get; set; }
        public bool IsPerStay { get; set; }
        public object SupplierPrice { get; set; }
        public Price3 Price { get; set; }
        public string RoomPromotion { get; set; }
        public List<string> Amenities { get; set; }
        public List<string> Amenity { get; set; }
        public string SmokingPreference { get; set; }
        public List<object> BedTypes { get; set; }
        public List<object> HotelSupplements { get; set; }
        public DateTime LastCancellationDate { get; set; }
        public List<CancellationPolicy3> CancellationPolicies { get; set; }
        public DateTime LastVoucherDate { get; set; }
        public string CancellationPolicy { get; set; }
        public List<string> Inclusion { get; set; }
        public bool IsPassportMandatory { get; set; }
        public bool IsPANMandatory { get; set; }
    }
    public class RoomCombination3
    {
        public List<int> RoomIndex { get; set; }
    }
    public class RoomCombinations3
    {
        public string InfoSource { get; set; }
        public bool IsPolicyPerStay { get; set; }
        public List<RoomCombination3> RoomCombination { get; set; }
    }
    public class GetHotelRoomResult
    {
        public int ResponseStatus { get; set; }
        public Error Error { get; set; }
        public string TraceId { get; set; }
        public bool IsUnderCancellationAllowed { get; set; }
        public bool IsPolicyPerStay { get; set; }
        public List<HotelRoomsDetail3> HotelRoomsDetails { get; set; }
        public RoomCombinations3 RoomCombinations { get; set; }
    }
}
