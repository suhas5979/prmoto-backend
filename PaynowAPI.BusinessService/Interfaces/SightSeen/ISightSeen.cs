using PaynowAPI.Objects.Request.SightSeenReq;
using PaynowAPI.Objects.Response.SightSeenRes;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace PaynowAPI.BusinessService.Interfaces.SightSeen
{
   public interface ISightSeen
    {
        Task<SightSearchResModel> SightSeenSearch(SightSeenSearchReq sightRequest, string controllerName, long? userId, string IpAddress);
        Task<SightSeenGetResponse> SightSeenGet(SightSeenGetRequest sightGetRequest, string controllerName, long? userId, string IpAddress);
        Task<SightSeenBlockResponse> SightSeenBlock(SightSeenBlockRequest sightBlockRequest, string controllerName, long? userId, string IpAddress);
        Task<SightSeenBookResponse> SightSeenBook(SightSeenBookRequest sightBookRequest, string controllerName, long? userId, string IpAddress);
        Task<SightSeenGetBokingResponse> SightSeenBokingDetails(SightSeenGetBookigDetails sightBokingDetailsRequest, string controllerName, long? userId, string IpAddress);
        Task<SightSeenChangeRes> SightSeenSendChange(SightSeenSendChangeReq sightSendChangeRequest, string controllerName, long? userId, string IpAddress);
    
   }
}
