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
using PaynowAPI.Objects.Response.Entitlement;
using PaynowAPI.Objects.Response.FlightsRes;
using PaynowAPI.Objects.Response.LeadManagement;
using PaynowAPI.Objects.Response.NotificationRes;
using PaynowAPI.Objects.Response.PaymentRes;
using PaynowAPI.Objects.Response.PmsRes;
using PaynowAPI.Objects.Response.Transactions;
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
    public interface IAccount
    {

        Task<IEnumerable<AuthenticateResponse>> authorization(string authHeader, string ip);

        Task<IEnumerable<UpdatePayinLinkSPResponse>> updateWhatsappCredentials(string userid, string appId, string businessId, string token, string phoneNoId, string code, string step);

        Task<IEnumerable<GetWhatsappCredentialsSPResponse>> getWhatsappCredentials(string userid, string secret);
        Task<IEnumerable<FetchSubscriptionDetailsResponse>> checkSubscription(string userid);

        Task<IEnumerable<FetchSubscriptionDetailsSPResponse>> getSubscriptionDetails(string userid);

        Task<IEnumerable<FetchEntitlementDetailsSPResponse>> getEntitlementDetails(string userid, string moduleId);

        Task<IEnumerable<FetchEntitlementDetailsGetAllModulesSPResponse>> getAllModules(string userid);

        Task<IEnumerable<FetchEntitlementDetailsGetAllServicesSPResponse>> getAllServices(string userid);

        Task<IEnumerable<BuySubscriptionPlanSPResponse>> buySubscriptionPlan(string userid, string planid);
        Task<IEnumerable<BuyAddOnsSPResponse>> buyAddOns(string userid, string addOns);

        Task<IEnumerable<BuySubscriptionPlanSPResponse>> upgradeSubscriptionPlan(string userid, string planid);

        Task<IEnumerable<StartTrialPlanSPResponse>> startTrialPlan(string userid);

        Task<IEnumerable<StartTrialPlanSPResponse>> cancelSubscriptionPlan(string userid, string reason);

        Task<IEnumerable<GeneratePayinLinkSPResponse>> generatePayinLink(string userid, string refId, string amount, string purpose);

        Task<IEnumerable<FetchSubscriptionPlansFeaturesSPResponse>> getPricingPlansFeatures(string userid, string planId);

        Task<IEnumerable<FetchSubscriptionPlansSPResponse>> getPricingPlans(string userid, string countryCode);

        Task<IEnumerable<FetchAlaCarteItemSpResponse>> getAlaCarteServicesItems(string userid);

        Task<IEnumerable<GetUserSuSubscriptionsSPResponse>> getAllUserSubscriptions(string userid);


    }
}




