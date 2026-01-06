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

namespace PaynowAPI.BusinessService.Services.Notification
{
    public class NotificationServices : INotification
    {
        public PaynowAPIDbContext _context { get; }
        private readonly IOptions<ConfigKeys> _configKeys;
        public NotificationServices(PaynowAPIDbContext context, IOptions<ConfigKeys> configKeys)
        {
            this._context = context;
            this._configKeys = configKeys;
        }

        public async Task<IEnumerable<PaymentGatewayChargesItem>> getPaymentGatewayCharges(GetPaymentGatewayChargesRequest req)
        {
            object[] parameters = { req.userid };
            string sqlQuery = "Call sp_r_get_pg_charges({0});";
            return (await _context.sp_r_get_pg_charges.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<GetAllNotificationProvidersItem>> getAllNotificationProviders(GetAllNotificationProvidersRequest req)
        {
            object[] parameters = { req.userid, req.type };
            string sqlQuery = "Call sp_r_notification_providers({0},{1});";
            return (await _context.sp_r_notification_providers.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<SaveNotificationProvidersItem>> saveNotificationProviders(SaveNotificationProvidersRequest req)
        {
            // _provider_id VARCHAR(200) , _provider_name VARCHAR(200) , _provider_api_key VARCHAR(200) , _provider_username VARCHAR(200) ,
            // _provider_password VARCHAR(200) ,  _provider_token VARCHAR(200) ,  _provider_url VARCHAR(200) ,  _provider_status VARCHAR(200) ,  _provider_type VARCHAR(200)
            object[] parameters = { req.provider_id, req.provider_name , req.api_key , req.auth_username , req.auth_password , req.auth_token , req.provider_requrl , req.status , req.channel };
            string sqlQuery = "Call sp_r_save_notification_providers({0},{1},{2},{3},{4},{5},{6},{7},{8});";
            return (await _context.sp_r_save_notification_providers.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<GetAllNotificationTemplatesItem>> getAllNotificationTemplates(GetAllNotificationTemplatesRequest req)
        {
            object[] parameters = { req.userid, req.type };
            string sqlQuery = "Call sp_r_notification_templates({0},{1});";
            return (await _context.sp_r_notification_templates.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<GetAllNotificationLogsItem>> getAllNotificationLogs(GetAllNotificationLogsRequest req)
        {
            object[] parameters = { req.userid, req.type };
            string sqlQuery = "Call sp_r_get_notification_logs({0},{1});";
            return (await _context.sp_r_get_notification_logs.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<AddNotificationTemplateItem>> addNotificationTemplate(AddNotificationTemplateRequest req)
        {
            // _template_id VARCHAR(200), _telemarketer VARCHAR(20) , _template_name VARCHAR(20),_template_type VARCHAR(20),_header VARCHAR(20),
            // _category VARCHAR(200), _ttype VARCHAR(20) , _consent_type VARCHAR(20),_template_message VARCHAR(20),_adminId VARCHAR(20)

            object[] parameters = { req.template_id, req.telemarketer,req.template_name,req.template_type,req.header,req.category,req.ttype,req.consent_type,req.template_message,req.adminId };
            string sqlQuery = "Call sp_r_add_notification_template({0},{1},{2},{3},{4},{5},{6},{7},{8},{9});";
            return (await _context.sp_r_add_notification_template.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<AddNotificationTemplateItem>> editNotificationTemplate(EditNotificatonTemplateRequest req)
        {
            // _template_id VARCHAR(200), _telemarketer VARCHAR(20) , _template_name VARCHAR(20),_template_type VARCHAR(20),_header VARCHAR(20),
            // _category VARCHAR(200), _ttype VARCHAR(20) , _consent_type VARCHAR(20),_template_message VARCHAR(20),_adminId VARCHAR(20)

            object[] parameters = { req.pk_template_id, req.template_id, req.telemarketer, req.template_name, req.template_type, req.header, req.category, req.ttype, req.consent_type, req.template_message, req.adminId,req.template_status };
            string sqlQuery = "Call sp_r_edit_notification_template({0},{1},{2},{3},{4},{5},{6},{7},{8},{9},{10},{11});";
            return (await _context.sp_r_edit_notification_template.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<GetAllNotificationChannelsItem>> getAllNotificationChannels(GetAllNotificationChannelsRequest req)
        {
            // _template_id VARCHAR(200), _telemarketer VARCHAR(20) , _template_name VARCHAR(20),_template_type VARCHAR(20),_header VARCHAR(20),
            // _category VARCHAR(200), _ttype VARCHAR(20) , _consent_type VARCHAR(20),_template_message VARCHAR(20),_adminId VARCHAR(20)

            object[] parameters = { req.userid };
            string sqlQuery = "Call sp_r_get_all_notification_channels({0});";
            return (await _context.sp_r_get_all_notification_channels.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<GetAllNotificationTriggersItem>> getAllNotificationTriggers(GetAllNotificationTriggersRequest req)
        {
            // _template_id VARCHAR(200), _telemarketer VARCHAR(20) , _template_name VARCHAR(20),_template_type VARCHAR(20),_header VARCHAR(20),
            // _category VARCHAR(200), _ttype VARCHAR(20) , _consent_type VARCHAR(20),_template_message VARCHAR(20),_adminId VARCHAR(20)

            object[] parameters = { req.userid };
            string sqlQuery = "Call sp_r_get_all_notification_triggers({0});";
            return (await _context.sp_r_get_all_notification_triggers.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<AddNotificationTriggerItem>> addNotificationTrigger(AddNotificationTriggerRequest req)
        {
            // _userid VARCHAR(50),_tigger_name VARCHAR(50), _channels VARCHAR(50), _templates VARCHAR(50)

            object[] parameters = { req.userid, req.trigger_name, req.channels, req.templates };
            string sqlQuery = "Call sp_r_add_notification_trigger({0},{1},{2},{3});";
            return (await _context.sp_r_add_notification_trigger.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<EditNotificationTriggerItem>> editNotificationTrigger(EditNotificationTriggerRequest req)
        {
            // _userid VARCHAR(50),_triggerid VARCHAR(50), _tigger_name VARCHAR(50), 
            // _channels VARCHAR(50), _templates VARCHAR(50),_status VARCHAR(50)

            object[] parameters = { req.userid,req.triggerId, req.trigger_name, req.channels, req.templates,req.status };
            string sqlQuery = "Call sp_r_edit_notification_trigger({0},{1},{2},{3},{4},{5});";
            return (await _context.sp_r_edit_notification_trigger.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<GetNotificationTemplatesByTriggerNameItem>> getNotificationTemplatesByTriggerName(GetNotificationTemplatesByTriggerNameRequest req)
        {
            // _userid VARCHAR(50),_triggerid VARCHAR(50), _tigger_name VARCHAR(50), 
            // _channels VARCHAR(50), _templates VARCHAR(50),_status VARCHAR(50)

            object[] parameters = { req.triggerName};
            string sqlQuery = "Call sp_r_get_templates_by_trigger({0});";
            return (await _context.sp_r_get_templates_by_trigger.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<GetNotificationTemplatesByTriggerNameItem>> executeTrigger(GetNotificationTemplatesByTriggerNameRequest req)
        {
            object[] parameters = { req.triggerName };
            string sqlQuery = "Call sp_r_get_templates_by_trigger({0});";
            var ress = (await _context.sp_r_get_templates_by_trigger.FromSqlRaw(sqlQuery, parameters).ToListAsync());

            NotificationUtil notificationUtil = new NotificationUtil();

            try
            {
                foreach (var template in ress.ToList())
                {
                    if (template.channel == "SMS")
                    {
                        SmsConfig smsConfig = new SmsConfig
                        {
                            AIRTEL_BASIC_AUTH = this._configKeys.Value.AIRTEL_BASIC_AUTH,
                            AIRTEL_CUSTOMER_ID = this._configKeys.Value.AIRTEL_CUSTOMER_ID,
                            AIRTEL_ENTITY_ID = this._configKeys.Value.AIRTEL_ENTITY_ID,
                            AIRTEL_MESSAGE_TYPE = this._configKeys.Value.AIRTEL_MESSAGE_TYPE,
                            AIRTEL_SMS_URL = this._configKeys.Value.AIRTEL_SMS_URL,
                            AIRTEL_SOURCE_ADDRESS = this._configKeys.Value.AIRTEL_SOURCE_ADDRESS
                        };
                        // New Load Request Received from {#var#} for amount {#var#} with REF No {#var#} kindly check. -BUMPPY
                        string[] vars = req.vars.ToArray();
                        NotificationResponse apiRes = notificationUtil.sendSMSAirtel(req.mobile, template, smsConfig, vars);
                        // _providerid VARCHAR(50),_mobile VARCHAR(50),_text VARCHAR(2000), _apiRes TEXT, _type VARCHAR(20)
                        object[] parameters2 = { "1", String.Join(",", req.mobile), apiRes.text, apiRes.response, "SMS" };
                        
                      //  CommonFunction.WriteLog("C:\\RajnishTyagi\\Log\\", "Notification", " notification log 1" + " " + System.DateTime.Now.ToString() + " IP:  <................>\r\n" + ex.ToString());

                        string sqlQuery2 = "Call sp_r_insert_notification_log({0},{1},{2},{3},{4});";
                        await _context.sp_r_insert_notification_log.FromSqlRaw(sqlQuery2, parameters2).ToListAsync();

                    }
                }
            }
            catch (Exception ex)
            {
                CommonFunction.WriteLog("C:\\RajnishTyagi\\Log\\", "Notification", " notification log 1" + " " + System.DateTime.Now.ToString() + " IP:  <................>\r\n" + ex.ToString());
            }
            return ress;
        }

        public async Task<IEnumerable<ExecuteTemplateItem>> executeTemplate(GetTemplateByIdRequest req)
        {
            object[] parameters = { req.templateId };
            string sqlQuery = "Call sp_r_get_template_by_id({0});";
            var ress = (await _context.sp_r_get_template_by_id.FromSqlRaw(sqlQuery, parameters).ToListAsync());

            NotificationUtil notificationUtil = new NotificationUtil();

            try
            {
                if(ress.Count() > 0)
                {
                    var template1 = ress.ToList()[0];
                        if (template1.channel == "SMS")
                        {
                            SmsConfig smsConfig = new SmsConfig
                            {
                                AIRTEL_BASIC_AUTH = this._configKeys.Value.AIRTEL_BASIC_AUTH,
                                AIRTEL_CUSTOMER_ID = this._configKeys.Value.AIRTEL_CUSTOMER_ID,
                                AIRTEL_ENTITY_ID = this._configKeys.Value.AIRTEL_ENTITY_ID,
                                AIRTEL_MESSAGE_TYPE = this._configKeys.Value.AIRTEL_MESSAGE_TYPE,
                                AIRTEL_SMS_URL = this._configKeys.Value.AIRTEL_SMS_URL,
                                AIRTEL_SOURCE_ADDRESS = this._configKeys.Value.AIRTEL_SOURCE_ADDRESS
                            };
                            // New Load Request Received from {#var#} for amount {#var#} with REF No {#var#} kindly check. -BUMPPY
                            string[] vars = req.vars.ToArray();
                        GetNotificationTemplatesByTriggerNameItem template = new GetNotificationTemplatesByTriggerNameItem
                        {
                            approval_status = template1.approval_status,
                            blacklisted_by = template1.blacklisted_by,
                            channel = template1.channel,
                            consent_type = template1.consent_type,
                            created_by = template1.created_by,
                            entity_id = template1.entity_id,
                            header = template1.header,
                            id = template1.id,
                            reason = template1.reason,
                            registered_dlt = template1.registered_dlt,
                            requested_on = template1.requested_on,
                            status_date = template1.status_date,
                            telemarketer = template1.telemarketer,
                            template_category = template1.template_category,
                            template_id = template1.template_id,
                            template_message = template1.template_message,
                            template_name = template1.template_name,
                            template_status = template1.template_status,
                            template_type = template1.template_type,
                            ttype = template1.ttype

                        };
                        NotificationResponse apiRes = notificationUtil.sendSMSAirtel(req.mobile, template, smsConfig, vars);
                            // _providerid VARCHAR(50),_mobile VARCHAR(50),_text VARCHAR(2000), _apiRes TEXT, _type VARCHAR(20)
                            object[] parameters2 = { "1", String.Join(",", req.mobile), apiRes.text, apiRes.response, "SMS" };

                            //  CommonFunction.WriteLog("C:\\RajnishTyagi\\Log\\", "Notification", " notification log 1" + " " + System.DateTime.Now.ToString() + " IP:  <................>\r\n" + ex.ToString());

                            string sqlQuery2 = "Call sp_r_insert_notification_log({0},{1},{2},{3},{4});";
                            await _context.sp_r_insert_notification_log.FromSqlRaw(sqlQuery2, parameters2).ToListAsync();

                        }
                }
             
            }
            catch (Exception ex)
            {
                CommonFunction.WriteLog("C:\\RajnishTyagi\\Log\\", "Notification", " notification Exception" + " " + System.DateTime.Now.ToString() + " IP:  <................>\r\n" + ex.ToString());
            }
            return ress;
        }
    }
}








