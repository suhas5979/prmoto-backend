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
using System.Xml;
using System.Xml.Serialization;
using PaynowAPI.Objects.DbModel.SP_Flights;
using PaynowAPI.Objects.Entities.Flight;

using PaynowAPI.Objects.Response.PG;
using PaynowAPI.Objects.Request.PG;
using PaynowAPI.BusinessService.Interfaces.Admin;
using PaynowAPI.Objects.Response.Admin;
using PaynowAPI.Objects.Request.Admin;
using PaynowAPI.Objects.Response.NotificationRes;
using PaynowAPI.Objects.Request.PaymentReq;
using PaynowAPI.Objects.Response.PaymentRes;
using PaynowAPI.Objects.Response.Transactions;
using PaynowAPI.Objects.Response.Whatsapp;
using PaynowAPI.Objects.Response.SuperAdmin;
using PaynowAPI.Objects.Response.Support;
using PaynowAPI.Objects.Response.Campaign;

namespace PaynowAPI.BusinessService.Services.Admin
{
    public class SuperAdminServices : ISuperAdmin
    {
        public PaynowAPIDbContext _context { get; }
        private readonly IOptions<ConfigKeys> _configKeys;
        public SuperAdminServices(PaynowAPIDbContext context, IOptions<ConfigKeys> configKeys)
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

        public async Task<IEnumerable<GetClientListResponse>> getClientList(string userid)
        {
            object[] parameters = { userid };
            string sqlQuery = "Call sp_anlook_super_admin_get_user_list({0});";
            return (await _context.sp_anlook_super_admin_get_user_list.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<GetWhitelistedAudienceResponse>> getWhiteListedAudience(string userid)
        {
            object[] parameters = { userid };
            string sqlQuery = "Call sp_anlook_get_whitelisted_audience_v1({0});";
            return (await _context.sp_anlook_get_whitelisted_audience_v1.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<AddWhitelistedAudienceSPResponse>> addWhiteListedAudience(string userid,string mobile , string name)
        {
            object[] parameters = { userid , mobile, name };
            string sqlQuery = "Call sp_anlook_add_whitelisted_audience_v1({0},{1},{2});";
            return (await _context.sp_anlook_add_whitelisted_audience_v1.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<AddWhitelistedAudienceSPResponse>> removeWhiteListedAudience(string userid, string audienceId)
        {
            object[] parameters = { userid, audienceId };
            string sqlQuery = "Call sp_anlook_remove_whitelisted_audience_v1({0},{1});";
            return (await _context.sp_anlook_remove_whitelisted_audience_v1.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }


        public async Task<IEnumerable<GetClientConfigurationsSPResponse>> getClientConfigurations(string userid)
        {
            object[] parameters = { userid };
            string sqlQuery = "Call sp_anlook_admin_get_client_configurations({0});";
            return (await _context.sp_anlook_admin_get_client_configurations.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<EditClientConfigurationsSPResponse>> editClientConfigurations(string userid, string clientId, string serverCharges, string monthlyRecurringCharges, string otherCharges, string chatCount,
           string liveChatCharges, string accountType, string receivedAmount, string emailAlertLimit, string minBalanceLimit, string billedOn, string gst,
           string billingType, string remarks,string submissionPercentage , string minWhitelistedCount = "")
        {
            // _userid VARCHAR(20) , _clientId VARCHAR(200) , _serverCharges VARCHAR(200) , _monthlyRecurrCharges VARCHAR(200) , _otherCharges VARCHAR(200) , _chatCount VARCHAR(200),
            // _liveCharCharges VARCHAR(200) , _accTypr VARCHAR(200) , _receivedAmt VARCHAR(200) , emailAlertLimit VARCHAR(200) , _minBalanceLimit VARCHAR(200) , _billedOn VARCHAR(200) , _gst VARCHAR(200) , 
            // _billingType VARCHAR(200) , _remarks VARCHAR(200)
            object[] parameters = { userid, clientId, serverCharges, monthlyRecurringCharges, otherCharges, chatCount, liveChatCharges, accountType, receivedAmount, emailAlertLimit, minBalanceLimit, billedOn, gst, billingType, remarks, submissionPercentage };
            string sqlQuery = "Call sp_anlook_admin_edit_client_configurations({0},{1},{2},{3},{4},{5},{6},{7},{8},{9},{10},{11},{12},{13},{14},{15});";
            return (await _context.sp_anlook_admin_edit_client_configurations.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<EditClientConfigurationsSPResponse>> editClientDetails(string userid , string clientId , string firstName,string lastName , string emailId , string mobileNumber , 
            string billingName , string expiredOn , string allowedIp )
        {
            // _userid VARCHAR(100) , _clientId VARCHAR(200),_firstName VARCHAR(200),_lastName VARCHAR(200) ,
            // //_email VARCHAR(200) , _mobile VARCHAR(200),_billingName VARCHAR(200),_expiredOn VARCHAR(200), _allowedIp VARCHAR(200)

            object[] parameters = { userid ,  clientId ,  firstName, lastName ,  emailId ,  mobileNumber , billingName ,  expiredOn ,  allowedIp };
            string sqlQuery = "Call sp_anlook_super_admin_edit_user_details({0},{1},{2},{3},{4},{5},{6},{7},{8});";
            return (await _context.sp_anlook_super_admin_edit_user_details.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<EditClientConfigurationsSPResponse>> createClient(string userid, string clientName, string clientNumber, string userType, string onboardingType, string billingName,
           string allowedIp, string firstName, string lastName,string password)
        {
            // CREATE DEFINER=`root`@`localhost` PROCEDURE `sp_anlook_admin_create_client`(_userid VARCHAR(20) , _clientName VARCHAR(200) , _clientNumber VARCHAR(200) ,
            // _userType VARCHAR(200) , _onboardingType VARCHAR(200) , _billingName VARCHAR(200) , _allowedIp VARCHAR(200),
            // _firstName VARCHAR(200) , _lastName VARCHAR(200) )

            object[] parameters = { userid, clientName, clientNumber, userType, onboardingType, billingName, allowedIp, firstName, lastName , password };
            string sqlQuery = "Call sp_anlook_admin_create_client({0},{1},{2},{3},{4},{5},{6},{7},{8},{9});";
            return (await _context.sp_anlook_admin_create_client.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<GetSupportChatUserSPResponse>> getChatUserList(string userid)
        {
            object[] parameters = { userid };
            string sqlQuery = "Call sp_anlook_support_get_chat_users({0});";
            return (await _context.sp_anlook_support_get_chat_users.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<EditClientConfigurationsSPResponse>> submitChatUserDetails(string userMobile , string userName,string userEmail)
        {
            object[] parameters = { userMobile, userName, userEmail };
            string sqlQuery = "Call sp_anlook_support_submit_chat_user_details({0},{1},{2});";
            return (await _context.sp_anlook_support_submit_chat_user_details.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<AddWhitelistedAudienceSPResponse>> creditTopupV1(string adminId , string userid, string amount, string refId , string remarks)
        {
            // _adminId VARCHAR(200) , _userid VARCHAR(200) , _amount VARCHAR(200) , _refId VARCHAR(200) , _remarks VARCHAR(200)
            object[] parameters = { adminId, userid, amount, refId, remarks };
            string sqlQuery = "Call sp_anlook_super_admin_credit_topup_v1({0},{1},{2},{3},{4});";
            return (await _context.sp_anlook_super_admin_credit_topup_v1.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<CreditTopupReportV1SPResponse>> creditTopupReportV1(string adminId, string userid)
        {
            // _adminId VARCHAR(200) , _userid VARCHAR(200) , _amount VARCHAR(200) , _refId VARCHAR(200) , _remarks VARCHAR(200)
            object[] parameters = { adminId, userid};
            string sqlQuery = "Call sp_anlook_super_admin_credit_topup_report_v1({0},{1});";
            return (await _context.sp_anlook_super_admin_credit_topup_report_v1.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<GetCampignsSuperAdminV1SPItem>> getCampaignsSuperAdminV1(string userid)
        {
            // _userid VARCHAR(20) , _contact_number VARCHAR(2000), _contact_email VARCHAR(20) , 
            // _contact_name VARCHAR(20) ,  _gender VARCHAR(2000), _tags VARCHAR(2000)
            object[] parameters = { userid };
            string sqlQuery = "Call sp_anlook_get_campaign_super_admin_v1({0});";
            return (await _context.sp_anlook_get_campaign_super_admin_v1.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<EditClientConfigurationsSPResponse>> userActivateDeactivateV1(string userid, string status)
        {
            object[] parameters = { userid, status };
            string sqlQuery = "Call sp_anlook_super_admin_change_user_status_v1({0},{1});";
            return (await _context.sp_anlook_super_admin_change_user_status_v1.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

    }
}








