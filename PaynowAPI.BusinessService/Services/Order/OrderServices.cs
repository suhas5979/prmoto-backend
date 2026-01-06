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
using PaynowAPI.Objects.Request.User;
using PaynowAPI.BusinessService.Interfaces.Order;
using PaynowAPI.Objects.Response.Order;
using PaynowAPI.Objects.Response.Transactions;
using PaynowAPI.Objects.Request.Order;

namespace PaynowAPI.BusinessService.Services.Order
{
    public class OrderServices : IOrder
    {
        public PaynowAPIDbContext _context { get; }
        private readonly IOptions<ConfigKeys> _configKeys;
        public OrderServices(PaynowAPIDbContext context, IOptions<ConfigKeys> configKeys)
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
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, "USER_SERVICES", " AUTHORIZATION " + System.DateTime.Now.ToString() + " IP: " + "  <................>\r\n" + JsonConvert.SerializeObject(ex.Message));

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


        public async Task<IEnumerable<GeneratePaymentIntentSPResponse>> generatePaymentLink(string userid ,string orderid)
        {
            // `sp_anlook_invite_user`(_userid VARCHAR(20), _email VARCHAR(20), _mobile VARCHAR(20),  _username VARCHAR(20) , _role VARCHAR(20) )
            object[] parameters = { userid , orderid };
            string sqlQuery = "Call sp_anlook_generate_payment_link({0},{1});";
            return (await _context.sp_anlook_generate_payment_link.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<GeneratePaymentIntentSPResponse>> generatePaymentLinkV2(string userid, string orderid)
        {
            // `sp_anlook_invite_user`(_userid VARCHAR(20), _email VARCHAR(20), _mobile VARCHAR(20),  _username VARCHAR(20) , _role VARCHAR(20) )
            object[] parameters = { userid, orderid };
            string sqlQuery = "Call sp_anlook_order_pos_generate_payment_link({0},{1});";
            return (await _context.sp_anlook_order_pos_generate_payment_link.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<GeneratePaymentIntentSPResponse>> deliveryDetailsV1(string orderId, string type , string p1 , string p2 , string p3)
        {
            // `sp_anlook_invite_user`(_userid VARCHAR(20), _email VARCHAR(20), _mobile VARCHAR(20),  _username VARCHAR(20) , _role VARCHAR(20) )
            object[] parameters = { orderId, type, p1, p2, p3 };
            string sqlQuery = "Call sp_anlook_order_delivery_details_v1({0},{1});";
            return (await _context.sp_anlook_order_delivery_details_v1.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<GetAllOrdersDataSPResponse>> getOrderDataV1(string userid)
        {
            // `sp_anlook_insert_catalog_order`(_userid VARCHAR(20) , _catalogid VARCHAR(200) ,  _productid VARCHAR(200) ,  _quantity VARCHAR(200) ,  _itemPrice VARCHAR(200) ,
            // _currency VARCHAR(200) ,  _mobile VARCHAR(200) ,  _custName VARCHAR(200) ,  _apiRes VARCHAR(200) )
            object[] parameters = { userid };
            string sqlQuery = "Call sp_anlook_order_get_order_data_v1({0});";
            return (await _context.sp_anlook_order_get_order_data_v1.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<GetOrderAnalyticsSP3Response>> getOrderAnalyticsV1(string userid)
        {
            // `sp_anlook_insert_catalog_order`(_userid VARCHAR(20) , _catalogid VARCHAR(200) ,  _productid VARCHAR(200) ,  _quantity VARCHAR(200) ,  _itemPrice VARCHAR(200) ,
            // _currency VARCHAR(200) ,  _mobile VARCHAR(200) ,  _custName VARCHAR(200) ,  _apiRes VARCHAR(200) )
            object[] parameters = { userid };
            string sqlQuery = "Call sp_anlook_order_get_order_data_v2({0});";
            return (await _context.sp_anlook_order_get_order_data_v2.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }


        public async Task<IEnumerable<GeneratePayinLinkSPResponse>> generatePayinLink(string userid, string refId, string amount, string purpose)
        {
            // _acc_no VARCHAR(20) , _utr VARCHAR(2000) , _mode VARCHAR(20) , _sender VARCHAR(200) ,  _amount VARCHAR(200) , _response TEXT
            object[] parameters = { userid, refId, amount, purpose };
            string sqlQuery = "Call sp_anlook_generate_payment_link_v1({0},{1},{2},{3});";
            return await _context.sp_anlook_generate_payment_link_v1.FromSqlRaw(sqlQuery, parameters).ToListAsync();
        }


        public async Task<IEnumerable<GeneratePaymentIntentSPResponse>> updatePaymentLink(string userid, string orderid , string virtualAcc , string virtualIfsc , string paymentLink )
        {
            // `sp_anlook_update_payment_link`( _userid VARCHAR(200) , _orderid VARCHAR(200) , _virtualAcc VARCHAR(200) , _virtualIfsc VARCHAR(200) , _paymentLink VARCHAR(2000) )
            object[] parameters = { userid, orderid , virtualAcc, virtualIfsc, paymentLink };
            string sqlQuery = "Call sp_anlook_update_payment_link({0},{1},{2},{3},{4});";
            return (await _context.sp_anlook_update_payment_link.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<GetWhatsappConversationSPResponse2>> insertWhatsappConversationV3(string userid, string contact, string message, string messageId, string sender, string messageType, string replyTo)
        {
            // _userid VARCHAR(20) , _secret VARCHAR(2000), _usermobile VARCHAR(20) , 
            // _useremail VARCHAR(2000), _profileUrl VARCHAR(2000) , _username VARCHAR(2000)
            object[] parameters = { userid, contact, message, messageId, sender, messageType, replyTo };
            string sqlQuery = "Call sp_anlook_insert_whatsapp_conversation_v1({0},{1},{2},{3},{4},{5},{6});";
            return (await _context.sp_anlook_insert_whatsapp_conversation_v1.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<AddCatalogItemUploadSPResponse>> generateOrder(string userid)
        {
            object[] parameters = { userid };
            string sqlQuery = "Call sp_anlook_generate_categolue_order_no({0});";
            return (await _context.sp_anlook_generate_categolue_order_no.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<InsertCatelogOrderSPResponse>> insertCatelogOrder(string userid, string productId, string productName, string quantity, string itemPrice, string currency, string custMobile, string custName, string apiRes, string orderId, string phoneNumberId, string trackId)
        {
            // `sp_anlook_insert_catalog_order`(_userid VARCHAR(20) , _catalogid VARCHAR(200) ,  _productid VARCHAR(200) ,  _quantity VARCHAR(200) ,  _itemPrice VARCHAR(200) ,
            // _currency VARCHAR(200) ,  _mobile VARCHAR(200) ,  _custName VARCHAR(200) ,  _apiRes VARCHAR(200) )
            object[] parameters = { userid, productId, productName, quantity, itemPrice, currency, custMobile, custName, apiRes, orderId, phoneNumberId, trackId };
            string sqlQuery = "Call sp_anlook_insert_catalog_order_v1({0},{1},{2},{3},{4},{5},{6},{7},{8},{9},{10},{11});";
            return (await _context.sp_anlook_insert_catalog_order_v1.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<InsertCatelogOrderSPResponse>> addItemToCart(string userid, string productId, string productName, string quantity, string itemPrice, string currency, string custMobile, string custName, string apiRes, string orderId, string phoneNumberId, string trackId,string action,string itemImage,string actualName,string sizeWords,string customization,string createdOn = "whatsapp")
        {
            // `sp_anlook_insert_catalog_order`(_userid VARCHAR(20) , _catalogid VARCHAR(200) ,  _productid VARCHAR(200) ,  _quantity VARCHAR(200) ,  _itemPrice VARCHAR(200) ,
            // _currency VARCHAR(200) ,  _mobile VARCHAR(200) ,  _custName VARCHAR(200) ,  _apiRes VARCHAR(200) )
            object[] parameters = { userid, productId, productName, quantity, itemPrice, currency, custMobile, custName, apiRes, orderId, phoneNumberId, trackId,action,itemImage , actualName, sizeWords , customization , createdOn };
            string sqlQuery = "Call sp_anlook_insert_catalog_order_v2({0},{1},{2},{3},{4},{5},{6},{7},{8},{9},{10},{11},{12},{13},{14},{15},{16},{17});";
            return (await _context.sp_anlook_insert_catalog_order_v2.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<InsertCatelogOrderSPResponse>> removeItemFromCart(string userid, string productId, string productName, string quantity, string itemPrice, string currency, string custMobile, string custName, string apiRes, string orderId, string phoneNumberId, string trackId, string action, string itemImage, string actualName, string sizeWords, string customization, string createdOn = "whatsapp")
        {
            // `sp_anlook_insert_catalog_order`(_userid VARCHAR(20) , _catalogid VARCHAR(200) ,  _productid VARCHAR(200) ,  _quantity VARCHAR(200) ,  _itemPrice VARCHAR(200) ,
            // _currency VARCHAR(200) ,  _mobile VARCHAR(200) ,  _custName VARCHAR(200) ,  _apiRes VARCHAR(200) )
            object[] parameters = { userid, productId, productName, quantity, itemPrice, currency, custMobile, custName, apiRes, orderId, phoneNumberId, trackId, action,itemImage , actualName, sizeWords , customization , createdOn };
            string sqlQuery = "Call sp_anlook_insert_catalog_order_v2({0},{1},{2},{3},{4},{5},{6},{7},{8},{9},{10},{11},{12},{13},{14},{15},{16},{17});";
            return (await _context.sp_anlook_insert_catalog_order_v2.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }


        public async Task<IEnumerable<InsertCatelogOrderSPResponse>> placePosOrderV1(string userid, string productId, string productName, string quantity, string itemPrice, string currency, string custMobile, string custName, string apiRes, string orderId, string phoneNumberId, string trackId, string action, string itemImage, string actualName, string sizeWords, string customization, string status, string paymentMode,string address, string tableNo, string dailyOrderNumber ,  string createdOn = "whatsapp")
        {
            // `sp_anlook_insert_catalog_order`(_userid VARCHAR(20) , _catalogid VARCHAR(200) ,  _productid VARCHAR(200) ,  _quantity VARCHAR(200) ,  _itemPrice VARCHAR(200) ,
            // _currency VARCHAR(200) ,  _mobile VARCHAR(200) ,  _custName VARCHAR(200) ,  _apiRes VARCHAR(200) )
            object[] parameters = { userid, productId, productName, quantity, itemPrice, currency, custMobile, custName, apiRes, orderId, phoneNumberId, trackId, action, itemImage, actualName, sizeWords, customization, createdOn , status , paymentMode , address, tableNo , dailyOrderNumber };
            string sqlQuery = "Call sp_anlook_order_place_pos_order_v1({0},{1},{2},{3},{4},{5},{6},{7},{8},{9},{10},{11},{12},{13},{14},{15},{16},{17},{18},{19},{20},{21},{22});";
            return (await _context.sp_anlook_order_place_pos_order_v1.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<InsertCatelogOrderSPResponse>> printKotV1(string orderId,string orderType)
        {
            // `sp_anlook_insert_catalog_order`(_userid VARCHAR(20) , _catalogid VARCHAR(200) ,  _productid VARCHAR(200) ,  _quantity VARCHAR(200) ,  _itemPrice VARCHAR(200) ,
            // _currency VARCHAR(200) ,  _mobile VARCHAR(200) ,  _custName VARCHAR(200) ,  _apiRes VARCHAR(200) )
            object[] parameters = {orderId , orderType };
            string sqlQuery = "Call sp_anlook_order_print_kot_v1({0},{1});";
            return (await _context.sp_anlook_order_print_kot_v1.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<InsertCatelogOrderSPResponse>> placePosOrderMainV1(string userid, string custMobile, string custName, string orderId, string subTotal, string status, string paymentMode, string deliveryAddress, string tableNo, string dailyOderNo)
        {
            //  `sp_anlook_order_place_pos_order_main_v1`(_userid VARCHAR(20) , _custMobile VARCHAR(200) ,  _custName VARCHAR(200), _orderid VARCHAR(200) , _subTotal VARCHAR(200) ,
            // _status VARCHAR(20) , _paymentMode VARCHAR(200), _deliveryAddress VARCHAR(200) , _tableNo VARCHAR(200) , _dailyOrderNumber VARCHAR(200))
            object[] parameters = { userid, custMobile,  custName,  orderId,  subTotal,  status,  paymentMode,  deliveryAddress,  tableNo,  dailyOderNo };
            string sqlQuery = "Call sp_anlook_order_place_pos_order_main_v1({0},{1},{2},{3},{4},{5},{6},{7},{8},{9});";
            return (await _context.sp_anlook_order_place_pos_order_main_v1.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<InsertCatelogOrderSPResponse>> placePosOrderMainV2(string userid, string custMobile, string custName, string orderId, string subTotal, string status, string paymentMode, string deliveryAddress, string tableNo, string dailyOderNo)
        {
            //  `sp_anlook_order_place_pos_order_main_v1`(_userid VARCHAR(20) , _custMobile VARCHAR(200) ,  _custName VARCHAR(200), _orderid VARCHAR(200) , _subTotal VARCHAR(200) ,
            // _status VARCHAR(20) , _paymentMode VARCHAR(200), _deliveryAddress VARCHAR(200) , _tableNo VARCHAR(200) , _dailyOrderNumber VARCHAR(200))
            object[] parameters = { userid, custMobile, custName, orderId, subTotal, status, paymentMode, deliveryAddress, tableNo, dailyOderNo };
            string sqlQuery = "Call sp_anlook_order_place_pos_order_main_v2({0},{1},{2},{3},{4},{5},{6},{7},{8},{9});";
            return (await _context.sp_anlook_order_place_pos_order_main_v2.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }
        /*
        public async Task<IEnumerable<GetPosOrderDetailsPlacePosOrdersSPResponse>> placePosOrderMainV2(string userid, string custMobile, string custName, string orderId, string subTotal, string status, string paymentMode, string deliveryAddress, string tableNo, string dailyOderNo)
        {
            //  `sp_anlook_order_place_pos_order_main_v1`(_userid VARCHAR(20) , _custMobile VARCHAR(200) ,  _custName VARCHAR(200), _orderid VARCHAR(200) , _subTotal VARCHAR(200) ,
            // _status VARCHAR(20) , _paymentMode VARCHAR(200), _deliveryAddress VARCHAR(200) , _tableNo VARCHAR(200) , _dailyOrderNumber VARCHAR(200))
            object[] parameters = { userid, custMobile, custName, orderId, subTotal, status, paymentMode, deliveryAddress, tableNo, dailyOderNo };
            string sqlQuery = "Call sp_anlook_order_place_pos_order_main_v2({0},{1},{2},{3},{4},{5},{6},{7},{8},{9});";
            return (await _context.sp_anlook_order_place_pos_order_main_v2.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }
        */

        public async Task<IEnumerable<InsertCatelogOrderSPResponse>> generateDailyOrderNumberV1(string userid)
        {
            // `sp_anlook_insert_catalog_order`(_userid VARCHAR(20) , _catalogid VARCHAR(200) ,  _productid VARCHAR(200) ,  _quantity VARCHAR(200) ,  _itemPrice VARCHAR(200) ,
            // _currency VARCHAR(200) ,  _mobile VARCHAR(200) ,  _custName VARCHAR(200) ,  _apiRes VARCHAR(200) )
            object[] parameters = { userid };
            string sqlQuery = "Call sp_anlook_order_generate_daily_order_id_v1({0});";
            return (await _context.sp_anlook_order_generate_daily_order_id_v1.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<InsertCatelogOrderSPResponse>> clearCartPosV1(string orderId)
        {
            // `sp_anlook_insert_catalog_order`(_userid VARCHAR(20) , _catalogid VARCHAR(200) ,  _productid VARCHAR(200) ,  _quantity VARCHAR(200) ,  _itemPrice VARCHAR(200) ,
            // _currency VARCHAR(200) ,  _mobile VARCHAR(200) ,  _custName VARCHAR(200) ,  _apiRes VARCHAR(200) )
            object[] parameters = { orderId };
            string sqlQuery = "Call sp_anlook_order_pos_clear_cart_v1({0});";
            return (await _context.sp_anlook_order_pos_clear_cart_v1.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<InsertCatelogOrderSPResponse>> insertPaymentRecordPosV1(string userid , string orderid , string amount , string paymentMode)
        {
            // _userid VARCHAR(2000),_orderid VARCHAR(2000) ,_amount VARCHAR(2000) ,_paymentMode VARCHAR(2000)
            object[] parameters = { userid, orderid, amount, paymentMode };
            string sqlQuery = "Call sp_anlook_order_pos_insert_payment_record_v1({0},{1},{2},{3});";
            return (await _context.sp_anlook_order_pos_insert_payment_record_v1.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<GeneratePaymentIntentSPResponse>> orderPaymentCaptured(string utr, string accNo, string mode, string sender, string amount, string response)
        {
            // _acc_no VARCHAR(20) , _utr VARCHAR(2000) , _mode VARCHAR(20) , _sender VARCHAR(200) ,  _amount VARCHAR(200) , _response TEXT
            object[] parameters = { accNo, utr, mode, sender, amount, response };
            string sqlQuery = "Call sp_anlook_order_payment_capture({0},{1},{2},{3},{4},{5});";
            return await _context.sp_anlook_order_payment_capture.FromSqlRaw(sqlQuery, parameters).ToListAsync();
        }

        public async Task<IEnumerable<GetOrderDeliveryInfoSPResponse>> getOrderDeliveryInfo(string userid, string orderid, string platform)
        {
            // _acc_no VARCHAR(20) , _utr VARCHAR(2000) , _mode VARCHAR(20) , _sender VARCHAR(200) ,  _amount VARCHAR(200) , _response TEXT
            object[] parameters = { userid, orderid, platform };
            string sqlQuery = "Call sp_anlook_order_get_order_delivery_info_v1({0},{1},{2});";
            return await _context.sp_anlook_order_get_order_delivery_info_v1.FromSqlRaw(sqlQuery, parameters).ToListAsync();
        }

        public async Task<IEnumerable<GeneratePaymentIntentSPResponse>> assignDeliveryPerson(string userid, string orderid, string deliveryPerson)
        {
            // _acc_no VARCHAR(20) , _utr VARCHAR(2000) , _mode VARCHAR(20) , _sender VARCHAR(200) ,  _amount VARCHAR(200) , _response TEXT
            object[] parameters = { userid,  orderid,  deliveryPerson };
            string sqlQuery = "Call sp_anlook_assign_delivery_person({0},{1},{2});";
            return await _context.sp_anlook_assign_delivery_person.FromSqlRaw(sqlQuery, parameters).ToListAsync();
        }

        public async Task<IEnumerable<GeneratePaymentIntentSPResponse>> deleteDeliveryPerson( string deliveryPerson)
        {
            // _acc_no VARCHAR(20) , _utr VARCHAR(2000) , _mode VARCHAR(20) , _sender VARCHAR(200) ,  _amount VARCHAR(200) , _response TEXT
            object[] parameters = {deliveryPerson };
            string sqlQuery = "Call sp_anlook_delete_delivery_person({0});";
            return await _context.sp_anlook_delete_delivery_person.FromSqlRaw(sqlQuery, parameters).ToListAsync();
        }

        public async Task<IEnumerable<GetReceiptDataSPResponse>> getReceiptData( string orderid)
        {
            // _acc_no VARCHAR(20) , _utr VARCHAR(2000) , _mode VARCHAR(20) , _sender VARCHAR(200) ,  _amount VARCHAR(200) , _response TEXT
            object[] parameters = { orderid };
            string sqlQuery = "Call sp_anlook_get_order_receipt_data({0});";
            return await _context.sp_anlook_get_order_receipt_data.FromSqlRaw(sqlQuery, parameters).ToListAsync();
        }

        public async Task<IEnumerable<GetPrintReceiptDataSPResponse>> getPrintReceiptData(string orderid)
        {
            // _acc_no VARCHAR(20) , _utr VARCHAR(2000) , _mode VARCHAR(20) , _sender VARCHAR(200) ,  _amount VARCHAR(200) , _response TEXT
            object[] parameters = { orderid };
            string sqlQuery = "Call sp_anlook_get_catalog_order_details_by_id_v1({0});";
            return await _context.sp_anlook_get_catalog_order_details_by_id_v1.FromSqlRaw(sqlQuery, parameters).ToListAsync();
        }

        public async Task<IEnumerable<GetPrintReceiptDataSPResponseV2>> getPrintReceiptDataV2(string orderid)
        {
            // _acc_no VARCHAR(20) , _utr VARCHAR(2000) , _mode VARCHAR(20) , _sender VARCHAR(200) ,  _amount VARCHAR(200) , _response TEXT
            object[] parameters = { orderid };
            string sqlQuery = "Call sp_anlook_get_catalog_order_details_by_id_v2({0});";
            return await _context.sp_anlook_get_catalog_order_details_by_id_v2.FromSqlRaw(sqlQuery, parameters).ToListAsync();
        }

        public async Task<IEnumerable<GetCartDetailsSPResponse>> getCartDetailsV1(string orderid)
        {
            // _acc_no VARCHAR(20) , _utr VARCHAR(2000) , _mode VARCHAR(20) , _sender VARCHAR(200) ,  _amount VARCHAR(200) , _response TEXT
            object[] parameters = { orderid };
            string sqlQuery = "Call sp_anlook_order_get_cart_details_v1({0});";
            return await _context.sp_anlook_order_get_cart_details_v1.FromSqlRaw(sqlQuery, parameters).ToListAsync();
        }

        public async Task<IEnumerable<GetPosOrderDetailsSPResponse>> getPosOrderDetailsV1(string orderid)
        {
            // _acc_no VARCHAR(20) , _utr VARCHAR(2000) , _mode VARCHAR(20) , _sender VARCHAR(200) ,  _amount VARCHAR(200) , _response TEXT
            object[] parameters = { orderid };
            string sqlQuery = "Call sp_anlook_order_get_pos_order_details_v1({0});";
            return await _context.sp_anlook_order_get_pos_order_details_v1.FromSqlRaw(sqlQuery, parameters).ToListAsync();
        }

        public async Task<IEnumerable<GetPosOrderItemsSPResponse>> getPosOrderItemsV1(string orderid)
        {
            // _acc_no VARCHAR(20) , _utr VARCHAR(2000) , _mode VARCHAR(20) , _sender VARCHAR(200) ,  _amount VARCHAR(200) , _response TEXT
            object[] parameters = { orderid };
            string sqlQuery = "Call sp_anlook_order_get_pos_order_items_v1({0});";
            return await _context.sp_anlook_order_get_pos_order_items_v1.FromSqlRaw(sqlQuery, parameters).ToListAsync();
        }

        public async Task<IEnumerable<GetPosOrderMainSPResponse>> getPosOrderMainV1(string orderid)
        {
            // _acc_no VARCHAR(20) , _utr VARCHAR(2000) , _mode VARCHAR(20) , _sender VARCHAR(200) ,  _amount VARCHAR(200) , _response TEXT
            object[] parameters = { orderid };
            string sqlQuery = "Call sp_anlook_order_get_pos_order_main_details_v1({0});";
            return await _context.sp_anlook_order_get_pos_order_main_details_v1.FromSqlRaw(sqlQuery, parameters).ToListAsync();
        }

        public async Task<GetPosOrderMainDetailsResponse> getPosOrderMainDetailsV1(string orderId)
        {
            var orderDetails = new GetPosOrderMainDetailsResponse { id="N" };
            var mainOrder = await getPosOrderMainV1(orderId);
            var orderItems = await getPosOrderItemsV1(orderId);

            if (mainOrder.Count() > 0)
            {
                var orderDetails1 = mainOrder.First();
                var orderItems1 = orderItems.ToList();

                var orderDetailsFinal = orderDetails1.toOrderDetails(orderItems1);

                return orderDetailsFinal;
            }

            return orderDetails;
        }

        public async Task<IEnumerable<AddCampaignContactSPResponse>> getOrderLinkStatusV1(string orderId)
        {
            // `sp_anlook_insert_whatsapp_logs`(_userid VARCHAR(20), _contact VARCHAR(200), _messageStatus VARCHAR(200),
            // _messageId VARCHAR(2000) , _product VARCHAR(200) , _category VARCHAR(200) )

            object[] parameters = { orderId};
            string sqlQuery = "Call sp_anlook_order_get_order_link_status_v1({0});";
            return (await _context.sp_anlook_order_get_order_link_status_v1.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }


        public async Task<IEnumerable<GetPrintReceiptDataSPResponseV2>> getPrintReceiptDataV3(string orderid)
        {
            // _acc_no VARCHAR(20) , _utr VARCHAR(2000) , _mode VARCHAR(20) , _sender VARCHAR(200) ,  _amount VARCHAR(200) , _response TEXT
            object[] parameters = { orderid };
            string sqlQuery = "Call sp_anlook_get_catalog_order_details_by_id_v3({0});";
            return await _context.sp_anlook_get_catalog_order_details_by_id_v3.FromSqlRaw(sqlQuery, parameters).ToListAsync();
        }

        public async Task<IEnumerable<AddCampaignContactSPResponse>> updateOrderTrackId(string orderId, string trackId, string response)
        {
            // `sp_anlook_insert_whatsapp_logs`(_userid VARCHAR(20), _contact VARCHAR(200), _messageStatus VARCHAR(200),
            // _messageId VARCHAR(2000) , _product VARCHAR(200) , _category VARCHAR(200) )

            object[] parameters = { orderId, trackId, response };
            string sqlQuery = "Call sp_anlook_update_order_track_id({0},{1},{2});";
            return (await _context.sp_anlook_update_order_track_id.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<GeneratePaymentIntentSPResponse>> editReceiptData(string userid, string address, string phone_no , string gst , string tagLine1 , string tagLine2 , string watermark1 , string watermark2 )
        {
            // _userid VARCHAR(20) , _address VARCHAR(200) , _phone_no VARCHAR(200) , _gst VARCHAR(200) , 
            // _tag_line1 VARCHAR(200), _tag_line2 VARCHAR(200), _watermark1 VARCHAR(200) , _watermark2 VARCHAR(200)
            object[] parameters = { userid, address,  phone_no,  gst,  tagLine1,  tagLine2,  watermark1,  watermark2 };
            string sqlQuery = "Call sp_anlook_edit_order_receipt_data({0},{1},{2},{3},{4},{5},{6},{7});";
            return await _context.sp_anlook_edit_order_receipt_data.FromSqlRaw(sqlQuery, parameters).ToListAsync();
        }

        public async Task<IEnumerable<GetOrderAnalyticsSP1Response>> getOrderAnalytics(string userid, string interval)
        {
            // _userid VARCHAR(20) , _address VARCHAR(200) , _phone_no VARCHAR(200) , _gst VARCHAR(200) , 
            // _tag_line1 VARCHAR(200), _tag_line2 VARCHAR(200), _watermark1 VARCHAR(200) , _watermark2 VARCHAR(200)
            object[] parameters = { userid, interval };
            string sqlQuery = "Call sp_anlook_get_order_analytics({0},{1});";
            return await _context.sp_anlook_get_order_analytics.FromSqlRaw(sqlQuery, parameters).ToListAsync();
        }

        public async Task<IEnumerable<GetOrderAnalyticsSP2Response>> getOrderAnalytics2(string userid, string interval)
        {
            // _userid VARCHAR(20) , _address VARCHAR(200) , _phone_no VARCHAR(200) , _gst VARCHAR(200) , 
            // _tag_line1 VARCHAR(200), _tag_line2 VARCHAR(200), _watermark1 VARCHAR(200) , _watermark2 VARCHAR(200)
            object[] parameters = { userid, interval };
            string sqlQuery = "Call sp_anlook_get_order_analytics_v1({0},{1});";
            return await _context.sp_anlook_get_order_analytics_v1.FromSqlRaw(sqlQuery, parameters).ToListAsync();
        }

        public async Task<IEnumerable<GetOrderSummaryDataSPResponse>> getOrderSummaryReport(string userid, string fromDate , string toDate)
        {
            // _userid VARCHAR(20) , _address VARCHAR(200) , _phone_no VARCHAR(200) , _gst VARCHAR(200) , 
            // _tag_line1 VARCHAR(200), _tag_line2 VARCHAR(200), _watermark1 VARCHAR(200) , _watermark2 VARCHAR(200)
            object[] parameters = { userid, fromDate,  toDate };
            string sqlQuery = "Call sp_anlook_get_order_summary_report({0},{1},{2});";
            return await _context.sp_anlook_get_order_summary_report.FromSqlRaw(sqlQuery, parameters).ToListAsync();
        }

        public async Task<IEnumerable<GetOrderSummaryDataV1SPResponse>> getOrderSummaryReportV1(string userid, string fromDate, string toDate)
        {
            // _userid VARCHAR(20) , _address VARCHAR(200) , _phone_no VARCHAR(200) , _gst VARCHAR(200) , 
            // _tag_line1 VARCHAR(200), _tag_line2 VARCHAR(200), _watermark1 VARCHAR(200) , _watermark2 VARCHAR(200)
            object[] parameters = { userid, fromDate, toDate };
            string sqlQuery = "Call sp_anlook_get_order_summary_report_v1({0},{1},{2});";
            return await _context.sp_anlook_get_order_summary_report_v1.FromSqlRaw(sqlQuery, parameters).ToListAsync();
        }

        public async Task<IEnumerable<GetOrderSummaryDataV1SPResponse>> getPosOrderSummaryReportV1(string userid, string fromDate, string toDate)
        {
            // _userid VARCHAR(20) , _address VARCHAR(200) , _phone_no VARCHAR(200) , _gst VARCHAR(200) , 
            // _tag_line1 VARCHAR(200), _tag_line2 VARCHAR(200), _watermark1 VARCHAR(200) , _watermark2 VARCHAR(200)
            object[] parameters = { userid, fromDate, toDate };
            string sqlQuery = "Call sp_anlook_pos_get_order_summary_report_v1({0},{1},{2});";
            return await _context.sp_anlook_pos_get_order_summary_report_v1.FromSqlRaw(sqlQuery, parameters).ToListAsync();
        }

        public async Task<IEnumerable<AddRestaurantTableSPResponse>> addRestaurantTable(string userid, string table)
        {
            // _userid VARCHAR(20) , _address VARCHAR(200) , _phone_no VARCHAR(200) , _gst VARCHAR(200) , 
            // _tag_line1 VARCHAR(200), _tag_line2 VARCHAR(200), _watermark1 VARCHAR(200) , _watermark2 VARCHAR(200)
            object[] parameters = { userid, table };
            string sqlQuery = "Call sp_anlook_restaurant_add_table({0},{1});";
            return await _context.sp_anlook_restaurant_add_table.FromSqlRaw(sqlQuery, parameters).ToListAsync();
        }

        public async Task<IEnumerable<GetRestaurantTableSPResponse>> getRestaurantTable(string userid)
        {
            // _userid VARCHAR(20) , _address VARCHAR(200) , _phone_no VARCHAR(200) , _gst VARCHAR(200) , 
            // _tag_line1 VARCHAR(200), _tag_line2 VARCHAR(200), _watermark1 VARCHAR(200) , _watermark2 VARCHAR(200)
            object[] parameters = { userid };
            string sqlQuery = "Call sp_anlook_restaurant_get_tables({0});";
            return await _context.sp_anlook_restaurant_get_tables.FromSqlRaw(sqlQuery, parameters).ToListAsync();
        }

        public async Task<IEnumerable<AddRestaurantTableSPResponse>> updateDeliveryProvider(string userid, string deliveryProvider)
        {
            // _userid VARCHAR(20) , _config VARCHAR(200)  , _p1 VARCHAR(200) , _p2 VARCHAR(200), _p3 VARCHAR(200)
            object[] parameters = { userid, "DELIVERY_PROVIDER" , deliveryProvider  , "",""};
            string sqlQuery = "Call sp_anlook_update_configuration({0},{1},{2},{3},{4});";
            return await _context.sp_anlook_update_configuration.FromSqlRaw(sqlQuery, parameters).ToListAsync();
        }

        public async Task<IEnumerable<AddRestaurantTableSPResponse>> updatePrintConfig(string userid, string config)
        {
            // _userid VARCHAR(20) , _config VARCHAR(200)  , _p1 VARCHAR(200) , _p2 VARCHAR(200), _p3 VARCHAR(200)
            object[] parameters = { userid, "PRINT_CONFIG", config, "", "" };
            string sqlQuery = "Call sp_anlook_update_configuration({0},{1},{2},{3},{4});";
            return await _context.sp_anlook_update_configuration.FromSqlRaw(sqlQuery, parameters).ToListAsync();
        }

        public async Task<IEnumerable<AddRestaurantTableSPResponse>> getDeliveryProvider(string userid, string secret)
        {
            // _userid VARCHAR(20) , _config VARCHAR(200)  , _p1 VARCHAR(200) , _p2 VARCHAR(200), _p3 VARCHAR(200)
            object[] parameters = { userid, "", "DELIVERY_PROVIDER" };
            string sqlQuery = "Call sp_anlook_get_configuration({0},{1},{2});";
            return await _context.sp_anlook_get_configuration.FromSqlRaw(sqlQuery, parameters).ToListAsync();
        }

        public async Task<IEnumerable<GetPendingOrdersSPResponse>> getPendingOrders(string status)
        {
            // _userid VARCHAR(20) , _config VARCHAR(200)  , _p1 VARCHAR(200) , _p2 VARCHAR(200), _p3 VARCHAR(200)
            object[] parameters = { status };
            string sqlQuery = "Call sp_anlook_order_get_pending_orders_v1({0});";
            return await _context.sp_anlook_order_get_pending_orders_v1.FromSqlRaw(sqlQuery, parameters).ToListAsync();
        }

        public async Task<IEnumerable<AddRestaurantTableSPResponse>> updatePendingOrders(string orderid, string status,string statusType)
        {
            // _userid VARCHAR(20) , _config VARCHAR(200)  , _p1 VARCHAR(200) , _p2 VARCHAR(200), _p3 VARCHAR(200)
            object[] parameters = { orderid, status, statusType };
            string sqlQuery = "Call sp_anlook_order_update_pending_orders_status_v1({0},{1},{2});";
            return await _context.sp_anlook_order_update_pending_orders_status_v1.FromSqlRaw(sqlQuery, parameters).ToListAsync();
        }

        public async Task<IEnumerable<AddRestaurantTableSPResponse>> updateDeliveryPartnerDetailsV1(string orderid, string deliveryPartner, string deliveryPartnerStatus,string deliveryPersonName , string deliveryPersonMobile)
        {
            // _orderId VARCHAR(100), _deliveryPartner VARCHAR(100), _deliveryPartnerStatus VARCHAR(100),  _deliveryPersonName VARCHAR(100), _deliveryPersonMobile VARCHAR(100)
            object[] parameters = { orderid, deliveryPartner, deliveryPartnerStatus, deliveryPersonName, deliveryPersonMobile };
            string sqlQuery = "Call sp_anlook_order_delivery_partner_details_update_v1({0},{1},{2},{3},{4});";
            return await _context.sp_anlook_order_delivery_partner_details_update_v1.FromSqlRaw(sqlQuery, parameters).ToListAsync();
        }

        public async Task<IEnumerable<GeneratePaymentIntentSPResponse>> calculateDeliveryChargesAndDiscountV1(string orderid,string orderType)
        {
            // `sp_anlook_invite_user`(_userid VARCHAR(20), _email VARCHAR(20), _mobile VARCHAR(20),  _username VARCHAR(20) , _role VARCHAR(20) )
            object[] parameters = { orderid , orderType };
            string sqlQuery = "Call sp_anlook_order_calculate_delivery_charges_and_discount_v1({0},{1});";
            return (await _context.sp_anlook_order_calculate_delivery_charges_and_discount_v1.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<GetOrderDetailsByOrderIdSPResponse>> getOrderDetailsByOrderIdV1(string orderid)
        {
            // _acc_no VARCHAR(20) , _utr VARCHAR(2000) , _mode VARCHAR(20) , _sender VARCHAR(200) ,  _amount VARCHAR(200) , _response TEXT
            object[] parameters = { orderid };
            string sqlQuery = "Call sp_anlook_get_order_details_by_orderid_v1({0});";
            return await _context.sp_anlook_get_order_details_by_orderid_v1.FromSqlRaw(sqlQuery, parameters).ToListAsync();
        }

        public async Task<IEnumerable<AddRestaurantTableSPResponse>> updateDeliveryChargesV1(string userid, string charges,string fromAmount,string toAmount,string chargeType)
        {
            // _userid VARCHAR(20) , _config VARCHAR(200)  , _p1 VARCHAR(200) , _p2 VARCHAR(200), _p3 VARCHAR(200)
            object[] parameters = { userid, charges,  fromAmount, toAmount, chargeType };
            string sqlQuery = "Call sp_anlook_order_update_order_delivery_charges_v1({0},{1},{2},{3},{4});";
            return await _context.sp_anlook_order_update_order_delivery_charges_v1.FromSqlRaw(sqlQuery, parameters).ToListAsync();
        }

        public async Task<IEnumerable<AddRestaurantTableSPResponse>> updateDiscountV1(string userid, string charges, string fromAmount, string toAmount, string chargeType,string orderType,string maxDiscount)
        {
            // _userid VARCHAR(20) , _config VARCHAR(200)  , _p1 VARCHAR(200) , _p2 VARCHAR(200), _p3 VARCHAR(200)
            object[] parameters = { userid, charges, fromAmount, toAmount, chargeType , orderType , maxDiscount };
            string sqlQuery = "Call sp_anlook_order_update_order_discount_v1({0},{1},{2},{3},{4},{5},{6});";
            return await _context.sp_anlook_order_update_order_discount_v1.FromSqlRaw(sqlQuery, parameters).ToListAsync();
        }

        public async Task<IEnumerable<GetOrderDiscountSPResponse>> getOrderDiscountV1(string userid)
        {
            // _userid VARCHAR(20) , _config VARCHAR(200)  , _p1 VARCHAR(200) , _p2 VARCHAR(200), _p3 VARCHAR(200)
            object[] parameters = { userid };
            string sqlQuery = "Call sp_anlook_order_get_order_discount_v1({0});";
            return await _context.sp_anlook_order_get_order_discount_v1.FromSqlRaw(sqlQuery, parameters).ToListAsync();
        }

        public async Task<IEnumerable<GetDeliveryChargesSPResponse>> getDeliveryChargesV1(string userid)
        {
            // _userid VARCHAR(20) , _config VARCHAR(200)  , _p1 VARCHAR(200) , _p2 VARCHAR(200), _p3 VARCHAR(200)
            object[] parameters = { userid };
            string sqlQuery = "Call sp_anlook_order_get_order_charges_v1({0});";
            return await _context.sp_anlook_order_get_order_charges_v1.FromSqlRaw(sqlQuery, parameters).ToListAsync();
        }

        public async Task<IEnumerable<AddRestaurantTableSPResponse>> deleteDiscountV1(string userid, string discountId)
        {
            // _userid VARCHAR(20) , _config VARCHAR(200)  , _p1 VARCHAR(200) , _p2 VARCHAR(200), _p3 VARCHAR(200)
            object[] parameters = { userid, discountId };
            string sqlQuery = "Call sp_anlook_order_delete_order_discount_v1({0},{1});";
            return await _context.sp_anlook_order_delete_order_discount_v1.FromSqlRaw(sqlQuery, parameters).ToListAsync();
        }

        public async Task<IEnumerable<AddRestaurantTableSPResponse>> deleteDeliveryChargesV1(string userid, string discountId)
        {
            // _userid VARCHAR(20) , _config VARCHAR(200)  , _p1 VARCHAR(200) , _p2 VARCHAR(200), _p3 VARCHAR(200)
            object[] parameters = { userid, discountId };
            string sqlQuery = "Call sp_anlook_order_delete_delivery_charges_v1({0},{1});";
            return await _context.sp_anlook_order_delete_delivery_charges_v1.FromSqlRaw(sqlQuery, parameters).ToListAsync();
        }

        public async Task<IEnumerable<AddRestaurantTableSPResponse>> updateOrderChargesV1(string userid, string charges, string fromAmount, string toAmount, string chargeType, string chargeOn)
        {
            // _userid VARCHAR(200) , _charges VARCHAR(200) , _fromAmount VARCHAR(200) , _toAmount VARCHAR(200) , _chargeType VARCHAR(200) , _chargeOn VARCHAR(200)
            object[] parameters = { userid, charges, fromAmount, toAmount, chargeType, chargeOn };
            string sqlQuery = "Call sp_anlook_order_update_charges_configuration_v1({0},{1},{2},{3},{4},{5});";
            return await _context.sp_anlook_order_update_charges_configuration_v1.FromSqlRaw(sqlQuery, parameters).ToListAsync();
        }

        public async Task<IEnumerable<GetOrderChargesSPResponse>> getOrderChargesV1(string userid)
        {
            // _userid VARCHAR(200) , _charges VARCHAR(200) , _fromAmount VARCHAR(200) , _toAmount VARCHAR(200) , _chargeType VARCHAR(200) , _chargeOn VARCHAR(200)
            object[] parameters = { userid };
            string sqlQuery = "Call sp_anlook_order_get_charges_configuration_v1({0});";
            return await _context.sp_anlook_order_get_charges_configuration_v1.FromSqlRaw(sqlQuery, parameters).ToListAsync();
        }

        public async Task<IEnumerable<GetSettlementConfigurationSPResponse>> getSettlementConfigV1(string userid)
        {
            // _userid VARCHAR(200) , _charges VARCHAR(200) , _fromAmount VARCHAR(200) , _toAmount VARCHAR(200) , _chargeType VARCHAR(200) , _chargeOn VARCHAR(200)
            object[] parameters = { userid };
            string sqlQuery = "Call sp_anlook_get_settlement_config_v1({0});";
            return await _context.sp_anlook_get_settlement_config_v1.FromSqlRaw(sqlQuery, parameters).ToListAsync();
        }

        public async Task<IEnumerable<GetFreeItemSPResponse>> getFreeItemsV1(string userid,string amount,string orderType)
        {
            // _userid VARCHAR(200) , _charges VARCHAR(200) , _fromAmount VARCHAR(200) , _toAmount VARCHAR(200) , _chargeType VARCHAR(200) , _chargeOn VARCHAR(200)
            object[] parameters = { userid , amount , orderType };
            string sqlQuery = "Call sp_anlook_order_get_free_items_v1({0},{1},{2});";
            return await _context.sp_anlook_order_get_free_items_v1.FromSqlRaw(sqlQuery, parameters).ToListAsync();
        }

        public async Task<IEnumerable<AddRestaurantTableSPResponse>> addFreeItemsV1(string userid, string minAmount , string itemId , string item,string singleUse)
        {
            // _orderId VARCHAR(100), _deliveryPartner VARCHAR(100), _deliveryPartnerStatus VARCHAR(100),  _deliveryPersonName VARCHAR(100), _deliveryPersonMobile VARCHAR(100)
            object[] parameters = { userid, minAmount, itemId, item , singleUse };
            string sqlQuery = "Call sp_anlook_order_add_free_items_v1({0},{1},{2},{3},{4});";
            return await _context.sp_anlook_order_add_free_items_v1.FromSqlRaw(sqlQuery, parameters).ToListAsync();
        }

        public async Task<IEnumerable<GetCouponCodesSPResponse>> getCouponCodesV1(string userid, string amount , string orderType)
        {
            // _userid VARCHAR(200) , _charges VARCHAR(200) , _fromAmount VARCHAR(200) , _toAmount VARCHAR(200) , _chargeType VARCHAR(200) , _chargeOn VARCHAR(200)
            object[] parameters = { userid, amount , orderType };
            string sqlQuery = "Call sp_anlook_order_get_coupon_codes_v1({0},{1},{2});";
            return await _context.sp_anlook_order_get_coupon_codes_v1.FromSqlRaw(sqlQuery, parameters).ToListAsync();
        }


        public async Task<IEnumerable<GetMerchantOffersSPResponse>> getMerchantOffersV1(string userid)
        {
            // _userid VARCHAR(20) , _config VARCHAR(200)  , _p1 VARCHAR(200) , _p2 VARCHAR(200), _p3 VARCHAR(200)
            object[] parameters = { userid };
            string sqlQuery = "Call sp_anlook_order_get_merchant_offers_v1({0});";
            return await _context.sp_anlook_order_get_merchant_offers_v1.FromSqlRaw(sqlQuery, parameters).ToListAsync();
        }

        public async Task<IEnumerable<GetCouponCodeSPResponse>> getMerchantCouponCodesV1(string userid)
        {
            // _userid VARCHAR(20) , _config VARCHAR(200)  , _p1 VARCHAR(200) , _p2 VARCHAR(200), _p3 VARCHAR(200)
            object[] parameters = { userid };
            string sqlQuery = "Call sp_anlook_order_get_coupon_codes_v2({0});";
            return await _context.sp_anlook_order_get_coupon_codes_v2.FromSqlRaw(sqlQuery, parameters).ToListAsync();
        }

        public async Task<IEnumerable<AddRestaurantTableSPResponse>> applyCouponCodeV1(string orderid, string couponCode)
        {
            // _orderId VARCHAR(100), _deliveryPartner VARCHAR(100), _deliveryPartnerStatus VARCHAR(100),  _deliveryPersonName VARCHAR(100), _deliveryPersonMobile VARCHAR(100)
            object[] parameters = { orderid, couponCode };
            string sqlQuery = "Call sp_anlook_order_apply_coupon_code_v1({0},{1});";
            return await _context.sp_anlook_order_apply_coupon_code_v1.FromSqlRaw(sqlQuery, parameters).ToListAsync();
        }

        public async Task<IEnumerable<AddRestaurantTableSPResponse>> changePaymentMode(string orderid, string paymentMode , string collectedBy , string remark)
        {
            // _orderid VARCHAR(200) ,  _paymentMode VARCHAR(200) ,  _collectedBy VARCHAR(200), _remark VARCHAR(200)
            object[] parameters = { orderid, paymentMode, collectedBy, remark };
            string sqlQuery = "Call sp_anlook_order_change_payment_mode_v1({0},{1},{2},{3});";
            return await _context.sp_anlook_order_change_payment_mode_v1.FromSqlRaw(sqlQuery, parameters).ToListAsync();
        }

        public async Task<IEnumerable<AddRestaurantTableSPResponse>> createMerchantCouponCodeV1(string userid, string couponCode , string discount , string discountType , string minAmount , string maxDiscount , string couponTitle , string couponDiscription,string SingleUse)
        {
            // _userid VARCHAR(20) , _couponCode VARCHAR(200) , _discount VARCHAR(200) , _discountType VARCHAR(200) ,
            // _minAmount VARCHAR(200) , _maxDiscount VARCHAR(200) , _couponTitle VARCHAR(200) , _couponDiscription VARCHAR(200)
            object[] parameters = { userid, couponCode, discount, discountType, minAmount, maxDiscount, couponTitle, couponDiscription , SingleUse };
            string sqlQuery = "Call sp_anlook_order_create_coupon_code_v1({0},{1},{2},{3},{4},{5},{6},{7},{8});";
            return await _context.sp_anlook_order_create_coupon_code_v1.FromSqlRaw(sqlQuery, parameters).ToListAsync();
        }

        public async Task<IEnumerable<AddRestaurantTableSPResponse>> disableMerchantCouponCodeV1(string userid, string couponId, string operation)
        {
            // _userid VARCHAR(20) , _couponCode VARCHAR(200) , _discount VARCHAR(200) , _discountType VARCHAR(200) ,
            // _minAmount VARCHAR(200) , _maxDiscount VARCHAR(200) , _couponTitle VARCHAR(200) , _couponDiscription VARCHAR(200)
            object[] parameters = { userid, couponId, operation };
            string sqlQuery = "Call sp_anlook_order_disable_coupon_code_v1({0},{1},{2});";
            return await _context.sp_anlook_order_disable_coupon_code_v1.FromSqlRaw(sqlQuery, parameters).ToListAsync();
        }

        public async Task<IEnumerable<GetMerchantLoyaltyPointsConfigSPResponse>> getMerchantLoyaltyPointsConfigV1(string userid)
        {
            // _userid VARCHAR(20) , _config VARCHAR(200)  , _p1 VARCHAR(200) , _p2 VARCHAR(200), _p3 VARCHAR(200)
            object[] parameters = { userid };
            string sqlQuery = "Call sp_anlook_order_get_loyalty_points_config_v1({0});";
            return await _context.sp_anlook_order_get_loyalty_points_config_v1.FromSqlRaw(sqlQuery, parameters).ToListAsync();
        }


        public async Task<IEnumerable<AddRestaurantTableSPResponse>> updateMerchantLoyaltyPointsConfigV1(string userid, string points, string value )
        {
            // _userid VARCHAR(20) , _couponCode VARCHAR(200) , _discount VARCHAR(200) , _discountType VARCHAR(200) ,
            // _minAmount VARCHAR(200) , _maxDiscount VARCHAR(200) , _couponTitle VARCHAR(200) , _couponDiscription VARCHAR(200)
            object[] parameters = { userid, points, value };
            string sqlQuery = "Call sp_anlook_order_update_loyalty_points_config_v1({0},{1},{2});";
            return await _context.sp_anlook_order_update_loyalty_points_config_v1.FromSqlRaw(sqlQuery, parameters).ToListAsync();
        }

        public async Task<IEnumerable<GetLoyaltyPointsSPResponse>> getgetLoyaltyPointsV1(string userid,string custMobile)
        {
            // _userid VARCHAR(20) , _config VARCHAR(200)  , _p1 VARCHAR(200) , _p2 VARCHAR(200), _p3 VARCHAR(200)
            object[] parameters = { userid , custMobile };
            string sqlQuery = "Call sp_anlook_order_get_loyalty_points_v1({0},{1});";
            return await _context.sp_anlook_order_get_loyalty_points_v1.FromSqlRaw(sqlQuery, parameters).ToListAsync();
        }

        public async Task<IEnumerable<AddRestaurantTableSPResponse>> updateRestaurantTimingV1(string userid, string opening, string closing,string weekOff)
        {
            // _userid VARCHAR(20) , _couponCode VARCHAR(200) , _discount VARCHAR(200) , _discountType VARCHAR(200) ,
            // _minAmount VARCHAR(200) , _maxDiscount VARCHAR(200) , _couponTitle VARCHAR(200) , _couponDiscription VARCHAR(200)
            object[] parameters = { userid, opening, closing,  weekOff };
            string sqlQuery = "Call sp_anlook_order_update_retaurant_timing_v1({0},{1},{2},{3});";
            return await _context.sp_anlook_order_update_retaurant_timing_v1.FromSqlRaw(sqlQuery, parameters).ToListAsync();
        }

        public async Task<IEnumerable<GetRestaurantTimingSPResponse>> getRestaurantTimingV1(string userid)
        {
            // _userid VARCHAR(20) , _couponCode VARCHAR(200) , _discount VARCHAR(200) , _discountType VARCHAR(200) ,
            // _minAmount VARCHAR(200) , _maxDiscount VARCHAR(200) , _couponTitle VARCHAR(200) , _couponDiscription VARCHAR(200)
            object[] parameters = { userid };
            string sqlQuery = "Call sp_anlook_order_get_retaurant_timing_v1({0});";
            return await _context.sp_anlook_order_get_retaurant_timing_v1.FromSqlRaw(sqlQuery, parameters).ToListAsync();
        }

        public async Task<IEnumerable<AddRestaurantTableSPResponse>> applyLoyaltyPointsV1(string orderid, string couponCode)
        {
            // _orderId VARCHAR(100), _deliveryPartner VARCHAR(100), _deliveryPartnerStatus VARCHAR(100),  _deliveryPersonName VARCHAR(100), _deliveryPersonMobile VARCHAR(100)
            object[] parameters = { orderid, couponCode };
            string sqlQuery = "Call sp_anlook_order_apply_loyalty_points_v1({0},{1});";
            return await _context.sp_anlook_order_apply_loyalty_points_v1.FromSqlRaw(sqlQuery, parameters).ToListAsync();
        }

        public async Task<IEnumerable<AddRestaurantTableSPResponse>> changeItemAvailabilityV1(string userid, string itemId , string homeDelivery,string takeaway , string dining)
        {
            // _orderId VARCHAR(100), _deliveryPartner VARCHAR(100), _deliveryPartnerStatus VARCHAR(100),  _deliveryPersonName VARCHAR(100), _deliveryPersonMobile VARCHAR(100)
            object[] parameters = { userid, itemId, homeDelivery, takeaway, dining };
            string sqlQuery = "Call sp_anlook_order_change_catalog_item_availability_v1({0},{1},{2},{3},{4});";
            return await _context.sp_anlook_order_change_catalog_item_availability_v1.FromSqlRaw(sqlQuery, parameters).ToListAsync();
        }

        public async Task<IEnumerable<AddRestaurantTableSPResponse>> insertCatalogItemV1(
         string userid, string item_name, string item_id, string status, string item_description,
         string dish, string photo, string item_name_trans, string item_description_trans,
         string category, string ratings, string price, string discount, string discount_price,
         string size, string size_id, string size_trans, string icon_dish, string position,
         string cat_id, string category_name, string sub_category, string category_description,
         string customizations)
        {
            object[] parameters = {   userid, item_name, item_id, status, item_description, dish, photo, item_name_trans,
                item_description_trans, category, ratings, price, discount, discount_price,
                size, size_id, size_trans, icon_dish, position, cat_id, category_name,
                sub_category, category_description, customizations
            };

            string sqlQuery = "CALL sp_anlook_order_insert_catalog_item_v1({0},{1},{2},{3},{4},{5},{6},{7},{8},{9},{10},{11},{12},{13},{14},{15},{16},{17},{18},{19},{20},{21},{22},{23});";

            return await _context.sp_anlook_order_insert_catalog_item_v1.FromSqlRaw(sqlQuery, parameters).ToListAsync();
        }


        public async Task<IEnumerable<GetCatalogItemSPResponse>> getCatalogItemsV1(string userid,string orderType)
        {
            object[] parameters = { userid , orderType };

            string sqlQuery = "CALL sp_anlook_order_get_catalog_item_v1({0},{1});";

            return await _context.sp_anlook_order_get_catalog_item_v1.FromSqlRaw(sqlQuery, parameters).ToListAsync();
        }

        public async Task<IEnumerable<AddRestaurantTableSPResponse>> insertCatalogItemsV1(string fk_user_id, string item_name, string item_description, string dish, string photo, string item_name_tans, string item_description_trans, string category, int ratings, int price, int discount, int discount_price, string size, string size_trans, string icon_dish, string position, string category_name, string sub_category, string category_description)
        {
            object[] parameter = { fk_user_id, item_name, item_description, dish, photo, item_name_tans, item_description_trans, category, ratings, price, discount, discount_price, size, size_trans, icon_dish, position, category_name, sub_category, category_description };
            string query = "Call sp_anlook_order_insert_catalog_item_v2 ({0},{1},{2},{3},{4},{5},{6},{7},{8},{9},{10},{11},{12},{13},{14},{15},{16},{17},{18})";
            return (await _context.sp_anlook_order_insert_catalog_item_v2.FromSqlRaw(query, parameter).ToListAsync());
        }

        public async Task<IEnumerable<AddRestaurantTableSPResponse>> updateCatalogItemsV1(string userid, string itemId, string sizeId, string itemName, string category, string size, string sellingPrice, string homeDeliveryPrice, string takewayPrice, string diningPrice, string taxPercentage)
        {
            // _userid VARCHAR(20), _itemId VARCHAR(200), _sizeId VARCHAR(500), _itemName VARCHAR(200), _category VARCHAR(200),
           // _size VARCHAR(20) , _sellingPrice VARCHAR(200)
            object[] parameter = { userid,  itemId,  sizeId,  itemName,  category,  size,  sellingPrice , homeDeliveryPrice, takewayPrice, diningPrice, taxPercentage };
            string query = "Call sp_anlook_order_update_catalog_item_v2 ({0},{1},{2},{3},{4},{5},{6},{7},{8},{9},{10})";
            return (await _context.sp_anlook_order_update_catalog_item_v2.FromSqlRaw(query, parameter).ToListAsync());
        }

        public async Task<IEnumerable<AddRestaurantTableSPResponse>> updateStockV1(string userid, string id , string type,string stock , string inStock)
        {
            // _orderId VARCHAR(100), _deliveryPartner VARCHAR(100), _deliveryPartnerStatus VARCHAR(100),  _deliveryPersonName VARCHAR(100), _deliveryPersonMobile VARCHAR(100)
            object[] parameters = { userid, id, type, stock, inStock };
            string sqlQuery = "Call sp_anlook_order_update_stock_v1({0},{1},{2},{3},{4});";
            return await _context.sp_anlook_order_update_stock_v1.FromSqlRaw(sqlQuery, parameters).ToListAsync();
        }

        public async Task<IEnumerable<AddRestaurantTableSPResponse>> updateCustomizationV1(string userid, string id, string type, string customization)
        {
            // _orderId VARCHAR(100), _deliveryPartner VARCHAR(100), _deliveryPartnerStatus VARCHAR(100),  _deliveryPersonName VARCHAR(100), _deliveryPersonMobile VARCHAR(100)
            object[] parameters = { userid, id, type, customization };
            string sqlQuery = "Call sp_anlook_order_update_customization_v1({0},{1},{2},{3});";
            return await _context.sp_anlook_order_update_customization_v1.FromSqlRaw(sqlQuery, parameters).ToListAsync();
        }

        public async Task<IEnumerable<GetCustomerListSPResponse>> getCustomerListV1(string userid, string digit)
        {
            // _userid VARCHAR(20) , _config VARCHAR(200)  , _p1 VARCHAR(200) , _p2 VARCHAR(200), _p3 VARCHAR(200)
            object[] parameters = { userid, digit };
            string sqlQuery = "Call sp_anlook_order_get_customer_list_v1({0},{1});";
            return await _context.sp_anlook_order_get_customer_list_v1.FromSqlRaw(sqlQuery, parameters).ToListAsync();
        }

        public async Task<IEnumerable<FetchCustomerDetailsSPResponse>> fetchCustomerV1(string userid, string digit)
        {
            // _userid VARCHAR(20) , _config VARCHAR(200)  , _p1 VARCHAR(200) , _p2 VARCHAR(200), _p3 VARCHAR(200)
            object[] parameters = { userid, digit };
            string sqlQuery = "Call sp_anlook_order_fetch_customer_details_v1({0},{1});";
            return await _context.sp_anlook_order_fetch_customer_details_v1.FromSqlRaw(sqlQuery, parameters).ToListAsync();
        }

        public async Task<IEnumerable<FetchCustomerAddressSPResponse>> fetchCustomerAddressV1(string userid, string digit)
        {
            // _userid VARCHAR(20) , _config VARCHAR(200)  , _p1 VARCHAR(200) , _p2 VARCHAR(200), _p3 VARCHAR(200)
            object[] parameters = { userid, digit };
            string sqlQuery = "Call sp_anlook_order_fetch_customer_address_v1({0},{1});";
            return await _context.sp_anlook_order_fetch_customer_address_v1.FromSqlRaw(sqlQuery, parameters).ToListAsync();
        }

        public async Task<IEnumerable<GetPosOrdersSPResponse>> getPosOrdersOrders(string userid, string secret, string status, string fromDate, string toDate)
        {
            object[] parameters = { userid, secret, status, fromDate, toDate };
            string sqlQuery = "Call sp_anlook_get_pos_orders_v1({0},{1},{2},{3},{4});";
            return (await _context.sp_anlook_get_pos_orders_v1.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<GetPosOrdersV2SPResponse>> getPosOrdersOrdersV2(string userid, string status, string fromDate, string toDate)
        {
            object[] parameters = { userid, status, fromDate, toDate };
            string sqlQuery = "Call sp_anlook_get_pos_orders_v2({0},{1},{2},{3});";
            return (await _context.sp_anlook_get_pos_orders_v2.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<GetPosOrdersV3SPResponse>> getPosOrdersV3(string userid, string status, string fromDate, string toDate,string pageIndex,string recordsPerPage)
        {
            object[] parameters = { userid, status, fromDate, toDate , pageIndex, recordsPerPage };
            string sqlQuery = "Call sp_anlook_get_pos_orders_v3({0},{1},{2},{3},{4},{5});";
            return (await _context.sp_anlook_get_pos_orders_v3.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<OrderDetailsSPResponse>> getOrderDetailsV1(string orderid,string purpose = "")
        {
            object[] parameters = { orderid , purpose };
            string sqlQuery = "Call sp_anlook_order_get_order_details_v1({0},{1});";
            return (await _context.sp_anlook_order_get_order_details_v1.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<AddRestaurantTableSPResponse>> updateOrderPaymentStatus(string orderid, string status)
        {
            // `sp_anlook_order_add_customer_address_v1`
            // (_userid VARCHAR(20) , _custMobile VARCHAR(200) , _custName VARCHAR(200) , _addressLine VARCHAR(200) , _addressJson TEXT)
            object[] parameters = { orderid, status };
            string sqlQuery = "Call sp_anlook_order_update_payment_status_v1({0},{1});";
            return await _context.sp_anlook_order_update_payment_status_v1.FromSqlRaw(sqlQuery, parameters).ToListAsync();
        }

        public async Task<IEnumerable<AddRestaurantTableSPResponse>> addDeliveryAddress(string userid, string custMobile, string custName, string address, string addressJson)
        {
            // `sp_anlook_order_add_customer_address_v1`
            // (_userid VARCHAR(20) , _custMobile VARCHAR(200) , _custName VARCHAR(200) , _addressLine VARCHAR(200) , _addressJson TEXT)
            object[] parameters = { userid, custMobile, custName, address, addressJson };
            string sqlQuery = "Call sp_anlook_order_add_customer_address_v1({0},{1},{2},{3},{4});";
            return await _context.sp_anlook_order_add_customer_address_v1.FromSqlRaw(sqlQuery, parameters).ToListAsync();
        }

        public async Task<IEnumerable<AddRestaurantTableSPResponse>> updateOrderTypeOptionsV1(string userid, string orderType, string status)
        {
            // `sp_anlook_order_add_customer_address_v1`
            // (_userid VARCHAR(20) , _custMobile VARCHAR(200) , _custName VARCHAR(200) , _addressLine VARCHAR(200) , _addressJson TEXT)
            object[] parameters = { userid, orderType, status };
            string sqlQuery = "Call sp_anlook_order_update_order_type_options_v1({0},{1},{2});";
            return await _context.sp_anlook_order_update_order_type_options_v1.FromSqlRaw(sqlQuery, parameters).ToListAsync();
        }

        public async Task<IEnumerable<GetOrderTypeOptionsSPResponse>> getOrderTypeOptionsV1(string userid)
        {
            // `sp_anlook_order_add_customer_address_v1`
            // (_userid VARCHAR(20) , _custMobile VARCHAR(200) , _custName VARCHAR(200) , _addressLine VARCHAR(200) , _addressJson TEXT)
            object[] parameters = { userid };
            string sqlQuery = "Call sp_anlook_order_get_order_type_options_v1({0});";
            return await _context.sp_anlook_order_get_order_type_options_v1.FromSqlRaw(sqlQuery, parameters).ToListAsync();
        }

        public async Task<IEnumerable<AddRestaurantTableSPResponse>> updateCustomerNameV1(string userid, string custMobile, string custName , string billingName , string address,string orderId)
        {
            // `sp_anlook_order_add_customer_address_v1`
            // (_userid VARCHAR(20) , _custMobile VARCHAR(200) , _custName VARCHAR(200) , _addressLine VARCHAR(200) , _addressJson TEXT)
            object[] parameters = { userid, custMobile, custName , billingName, address , orderId };
            string sqlQuery = "Call sp_anlook_order_update_customer_details_v1({0},{1},{2},{3},{4},{5});";
            return await _context.sp_anlook_order_update_customer_details_v1.FromSqlRaw(sqlQuery, parameters).ToListAsync();
        }

        public async Task<IEnumerable<AddRestaurantTableSPResponse>> addRestaurantRoomV1(string userid, string roomNumber)
        {
            // `sp_anlook_order_add_customer_address_v1`
            // (_userid VARCHAR(20) , _custMobile VARCHAR(200) , _custName VARCHAR(200) , _addressLine VARCHAR(200) , _addressJson TEXT)
            object[] parameters = { userid, roomNumber };
            string sqlQuery = "Call sp_anlook_order_add_room_v1({0},{1});";
            return await _context.sp_anlook_order_add_room_v1.FromSqlRaw(sqlQuery, parameters).ToListAsync();
        }

        public async Task<IEnumerable<AddRestaurantTableSPResponse>> addPaymentMethodToPosOrderV1(string orderid, string paymentMethod)
        {
            // `sp_anlook_order_add_customer_address_v1`
            // (_userid VARCHAR(20) , _custMobile VARCHAR(200) , _custName VARCHAR(200) , _addressLine VARCHAR(200) , _addressJson TEXT)
            object[] parameters = { orderid, paymentMethod };
            string sqlQuery = "Call sp_anlook_order_pos_add_payment_method_v1({0},{1});";
            return await _context.sp_anlook_order_pos_add_payment_method_v1.FromSqlRaw(sqlQuery, parameters).ToListAsync();
        }

        public async Task<IEnumerable<AddRestaurantTableSPResponse>> setDefaultDeliveryAddressV1(string userid, string custMobile, string address)
        {
            // `sp_anlook_order_add_customer_address_v1`
            // (_userid VARCHAR(20) , _custMobile VARCHAR(200) , _custName VARCHAR(200) , _addressLine VARCHAR(200) , _addressJson TEXT)
            object[] parameters = { userid, custMobile, address };
            string sqlQuery = "Call sp_anlook_order_set_default_address_v1({0},{1},{2});";
            return await _context.sp_anlook_order_set_default_address_v1.FromSqlRaw(sqlQuery, parameters).ToListAsync();
        }

        public async Task<IEnumerable<AddRestaurantTableSPResponse>> selectDiscountPosOrderV1(string orderId, string discountId)
        {
            // `sp_anlook_order_add_customer_address_v1`
            // (_userid VARCHAR(20) , _custMobile VARCHAR(200) , _custName VARCHAR(200) , _addressLine VARCHAR(200) , _addressJson TEXT)
            object[] parameters = { orderId, discountId };
            string sqlQuery = "Call sp_anlook_order_apply_pos_discount_v1({0},{1});";
            return await _context.sp_anlook_order_apply_pos_discount_v1.FromSqlRaw(sqlQuery, parameters).ToListAsync();
        }

        public async Task<IEnumerable<AddRestaurantTableSPResponse>> removeDiscountPosOrderV1(string orderId, string discountId)
        {
            // `sp_anlook_order_add_customer_address_v1`
            // (_userid VARCHAR(20) , _custMobile VARCHAR(200) , _custName VARCHAR(200) , _addressLine VARCHAR(200) , _addressJson TEXT)
            object[] parameters = { orderId, discountId };
            string sqlQuery = "Call sp_anlook_order_clear_pos_discount_v1({0},{1});";
            return await _context.sp_anlook_order_clear_pos_discount_v1.FromSqlRaw(sqlQuery, parameters).ToListAsync();
        }

        public async Task<IEnumerable<GetPosDiscountListSPResponse>> getPosDiscountListV1(string userid, string amount, string orderType)
        {
            // `sp_anlook_order_add_customer_address_v1`
            // (_userid VARCHAR(20) , _custMobile VARCHAR(200) , _custName VARCHAR(200) , _addressLine VARCHAR(200) , _addressJson TEXT)
            object[] parameters = { userid, amount, orderType };
            string sqlQuery = "Call sp_anlook_order_get_pos_discount_v1({0},{1},{2});";
            return await _context.sp_anlook_order_get_pos_discount_v1.FromSqlRaw(sqlQuery, parameters).ToListAsync();
        }

        public async Task<IEnumerable<GetPosDiscountListV2SPResponse>> getPosDiscountListV2(string userid)
        {
            // `sp_anlook_order_add_customer_address_v1`
            // (_userid VARCHAR(20) , _custMobile VARCHAR(200) , _custName VARCHAR(200) , _addressLine VARCHAR(200) , _addressJson TEXT)
            object[] parameters = { userid };
            string sqlQuery = "Call sp_anlook_order_get_pos_discount_v2({0});";
            return await _context.sp_anlook_order_get_pos_discount_v2.FromSqlRaw(sqlQuery, parameters).ToListAsync();
        }

        public async Task<IEnumerable<GetBestSellingProductsSPResponse>> getBestSellingProductsV1(string userid,string interval , string platform)
        {
            // `sp_anlook_order_add_customer_address_v1`
            // (_userid VARCHAR(20) , _custMobile VARCHAR(200) , _custName VARCHAR(200) , _addressLine VARCHAR(200) , _addressJson TEXT)
            object[] parameters = { userid , interval, platform };
            string sqlQuery = "Call sp_anlook_order_get_best_selling_products_v1({0},{1},{2});";
            return await _context.sp_anlook_order_get_best_selling_products_v1.FromSqlRaw(sqlQuery, parameters).ToListAsync();
        }

        public async Task<IEnumerable<GetRestaurantRoomsSPResponse>> getRestaurantRoomsV1(string userid)
        {
            // `sp_anlook_order_add_customer_address_v1`
            // (_userid VARCHAR(20) , _custMobile VARCHAR(200) , _custName VARCHAR(200) , _addressLine VARCHAR(200) , _addressJson TEXT)
            object[] parameters = { userid };
            string sqlQuery = "Call sp_anlook_order_get_rooms_v1({0});";
            return await _context.sp_anlook_order_get_rooms_v1.FromSqlRaw(sqlQuery, parameters).ToListAsync();
        }

        public async Task<IEnumerable<GetPosPaymentMethodsSPResponse>> getPosPaymentMethodsV1(string userid)
        {
            // `sp_anlook_order_add_customer_address_v1`
            // (_userid VARCHAR(20) , _custMobile VARCHAR(200) , _custName VARCHAR(200) , _addressLine VARCHAR(200) , _addressJson TEXT)
            object[] parameters = { userid };
            string sqlQuery = "Call sp_anlook_order_pos_get_payment_method_v1({0});";
            return await _context.sp_anlook_order_pos_get_payment_method_v1.FromSqlRaw(sqlQuery, parameters).ToListAsync();
        }

        public async Task<IEnumerable<GetPosOrderCustomizationsSPResponse>> getPosOrderCustomizationsV1(string userid)
        {
            // `sp_anlook_order_add_customer_address_v1`
            // (_userid VARCHAR(20) , _custMobile VARCHAR(200) , _custName VARCHAR(200) , _addressLine VARCHAR(200) , _addressJson TEXT)
            object[] parameters = { userid };
            string sqlQuery = "Call sp_anlook_order_get_pos_customization_v1({0});";
            return await _context.sp_anlook_order_get_pos_customization_v1.FromSqlRaw(sqlQuery, parameters).ToListAsync();
        }

        public async Task<IEnumerable<AddRestaurantTableSPResponse>> cancelPosOrderV1(string orderid, string reason, string platform)
        {
            // `sp_anlook_order_add_customer_address_v1`
            // (_userid VARCHAR(20) , _custMobile VARCHAR(200) , _custName VARCHAR(200) , _addressLine VARCHAR(200) , _addressJson TEXT)
            object[] parameters = { orderid, reason, platform };
            string sqlQuery = "Call sp_anlook_order_cancel_order_v1({0},{1},{2});";
            return await _context.sp_anlook_order_cancel_order_v1.FromSqlRaw(sqlQuery, parameters).ToListAsync();
        }

        public async Task<IEnumerable<AddRestaurantTableSPResponse>> addPrinterCodeToItemV1(string userid, string itemId, string printerCode , string printerAlias)
        {
            // `sp_anlook_order_add_customer_address_v1`
            // (_userid VARCHAR(20) , _custMobile VARCHAR(200) , _custName VARCHAR(200) , _addressLine VARCHAR(200) , _addressJson TEXT)
            object[] parameters = { userid, itemId, printerCode, printerAlias };
            string sqlQuery = "Call sp_anlook_order_add_printer_code_v1({0},{1},{2},{3});";
            return await _context.sp_anlook_order_add_printer_code_v1.FromSqlRaw(sqlQuery, parameters).ToListAsync();
        }

        public async Task<IEnumerable<AddRestaurantTableSPResponse>> updatePosDiscountV1(string userid, string discount, string chargeType, string orderType)
        {
            // `sp_anlook_order_add_customer_address_v1`
            // (_userid VARCHAR(20) , _custMobile VARCHAR(200) , _custName VARCHAR(200) , _addressLine VARCHAR(200) , _addressJson TEXT)
            object[] parameters = { userid, discount, chargeType, orderType };
            string sqlQuery = "Call sp_anlook_order_pos_update_order_discount_v1({0},{1},{2},{3});";
            return await _context.sp_anlook_order_pos_update_order_discount_v1.FromSqlRaw(sqlQuery, parameters).ToListAsync();
        }

        public async Task<IEnumerable<AddRestaurantTableSPResponse>> deletePosDiscountV1(string userid, string discountId)
        {
            // `sp_anlook_order_add_customer_address_v1`
            // (_userid VARCHAR(20) , _custMobile VARCHAR(200) , _custName VARCHAR(200) , _addressLine VARCHAR(200) , _addressJson TEXT)
            object[] parameters = { userid, discountId };
            string sqlQuery = "Call sp_anlook_order_pos_delete_order_discount_v1({0},{1});";
            return await _context.sp_anlook_order_pos_delete_order_discount_v1.FromSqlRaw(sqlQuery, parameters).ToListAsync();
        }

        public async Task<IEnumerable<AddRestaurantTableSPResponse>> addPaymentMethodOptionPosV1(string userid, string paymentMethod)
        {
            // `sp_anlook_order_add_customer_address_v1`
            // (_userid VARCHAR(20) , _custMobile VARCHAR(200) , _custName VARCHAR(200) , _addressLine VARCHAR(200) , _addressJson TEXT)
            object[] parameters = { userid, paymentMethod };
            string sqlQuery = "Call sp_anlook_order_pos_insert_payment_method_v1({0},{1});";
            return await _context.sp_anlook_order_pos_insert_payment_method_v1.FromSqlRaw(sqlQuery, parameters).ToListAsync();
        }

        public async Task<IEnumerable<AddRestaurantTableSPResponse>> deletePaymentMethodOptionPosV1(string userid, string paymentMethodId)
        {
            // `sp_anlook_order_add_customer_address_v1`
            // (_userid VARCHAR(20) , _custMobile VARCHAR(200) , _custName VARCHAR(200) , _addressLine VARCHAR(200) , _addressJson TEXT)
            object[] parameters = { userid, paymentMethodId };
            string sqlQuery = "Call sp_anlook_order_pos_delete_payment_method_v1({0},{1});";
            return await _context.sp_anlook_order_pos_delete_payment_method_v1.FromSqlRaw(sqlQuery, parameters).ToListAsync();
        }

        public async Task<IEnumerable<AddRestaurantTableSPResponse>> addCustomizationPosV1(string userid, string customization,string customizationType)
        {
            // `sp_anlook_order_add_customer_address_v1`
            // (_userid VARCHAR(20) , _custMobile VARCHAR(200) , _custName VARCHAR(200) , _addressLine VARCHAR(200) , _addressJson TEXT)
            object[] parameters = { userid, customization, customizationType };
            string sqlQuery = "Call sp_anlook_order_pos_insert_customization_v1({0},{1},{2});";
            return await _context.sp_anlook_order_pos_insert_customization_v1.FromSqlRaw(sqlQuery, parameters).ToListAsync();
        }

        public async Task<IEnumerable<AddRestaurantTableSPResponse>> deleteCustomizationPosV1(string userid, string customizationId)
        {
            // `sp_anlook_order_add_customer_address_v1`
            // (_userid VARCHAR(20) , _custMobile VARCHAR(200) , _custName VARCHAR(200) , _addressLine VARCHAR(200) , _addressJson TEXT)
            object[] parameters = { userid, customizationId };
            string sqlQuery = "Call sp_anlook_order_pos_delete_customization_v1({0},{1});";
            return await _context.sp_anlook_order_pos_delete_customization_v1.FromSqlRaw(sqlQuery, parameters).ToListAsync();
        }

        public async Task<IEnumerable<AddRestaurantTableSPResponse>> changeCustomerOrderV1(string userid, string orderId,string custMobile , string custName,string platform)
        {
            // `sp_anlook_order_add_customer_address_v1`
            // (_userid VARCHAR(20) , _custMobile VARCHAR(200) , _custName VARCHAR(200) , _addressLine VARCHAR(200) , _addressJson TEXT)
            object[] parameters = { userid, orderId,  custMobile,  custName , platform };
            string sqlQuery = "Call sp_anlook_order_change_customer_v1({0},{1},{2},{3},{4});";
            return await _context.sp_anlook_order_change_customer_v1.FromSqlRaw(sqlQuery, parameters).ToListAsync();
        }

        public async Task<IEnumerable<AddRestaurantTableSPResponse>> addPrinterV1(string userid, string printerName, string printerAlias)
        {
            // `sp_anlook_order_add_customer_address_v1`
            // (_userid VARCHAR(20) , _custMobile VARCHAR(200) , _custName VARCHAR(200) , _addressLine VARCHAR(200) , _addressJson TEXT)
            object[] parameters = { userid, printerName, printerAlias };
            string sqlQuery = "Call sp_anlook_order_add_printer_v1({0},{1},{2});";
            return await _context.sp_anlook_order_add_printer_v1.FromSqlRaw(sqlQuery, parameters).ToListAsync();
        }

        public async Task<IEnumerable<GetOrderPrintersSPResponse>> getPrintersV1(string userid)
        {
            // `sp_anlook_order_add_customer_address_v1`
            // (_userid VARCHAR(20) , _custMobile VARCHAR(200) , _custName VARCHAR(200) , _addressLine VARCHAR(200) , _addressJson TEXT)
            object[] parameters = { userid };
            string sqlQuery = "Call sp_anlook_order_get_printers_v1({0});";
            return await _context.sp_anlook_order_get_printers_v1.FromSqlRaw(sqlQuery, parameters).ToListAsync();
        }

        public async Task<IEnumerable<GetMediaGallarySPResponse>> getMediaGalleryV1(string userid, string directory)
        {
            object[] parameters = { userid, directory };
            string sqlQuery = "Call sp_anlook_media_get_gallery_images_v1({0},{1})";
            return (await _context.sp_anlook_media_get_gallery_images_v1.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<GetOrderReceiptDetailsV1SPResponse>> getReceiptDetailsV1(string orderid, string platform)
        {
            object[] parameters = { orderid, platform };
            string sqlQuery = "Call sp_anlook_order_get_receipt_details_v1({0},{1})";
            return (await _context.sp_anlook_order_get_receipt_details_v1.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<GetOrderReceiptDetailsItemV1SPResponse>> getReceiptDetailsItemsV1(string orderid, string platform)
        {
            object[] parameters = { orderid, platform };
            string sqlQuery = "Call sp_anlook_order_get_receipt_details_items_v1({0},{1})";
            return (await _context.sp_anlook_order_get_receipt_details_items_v1.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<AddRestaurantTableSPResponse>> insertImageGalleryV1(string userid, string filename, string filecode, string parentid, string fileurl, string filetype)
        {
            object[] parameters = { userid, filename, filecode, parentid, fileurl, filetype };
            string query = "Call sp_anlook_gallery_insert_file_v1({0},{1},{2},{3},{4},{5})";
            return (await _context.sp_anlook_gallery_insert_file_v1.FromSqlRaw(query, parameters).ToListAsync());
        }
        public async Task<IEnumerable<AddRestaurantTableSPResponse>> updateImageGalleryV1(string userid, string filecode)
        {
            object[] parameters = { userid, filecode };
            string query = "Call sp_anlook_gallery_update_file_v1({0},{1})";
            return (await _context.sp_anlook_gallery_update_file_v1.FromSqlRaw(query, parameters).ToListAsync());
        }
    }
}








