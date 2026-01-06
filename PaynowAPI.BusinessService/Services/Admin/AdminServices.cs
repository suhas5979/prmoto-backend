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
using PaynowAPI.Objects.Response.Apritraxt.Admin.aeps;

namespace PaynowAPI.BusinessService.Services.Admin
{
    public class AdminServices : IAdmin
    {
        public PaynowAPIDbContext _context { get; }
        private readonly IOptions<ConfigKeys> _configKeys;
        public AdminServices(PaynowAPIDbContext context, IOptions<ConfigKeys> configKeys)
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

        public async Task<IEnumerable<AdminLoginItem>> adminLogin(string mobile,string password , string step ,string ip, string otp , string latitude , string longitude)
        {
            // _loginid VARCHAR(100),_password VARCHAR(100),_ipaddress VARCHAR(30),_step VARCHAR(20),_otp VARCHAR(20)
            object[] parameters = { mobile, password, "", step, otp, ip, latitude, longitude };
            string sqlQuery = "Call sp_anlook_admin_login({0},{1},{2},{3},{4},{5},{6},{7});";
            return (await _context.sp_anlook_admin_login.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<AdminActivitySPResponse>> adminActivity(string userid , string activity , string ip , string latitude , string longitude)
        {
            // _userid VARCHAR(100) , _activity VARCHAR(200) , _ip VARCHAR(200) , _latitude VARCHAR(200)  , _longitude VARCHAR(200)
            object[] parameters = { userid , activity,  ip, latitude, longitude };
            string sqlQuery = "Call sp_anlook_admin_user_activity({0},{1},{2},{3},{4});";
            return (await _context.sp_anlook_admin_user_activity.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<GetAllClientListSPResponse>> getAllClients(string userid)
        {
            // _usercode VARCHAR(100),_orderid VARCHAR(100),_status VARCHAR(100) , _custName VARCHAR(200) , 
            // _cardNo VARCHAR(20), _aadhaarNo VARCHAR(20)
            object[] parameters = { userid };
            string sqlQuery = "Call sp_anlook_admin_get_all_clients({0});";
            return (await _context.sp_anlook_admin_get_all_clients.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<AdminChangeUserDetailsSPResponse>> changeClientDetails(string userid,string type , string p1 , string p2 , string p3)
        {
            // _usercode VARCHAR(100),_orderid VARCHAR(100),_status VARCHAR(100) , _custName VARCHAR(200) , 
            // _cardNo VARCHAR(20), _aadhaarNo VARCHAR(20)
            object[] parameters = { userid , type,  p1,  p2, p3 };
            string sqlQuery = "Call sp_anlook_admin_change_client_details({0},{1},{2},{3},{4});";
            return (await _context.sp_anlook_admin_change_client_details.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<ConfigureWhatsappCredentialsSPResponse>> configureWhatsappCredentials(string userid, string appId, string  businessAccId, string token, string phoneNoId )
        {
            // _userid VARCHAR(20) , _appid VARCHAR(2000), _bussinness_acc_id VARCHAR(20) , 
            // _token VARCHAR(2000), _phone_no_id VARCHAR(2000)
            object[] parameters = { userid, appId, businessAccId, token,phoneNoId };
            string sqlQuery = "Call sp_anlook_admin_configure_wa_credentials({0},{1},{2},{3},{4});";
            return (await _context.sp_anlook_admin_configure_wa_credentials.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<ChangeOrderStatusResponse>> changeOrderStatus(string userid, string orderid, string status)
        {
            // _userid VARCHAR(20) , _appid VARCHAR(2000), _bussinness_acc_id VARCHAR(20) , 
            // _token VARCHAR(2000), _phone_no_id VARCHAR(2000)
            object[] parameters = { userid, orderid, status };
            string sqlQuery = "Call sp_anlook_admin_change_catalog_order_status({0},{1},{2});";
            return (await _context.sp_anlook_admin_change_catalog_order_status.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<AllClientsCatalogueOrdersSPResponse>> getAllClientsCatalogueOrders(string userid , string status, string fromDate, string toDate)
        {
            object[] parameters = { userid, status, fromDate, toDate };
            string sqlQuery = "Call sp_anlook_admin_get_catalog_order({0},{1},{2},{3});";
            return (await _context.sp_anlook_admin_get_catalog_order.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<GetAllPayoutsAdminSPResponse>> getAllPayoutsAdmin(string userid,string fromDate , string toDate)
        {
            // _usercode VARCHAR(100),_orderid VARCHAR(100),_status VARCHAR(100) , _custName VARCHAR(200) , 
            // _cardNo VARCHAR(20), _aadhaarNo VARCHAR(20)
            object[] parameters = { userid , fromDate,  toDate };
            string sqlQuery = "Call sp_anlook_admin_get_payout_report({0},{1},{2});";
            return (await _context.sp_anlook_admin_get_payout_report.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }


        public async Task<IEnumerable<GetAllPayoutsAnalyticsAdminSPResponse>> getAllPayoutsAnalyticsAdmin(string userid, string fromDate, string toDate)
        {
            // _usercode VARCHAR(100),_orderid VARCHAR(100),_status VARCHAR(100) , _custName VARCHAR(200) , 
            // _cardNo VARCHAR(20), _aadhaarNo VARCHAR(20)
            object[] parameters = { userid, fromDate, toDate };
            string sqlQuery = "Call sp_anlook_admin_get_payout_analytics({0},{1},{2});";
            return (await _context.sp_anlook_admin_get_payout_analytics.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<GetDashboardAnaltyticsSPResponse>> getDashboardAnalyticsAdmin(string userid, string interval)
        {
            // _usercode VARCHAR(100),_orderid VARCHAR(100),_status VARCHAR(100) , _custName VARCHAR(200) , 
            // _cardNo VARCHAR(20), _aadhaarNo VARCHAR(20)
            object[] parameters = { userid, interval };
            string sqlQuery = "Call sp_anlook_admin_get_dashboard_analytics({0},{1});";
            return (await _context.sp_anlook_admin_get_dashboard_analytics.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }


        public async Task<IEnumerable<GetAllVendorAccountsAdminItem>> getAllVendorAccountsAdmin(GetAllVendorTopupAdminRequest req)
        {
            // _usercode VARCHAR(100),_orderid VARCHAR(100),_status VARCHAR(100) , _custName VARCHAR(200) , 
            // _cardNo VARCHAR(20), _aadhaarNo VARCHAR(20)
            object[] parameters = { req.userid };
            string sqlQuery = "Call sp_r_get_all_vendor_accounts({0});";
            return (await _context.sp_r_get_all_vendor_accounts_admin.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<GetAllVendorTopupItem>> getAllVendorTopupAdmin(GetAllVendorTopupAdminRequest req)
        {
            // _usercode VARCHAR(100),_orderid VARCHAR(100),_status VARCHAR(100) , _custName VARCHAR(200) , 
            // _cardNo VARCHAR(20), _aadhaarNo VARCHAR(20)
            object[] parameters = { req.userid };
            string sqlQuery = "Call sp_r_get_all_vendor_topup_admin({0});";
            return (await _context.sp_r_get_all_vendor_topup_admin.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<GetAllCommissionChartResponse.Data>> getAllUserCommission(GetAllCommissionChartRequest req)
        {
            // _usercode VARCHAR(100),_orderid VARCHAR(100),_status VARCHAR(100) , _custName VARCHAR(200) , 
            // _cardNo VARCHAR(20), _aadhaarNo VARCHAR(20)
            object[] parameters = { req.userid,req.service };
            string sqlQuery = "Call sp_r_get_commission_chart_info({0},{1});";
            return (await _context.sp_r_get_commission_chart_info.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<AdminVendorTopupItem>> adminVendorTopup(AdminVendorTopupRequest req)
        {
            // _usercode VARCHAR(100),_orderid VARCHAR(100),_status VARCHAR(100) , _custName VARCHAR(200) , 
            // _cardNo VARCHAR(20), _aadhaarNo VARCHAR(20)
            object[] parameters = { req.adminid,req.vendorid , req.amount };
            string sqlQuery = "Call sp_r_admin_vendor_topup({0},{1},{2});";
            return (await _context.sp_r_admin_vendor_topup.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<GetAllWhatsappLogsResponse>> getAllWhatsappLogs(string adminId , string fromDate, string toDate)
        {
            object[] parameters = { adminId, fromDate, toDate };
            string sqlQuery = "Call sp_anlook_get_all_whatsapp_logs_admin({0},{1},{2});";
            return (await _context.sp_anlook_get_all_whatsapp_logs_admin.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<GetAllTransactionReportSPResponse>> getAllTransactionsReport(string adminId, string fromDate, string toDate,string pageIndex , string recordPerPage)
        {
            object[] parameters = { adminId, fromDate, toDate , pageIndex, recordPerPage };
            string sqlQuery = "Call sp_anlook_admin_get_transaction_report({0},{1},{2},{3},{4});";
            return (await _context.sp_anlook_admin_get_transaction_report.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<AdminAccessSPResponse>> getUserAccessV1(string userid)
        {
            // _usercode VARCHAR(100),_orderid VARCHAR(100),_status VARCHAR(100) , _custName VARCHAR(200) , 
            // _cardNo VARCHAR(20), _aadhaarNo VARCHAR(20)
            object[] parameters = { userid };
            string sqlQuery = "Call sp_anlook_admin_get_access({0});";
            return (await _context.sp_anlook_admin_get_access.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<ChangeOrderStatusResponse>> updateSettlementConfigurationV1(string userid, string adminId, string settlementCycle, string settlementDay)
        {
            // _userid VARCHAR(20) , _appid VARCHAR(2000), _bussinness_acc_id VARCHAR(20) , 
            // _token VARCHAR(2000), _phone_no_id VARCHAR(2000)
            object[] parameters = { userid, adminId, settlementCycle, settlementDay };
            string sqlQuery = "Call sp_anlook_update_settlement_config_v1({0},{1},{2},{3});";
            return (await _context.sp_anlook_update_settlement_config_v1.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<GetSettlementReportSPResponse>> getSettlementReportV1(string userid, string fromDate, string toDate)
        {
            // _acc_no VARCHAR(20) , _utr VARCHAR(2000) , _mode VARCHAR(20) , _sender VARCHAR(200) ,  _amount VARCHAR(200) , _response TEXT
            object[] parameters = { userid, fromDate, toDate };
            string sqlQuery = "Call sp_anlook_admin_get_settlement_report_v1({0},{1},{2});";
            return await _context.sp_anlook_admin_get_settlement_report_v1.FromSqlRaw(sqlQuery, parameters).ToListAsync();
        }

        public async Task<IEnumerable<AddSettlementBankAccountResponse>> processSettlementV1(string userid, string fromDate, string toDate)
        {
            // _acc_no VARCHAR(20) , _utr VARCHAR(2000) , _mode VARCHAR(20) , _sender VARCHAR(200) ,  _amount VARCHAR(200) , _response TEXT
            object[] parameters = { userid, fromDate, toDate };
            string sqlQuery = "Call sp_anlook_admin_process_settlement_v1({0},{1},{2});";
            return await _context.sp_anlook_admin_process_settlement_v1.FromSqlRaw(sqlQuery, parameters).ToListAsync();
        }

        public async Task<IEnumerable<GetProcessedSettlementsReportSPResponse>> getProcessedSettlementsV1(string userid, string fromDate, string toDate)
        {
            // _acc_no VARCHAR(20) , _utr VARCHAR(2000) , _mode VARCHAR(20) , _sender VARCHAR(200) ,  _amount VARCHAR(200) , _response TEXT
            object[] parameters = { userid, fromDate, toDate };
            string sqlQuery = "Call sp_anlook_admin_get_settlements_v1({0},{1},{2});";
            return await _context.sp_anlook_admin_get_settlements_v1.FromSqlRaw(sqlQuery, parameters).ToListAsync();
        }

    }
}








