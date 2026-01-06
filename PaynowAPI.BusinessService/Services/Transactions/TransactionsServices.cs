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
using PaynowAPI.BusinessService.Interfaces.Transactions;
using PaynowAPI.Objects.Response.Transactions;
using PaynowAPI.Objects.Response.Admin;

namespace PaynowAPI.BusinessService.Services.Transactions
{
    public class TransactionsServices : ITransactions
    {
        public PaynowAPIDbContext _context { get; }
        private readonly IOptions<ConfigKeys> _configKeys;
        public TransactionsServices(PaynowAPIDbContext context, IOptions<ConfigKeys> configKeys)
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

        public async Task<IEnumerable<GetTransactionsReportSPResponse>> getTransactionReport(string userid , string fromDate , string toDate)
        {
            // _acc_no VARCHAR(20) , _utr VARCHAR(2000) , _mode VARCHAR(20) , _sender VARCHAR(200) ,  _amount VARCHAR(200) , _response TEXT
            object[] parameters = { userid,  fromDate,  toDate };
            string sqlQuery = "Call sp_anlook_get_transaction_report({0},{1},{2});";
            return await _context.sp_anlook_get_transaction_report.FromSqlRaw(sqlQuery, parameters).ToListAsync();
        }

        public async Task<IEnumerable<GetTransactionsReportV1SPResponse>> getTransactionReportV1(string userid, string fromDate, string toDate,string paymentMode)
        {
            // _acc_no VARCHAR(20) , _utr VARCHAR(2000) , _mode VARCHAR(20) , _sender VARCHAR(200) ,  _amount VARCHAR(200) , _response TEXT
            object[] parameters = { userid, fromDate, toDate , paymentMode };
            string sqlQuery = "Call sp_anlook_get_transaction_report_v1({0},{1},{2},{3});";
            return await _context.sp_anlook_get_transaction_report_v1.FromSqlRaw(sqlQuery, parameters).ToListAsync();
        }

        public async Task<IEnumerable<GetTransactionsAnalyticsSPResponse>> getTransactionAnalyticsV1(string userid, string fromDate, string toDate)
        {
            // _acc_no VARCHAR(20) , _utr VARCHAR(2000) , _mode VARCHAR(20) , _sender VARCHAR(200) ,  _amount VARCHAR(200) , _response TEXT
            object[] parameters = { userid, fromDate, toDate };
            string sqlQuery = "Call sp_anlook_order_get_transaction_analytics_v1({0},{1},{2});";
            return await _context.sp_anlook_order_get_transaction_analytics_v1.FromSqlRaw(sqlQuery, parameters).ToListAsync();
        }

        public async Task<IEnumerable<GetWalletDetailsSPResponse>> getWalletDetails(string userid)
        { 
            // _acc_no VARCHAR(20) , _utr VARCHAR(2000) , _mode VARCHAR(20) , _sender VARCHAR(200) ,  _amount VARCHAR(200) , _response TEXT
            object[] parameters = { userid};
            string sqlQuery = "Call sp_anlook_get_wallet_details({0});";
            return await _context.sp_anlook_get_wallet_details.FromSqlRaw(sqlQuery, parameters).ToListAsync();
        }

        public async Task<IEnumerable<GetAllSettlementBankAccountsSPResponse>> getAllSettlementBankAccounts(string userid)
        {
            // _acc_no VARCHAR(20) , _utr VARCHAR(2000) , _mode VARCHAR(20) , _sender VARCHAR(200) ,  _amount VARCHAR(200) , _response TEXT
            object[] parameters = { userid };
            string sqlQuery = "Call sp_anlook_get_all_settlement_accounts({0});";
            return await _context.sp_anlook_get_all_settlement_accounts.FromSqlRaw(sqlQuery, parameters).ToListAsync();
        }

        public async Task<IEnumerable<GetAllPayoutsSPResponse>> getAllPayouts(string userid,string fromDate,string toDate)
        {
            // _acc_no VARCHAR(20) , _utr VARCHAR(2000) , _mode VARCHAR(20) , _sender VARCHAR(200) ,  _amount VARCHAR(200) , _response TEXT
            object[] parameters = { userid , fromDate,  toDate };
            string sqlQuery = "Call sp_anlook_get_payout_report({0},{1},{2});";
            return await _context.sp_anlook_get_payout_report.FromSqlRaw(sqlQuery, parameters).ToListAsync();
        }

        public async Task<IEnumerable<SettlementProccessSPResponse>> payoutProcess(string userid, string amount, string mode)
        {
            // _acc_no VARCHAR(20) , _utr VARCHAR(2000) , _mode VARCHAR(20) , _sender VARCHAR(200) ,  _amount VARCHAR(200) , _response TEXT
            object[] parameters = { userid, amount,  mode };
            string sqlQuery = "Call sp_anlook_process_settlement({0},{1},{2});";
            return await _context.sp_anlook_process_settlement.FromSqlRaw(sqlQuery, parameters).ToListAsync();
        }

        public async Task<IEnumerable<SettlementProccessSPResponse>> refundProcess(string userid, string amount, string transactionId)
        {
            // _acc_no VARCHAR(20) , _utr VARCHAR(2000) , _mode VARCHAR(20) , _sender VARCHAR(200) ,  _amount VARCHAR(200) , _response TEXT
            object[] parameters = { userid, amount, transactionId };
            string sqlQuery = "Call sp_anlook_order_refund_process_v1({0},{1},{2});";
            return await _context.sp_anlook_order_refund_process_v1.FromSqlRaw(sqlQuery, parameters).ToListAsync();
        }

        public async Task<IEnumerable<AddSettlementBankAccountResponse>> addSettlementBankAccount(string userid , string account , string ifsc , string bankName , string bankHolderName)
        {
            // _acc_no VARCHAR(20) , _utr VARCHAR(2000) , _mode VARCHAR(20) , _sender VARCHAR(200) ,  _amount VARCHAR(200) , _response TEXT
            object[] parameters = { userid , account,  ifsc,  bankName,  bankHolderName };
            string sqlQuery = "Call sp_anlook_add_settlement_account({0},{1},{2},{3},{4});";
            return await _context.sp_anlook_add_settlement_account.FromSqlRaw(sqlQuery, parameters).ToListAsync();
        }

        public async Task<IEnumerable<GeneratePayinLinkSPResponse>> generatePayinLink(string userid , string refId ,  string amount, string purpose)
        {
            // _acc_no VARCHAR(20) , _utr VARCHAR(2000) , _mode VARCHAR(20) , _sender VARCHAR(200) ,  _amount VARCHAR(200) , _response TEXT
            object[] parameters = { userid, refId , amount, purpose };
            string sqlQuery = "Call sp_anlook_generate_payment_link_v1({0},{1},{2},{3});";
            return await _context.sp_anlook_generate_payment_link_v1.FromSqlRaw(sqlQuery, parameters).ToListAsync();
        }

        public async Task<IEnumerable<UpdatePayinLinkSPResponse>> updatePayinLink(string refid, string status, string amount , string rrn , string payuid)
        {
            // _acc_no VARCHAR(20) , _utr VARCHAR(2000) , _mode VARCHAR(20) , _sender VARCHAR(200) ,  _amount VARCHAR(200) , _response TEXT
            object[] parameters = { refid,  status, amount, rrn, payuid };
            string sqlQuery = "Call sp_anlook_update_payment_link_v1({0},{1},{2},{3},{4});";
            return await _context.sp_anlook_update_payment_link_v1.FromSqlRaw(sqlQuery, parameters).ToListAsync();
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








