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
using PaynowAPI.Objects.Response.Admin;
using PaynowAPI.Objects.Response.Doordash;
using PaynowAPI.Objects.Response.Template;
using PaynowAPI.Objects.Response.Campaign;
using PaynowAPI.Objects.Response.Order;

namespace PaynowAPI.BusinessService.Services.Whatsapp
{
    public class WhatsappServices : IWhatsapp
    {
        public PaynowAPIDbContext _context { get; }
        private readonly IOptions<ConfigKeys> _configKeys;
        public WhatsappServices(PaynowAPIDbContext context, IOptions<ConfigKeys> configKeys)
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

        public async Task<IEnumerable<GetWhatsappCredentialsSPResponse>> getWhatsappCredentials(string userid , string secret)
        {
            object[] parameters = { userid , secret };
            string sqlQuery = "Call sp_anlook_get_whatsapp_credetials({0},{1});";
            return (await _context.sp_anlook_get_whatsapp_credetials.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<GetWhatsappCredentialsV1SPResponse>> getWhatsappCredentialsV1(string userid, string secret)
        {
            object[] parameters = { userid, secret };
            string sqlQuery = "Call sp_anlook_get_whatsapp_credentials_v1({0},{1});";
            return (await _context.sp_anlook_get_whatsapp_credentials_v1.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<GetWhatsappCredentialsSPResponse>> getWhatsappCredentials2(string userid)
        {
            object[] parameters = { userid };
            string sqlQuery = "Call sp_anlook_get_whatsapp_credetials_2({0});";
            return (await _context.sp_anlook_get_whatsapp_credetials_2.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<GetWhatsappCredentialsSPResponse>> getWhatsappCredentialsV2(string userid,string phoneNumberId)
        {
            object[] parameters = { userid , phoneNumberId };
            string sqlQuery = "Call sp_anlook_get_whatsapp_credetials_v2({0},{1});";
            return (await _context.sp_anlook_get_whatsapp_credetials_v2.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<GetPricingPlansItem>> getPricingPlans(GetPricingPlansRequest req)
        {
            object[] parameters = { req.userid };
            string sqlQuery = "Call sp_anlook_get_pricing_plans({0});";
            return (await _context.sp_anlook_get_pricing_plans.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<AddWhatsappCredentialsResponse.AddWhatsappCredentialsSPResponse>> addWhatsappCredentials(AddWhatsappCredentialsRequest req)
        {
            // _userid VARCHAR(20) , _appid VARCHAR(2000), _bussinness_acc_id VARCHAR(20) , 
            // _token VARCHAR(2000), _phone_no_id VARCHAR(2000)
            object[] parameters = { req.userid, req.appId, req.businessAccId, req.token, req.phoneNoId };
            string sqlQuery = "Call sp_anlook_add_wa_credentials({0},{1},{2},{3},{4});";
            return (await _context.sp_anlook_add_wa_credentials.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<SsoLoginSPResponse>> ssoLogin(SSOVerifyTokenResponse.Profile req,string token)
        {
            // _userid VARCHAR(20) , _secret VARCHAR(2000), _usermobile VARCHAR(20) , 
            // _useremail VARCHAR(2000), _profileUrl VARCHAR(2000) , _username VARCHAR(2000)
            object[] parameters = { req.profile_id , token ,req.user_phone , req.user_email , "",req.user_name };
            string sqlQuery = "Call sp_anlook_login_sso({0},{1},{2},{3},{4},{5});";
            return (await _context.sp_anlook_login_sso.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<GetWhatsappConversationSPResponse>> insertWhatsappConversation(InsertWhatsappConversationRequest req)
        {
            // _userid VARCHAR(20) , _secret VARCHAR(2000), _usermobile VARCHAR(20) , 
            // _useremail VARCHAR(2000), _profileUrl VARCHAR(2000) , _username VARCHAR(2000)
            object[] parameters = { req.userid, req.contact, req.message, req.meta , req.sender};
            string sqlQuery = "Call sp_anlook_insert_whatsapp_conversation({0},{1},{2},{3},{4});";
            return (await _context.sp_anlook_insert_whatsapp_conversation.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<GetWhatsappConversationSPResponse>> insertWhatsappConversationV2(string userid , string contact , string message , string meta , string sender)
        {
            // _userid VARCHAR(20) , _secret VARCHAR(2000), _usermobile VARCHAR(20) , 
            // _useremail VARCHAR(2000), _profileUrl VARCHAR(2000) , _username VARCHAR(2000)
            object[] parameters = { userid, contact, message, meta, sender };
            string sqlQuery = "Call sp_anlook_insert_whatsapp_conversation({0},{1},{2},{3},{4});";
            return (await _context.sp_anlook_insert_whatsapp_conversation.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<GetWhatsappConversationSPResponse2>> insertWhatsappConversationV3(string userid, string contact, string message, string messageId, string sender , string messageType , string replyTo)
        {
            // _userid VARCHAR(20) , _secret VARCHAR(2000), _usermobile VARCHAR(20) , 
            // _useremail VARCHAR(2000), _profileUrl VARCHAR(2000) , _username VARCHAR(2000)
            object[] parameters = { userid, contact, message, messageId, sender , messageType,  replyTo };
            string sqlQuery = "Call sp_anlook_insert_whatsapp_conversation_v1({0},{1},{2},{3},{4},{5},{6});";
            return (await _context.sp_anlook_insert_whatsapp_conversation_v1.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<GetWhatsappConversationSPResponse>> getWhatsappConversation(GetWhatsappConversationRequest req)
        {
            // _userid VARCHAR(20) , _secret VARCHAR(2000), _usermobile VARCHAR(20) , 
            // _useremail VARCHAR(2000), _profileUrl VARCHAR(2000) , _username VARCHAR(2000)
            object[] parameters = { req.userid, req.contact };
            string sqlQuery = "Call sp_anlook_get_whatsapp_conversation({0},{1});";
            return (await _context.sp_anlook_get_whatsapp_conversation.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<GetWhatsappConversationSPResponse>> getWhatsappConversationV1(string userid , string contact , string pageIndex , string recordPerPage)
        {
            // _userid VARCHAR(20) , _secret VARCHAR(2000), _usermobile VARCHAR(20) , 
            // _useremail VARCHAR(2000), _profileUrl VARCHAR(2000) , _username VARCHAR(2000)
            object[] parameters = { userid, contact , pageIndex , recordPerPage };
            string sqlQuery = "Call sp_anlook_get_whatsapp_conversation_v1({0},{1},{2},{3});";
            return (await _context.sp_anlook_get_whatsapp_conversation_v1.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<InsertCatelogOrderSPResponse>> insertCatelogOrder(string userid , string catalogid , string productid , string quantity , string itemPrice , string currency , string custMobile , string custName , string apiRes , string orderId, string phoneNumberId , string trackId)
        {
            // `sp_anlook_insert_catalog_order`(_userid VARCHAR(20) , _catalogid VARCHAR(200) ,  _productid VARCHAR(200) ,  _quantity VARCHAR(200) ,  _itemPrice VARCHAR(200) ,
            // _currency VARCHAR(200) ,  _mobile VARCHAR(200) ,  _custName VARCHAR(200) ,  _apiRes VARCHAR(200) )
            object[] parameters = {  userid,  catalogid,  productid,  quantity,  itemPrice,  currency,  custMobile,  custName,  apiRes , orderId , phoneNumberId , trackId };
            string sqlQuery = "Call sp_anlook_insert_catalog_order({0},{1},{2},{3},{4},{5},{6},{7},{8},{9},{10},{11});";
            return (await _context.sp_anlook_insert_catalog_order.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<AddCatalogItemUploadSPResponse>> generateOrder(string userid,string custMobile)
        {
            object[] parameters = { userid, custMobile };
            string sqlQuery = "Call sp_anlook_generate_categolue_order_no({0},{1});";
            return (await _context.sp_anlook_generate_categolue_order_no.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<AddCatalogItemUploadSPResponse>> generateOrderV1(string userid, string custMobile,string orderType,string orderTrack)
        {
            object[] parameters = { userid, custMobile , orderType, orderTrack };
            string sqlQuery = "Call sp_anlook_generate_catalog_order_no_v1({0},{1},{2},{3});";
            return (await _context.sp_anlook_generate_catalog_order_no_v1.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<AddCatalogItemUploadSPResponse>> getDinningOrderNumber(string phoneNumberId, string custMobile)
        {
            object[] parameters = { phoneNumberId, custMobile };
            string sqlQuery = "Call sp_anlook_order_get_dining_order_no_v1({0},{1});";
            return (await _context.sp_anlook_order_get_dining_order_no_v1.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<InsertCatelogOrderSPResponse>> updateCatelogOrderLocation(string userid, string custMobile ,  string latitude, string longitude,string type,string custName="")
        {
            // `sp_anlook_insert_catalog_order`(_userid VARCHAR(20) , _catalogid VARCHAR(200) ,  _productid VARCHAR(200) ,  _quantity VARCHAR(200) ,  _itemPrice VARCHAR(200) ,
            // _currency VARCHAR(200) ,  _mobile VARCHAR(200) ,  _custName VARCHAR(200) ,  _apiRes VARCHAR(200) )
            object[] parameters = { userid, custMobile ,  latitude, longitude , type , custName };
            string sqlQuery = "Call sp_anlook_update_catalog_order_location({0},{1},{2},{3},{4},{5});";
            return (await _context.sp_anlook_update_catalog_order_location.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<GetCatalogOrdersSPResponse>> getCatalogOrders(string userid, string secret , string status , string fromDate , string toDate)
        {
            object[] parameters = { userid, secret , status , fromDate , toDate };
            string sqlQuery = "Call sp_anlook_get_catalog_order({0},{1},{2},{3},{4});";
            return (await _context.sp_anlook_get_catalog_order.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<GetCatalogOrdersSPResponse>> getCatalogOrdersByPartner(string userid, string partner, string fromDate, string toDate)
        {
            object[] parameters = { userid, partner, fromDate, toDate };
            string sqlQuery = "Call sp_anlook_get_catalog_order_by_partner({0},{1},{2},{3});";
            return (await _context.sp_anlook_get_catalog_order_by_partner.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<GetDashboardDataSPResponse>> getDashboardData(string userid, string secret)
        {
            object[] parameters = { userid, secret };
            string sqlQuery = "Call sp_anlook_dashboard_data({0},{1});";
            return (await _context.sp_anlook_dashboard_data.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<GetWhatsappAnalyticsSPResponse>> getWhatsappAnalytics(string userid, string secret)
        {
            object[] parameters = { userid, secret };
            string sqlQuery = "Call sp_anlook_get_whatsapp_analytics({0},{1});";
            return (await _context.sp_anlook_get_whatsapp_analytics.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<InsertCatelogOrderSPResponse>> changeCatelogOrderStatus(string userid, string orderid, string productid, string status , string time , string payment,string remark)
        {
            // `sp_anlook_change_catalog_order_status`(_userid VARCHAR(20) , _orderid VARCHAR(200) ,  _productid VARCHAR(200) ,
            // _status VARCHAR(200) ,  _time VARCHAR(200) ,   _payment VARCHAR(200) )
            object[] parameters = {  userid,  orderid,  productid,  status,  time,  payment,remark };
            string sqlQuery = "Call sp_anlook_change_catalog_order_status({0},{1},{2},{3},{4},{5},{6});";
            return (await _context.sp_anlook_change_catalog_order_status.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<AddCatalogItemUploadSPResponse>> insertCatalogItemUpload(AddCatalogItemUploadRequest req )
        {
            // _userid VARCHAR(20), _title VARCHAR(20), _desc VARCHAR(20), _availability VARCHAR(20), 
            // _condition VARCHAR(20), _price VARCHAR(200), _link VARCHAR(200) , _image_link VARCHAR(200) , _brand VARCHAR(200) , _google_product_category VARCHAR(200) , _fb_product_category VARCHAR(200),
			// _quantity_to_sell_on_facebook VARCHAR(200) , _sale_price VARCHAR(200) , _sale_price_effective_date VARCHAR(200) , _item_group_id VARCHAR(200) , _gender VARCHAR(200) , _color VARCHAR(200) ,
			// _size VARCHAR(200) , _age_group VARCHAR(200) , _material VARCHAR(200) , _pattern VARCHAR(200) , _shipping VARCHAR(200) , _shipping_weight VARCHAR(200) , _videoUrl VARCHAR(200) , _videoTag VARCHAR(200) , _style VARCHAR(200)
            object[] parameters = { req.userid, req.title, req.description, req.availability, req.condition, req.price , req.link , req.image_link , req.brand , req.google_product_category , req.fb_product_category , req.quantity_to_sell_on_facebook,
                req.sale_price , req.sale_price_effective_date , req.item_group_id , req.gender, req.color , req.size , req.age_group , req.material , req.pattern , req.shipping , req.shipping_weight , req.videoUrl , req.videoTag , req.style};
            string sqlQuery = "Call sp_anlook_insert_catalog_item_upload({0},{1},{2},{3},{4},{5},{6},{7},{8},{9},{10},{11},{12},{13},{14},{15},{16},{17},{18},{19},{20},{21},{22},{23},{24},{25});";
            return (await _context.sp_anlook_insert_catalog_item_upload.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<AddCatalogItemUploadSPResponse>> deleteCatalogItemUpload(DeleteCatalogItemUploadRequest req)
        {

            object[] parameters = { req.userid, req.itemId };
            string sqlQuery = "Call sp_anlook_delete_catalog_item_upload({0},{1});";
            return (await _context.sp_anlook_delete_catalog_item_upload.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<GetAllCatalogItemUploadSPResponse>> getAllCatalogItemUpload(GetAllCatalogItemUploadRequest req)
        {

            object[] parameters = { req.userid, req.secret };
            string sqlQuery = "Call sp_anlook_get_catalog_item_upload({0},{1});";
            return (await _context.sp_anlook_get_catalog_item_upload.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<GetAllWhatsappLogsResponse>> getAllWhatsappLogs(string userid , string fromDate , string toDate , string page , string offset )
        {
            object[] parameters = { userid , fromDate,  toDate , page, offset };
            string sqlQuery = "Call sp_anlook_get_all_whatsapp_logs({0},{1},{2},{3},{4});";
            return (await _context.sp_anlook_get_all_whatsapp_logs.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<GetAllWhatsappLogsV1Response>> getAllWhatsappLogsV1(string userid, string campaignId,string status)
        {
            object[] parameters = { userid, campaignId , status };
            string sqlQuery = "Call sp_anlook_get_all_whatsapp_logs_v1({0},{1},{2});";
            return (await _context.sp_anlook_get_all_whatsapp_logs_v1.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }




        public async Task<IEnumerable<GetTemplateFromLibraryResponse>> getTemplateFromLibrary(string userid , string eventName)
        {
            object[] parameters = { userid, eventName };
            string sqlQuery = "Call sp_anlook_get_template_from_library({0},{1});";
            return (await _context.sp_anlook_get_template_from_library.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<GetOrderDetailsSPResponse>> getOrderDetails(string orderid)
        {
            object[] parameters = { orderid };
            string sqlQuery = "Call sp_anlook_get_order_details({0});";
            return (await _context.sp_anlook_get_order_details.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<SendReceiptDetailsV1SPResponse>> setReceiptDetailsV1(string orderid)
        {
            object[] parameters = { orderid };
            string sqlQuery = "Call sp_anlook_order_send_receipt_details_v1({0});";
            return (await _context.sp_anlook_order_send_receipt_details_v1.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<GetLibraryTemplatesResponse>> getLibraryTemplates(string userid)
        {
            object[] parameters = { userid };
            string sqlQuery = "Call sp_anlook_get_library_templates({0});";
            return (await _context.sp_anlook_get_library_templates.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<GetWhastappMessageAnalyticsResponse>> getWhastappMessageAnalytics(string userid)
        {
            object[] parameters = { userid };
            string sqlQuery = "Call sp_anlook_get_whatsapp_messages_analytics({0});";
            return (await _context.sp_anlook_get_whatsapp_messages_analytics.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<AddCampaignContactSPResponse>> insertWhatsappLogs(string userid, string contact, string messageStatus, string messageId, string product, string category , string campaign_id , string template_name,string actualStatus,string error = "",string errorCode ="",string businessId = "" , string phoneNumberId = "")
        {
            // `sp_anlook_insert_whatsapp_logs`(_userid VARCHAR(20), _contact VARCHAR(200), _messageStatus VARCHAR(200),
            // _messageId VARCHAR(2000) , _product VARCHAR(200) , _category VARCHAR(200) )

            object[] parameters = { userid, contact, messageStatus, messageId, product, category , campaign_id,  template_name , actualStatus , error,errorCode , businessId, phoneNumberId };
            string sqlQuery = "Call sp_anlook_insert_whatsapp_logs({0},{1},{2},{3},{4},{5},{6},{7},{8},{9},{10},{11},{12});";
            return (await _context.sp_anlook_insert_whatsapp_logs.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<AddCampaignContactSPResponse>> updateWhatsappLogs(string userid, string contact, string messageStatus, string messageId , string error , string messageType,string errorCode)
        {
            // `sp_anlook_insert_whatsapp_logs`(_userid VARCHAR(20), _contact VARCHAR(200), _messageStatus VARCHAR(200),
            // _messageId VARCHAR(2000) , _product VARCHAR(200) , _category VARCHAR(200) )

            object[] parameters = { userid, contact, messageStatus, messageId , error, messageType , errorCode };
            string sqlQuery = "Call sp_anlook_update_whatsapp_logs({0},{1},{2},{3},{4},{5},{6});";
            return (await _context.sp_anlook_update_whatsapp_logs.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<AddCampaignContactSPResponse>> updateWhatsappLogsV1(string userid, string contact, string messageStatus, string messageId, string error, string messageType, string errorCode)
        {
            // `sp_anlook_insert_whatsapp_logs`(_userid VARCHAR(20), _contact VARCHAR(200), _messageStatus VARCHAR(200),
            // _messageId VARCHAR(2000) , _product VARCHAR(200) , _category VARCHAR(200) )

            object[] parameters = { userid, contact, messageStatus, messageId, error, messageType, errorCode };
            string sqlQuery = "Call sp_anlook_update_whatsapp_logs_v1({0},{1},{2},{3},{4},{5},{6});";
            return (await _context.sp_anlook_update_whatsapp_logs_v1.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<UpdateDeliveryTypeSPResponse>> updateOrderType(string messageId, string type,string p1 ="",string p2 ="",string p3="")
        {
            // `sp_anlook_insert_whatsapp_logs`(_userid VARCHAR(20), _contact VARCHAR(200), _messageStatus VARCHAR(200),
            // _messageId VARCHAR(2000) , _product VARCHAR(200) , _category VARCHAR(200) )

            object[] parameters = { messageId,  type , p1 , p2 , p3 };
            string sqlQuery = "Call sp_anlook_update_order_type({0},{1},{2},{3},{4});";
            return (await _context.sp_anlook_update_order_type.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<UpdateCarNumberSPResponse>> updateCarNumberV1(string userId, string orderId, string carNumber)
        {
            // `sp_anlook_insert_whatsapp_logs`(_userid VARCHAR(20), _contact VARCHAR(200), _messageStatus VARCHAR(200),
            // _messageId VARCHAR(2000) , _product VARCHAR(200) , _category VARCHAR(200) )

            object[] parameters = { userId, orderId, carNumber };
            string sqlQuery = "Call sp_anlook_order_update_car_number_v1({0},{1},{2});";
            return (await _context.sp_anlook_order_update_car_number_v1.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<CheckOrderingStatusSPResponse>> checkOrderingStatusV1(string userId)
        {
            // `sp_anlook_insert_whatsapp_logs`(_userid VARCHAR(20), _contact VARCHAR(200), _messageStatus VARCHAR(200),
            // _messageId VARCHAR(2000) , _product VARCHAR(200) , _category VARCHAR(200) )

            object[] parameters = { userId};
            string sqlQuery = "Call sp_anlook_check_ordering_status_v1({0});";
            return (await _context.sp_anlook_check_ordering_status_v1.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }


        public async Task<IEnumerable<GeneratePaymentIntentSPResponse>> deliveryDetailsV1(string orderId, string type, string p1="", string p2="", string p3="")
        {
            // `sp_anlook_invite_user`(_userid VARCHAR(20), _email VARCHAR(20), _mobile VARCHAR(20),  _username VARCHAR(20) , _role VARCHAR(20) )
            object[] parameters = { orderId, type, p1, p2, p3 };
            string sqlQuery = "Call sp_anlook_order_delivery_details_v1({0},{1},{2},{3},{4});";
            return (await _context.sp_anlook_order_delivery_details_v1.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<UpdateDeliveryTypeSPResponse>> placeOrderV1(string orderId, string type, string p1 = "", string p2 = "", string p3 = "")
        {
            // `sp_anlook_insert_whatsapp_logs`(_userid VARCHAR(20), _contact VARCHAR(200), _messageStatus VARCHAR(200),
            // _messageId VARCHAR(2000) , _product VARCHAR(200) , _category VARCHAR(200) )

            object[] parameters = { orderId, type, p1, p2, p3 };
            string sqlQuery = "Call sp_anlook_order_place_order_v1({0},{1},{2},{3},{4});";
            return (await _context.sp_anlook_update_order_type.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<AddCampaignContactSPResponse>> updateOrderTrackId(string orderId, string trackId,string response)
        {
            // `sp_anlook_insert_whatsapp_logs`(_userid VARCHAR(20), _contact VARCHAR(200), _messageStatus VARCHAR(200),
            // _messageId VARCHAR(2000) , _product VARCHAR(200) , _category VARCHAR(200) )

            object[] parameters = { orderId, trackId , response  };
            string sqlQuery = "Call sp_anlook_update_order_track_id({0},{1},{2});";
            return (await _context.sp_anlook_update_order_track_id.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<AddCampaignContactSPResponse>> updateOrderTrackIdResponse(string trackId, string type, string response)
        {
            // `sp_anlook_insert_whatsapp_logs`(_userid VARCHAR(20), _contact VARCHAR(200), _messageStatus VARCHAR(200),
            // _messageId VARCHAR(2000) , _product VARCHAR(200) , _category VARCHAR(200) )

            object[] parameters = { trackId,  type, response };
            string sqlQuery = "Call sp_anlook_order_update_track_id_response({0},{1},{2});";
            return (await _context.sp_anlook_order_update_track_id_response.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<AddCampaignContactSPResponse>> insertContactFromWhatsappResponse(string userid, string custMobile, string custName)
        {
            // `sp_anlook_insert_whatsapp_logs`(_userid VARCHAR(20), _contact VARCHAR(200), _messageStatus VARCHAR(200),
            // _messageId VARCHAR(2000) , _product VARCHAR(200) , _category VARCHAR(200) )

            object[] parameters = { userid, custMobile, custName };
            string sqlQuery = "Call sp_anlook_insert_contact_from_response({0},{1},{2});";
            return (await _context.sp_anlook_insert_contact_from_response.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<AddCampaignContactSPResponse>> getCatelogueStatus(string userid)
        {
            object[] parameters = { userid };
            string sqlQuery = "Call sp_anlook_get_catalogue_status({0});";
            return (await _context.sp_anlook_get_catalogue_status.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<AddCampaignContactSPResponse>> updateCatelogueStatus(string userid, string status)
        {
            object[] parameters = { userid, status };
            string sqlQuery = "Call sp_anlook_update_catalogue_status({0},{1});";
            return (await _context.sp_anlook_update_catalogue_status.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<BlockWhatsappUserSPResponse>> checkForBlockedUser(string userid,string mobile)
        {
            object[] parameters = { userid , mobile };
            string sqlQuery = "Call sp_anlook_check_wa_blocked_user({0},{1});";
            return (await _context.sp_anlook_check_wa_blocked_user.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<GetDashboardAnalyticsSPResponse>> getDashboardAnalytics(string userid, string interval)
        {
            // `sp_anlook_insert_whatsapp_logs`(_userid VARCHAR(20), _contact VARCHAR(200), _messageStatus VARCHAR(200),
            // _messageId VARCHAR(2000) , _product VARCHAR(200) , _category VARCHAR(200) )

            object[] parameters = { userid, interval };
            string sqlQuery = "Call sp_anlook_get_dashboard_analytics({0},{1});";
            return (await _context.sp_anlook_get_dashboard_analytics.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<GetLibraryTemplatesSPResponse>> getLibraryTemplatesV1(string userid)
        {
            // `sp_anlook_insert_whatsapp_logs`(_userid VARCHAR(20), _contact VARCHAR(200), _messageStatus VARCHAR(200),
            // _messageId VARCHAR(2000) , _product VARCHAR(200) , _category VARCHAR(200) )

            object[] parameters = { userid };
            string sqlQuery = "Call sp_anlook_get_library_templates_v1({0});";
            return (await _context.sp_anlook_get_library_templates_v1.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<AddCampaignContactSPResponse>> assignLabelToChat(string userid,string contactId , string contactNumber , string label)
        {
            // `sp_anlook_insert_whatsapp_logs`(_userid VARCHAR(20), _contact VARCHAR(200), _messageStatus VARCHAR(200),
            // _messageId VARCHAR(2000) , _product VARCHAR(200) , _category VARCHAR(200) )

            object[] parameters = { userid , contactId,  contactNumber,  label };
            string sqlQuery = "Call sp_anlook_assign_chat_label_to_whatsapp({0},{1},{2},{3});";
            return (await _context.sp_anlook_assign_chat_label_to_whatsapp.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<ChatLabelsDBModel>> getChatLabelsV1(string userid)
        {
            // `sp_anlook_insert_whatsapp_logs`(_userid VARCHAR(20), _contact VARCHAR(200), _messageStatus VARCHAR(200),
            // _messageId VARCHAR(2000) , _product VARCHAR(200) , _category VARCHAR(200) )

            object[] parameters = { userid };
            string sqlQuery = "Call sp_anlook_get_chat_labels({0});";
            return (await _context.sp_anlook_get_chat_labels.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<AddCampaignContactSPResponse>> assignTeamMemberToChat(string userid, string contactId, string teamMemberId)
        {
            // `sp_anlook_insert_whatsapp_logs`(_userid VARCHAR(20), _contact VARCHAR(200), _messageStatus VARCHAR(200),
            // _messageId VARCHAR(2000) , _product VARCHAR(200) , _category VARCHAR(200) )

            object[] parameters = { userid, contactId, teamMemberId };
            string sqlQuery = "Call sp_anlook_assign_user_to_whatsapp_chat({0},{1},{2});";
            return (await _context.sp_anlook_assign_user_to_whatsapp_chat.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<AddCampaignContactSPResponse>> getWhatsappQrCode(string userid, string qr)
        {
            // `sp_anlook_insert_whatsapp_logs`(_userid VARCHAR(20), _contact VARCHAR(200), _messageStatus VARCHAR(200),
            // _messageId VARCHAR(2000) , _product VARCHAR(200) , _category VARCHAR(200) )

            object[] parameters = { userid, qr };
            string sqlQuery = "Call sp_anlook_get_whatsapp_qr_code({0},{1});";
            return (await _context.sp_anlook_get_whatsapp_qr_code.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<AddCampaignContactSPResponse>> generateWhatsappQrCode(string userid, string qrLink,string deepLink)
        {
            // `sp_anlook_insert_whatsapp_logs`(_userid VARCHAR(20), _contact VARCHAR(200), _messageStatus VARCHAR(200),
            // _messageId VARCHAR(2000) , _product VARCHAR(200) , _category VARCHAR(200) )

            object[] parameters = { userid, qrLink, deepLink };
            string sqlQuery = "Call sp_anlook_r_generate_qr_v1({0},{1},{2});";
            return (await _context.sp_anlook_r_generate_qr_v1.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<AddCampaignContactSPResponse>> reserveOrderTable(string userid, string contactNo, string tableNo)
        {
            // `sp_anlook_insert_whatsapp_logs`(_userid VARCHAR(20), _contact VARCHAR(200), _messageStatus VARCHAR(200),
            // _messageId VARCHAR(2000) , _product VARCHAR(200) , _category VARCHAR(200) )

            object[] parameters = { userid, contactNo,  tableNo };
            string sqlQuery = "Call sp_anlook_order_reserve_table({0},{1},{2});";
            return (await _context.sp_anlook_order_reserve_table.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<AddCatalogItemUploadSPResponse>> attachOrderTrackingId(string orderid , string trackId , string type  )
        {
            object[] parameters = { orderid,  trackId,  type };
            string sqlQuery = "Call sp_anlook_order_attach_track_id({0},{1},{2});";
            return (await _context.sp_anlook_order_attach_track_id.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<GetOrderDetailsDoordashResponse>> getOrderDetailsForDoordash(string orderid)
        {
            // `sp_anlook_invite_user`(_userid VARCHAR(20), _email VARCHAR(20), _mobile VARCHAR(20),  _username VARCHAR(20) , _role VARCHAR(20) )
            object[] parameters = { orderid };
            string sqlQuery = "Call sp_anlook_doordash_get_order_details({0});";
            return (await _context.sp_anlook_doordash_get_order_details.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<GetAllQueuedWAMessagesSPResponse>> getQueuedWhatsappMessages()
        {
            // `sp_anlook_insert_whatsapp_logs`(_userid VARCHAR(20), _contact VARCHAR(200), _messageStatus VARCHAR(200),
            // _messageId VARCHAR(2000) , _product VARCHAR(200) , _category VARCHAR(200) )

            object[] parameters = { };
            string sqlQuery = "Call sp_anlook_get_all_queued_wa_messages();";
            return (await _context.sp_anlook_get_all_queued_wa_messages.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<AddCampaignContactSPResponse>> updateQueuedWhatsappMessages(string messageId,string status)
        {
            // `sp_anlook_insert_whatsapp_logs`(_userid VARCHAR(20), _contact VARCHAR(200), _messageStatus VARCHAR(200),
            // _messageId VARCHAR(2000) , _product VARCHAR(200) , _category VARCHAR(200) )

            object[] parameters = { messageId,  status };
            string sqlQuery = "Call sp_anlook_update_queued_wa_messages({0},{1});";
            return (await _context.sp_anlook_update_queued_wa_messages.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<InviteUserSPResponse>> insertMedia(string userid, string mediaUrl, string mediaId, string mediaType , string metaId , string step)
        {
            object[] parameters = { userid, mediaUrl, mediaId, mediaType , metaId,  step };
            string sqlQuery = "Call sp_anlook_insert_user_media({0},{1},{2},{3},{4},{5});";
            return (await _context.sp_anlook_insert_user_media.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<GetUserUploadedSPMediaResponse>> getUploadedMedia(string userid, string page, string offset)
        {
            object[] parameters = { userid, page,  offset };
            string sqlQuery = "Call sp_anlook_get_user_media({0},{1},{2});";
            return (await _context.sp_anlook_get_user_media.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<GetUserUploadedSPMediaResponse>> getUploadedMediaById(string userid, string mediaId)
        {
            object[] parameters = { userid, mediaId };
            string sqlQuery = "Call sp_anlook_get_user_media_by_id({0},{1});";
            return (await _context.sp_anlook_get_user_media_by_id.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<WhatsappMessagesLogStatusSPResponse>> getWhatsappMessagesStatusLogs(string userid, string interval)
        {
            object[] parameters = { userid, interval };
            string sqlQuery = "Call sp_anlook_get_campaign_messages_status({0},{1});";
            return (await _context.sp_anlook_get_campaign_messages_status.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<GetParentWalletSPResponse>> getParentWallet(string userid)
        {
            object[] parameters = { userid };
            string sqlQuery = "Call sp_anlook_get_wallet_details_v1({0});";
            return (await _context.sp_anlook_get_wallet_details_v1.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<GetWhatsappLanguagesSPResponse>> getLanguagesV1(string userid, string secret)
        {
            object[] parameters = { userid, secret };
            string sqlQuery = "Call sp_anlook_get_languages_v1({0},{1});";
            return (await _context.sp_anlook_get_languages_v1.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<SaveTemplateSPResponse>> saveWhatsappTemplate(string userid, string phoneNumberId , string templateName , string templateData)
        {
            object[] parameters = { userid, phoneNumberId, templateName, templateData };
            string sqlQuery = "Call sp_anlook_save_whatsapp_template_v1({0},{1},{2},{3});";
            return (await _context.sp_anlook_save_whatsapp_template_v1.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<GetBillingLedgerDataItem>> getBillingLedgerV1(string userid,string fromDate , string toDate)
        {
            object[] parameters = { userid , fromDate , toDate };
            string sqlQuery = "Call sp_anlook_get_billing_ledger_v1({0},{1},{2});";
            return (await _context.sp_anlook_get_billing_ledger_v1.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }


        public async Task<IEnumerable<InviteUserSPResponse>> orderMessagesCountV1(string phoneNumberId, string custMobile)
        {
            // `sp_anlook_insert_whatsapp_logs`(_userid VARCHAR(20), _contact VARCHAR(200), _messageStatus VARCHAR(200),
            // _messageId VARCHAR(2000) , _product VARCHAR(200) , _category VARCHAR(200) )

            object[] parameters = { phoneNumberId, custMobile };
            string sqlQuery = "Call sp_anlook_order_count_order_messages_v1({0},{1});";
            return (await _context.sp_anlook_order_count_order_messages_v1.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }


    }
}








