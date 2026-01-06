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
using PaynowAPI.Objects.Response.Doordash;

namespace PaynowAPI.BusinessService.Services.Order
{
    public class DoordashServices : IDoordash
    {
        public PaynowAPIDbContext _context { get; }
        private readonly IOptions<ConfigKeys> _configKeys;
        public DoordashServices(PaynowAPIDbContext context, IOptions<ConfigKeys> configKeys)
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


        public async Task<IEnumerable<GetBusinessInfoResponse>> getBusinessInfo(string userid)
        {
            // `sp_anlook_invite_user`(_userid VARCHAR(20), _email VARCHAR(20), _mobile VARCHAR(20),  _username VARCHAR(20) , _role VARCHAR(20) )
            object[] parameters = { userid };
            string sqlQuery = "Call sp_anlook_get_business_info({0});";
            return (await _context.sp_anlook_get_business_info.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<GetOrderDetailsDoordashResponse>> getOrderDetails(string orderid)
        {
            // `sp_anlook_invite_user`(_userid VARCHAR(20), _email VARCHAR(20), _mobile VARCHAR(20),  _username VARCHAR(20) , _role VARCHAR(20) )
            object[] parameters = { orderid };
            string sqlQuery = "Call sp_anlook_doordash_get_order_details({0});";
            return (await _context.sp_anlook_doordash_get_order_details.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<AddRestaurantTableSPResponse>> updateDeliveryStatus(string partner , string partner_id , string status)
        {
            // `sp_anlook_invite_user`(_userid VARCHAR(20), _email VARCHAR(20), _mobile VARCHAR(20),  _username VARCHAR(20) , _role VARCHAR(20) )
            object[] parameters = { partner , partner_id , status };
            string sqlQuery = "Call sp_anlook_order_delivery_partner_status_update({0},{1},{2});";
            return (await _context.sp_anlook_order_delivery_partner_status_update.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<InsertCatelogOrderSPResponse>> updateOrderStatus(string userid, string orderid, string status, string remark)
        {
            // `sp_anlook_change_catalog_order_status`(_userid VARCHAR(20) , _orderid VARCHAR(200) ,  _productid VARCHAR(200) ,
            // _status VARCHAR(200) ,  _time VARCHAR(200) ,   _payment VARCHAR(200) )
            object[] parameters = { userid, orderid , status , remark };
            string sqlQuery = "Call sp_anlook_change_catalog_order_status_v1({0},{1},{2},{3});";
            return (await _context.sp_anlook_change_catalog_order_status_v1.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }
    }
}








