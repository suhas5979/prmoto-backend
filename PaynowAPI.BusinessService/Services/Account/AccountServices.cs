using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using PaynowAPI.BusinessService.Common;
using PaynowAPI.BusinessService.Interfaces.Flights;
using PaynowAPI.DataAccess.DAL;
using PaynowAPI.Objects.BBPS.Request;
using PaynowAPI.Objects.BBPS.Response;
using PaynowAPI.Objects.Model;
using PaynowAPI.Objects.Request;
using PaynowAPI.Objects.Request.FlightsReq;
using PaynowAPI.Objects.Response;
using PaynowAPI.Objects.Response.FlightsRes;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using PaynowAPI.BusinessService.Interfaces;
using PaynowAPI.Objects.Request.PaymentReq;
using PaynowAPI.Objects.Response.PaymentRes;
using PaynowAPI.Objects.Response.NotificationRes;
using PaynowAPI.Objects.Request.NotificationReq;
using static PaynowAPI.BusinessService.Common.NotificationUtil;
using PaynowAPI.Objects.Response.Whatsapp;
using PaynowAPI.Objects.Response.User;
using PaynowAPI.Objects.Request.Whatsapp;
using PaynowAPI.Objects.Response.Campaign;
using PaynowAPI.Objects.Request.Campaign;
using PaynowAPI.Objects.Response.LeadManagement;
using PaynowAPI.Objects.Response.Entitlement;
using PaynowAPI.Objects.Response.Transactions;

namespace PaynowAPI.BusinessService.Services.LeadManagement
{
    public class AccountServices : IAccount
    {
        public PaynowAPIDbContext _context { get; }
        private readonly IOptions<ConfigKeys> _configKeys;
        public AccountServices(PaynowAPIDbContext context, IOptions<ConfigKeys> configKeys)
        {
            this._context = context;
            this._configKeys = configKeys;
        }

        public async Task<IEnumerable<AuthenticateResponse>> authorization(string authHeader, string ip)
        {
            try
            {
                // Decode the Basic Authentication header
                string base64Credentials = authHeader.Substring("Basic ".Length).Trim();
                byte[] base64Bytes = Convert.FromBase64String(base64Credentials);
                string decodedCredentials = Encoding.UTF8.GetString(base64Bytes);

                string[] credentials = decodedCredentials.Split(':');
                string username = credentials[0];
                string password = credentials[1];

                object[] parameters = { username, password, ip };
                string sqlQuery = "Call sp_api_client_authenticate({0},{1},{2});";
                return (await _context.sp_api_client_authenticate.FromSqlRaw(sqlQuery, parameters).ToListAsync());
            }
            catch (Exception ex)
            {
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, "API_CLIENT_SERVICES", " authorization " + System.DateTime.Now.ToString() + " IP: " + "  <................>\r\n" + JsonConvert.SerializeObject(ex.Message));

                return new List<AuthenticateResponse>
                {
                    new AuthenticateResponse { Id = "401|UnAuthorized|" }
                };
            }

        }

        public async Task<IEnumerable<FetchSubscriptionDetailsResponse>> checkSubscription(string userid)
        {
            object[] parameters = { userid };
            string sqlQuery = "Call sp_anlook_pricing_check_subscription({0});";
            return (await _context.sp_anlook_pricing_check_subscription.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<UpdatePayinLinkSPResponse>> updateWhatsappCredentials(string userid , string appId , string businessId , string token , string phoneNoId , string code , string step)
        {
            // `sp_anlook_update_wa_credentials_techprovider`(_userid VARCHAR(20) , _appid VARCHAR(2000), _bussinness_acc_id VARCHAR(20) , 
            // _token VARCHAR(2000), _phone_no_id VARCHAR(2000) , _code VARCHAR(200) , _step VARCHAR(200))
            object[] parameters = { userid , appId, businessId, token, phoneNoId, code, step };
            string sqlQuery = "Call sp_anlook_update_wa_credentials_techprovider({0},{1},{2},{3},{4},{5},{6});";
            return (await _context.sp_anlook_update_wa_credentials_techprovider.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<GetWhatsappCredentialsSPResponse>> getWhatsappCredentials(string userid, string secret)
        {
            object[] parameters = { userid, secret };
            string sqlQuery = "Call sp_anlook_get_whatsapp_credetials({0},{1});";
            return (await _context.sp_anlook_get_whatsapp_credetials.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<FetchSubscriptionDetailsSPResponse>> getSubscriptionDetails(string userid)
        {
            object[] parameters = { userid };
            string sqlQuery = "Call sp_anlook_pricing_get_subscription_details({0});";
            return (await _context.sp_anlook_pricing_get_subscription_details.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<FetchEntitlementDetailsSPResponse>> getEntitlementDetails(string userid, string moduleId)
        {
            object[] parameters = { userid, moduleId };
            string sqlQuery = "Call sp_anlook_pricing_get_user_entitlement({0},{1});";
            return (await _context.sp_anlook_pricing_get_user_entitlement.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<FetchEntitlementDetailsGetAllModulesSPResponse>> getAllModules(string userid)
        {
            object[] parameters = { userid };
            string sqlQuery = "Call sp_anlook_pricing_get_all_modules({0});";
            return (await _context.sp_anlook_pricing_get_all_modules.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<FetchEntitlementDetailsGetAllServicesSPResponse>> getAllServices(string userid)
        {
            object[] parameters = { userid };
            string sqlQuery = "Call sp_anlook_pricing_get_all_services({0});";
            return (await _context.sp_anlook_pricing_get_all_services.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<BuySubscriptionPlanSPResponse>> buySubscriptionPlan(string userid, string planid)
        {
            object[] parameters = { userid, planid };
            string sqlQuery = "Call sp_anlook_buy_subscription_plan({0},{1});";
            return (await _context.sp_anlook_buy_subscription_plan.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<BuyAddOnsSPResponse>> buyAddOns(string userid, string addOns)
        {
            object[] parameters = { userid, addOns };
            string sqlQuery = "Call sp_anlook_buy_add_on_module({0},{1});";
            return (await _context.sp_anlook_buy_add_on_module.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<BuySubscriptionPlanSPResponse>> upgradeSubscriptionPlan(string userid, string planid)
        {
            object[] parameters = { userid, planid };
            string sqlQuery = "Call sp_anlook_upgrade_subscription_plan({0},{1});";
            return (await _context.sp_anlook_upgrade_subscription_plan.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<StartTrialPlanSPResponse>> startTrialPlan(string userid)
        {
            object[] parameters = { userid };
            string sqlQuery = "Call sp_anlook_start_trial_plan({0});";
            return (await _context.sp_anlook_start_trial_plan.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<StartTrialPlanSPResponse>> cancelSubscriptionPlan(string userid, string reason)
        {
            object[] parameters = { userid, reason };
            string sqlQuery = "Call sp_anlook_cancel_subscription_plan({0},{1});";
            return (await _context.sp_anlook_cancel_subscription_plan.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<GeneratePayinLinkSPResponse>> generatePayinLink(string userid, string refId, string amount, string purpose)
        {
            // _acc_no VARCHAR(20) , _utr VARCHAR(2000) , _mode VARCHAR(20) , _sender VARCHAR(200) ,  _amount VARCHAR(200) , _response TEXT
            object[] parameters = { userid, refId, amount, purpose };
            string sqlQuery = "Call sp_anlook_generate_payment_link_v1({0},{1},{2},{3});";
            return await _context.sp_anlook_generate_payment_link_v1.FromSqlRaw(sqlQuery, parameters).ToListAsync();
        }

        public async Task<IEnumerable<FetchSubscriptionPlansFeaturesSPResponse>> getPricingPlansFeatures(string userid, string planId)
        {
            // _acc_no VARCHAR(20) , _utr VARCHAR(2000) , _mode VARCHAR(20) , _sender VARCHAR(200) ,  _amount VARCHAR(200) , _response TEXT
            object[] parameters = { userid, planId };
            string sqlQuery = "Call sp_anlook_pricing_get_plan_features({0},{1});";
            return await _context.sp_anlook_pricing_get_plan_features.FromSqlRaw(sqlQuery, parameters).ToListAsync();
        }

        public async Task<IEnumerable<FetchSubscriptionPlansSPResponse>> getPricingPlans(string userid, string countryCode)
        {
            // _acc_no VARCHAR(20) , _utr VARCHAR(2000) , _mode VARCHAR(20) , _sender VARCHAR(200) ,  _amount VARCHAR(200) , _response TEXT
            object[] parameters = { userid, countryCode };
            string sqlQuery = "Call sp_anlook_pricing_get_plans({0},{1});";
            return await _context.sp_anlook_pricing_get_plans.FromSqlRaw(sqlQuery, parameters).ToListAsync();
        }

        public async Task<IEnumerable<FetchAlaCarteItemSpResponse>> getAlaCarteServicesItems(string userid)
        {
            // _acc_no VARCHAR(20) , _utr VARCHAR(2000) , _mode VARCHAR(20) , _sender VARCHAR(200) ,  _amount VARCHAR(200) , _response TEXT
            object[] parameters = { userid };
            string sqlQuery = "Call sp_anlook_pricing_get_add_on_services({0});";
            return await _context.sp_anlook_pricing_get_add_on_services.FromSqlRaw(sqlQuery, parameters).ToListAsync();
        }

        public async Task<IEnumerable<GetUserSuSubscriptionsSPResponse>> getAllUserSubscriptions(string userid)
        {
            // _acc_no VARCHAR(20) , _utr VARCHAR(2000) , _mode VARCHAR(20) , _sender VARCHAR(200) ,  _amount VARCHAR(200) , _response TEXT
            object[] parameters = { userid };
            string sqlQuery = "Call sp_anlook_get_user_subscriptions({0});";
            return await _context.sp_anlook_get_user_subscriptions.FromSqlRaw(sqlQuery, parameters).ToListAsync();
        }



    }
}








