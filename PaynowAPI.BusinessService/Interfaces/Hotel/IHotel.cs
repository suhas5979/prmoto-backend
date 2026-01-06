using PaynowAPI.Objects.BBPS.Request;
using PaynowAPI.Objects.BBPS.Response;
using PaynowAPI.Objects.Request.HotelReq;
using PaynowAPI.Objects.Response.HotelRes;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace PaynowAPI.BusinessService.Interfaces.Hotel
{
  public  interface IHotel
    {
        Task<Authentication1> ClientLogin(AuthRequest authrequest, string controllerName, long? userId, string IpAddress);
        Task<LogoutResponse> Logout(LogoutRequest logrequest, string controllerName, long? userId, string IpAddress);
        Task<TopDestinationsResponse> TopDestination(TopDestinationsRequest topdestination, string controllerName, long? userId, string IpAddress);
        Task<CountryListResponse> Country(CountryListRequest countryrequest, string controllerName, long? userId, string IpAddress);
        Task<GetDestinationSearchStaticDataModel> SearchCity(GetDestinationSearchStaticDataRequest countryrequest, string controllerName, long? userId, string IpAddress);
        Task<GetDestinationSearchStaticDataHotelResponse> SearchHotel(GetDestinationSearchStaticDataRequest searchStaticDataRequest, string controllerName, long? userId, string IpAddress);
        Task<GetTransferStaticDataResponse> TransferStaticData(GetTransferStaticDataRequest TransferStaticData, string controllerName, long? userId, string IpAddress);
        Task<GetHotelResultResponse> GetHotelResult(GetHotelResultRequest hotelResultRequest, string controllerName, long? userId, string IpAddress);
        Task<HotelInfoResponse> HotelInfo(HotelInfoRequest hotelinfo, string controllerName, long? userId, string IpAddress);
        Task<GetHotelRoomResponse> HotelRoom(GetHotelRoomRequest hotelroom, string controllerName, long? userId, string IpAddress);
        Task<BlockRoomResponse> BlockRoom(BlockRoomRequest blockroom, string controllerName, long? userId, string IpAddress);
        Task<HotelBookResponse> BookHotel(HotelBookRequest bookRequest, string controllerName, long? userId, string IpAddress);
        Task<GetBookingDetailResponse> GetBookingDetail(GetBookingDetailRequest bookingdetailRequest, string controllerName, long? userId, string IpAddress);
        Task<SendChangeResponse> SendChange(SendChangeRequest changeRequest, string controllerName, long? userId, string IpAddress);
        Task<GetChangeRequestStatusResponse> GetChangeStatus(GetChangeRequestStatus getchangestatusRequest, string controllerName, long? userId, string IpAddress);
    }


}
