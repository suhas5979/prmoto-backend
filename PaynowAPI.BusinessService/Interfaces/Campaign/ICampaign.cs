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
using PaynowAPI.Objects.Response.NotificationRes;
using PaynowAPI.Objects.Response.PaymentRes;
using PaynowAPI.Objects.Response.PmsRes;
using PaynowAPI.Objects.Response.SuperAdmin;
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
    public interface ICampaign
    {

        Task<IEnumerable<AddCampaignContactSPResponse>> addCampaignContact(AddCampaignContactRequest req, string clientId);
        Task<IEnumerable<AddCampaignContactSPResponse>> editCampaignContact(AddCampaignContactRequest req, string clientId);
        Task<IEnumerable<AddCampaignContactSPResponse>> deleteCampaignContact(DeleteCampaignContactRequest req, string clientId);
        Task<IEnumerable<GetContactsCampaignSPResponse>> getCampaignContacts(string clientId);

        Task<IEnumerable<GetContactsCampaignSPResponse>> getCampaignContactsV1(string clientId, string pageIndex, string recordPerPage);
        Task<IEnumerable<AuthenticateResponse>> authorization(string authHeader, string ip);

        Task<IEnumerable<GetWhatsappCredentialsSPResponse>> getWhatsappCredentials(string userid, string secret);

        Task<IEnumerable<AddCampaignContactSPResponse>> addCampaign(CreateCampaignRequest req);

        Task<IEnumerable<AddCampaignContactSPResponse>> createCampaignV2(string userid, string campaignName, string startTime, string endTime, string interval, string channel, List<string> members, string template, string headerParams, string bodyParams, string language_code, string templateMetaId, string purpose, string instant, string template_category);

        Task<IEnumerable<AddCampaignContactSPResponse>> createCampaignV22(string userid, string campaignName, string startTime, string endTime, string interval, string channel, List<string> members, string template, string headerParams, string bodyParams, string language_code, string templateMetaId, string purpose, string instant, string template_category, string excelUrl,string media,string templateFormat);
        Task<IEnumerable<AddCampaignContactSPResponse>> editCampaign(EditCampaignRequest req);
        Task<IEnumerable<AddCampaignContactSPResponse>> deleteCampaign(ChangeCampaignStatusRequest req);
        Task<IEnumerable<AddCampaignContactSPResponse>> changeCampaignStatus(ChangeCampaignStatusRequest req);
        Task<IEnumerable<GetCampignsItem>> getCampaigns(string userid, string campaignName);

        Task<IEnumerable<GetCampignsV1SPItem>> getCampaignsV1(string userid);

        Task<IEnumerable<GetCampaignTemplatesSPResponse>> getCampaignTemplates(string userid);
        Task<IEnumerable<AddCampaignContactSPResponse>> updateActiveCampaign(string campaignId, string status);
        Task<IEnumerable<AddCampaignContactSPResponse>> insertWhatsappLogs(string userid, string contact, string messageStatus, string messageId, string product, string category);

        Task<IEnumerable<GetCampignsItem>> getCampaigns();

        Task<IEnumerable<GetCampignsSPItem>> getCampaignsV1();

        Task<IEnumerable<GetWhiteListedAudienceResponse>> getWhiteListedAudience(string userid);

        Task<IEnumerable<AddWhitelistedAudienceSPResponse>> addWhiteListedAudience(string userid, string mobile, string name);

        Task<IEnumerable<GetCampaignAnalyticsSPResponse2>> getCampaignAnalytics(string userid, string campaignId, string interval);

        Task<IEnumerable<AddCampaignContactSPResponse>> calculateCampaignAnalytics(string campaignId);

        Task<IEnumerable<InsertCampaignAnalyticsSPResponse>> insertCampaignAnalyticsV1(string campaignId, string userid, string uploaded, string duplicate);

        Task<IEnumerable<GetCampaignAnalyticsV1SPResponse>> getCampaignAnalyticsV11(string userid, string interval);

        Task<IEnumerable<GetTodaysCampignsSPItem>> getTodaysCampaignsV1(string interval);

    }
}




