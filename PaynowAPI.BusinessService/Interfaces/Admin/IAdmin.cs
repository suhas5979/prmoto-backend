
using PaynowAPI.Objects.DbModel.SP_Flights;
using PaynowAPI.Objects.Entities.Flight;
using PaynowAPI.Objects.Request;
using PaynowAPI.Objects.Request.Admin;
using PaynowAPI.Objects.Request.FlightsReq;
using PaynowAPI.Objects.Request.PaymentReq;
using PaynowAPI.Objects.Response.Admin;
using PaynowAPI.Objects.Response.Apritraxt.Admin.aeps;
using PaynowAPI.Objects.Response.FlightsRes;
using PaynowAPI.Objects.Response.NotificationRes;
using PaynowAPI.Objects.Response.PaymentRes;
using PaynowAPI.Objects.Response.PayoutRes;
using PaynowAPI.Objects.Response.PG;
using PaynowAPI.Objects.Response.PmsRes;
using PaynowAPI.Objects.Response.Transactions;
using PaynowAPI.Objects.Response.Whatsapp;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace PaynowAPI.BusinessService.Interfaces.Admin
{
    public interface IAdmin
    {

        Task<IEnumerable<AuthenticateResponse>> authorization(string authHeader, string ip);

        Task<IEnumerable<AdminLoginItem>> adminLogin(string mobile, string password, string step, string ip, string otp, string latitude, string longitude);

        Task<IEnumerable<GetAllClientListSPResponse>> getAllClients(string userid);

        Task<IEnumerable<GetAllPayoutsAdminSPResponse>> getAllPayoutsAdmin(string userid, string fromDate, string toDate);

        Task<IEnumerable<GetAllPayoutsAnalyticsAdminSPResponse>> getAllPayoutsAnalyticsAdmin(string userid, string fromDate, string toDate);

        Task<IEnumerable<GetDashboardAnaltyticsSPResponse>> getDashboardAnalyticsAdmin(string userid, string interval);

        Task<IEnumerable<AllClientsCatalogueOrdersSPResponse>> getAllClientsCatalogueOrders(string userid, string status, string fromDate, string toDate);

        Task<IEnumerable<AdminActivitySPResponse>> adminActivity(string userid, string activity, string ip, string latitude, string longitude);
        Task<IEnumerable<GetAllVendorAccountsAdminItem>> getAllVendorAccountsAdmin(GetAllVendorTopupAdminRequest req);
        Task<IEnumerable<GetAllVendorTopupItem>> getAllVendorTopupAdmin(GetAllVendorTopupAdminRequest req);
        Task<IEnumerable<GetAllCommissionChartResponse.Data>> getAllUserCommission(GetAllCommissionChartRequest req);
        Task<IEnumerable<AdminVendorTopupItem>> adminVendorTopup(AdminVendorTopupRequest req);

        Task<IEnumerable<AdminChangeUserDetailsSPResponse>> changeClientDetails(string userid, string type, string p1, string p2, string p3);

        Task<IEnumerable<ConfigureWhatsappCredentialsSPResponse>> configureWhatsappCredentials(string userid, string appId, string businessAccId, string token, string phoneNoId);

        Task<IEnumerable<ChangeOrderStatusResponse>> changeOrderStatus(string userid, string orderid, string status);

        Task<IEnumerable<GetAllWhatsappLogsResponse>> getAllWhatsappLogs(string adminId, string fromDate, string toDate);

        Task<IEnumerable<GetAllTransactionReportSPResponse>> getAllTransactionsReport(string adminId, string fromDate, string toDate, string pageIndex, string recordPerPage);

        Task<IEnumerable<AdminAccessSPResponse>> getUserAccessV1(string userid);

        Task<IEnumerable<ChangeOrderStatusResponse>> updateSettlementConfigurationV1(string userid, string adminId, string settlementCycle, string settlementDay);

        Task<IEnumerable<GetSettlementReportSPResponse>> getSettlementReportV1(string userid, string fromDate, string toDate);

        Task<IEnumerable<AddSettlementBankAccountResponse>> processSettlementV1(string userid, string fromDate, string toDate);

        Task<IEnumerable<GetProcessedSettlementsReportSPResponse>> getProcessedSettlementsV1(string userid, string fromDate, string toDate);


    }
}




