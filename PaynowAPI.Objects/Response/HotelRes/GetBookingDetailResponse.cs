using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Response.HotelRes
{
  public class GetBookingDetailResponse
    {
        public GetBookingDetailResult GetBookingDetailResult { get; set; }
    }
    public class GetBookingDetailResult
    {
        public bool VoucherStatus { get; set; }
        public int ResponseStatus { get; set; }
        public Error12 Error { get; set; }
        public string TraceId { get; set; }
        public int Status { get; set; }
        public string HotelBookingStatus { get; set; }
        public string ConfirmationNo { get; set; }
        public string BookingRefNo { get; set; }
        public int BookingId { get; set; }
        public bool IsPriceChanged { get; set; }
        public bool IsCancellationPolicyChanged { get; set; }
        public List<HotelRoomsDetail12> HotelRoomsDetails { get; set; }
        public string AgentRemarks { get; set; }
        public string BookingSource { get; set; }
        public object CreditNoteGSTIN { get; set; }
        public object GSTIN { get; set; }
        public string GuestNationality { get; set; }
        public string HotelPolicyDetail { get; set; }
        public object IntHotelPassportDetails { get; set; }
        public int InvoiceAmount { get; set; }
        public DateTime InvoiceCreatedOn { get; set; }
        public string InvoiceNo { get; set; }
        public bool IsCorporate { get; set; }
        public bool IsTcsApplicableOnVoucher { get; set; }
        public object HotelConfirmationNo { get; set; }
        public string HotelCode { get; set; }
        public int HotelId { get; set; }
        public string HotelName { get; set; }
        public string TBOHotelCode { get; set; }
        public int StarRating { get; set; }
        public string AddressLine1 { get; set; }
        public string AddressLine2 { get; set; }
        public string CountryCode { get; set; }
        public string Latitude { get; set; }
        public string Longitude { get; set; }
        public string City { get; set; }
        public int CityId { get; set; }
        public DateTime CheckInDate { get; set; }
        public DateTime InitialCheckInDate { get; set; }
        public DateTime CheckOutDate { get; set; }
        public DateTime InitialCheckOutDate { get; set; }
        public DateTime LastCancellationDate { get; set; }
        public DateTime LastVoucherDate { get; set; }
        public int NoOfRooms { get; set; }
        public DateTime BookingDate { get; set; }
        public string SpecialRequest { get; set; }
        public bool IsDomestic { get; set; }
        public bool BookingAllowedForRoamer { get; set; }
    }
    public class HotelRoomsDetail12
    {
        public int AdultCount { get; set; }
        public string AvailabilityType { get; set; }
        public int ChildCount { get; set; }
        public List<HotelPassenger> HotelPassenger { get; set; }
        public bool RequireAllPaxDetails { get; set; }
        public int RoomId { get; set; }
        public int RoomStatus { get; set; }
        public int RoomIndex { get; set; }
        public string RoomTypeCode { get; set; }
        public string RoomDescription { get; set; }
        public string RoomTypeName { get; set; }
        public string RatePlanCode { get; set; }
        public int RatePlan { get; set; }
        public List<DayRate12> DayRates { get; set; }
        public bool IsPerStay { get; set; }
        public object SupplierPrice { get; set; }
        public Price12 Price { get; set; }
        public string RoomPromotion { get; set; }
        public List<string> Amenities { get; set; }
        public List<string> Amenity { get; set; }
        public string SmokingPreference { get; set; }
        public List<object> BedTypes { get; set; }
        public object HotelSupplements { get; set; }
        public DateTime LastCancellationDate { get; set; }
        public List<CancellationPolicy12> CancellationPolicies { get; set; }
        public DateTime LastVoucherDate { get; set; }
        public string CancellationPolicy { get; set; }
        public List<string> Inclusion { get; set; }
    }
    public class CancellationPolicy12
    {
        public double Charge { get; set; }
        public int ChargeType { get; set; }
        public string Currency { get; set; }
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
    }
    public class Price12
    {
        public string CurrencyCode { get; set; }
        public double RoomPrice { get; set; }
        public double Tax { get; set; }
        public int ExtraGuestCharge { get; set; }
        public int ChildCharge { get; set; }
        public double OtherCharges { get; set; }
        public int Discount { get; set; }
        public double PublishedPrice { get; set; }
        public int PublishedPriceRoundedOff { get; set; }
        public double OfferedPrice { get; set; }
        public int OfferedPriceRoundedOff { get; set; }
        public double AgentCommission { get; set; }
        public int AgentMarkUp { get; set; }
        public double ServiceTax { get; set; }
        public int TCS { get; set; }
        public double TDS { get; set; }
        public int ServiceCharge { get; set; }
        public double TotalGSTAmount { get; set; }
        public GST12 GST { get; set; }
    }
    public class GST12
    {
        public int CGSTAmount { get; set; }
        public double CGSTRate { get; set; }
        public double CessAmount { get; set; }
        public double CessRate { get; set; }
        public double IGSTAmount { get; set; }
        public double IGSTRate { get; set; }
        public int SGSTAmount { get; set; }
        public double SGSTRate { get; set; }
        public double TaxableAmount { get; set; }
    }
    public class DayRate12
    {
        public double Amount { get; set; }
        public DateTime Date { get; set; }
    }
    public class HotelPassenger
    {
        public int Age { get; set; }
        public string Email { get; set; }
        public string FirstName { get; set; }
        public object GSTCompanyAddress { get; set; }
        public object GSTCompanyContactNumber { get; set; }
        public object GSTCompanyEmail { get; set; }
        public object GSTCompanyName { get; set; }
        public object GSTNumber { get; set; }
        public string LastName { get; set; }
        public bool LeadPassenger { get; set; }
        public object MiddleName { get; set; }
        public string PAN { get; set; }
        public object PassportExpDate { get; set; }
        public object PassportIssueDate { get; set; }
        public object PassportNo { get; set; }
        public int PaxId { get; set; }
        public int PaxType { get; set; }
        public string Phoneno { get; set; }
        public string Title { get; set; }
    }
    public class Error12
    {
        public int ErrorCode { get; set; }
        public string ErrorMessage { get; set; }
    }
}
