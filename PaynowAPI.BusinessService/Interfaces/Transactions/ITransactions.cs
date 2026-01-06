using PaynowAPI.Objects.DbModel.SP_Flights;
using PaynowAPI.Objects.Entities.Flight;
using PaynowAPI.Objects.Request;
using PaynowAPI.Objects.Request.FlightsReq;
using PaynowAPI.Objects.Request.NotificationReq;
using PaynowAPI.Objects.Request.PaymentReq;
using PaynowAPI.Objects.Request.PmsReq;
using PaynowAPI.Objects.Request.SalesReq;
using PaynowAPI.Objects.Request.User;
using PaynowAPI.Objects.Request.Whatsapp;
using PaynowAPI.Objects.Response;
using PaynowAPI.Objects.Response.Admin;
using PaynowAPI.Objects.Response.FlightsRes;
using PaynowAPI.Objects.Response.NotificationRes;
using PaynowAPI.Objects.Response.Order;
using PaynowAPI.Objects.Response.PaymentRes;
using PaynowAPI.Objects.Response.PmsRes;
using PaynowAPI.Objects.Response.Transactions;
using PaynowAPI.Objects.Response.User;
using PaynowAPI.Objects.Response.Whatsapp;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using static PaynowAPI.Objects.Response.SalesRes.InsertSalesTrackResponse;
using static PaynowAPI.Objects.Response.SalesRes.SalesLeaveSubmitResponse;
using static PaynowAPI.Objects.Response.SalesRes.SalesProfileUpdateResponse;

namespace PaynowAPI.BusinessService.Interfaces.Transactions
{
    public interface ITransactions
    {

        Task<IEnumerable<AuthenticateResponse>> authorization(string authHeader, string ip);

        Task<IEnumerable<GetTransactionsReportSPResponse>> getTransactionReport(string userid, string fromDate, string toDate);

        Task<IEnumerable<GetTransactionsReportV1SPResponse>> getTransactionReportV1(string userid, string fromDate, string toDate, string paymentMode);

        Task<IEnumerable<GetTransactionsAnalyticsSPResponse>> getTransactionAnalyticsV1(string userid, string fromDate, string toDate);

        Task<IEnumerable<GetWalletDetailsSPResponse>> getWalletDetails(string userid);

        Task<IEnumerable<GetAllSettlementBankAccountsSPResponse>> getAllSettlementBankAccounts(string userid);
        Task<IEnumerable<GetAllPayoutsSPResponse>> getAllPayouts(string userid, string fromDate, string toDate);

        Task<IEnumerable<SettlementProccessSPResponse>> payoutProcess(string userid, string amount, string mode);

        Task<IEnumerable<SettlementProccessSPResponse>> refundProcess(string userid, string amount, string transactionId);

        Task<IEnumerable<AddSettlementBankAccountResponse>> addSettlementBankAccount(string userid, string account, string ifsc, string bankName, string bankHolderName);

        Task<IEnumerable<GeneratePayinLinkSPResponse>> generatePayinLink(string userid, string refId, string amount, string purpose);

        Task<IEnumerable<UpdatePayinLinkSPResponse>> updatePayinLink(string refid, string status, string amount, string rrn, string payuid);

        Task<IEnumerable<GetProcessedSettlementsReportSPResponse>> getProcessedSettlementsV1(string userid, string fromDate, string toDate);

    }
}




