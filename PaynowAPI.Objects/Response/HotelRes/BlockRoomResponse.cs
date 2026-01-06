using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Response.HotelRes
{
   public class BlockRoomResponse
    {
        public BlockRoomResult1 BlockRoomResult { get; set; }
    }
    public class BlockRoomResult1
    {
        public string TraceId { get; set; }
        public int ResponseStatus { get; set; }
        public Error9 Error { get; set; }
        public bool IsCancellationPolicyChanged { get; set; }
        public bool IsHotelPolicyChanged { get; set; }
        public bool IsPriceChanged { get; set; }
        public bool IsPackageFare { get; set; }
        public bool IsDepartureDetailsMandatory { get; set; }
        public bool IsPackageDetailsMandatory { get; set; }
        public string AvailabilityType { get; set; }
        public bool GSTAllowed { get; set; }
        public string HotelNorms { get; set; }
        public string HotelName { get; set; }
        public string AddressLine1 { get; set; }
        public string AddressLine2 { get; set; }
        public int StarRating { get; set; }
        public string HotelPolicyDetail { get; set; }
        public string Latitude { get; set; }
        public string Longitude { get; set; }
        public bool BookingAllowedForRoamer { get; set; }
        public List<object> AncillaryServices { get; set; }
        public List<HotelRoomsDetail1> HotelRoomsDetails { get; set; }
        public List<object> ValidationsAtConfirm { get; set; }
    }
    public class HotelRoomsDetail1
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
        public List<DayRate1> DayRates { get; set; }
        public bool IsPerStay { get; set; }
        public object SupplierPrice { get; set; }
        public Price1 Price { get; set; }
        public string RoomPromotion { get; set; }
        public List<string> Amenities { get; set; }
        public List<string> Amenity { get; set; }
        public string SmokingPreference { get; set; }
        public List<object> BedTypes { get; set; }
        public List<object> HotelSupplements { get; set; }
        public DateTime LastCancellationDate { get; set; }
        public string SupplierSpecificData { get; set; }
        public List<CancellationPolicy1> CancellationPolicies { get; set; }
        public DateTime LastVoucherDate { get; set; }
        public string CancellationPolicy { get; set; }
        public List<string> Inclusion { get; set; }
        public bool IsPassportMandatory { get; set; }
        public bool IsPANMandatory { get; set; }
    }
    public class CancellationPolicy1
    {
        public int Charge { get; set; }
        public int ChargeType { get; set; }
        public string Currency { get; set; }
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
    }
    public class Price1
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
        public GST1 GST { get; set; }
    }
    public class GST1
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
    public class DayRate1
    {
        public double Amount { get; set; }
        public DateTime Date { get; set; }
    }
    public class Error9
    {
        public int ErrorCode { get; set; }
        public string ErrorMessage { get; set; }
    }
}
