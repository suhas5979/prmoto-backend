using PaynowAPI.Objects.DbModel.SP_Flights;
using PaynowAPI.Objects.Entities.Flight;
using PaynowAPI.Objects.Request;
using PaynowAPI.Objects.Request.Campaign;
using PaynowAPI.Objects.Request.FlightsReq;
using PaynowAPI.Objects.Request.NotificationReq;
using PaynowAPI.Objects.Request.PaymentReq;
using PaynowAPI.Objects.Request.PmsReq;
using PaynowAPI.Objects.Request.SalesReq;
using PaynowAPI.Objects.Request.Whatsapp;
using PaynowAPI.Objects.Response;
using PaynowAPI.Objects.Response.Campaign;
using PaynowAPI.Objects.Response.FlightsRes;
using PaynowAPI.Objects.Response.LeadManagement;
using PaynowAPI.Objects.Response.NotificationRes;
using PaynowAPI.Objects.Response.PaymentRes;
using PaynowAPI.Objects.Response.PmsRes;
using PaynowAPI.Objects.Response.User;
using PaynowAPI.Objects.Response.Whatsapp;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using static PaynowAPI.Objects.Response.SalesRes.InsertSalesTrackResponse;
using static PaynowAPI.Objects.Response.SalesRes.SalesLeaveSubmitResponse;
using static PaynowAPI.Objects.Response.SalesRes.SalesProfileUpdateResponse;

namespace PaynowAPI.BusinessService.Interfaces
{
    public interface ILeadManagement
    {

        Task<IEnumerable<AuthenticateResponse>> authorization(string authHeader, string ip);
        Task<IEnumerable<AddCampaignContactSPResponse>> addCampaignContact(AddCampaignContactRequest req, string clientId);
        Task<IEnumerable<GetContactsCampaignSPResponse>> getCampaignContacts(string clientId);

        Task<IEnumerable<GetCampaignLeadsSPResponse>> getLeadsByCampaign(string userid, string campaignId, string status);

        Task<IEnumerable<CreateAudienceSPResponse>> createAudienceGroup(string userid, string name, string members);

        Task<IEnumerable<GetWhatsappCredentialsSPResponse>> getWhatsappCredentials(string userid, string secret);

        Task<IEnumerable<GetAudienceGroupSPResponse>> getAudienceGroup(string userid);


    }
}




