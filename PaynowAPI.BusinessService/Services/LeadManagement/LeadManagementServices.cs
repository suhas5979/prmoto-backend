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
using PaynowAPI.Objects.Response.LeadManagement;

namespace PaynowAPI.BusinessService.Services.LeadManagement
{
    public class LeadManagementServices : ILeadManagement
    {
        public PaynowAPIDbContext _context { get; }
        private readonly IOptions<ConfigKeys> _configKeys;
        public LeadManagementServices(PaynowAPIDbContext context, IOptions<ConfigKeys> configKeys)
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

        public async Task<IEnumerable<GetCampaignLeadsSPResponse>> getLeadsByCampaign(string userid, string campaignId, string status)
        {
            object[] parameters = { userid, campaignId,  status };
            string sqlQuery = "Call sp_anlook_get_campaign_leads({0},{1},{2});";
            return (await _context.sp_anlook_get_campaign_leads.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<CreateAudienceSPResponse>> createAudienceGroup(string userid, string name, string members)
        {
            object[] parameters = { userid, name, members };
            string sqlQuery = "Call sp_anlook_create_audience({0},{1},{2});";
            return (await _context.sp_anlook_create_audience.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<GetAudienceGroupSPResponse>> getAudienceGroup(string userid)
        {
            object[] parameters = { userid };
            string sqlQuery = "Call sp_anlook_get_audience_groups({0});";
            return (await _context.sp_anlook_get_audience_groups.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<AddCampaignContactSPResponse>> addCampaignContact(AddCampaignContactRequest req, string clientId)
        {
            // _userid VARCHAR(20) , _contact_number VARCHAR(2000), _contact_email VARCHAR(20) , 
            // _contact_name VARCHAR(20) ,  _gender VARCHAR(2000), _tags VARCHAR(2000)
            object[] parameters = { req.userid, req.contactNumber, req.contactEmail, req.contactName, req.gender, JsonConvert.SerializeObject(req.tags) };
            string sqlQuery = "Call sp_anlook_add_contacts_campaign({0},{1},{2},{3},{4},{5});";
            return (await _context.sp_anlook_add_contacts_campaign.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }



        public async Task<IEnumerable<GetContactsCampaignSPResponse>> getCampaignContacts(string clientId)
        {
            // _userid VARCHAR(20) , _contact_number VARCHAR(2000), _contact_email VARCHAR(20) , 
            // _contact_name VARCHAR(20) ,  _gender VARCHAR(2000), _tags VARCHAR(2000)
            object[] parameters = { clientId };
            string sqlQuery = "Call sp_anlook_get_contacts_campaign({0});";
            return (await _context.sp_anlook_get_contacts_campaign.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }


    }
}








