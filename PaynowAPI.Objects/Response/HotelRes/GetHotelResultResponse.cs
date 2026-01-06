using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Response.HotelRes
{
  public  class GetHotelResultResponse
    {
        public HotelSearchResult2 HotelSearchResult { get; set; }
    }
    public class Error6
    {
        public int ErrorCode { get; set; }
        public string ErrorMessage { get; set; }
    }
    public class RoomGuest2
    {
        public int NoOfAdults { get; set; }
        public int NoOfChild { get; set; }
        public object ChildAge { get; set; }
    }
    public class GST2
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
    public class Price2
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
        public GST2 GST { get; set; }
    }
    public class HotelResult2
    {
        public bool IsHotDeal { get; set; }
        public int ResultIndex { get; set; }
        public string HotelCode { get; set; }
        public string HotelName { get; set; }
        public string HotelCategory { get; set; }
        public int StarRating { get; set; }
        public string HotelDescription { get; set; }
        public string HotelPromotion { get; set; }
        public string HotelPolicy { get; set; }
        public Price2 Price { get; set; }
        public string HotelPicture { get; set; }
        public string HotelAddress { get; set; }
        public string HotelContactNo { get; set; }
        public object HotelMap { get; set; }
        public string Latitude { get; set; }
        public string Longitude { get; set; }
        public object HotelLocation { get; set; }
        public object SupplierPrice { get; set; }
        public List<object> RoomDetails { get; set; }
    }
    public class HotelSearchResult2
    {
        public int ResponseStatus { get; set; }
        public Error6 Error { get; set; }
        public string TraceId { get; set; }
        public string CityId { get; set; }
        public string Remarks { get; set; }
        public string CheckInDate { get; set; }
        public string CheckOutDate { get; set; }
        public string PreferredCurrency { get; set; }
        public int NoOfRooms { get; set; }
        public List<RoomGuest2> RoomGuests { get; set; }
        public List<HotelResult2> HotelResults { get; set; }
    }
}
