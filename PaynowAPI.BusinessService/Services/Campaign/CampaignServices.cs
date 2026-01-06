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
using PaynowAPI.BusinessService.Interfaces.Pms;
using PaynowAPI.Objects.Response.PmsRes;
using PaynowAPI.Objects.Request.PmsReq;
using PaynowAPI.BusinessService.Interfaces.Sales;
using PaynowAPI.Objects.Request.SalesReq;
using static PaynowAPI.Objects.Response.SalesRes.SalesProfileUpdateResponse;
using static PaynowAPI.Objects.Response.SalesRes.SalesLeaveSubmitResponse;
using static PaynowAPI.Objects.Response.SalesRes.InsertSalesTrackResponse;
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
using PaynowAPI.Objects.Response.SuperAdmin;

namespace PaynowAPI.BusinessService.Services.Campaign
{
    public class CampaignServices : ICampaign
    {
        public PaynowAPIDbContext _context { get; }
        private readonly IOptions<ConfigKeys> _configKeys;
        public CampaignServices(PaynowAPIDbContext context, IOptions<ConfigKeys> configKeys)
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

        public async Task<IEnumerable<GetWhatsappCredentialsSPResponse>> getWhatsappCredentials(string userid, string secret)
        {
            object[] parameters = { userid, secret };
            string sqlQuery = "Call sp_anlook_get_whatsapp_credetials({0},{1});";
            return (await _context.sp_anlook_get_whatsapp_credetials.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<AddCampaignContactSPResponse>> addCampaignContact(AddCampaignContactRequest req, string clientId)
        {
            // _userid VARCHAR(20) , _contact_number VARCHAR(2000), _contact_email VARCHAR(20) , 
            // _contact_name VARCHAR(20) ,  _gender VARCHAR(2000), _tags VARCHAR(2000)
            var contactNumber = req.contactNumber.Replace("+", "");
            contactNumber = contactNumber.Replace(" ", "");
            contactNumber = contactNumber.Replace(" ", "");
            contactNumber = contactNumber.Replace(" ", "");
            contactNumber = contactNumber.Replace(" ", "");
            object[] parameters = { req.userid, contactNumber, req.contactEmail, req.contactName, req.gender, JsonConvert.SerializeObject(req.tags) };
            string sqlQuery = "Call sp_anlook_add_contacts_campaign({0},{1},{2},{3},{4},{5});";
            return (await _context.sp_anlook_add_contacts_campaign.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<AddCampaignContactSPResponse>> editCampaignContact(AddCampaignContactRequest req, string clientId)
        {
            // _userid VARCHAR(20) , _contact_number VARCHAR(2000), _contact_email VARCHAR(20) , 
            // _contact_name VARCHAR(20) ,  _gender VARCHAR(2000), _tags VARCHAR(2000)
            object[] parameters = { req.userid, req.contactNumber, req.contactEmail, req.contactName, req.gender, JsonConvert.SerializeObject(req.tags) };
            string sqlQuery = "Call sp_anlook_edit_contacts_campaign({0},{1},{2},{3},{4},{5});";
            return (await _context.sp_anlook_edit_contacts_campaign.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<AddCampaignContactSPResponse>> deleteCampaignContact(DeleteCampaignContactRequest req, string clientId)
        {
            // _userid VARCHAR(20) , _contact_number VARCHAR(2000), _contact_email VARCHAR(20) , 
            // _contact_name VARCHAR(20) ,  _gender VARCHAR(2000), _tags VARCHAR(2000)
            object[] parameters = { req.userid, req.contactNumber };
            string sqlQuery = "Call sp_anlook_delete_contacts_campaign({0},{1});";
            return (await _context.sp_anlook_delete_contacts_campaign.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }


        public async Task<IEnumerable<GetContactsCampaignSPResponse>> getCampaignContacts(string clientId)
        {
            // _userid VARCHAR(20) , _contact_number VARCHAR(2000), _contact_email VARCHAR(20) , 
            // _contact_name VARCHAR(20) ,  _gender VARCHAR(2000), _tags VARCHAR(2000)
            object[] parameters = { clientId};
            string sqlQuery = "Call sp_anlook_get_contacts_campaign({0});";
            return (await _context.sp_anlook_get_contacts_campaign.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<GetContactsCampaignSPResponse>> getCampaignContactsV1(string clientId, string pageIndex , string recordPerPage)
        {
            // _userid VARCHAR(20) , _contact_number VARCHAR(2000), _contact_email VARCHAR(20) , 
            // _contact_name VARCHAR(20) ,  _gender VARCHAR(2000), _tags VARCHAR(2000)
            object[] parameters = { clientId , pageIndex,  recordPerPage };
            string sqlQuery = "Call sp_anlook_get_contacts_campaign_v1({0},{1},{2});";
            return (await _context.sp_anlook_get_contacts_campaign_v1.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<AddCampaignContactSPResponse>> addCampaign(CreateCampaignRequest req)
        {
            // _userid VARCHAR(20), _campaignName VARCHAR(20), _startTime VARCHAR(20), _endTime VARCHAR(20), 
            // _interval VARCHAR(20), _channel VARCHAR(20), _members VARCHAR(20), _template VARCHAR(20)
            int memberCount = req.members.Count();
            object[] parameters = { req.userid, req.campaignName, req.startTime, req.endTime, req.interval, req.channel , JsonConvert.SerializeObject(req.members) , req.template , JsonConvert.SerializeObject(req.headerParams)  , JsonConvert.SerializeObject(req.bodyParams) , req.language_code , req.templateMetaId , req.purpose,req.instant,req.template_category , memberCount};
            string sqlQuery = "Call sp_anlook_add_campaign({0},{1},{2},{3},{4},{5},{6},{7},{8},{9},{10},{11},{12},{13},{14},{15});";
            return (await _context.sp_anlook_add_campaign.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<AddCampaignContactSPResponse>> createCampaignV2(string userid, string campaignName, string startTime, string endTime, string interval, string channel, List<string> members , string template, string headerParams, string bodyParams, string language_code, string templateMetaId, string purpose, string instant, string template_category )
        {
            // _userid VARCHAR(20), _campaignName VARCHAR(20), _startTime VARCHAR(20), _endTime VARCHAR(20), 
            // _interval VARCHAR(20), _channel VARCHAR(20), _members VARCHAR(20), _template VARCHAR(20)
            int memberCount = members.Count();
            object[] parameters = { userid,  campaignName,  startTime,  endTime,  interval,  channel, JsonConvert.SerializeObject( members),  template,  headerParams,  bodyParams,  language_code,  templateMetaId,  purpose,  instant,  template_category, memberCount };
            string sqlQuery = "Call sp_anlook_add_campaign({0},{1},{2},{3},{4},{5},{6},{7},{8},{9},{10},{11},{12},{13},{14},{15});";
            return (await _context.sp_anlook_add_campaign.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<AddCampaignContactSPResponse>> createCampaignV22(string userid, string campaignName, string startTime, string endTime, string interval, string channel, List<string> members, string template, string headerParams, string bodyParams, string language_code, string templateMetaId, string purpose, string instant, string template_category,string excelUrl,string media,string templateFormat)
        {

            int memberCount = 0;
            object[] parameters = { userid, campaignName, startTime, endTime, interval, channel, JsonConvert.SerializeObject(members), template, headerParams, bodyParams, language_code, templateMetaId, purpose, instant, template_category, memberCount , excelUrl, media , templateFormat };
            string sqlQuery = "Call sp_anlook_create_campaign_v2({0},{1},{2},{3},{4},{5},{6},{7},{8},{9},{10},{11},{12},{13},{14},{15},{16},{17},{18});";
            return (await _context.sp_anlook_create_campaign_v2.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<AddCampaignContactSPResponse>> getCampaignAnalyticsV1(string userid, string campaignId)
        {

            int memberCount = 0;
            object[] parameters = { userid, campaignId };
            string sqlQuery = "Call sp_anlook_create_campaign_v2({0},{1});";
            return (await _context.sp_anlook_create_campaign_v2.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }


        public async Task<IEnumerable<AddCampaignContactSPResponse>> editCampaign(EditCampaignRequest req)
        {
            // _campaignId VARCHAR(20),_userid VARCHAR(20), _campaignName VARCHAR(20), _startTime VARCHAR(20), _endTime VARCHAR(20), 
            // _interval VARCHAR(20), _channel VARCHAR(20), _members TEXT, _template VARCHAR(20) , _status VARCHAR(20)
            object[] parameters = { req.campaignId ,  req.userid, req.campaignName, req.startTime, req.endTime, req.interval, req.channel, JsonConvert.SerializeObject(req.members), req.template , req.status , JsonConvert.SerializeObject(req.headerParams), JsonConvert.SerializeObject(req.bodyParams) };
            string sqlQuery = "Call sp_anlook_edit_campaign({0},{1},{2},{3},{4},{5},{6},{7},{8},{9},{10},{11});";
            return (await _context.sp_anlook_edit_campaign.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<AddCampaignContactSPResponse>> deleteCampaign(ChangeCampaignStatusRequest req)
        {
            // _campaignId VARCHAR(20),_userid VARCHAR(20), _campaignName VARCHAR(20), _startTime VARCHAR(20), _endTime VARCHAR(20), 
            // _interval VARCHAR(20), _channel VARCHAR(20), _members TEXT, _template VARCHAR(20) , _status VARCHAR(20)
            object[] parameters = { req.campaignId, req.userid};
            string sqlQuery = "Call sp_anlook_delete_campaign({0},{1});";
            return (await _context.sp_anlook_delete_campaign.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<AddCampaignContactSPResponse>> changeCampaignStatus(ChangeCampaignStatusRequest req)
        {
            // _campaignId VARCHAR(20),_userid VARCHAR(20), _campaignName VARCHAR(20), _startTime VARCHAR(20), _endTime VARCHAR(20), 
            // _interval VARCHAR(20), _channel VARCHAR(20), _members TEXT, _template VARCHAR(20) , _status VARCHAR(20)
            object[] parameters = {req.userid , req.secret , req.campaignId , req.status };
            string sqlQuery = "Call sp_anlook_change_campaign_status({0},{1},{2},{3});";
            return (await _context.sp_anlook_change_campaign_status.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }


        public async Task<IEnumerable<AddCampaignContactSPResponse>> updateActiveCampaign(string campaignId , string status)
        {
            // _campaignId VARCHAR(20),_userid VARCHAR(20), _campaignName VARCHAR(20), _startTime VARCHAR(20), _endTime VARCHAR(20), 
            // _interval VARCHAR(20), _channel VARCHAR(20), _members TEXT, _template VARCHAR(20) , _status VARCHAR(20)
            object[] parameters = { campaignId , status };
            string sqlQuery = "Call sp_anlook_update_active_campaign({0},{1});";
            return (await _context.sp_anlook_update_active_campaign.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<AddCampaignContactSPResponse>> insertWhatsappLogs(string userid , string contact , string messageStatus , string messageId , string product , string category)
        {
            // `sp_anlook_insert_whatsapp_logs`(_userid VARCHAR(20), _contact VARCHAR(200), _messageStatus VARCHAR(200),
            // _messageId VARCHAR(2000) , _product VARCHAR(200) , _category VARCHAR(200) )

            object[] parameters = {  userid,  contact,  messageStatus,  messageId,  product,  category };
            string sqlQuery = "Call sp_anlook_insert_whatsapp_logs({0},{1},{2},{3},{4},{5});";
            return (await _context.sp_anlook_insert_whatsapp_logs.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<GetCampignsItem>> getCampaigns(string userid , string campaignName)
        {
            // _userid VARCHAR(20) , _contact_number VARCHAR(2000), _contact_email VARCHAR(20) , 
            // _contact_name VARCHAR(20) ,  _gender VARCHAR(2000), _tags VARCHAR(2000)
            object[] parameters = { userid, campaignName };
            string sqlQuery = "Call sp_anlook_get_campaign({0},{1});";
            return (await _context.sp_anlook_get_campaign.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<GetCampignsV1SPItem>> getCampaignsV1(string userid)
        {
            // _userid VARCHAR(20) , _contact_number VARCHAR(2000), _contact_email VARCHAR(20) , 
            // _contact_name VARCHAR(20) ,  _gender VARCHAR(2000), _tags VARCHAR(2000)
            object[] parameters = { userid };
            string sqlQuery = "Call sp_anlook_get_campaign_v1({0});";
            return (await _context.sp_anlook_get_campaign_v1.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<GetCampignsItem>> getCampaigns()
        {
            // _userid VARCHAR(20) , _contact_number VARCHAR(2000), _contact_email VARCHAR(20) , 
            // _contact_name VARCHAR(20) ,  _gender VARCHAR(2000), _tags VARCHAR(2000)
            object[] parameters = { };
            string sqlQuery = "Call sp_anlook_get_active_campaign();";
            return (await _context.sp_anlook_get_active_campaign.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<GetCampignsSPItem>> getCampaignsV1()
        {
            // _userid VARCHAR(20) , _contact_number VARCHAR(2000), _contact_email VARCHAR(20) , 
            // _contact_name VARCHAR(20) ,  _gender VARCHAR(2000), _tags VARCHAR(2000)
            object[] parameters = { };
            string sqlQuery = "Call sp_anlook_get_active_campaign_v1();";
            return (await _context.sp_anlook_get_active_campaign_v1.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<GetWhiteListedAudienceResponse>> getWhiteListedAudience(string userid)
        {
            // _userid VARCHAR(20) , _contact_number VARCHAR(2000), _contact_email VARCHAR(20) , 
            // _contact_name VARCHAR(20) ,  _gender VARCHAR(2000), _tags VARCHAR(2000)
            object[] parameters = { userid };
            string sqlQuery = "Call sp_anlook_get_whitelisted_audience({0});";
            return (await _context.sp_anlook_get_whitelisted_audience.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<AddWhitelistedAudienceSPResponse>> addWhiteListedAudience(string userid, string mobile, string name)
        {
            object[] parameters = { userid, mobile, name };
            string sqlQuery = "Call sp_anlook_add_whitelisted_audience_v1({0},{1},{2});";
            return (await _context.sp_anlook_add_whitelisted_audience_v1.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<GetCampignsItem>> getPricingPlans(GetCampaignsRequest req)
        {
            // _userid VARCHAR(20) , _contact_number VARCHAR(2000), _contact_email VARCHAR(20) , 
            // _contact_name VARCHAR(20) ,  _gender VARCHAR(2000), _tags VARCHAR(2000)
            object[] parameters = { req.userid, req.campaignName };
            string sqlQuery = "Call sp_anlook_get_campaign({0},{1});";
            return (await _context.sp_anlook_get_campaign.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<GetCampignsItem>> getCampaignAnalytics(GetCampaignsRequest req)
        {
            // _userid VARCHAR(20) , _contact_number VARCHAR(2000), _contact_email VARCHAR(20) , 
            // _contact_name VARCHAR(20) ,  _gender VARCHAR(2000), _tags VARCHAR(2000)
            object[] parameters = { req.userid, req.campaignName };
            string sqlQuery = "Call sp_anlook_get_campaign({0},{1});";
            return (await _context.sp_anlook_get_campaign.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<GetCampaignTemplatesSPResponse>> getCampaignTemplates(string userid)
        {
            // _userid VARCHAR(20) , _contact_number VARCHAR(2000), _contact_email VARCHAR(20) , 
            // _contact_name VARCHAR(20) ,  _gender VARCHAR(2000), _tags VARCHAR(2000)
            object[] parameters = { userid };
            string sqlQuery = "Call sp_anlook_get_campaign_templates_for_analytics({0});";
            return (await _context.sp_anlook_get_campaign_templates_for_analytics.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<GetCampaignAnalyticsSPResponse2>> getCampaignAnalytics(string userid , string campaignId ,string interval)
        {
            // _userid VARCHAR(20) , _contact_number VARCHAR(2000), _contact_email VARCHAR(20) , 
            // _contact_name VARCHAR(20) ,  _gender VARCHAR(2000), _tags VARCHAR(2000)
            object[] parameters = { userid , campaignId, interval };
            string sqlQuery = "Call sp_anlook_get_campaign_analytics({0},{1},{2});";
            return (await _context.sp_anlook_get_campaign_analytics.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<AddCampaignContactSPResponse>> calculateCampaignAnalytics(string campaignId)
        {
            object[] parameters = { campaignId };
            string sqlQuery = "Call sp_anlook_calculate_campaign_analytics({0});";
            return (await _context.sp_anlook_calculate_campaign_analytics.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<InsertCampaignAnalyticsSPResponse>> insertCampaignAnalyticsV1(string campaignId,string userid , string uploaded , string duplicate)
        {
            object[] parameters = { campaignId , userid,  uploaded,  duplicate };
            string sqlQuery = "Call sp_anlook_insert_campaign_analytics_v1({0},{1},{2},{3});";
            return (await _context.sp_anlook_insert_campaign_analytics_v1.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<GetCampaignAnalyticsV1SPResponse>> getCampaignAnalyticsV11(string userid , string interval)
        {
            object[] parameters = { userid, interval };
            string sqlQuery = "Call sp_anlook_get_campaign_analytics_v1({0},{1});";
            return (await _context.sp_anlook_get_campaign_analytics_v1.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<GetTodaysCampignsSPItem>> getTodaysCampaignsV1(string interval)
        {
            // _userid VARCHAR(20) , _contact_number VARCHAR(2000), _contact_email VARCHAR(20) , 
            // _contact_name VARCHAR(20) ,  _gender VARCHAR(2000), _tags VARCHAR(2000)
            object[] parameters = { interval };
            string sqlQuery = "Call sp_anlook_get_todays_campaign({0});";
            return (await _context.sp_anlook_get_todays_campaign.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }


    }
}








