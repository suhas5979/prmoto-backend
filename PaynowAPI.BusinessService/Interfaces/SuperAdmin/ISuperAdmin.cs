
using PaynowAPI.Objects.DbModel.SP_Flights;
using PaynowAPI.Objects.Entities.Flight;
using PaynowAPI.Objects.Request;
using PaynowAPI.Objects.Request.Admin;
using PaynowAPI.Objects.Request.FlightsReq;
using PaynowAPI.Objects.Request.PaymentReq;
using PaynowAPI.Objects.Response.Admin;
using PaynowAPI.Objects.Response.Campaign;
using PaynowAPI.Objects.Response.FlightsRes;
using PaynowAPI.Objects.Response.NotificationRes;
using PaynowAPI.Objects.Response.PaymentRes;
using PaynowAPI.Objects.Response.PayoutRes;
using PaynowAPI.Objects.Response.PG;
using PaynowAPI.Objects.Response.PmsRes;
using PaynowAPI.Objects.Response.SuperAdmin;
using PaynowAPI.Objects.Response.Support;
using PaynowAPI.Objects.Response.Transactions;
using PaynowAPI.Objects.Response.Whatsapp;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace PaynowAPI.BusinessService.Interfaces.Admin
{
    public interface ISuperAdmin
    {

        Task<IEnumerable<AuthenticateResponse>> authorization(string authHeader, string ip);

        Task<IEnumerable<GetClientListResponse>> getClientList(string userid);

        Task<IEnumerable<GetWhitelistedAudienceResponse>> getWhiteListedAudience(string userid);

        Task<IEnumerable<AddWhitelistedAudienceSPResponse>> addWhiteListedAudience(string userid, string mobile, string name);

        Task<IEnumerable<AddWhitelistedAudienceSPResponse>> removeWhiteListedAudience(string userid, string audienceId);

        Task<IEnumerable<GetClientConfigurationsSPResponse>> getClientConfigurations(string userid);

        Task<IEnumerable<EditClientConfigurationsSPResponse>> createClient(string userid, string clientName, string clientNumber, string userType, string onboardingType, string billingName,
           string allowedIp, string firstName, string lastName, string password);

        Task<IEnumerable<EditClientConfigurationsSPResponse>> editClientDetails(string userid, string clientId, string firstName, string lastName, string emailId, string mobileNumber,
            string billingName, string expiredOn, string allowedIp);

        Task<IEnumerable<EditClientConfigurationsSPResponse>> editClientConfigurations(string userid, string clientId, string serverCharges, string monthlyRecurringCharges, string otherCharges, string chatCount,
            string liveChatCharges, string accountType, string receivedAmount, string emailAlertLimit, string minBalanceLimit, string billedOn, string gst,
            string billingType, string remarks,string submissionPercentage, string minWhitelistedCount = "");

        Task<IEnumerable<GetSupportChatUserSPResponse>> getChatUserList(string userid);

        Task<IEnumerable<EditClientConfigurationsSPResponse>> submitChatUserDetails(string userMobile, string userName, string userEmail);

        Task<IEnumerable<AddWhitelistedAudienceSPResponse>> creditTopupV1(string adminId, string userid, string amount, string refId, string remarks);

        Task<IEnumerable<CreditTopupReportV1SPResponse>> creditTopupReportV1(string adminId, string userid);

        Task<IEnumerable<GetCampignsSuperAdminV1SPItem>> getCampaignsSuperAdminV1(string userid);

        Task<IEnumerable<EditClientConfigurationsSPResponse>> userActivateDeactivateV1(string userid, string status);


    }
}




