using Microsoft.EntityFrameworkCore;
using PaynowAPI.Objects.DbModel;
using PaynowAPI.Objects.DbModel.SP_Flights;
using PaynowAPI.Objects.DbModel.SP_Hotel;
using PaynowAPI.Objects.DbModel.SP_SightSeen;
using PaynowAPI.Objects.Request.AEPS;
using PaynowAPI.Objects.Request.Order;
using PaynowAPI.Objects.Request.Whatsapp;
using PaynowAPI.Objects.Response.Admin;
using PaynowAPI.Objects.Response.Apritraxt.Admin.aeps;
using PaynowAPI.Objects.Response.Campaign;
using PaynowAPI.Objects.Response.DMT;
using PaynowAPI.Objects.Response.Doordash;
using PaynowAPI.Objects.Response.Entitlement;
using PaynowAPI.Objects.Response.FlightAdmin;
using PaynowAPI.Objects.Response.FlightsRes;
using PaynowAPI.Objects.Response.Inventory;
using PaynowAPI.Objects.Response.LeadManagement;
using PaynowAPI.Objects.Response.NotificationRes;
using PaynowAPI.Objects.Response.Order;
using PaynowAPI.Objects.Response.PaymentRes;
using PaynowAPI.Objects.Response.PG;
using PaynowAPI.Objects.Response.PmsRes;
using PaynowAPI.Objects.Response.SalaryRes;
using PaynowAPI.Objects.Response.SalesRes;
using PaynowAPI.Objects.Response.SuperAdmin;
using PaynowAPI.Objects.Response.Support;
using PaynowAPI.Objects.Response.Template;
using PaynowAPI.Objects.Response.Transactions;
using PaynowAPI.Objects.Response.User;
using PaynowAPI.Objects.Response.Whatsapp;
using System;
using System.Collections.Generic;
using System.Text;
using static PaynowAPI.Objects.Response.FlightAdmin.GetAuthorsBlogResponse;
using static PaynowAPI.Objects.Response.SalesRes.InsertSalesTrackResponse;
using static PaynowAPI.Objects.Response.SalesRes.SalesAppVisitCheckOutResponse;
using static PaynowAPI.Objects.Response.SalesRes.SalesLeaveSubmitResponse;
using static PaynowAPI.Objects.Response.SalesRes.SalesProfileUpdateResponse;

namespace PaynowAPI.DataAccess.DAL
{
    public class PaynowAPIDbContext : DbContext
    {


        public PaynowAPIDbContext(DbContextOptions<PaynowAPIDbContext> options) : base(options)
        {

        }

        #region Beneficiary

        //public DbSet<SP_InsertBeneficiaryotp> SP_InsertBeneficiaryotp { get; set; }

        //public DbSet<SP_InsertBeneficiary> SP_InsertBeneficiary { get; set; }

        //public DbSet<SP_BeneficiaryDetails> SP_BeneficiaryDetails { get; set; }

        //public DbSet<SP_BeneficiaryActivationDeactivation> SP_BeneficiaryActivationDeactivations { get; set; }
        #endregion
        #region customer
        //public DbSet<SP_InsertCustomer> SP_InsertCustomer { get; set; }

        //public DbSet<SP_AddUpdateCustomerProduct> SP_AddUpdateCustomerProduct { get; set; }

        //public DbSet<SP_UpdateCustomerKYC> SP_UpdateCustomerKYC { get; set; }
        #endregion
        #region Agent
        //public DbSet<SP_InsertAgent> SP_InsertAgent { get; set; }

        //public DbSet<SP_UpdateAgent> SP_UpdateAgent { get; set; }
        #endregion

        //public DbSet<SP_InsertFundTransfer> SP_InsertFundTransfer { get; set; }


        #region Report
        //public DbSet<SP_GetCustomers> SP_GetCustomers { get; set; }

        //public DbSet<SP_GetMobCustomer> SP_GetMobCustomer { get; set; }

        //public DbSet<SP_GetBeneficiary> SP_GetBeneficiary { get; set; }

        //public DbSet<SP_GetAgents> SP_GetAgents { get; set; }

        //public DbSet<sp_InsertVirtualPayments> sp_InsertVirtualPayments { get; set; }

        #endregion

        #region TempAgent
        //public DbSet<SP_InsertTempAgent> SP_InsertTempAgent { get; set; }

        #endregion

        #region Ekyc
        //public DbSet<SP_UpdateAgentEkyc> SP_UpdateAgentEkyc { get; set; }

        //public DbSet<SP_UpdateCustomerEkyc> SP_UpdateCustomerEkyc { get; set; }

        #endregion

        #region BBPS

        //public DbSet<SP_InsertUpdateAllMDM> SP_InsertUpdateAllMDM { get; set; }

        //public DbSet<SP_InsertBillPayment> SP_InsertBillPayment { get; set; }

        //public DbSet<SP_UpdateBillPayment> SP_UpdateBillPayment { get; set; }

        //public DbSet<SP_GetCustomerParamsCount> SP_GetCustomerParamsCount { get; set; }

        #endregion

        #region VirtualAccount
        //public DbSet<SP_InsertVirtualAccount> SP_InsertVirtualAccount { get; set; }

        //public DbSet<SP_InsertValidate> SP_InsertValidate { get; set; }

        //public DbSet<SP_InsertNotify> SP_InsertNotify { get; set; }

        //public DbSet<SP_CheckValidate> SP_CheckValidate { get; set; }

        #endregion

        //public DbSet<SP_CustomerOTP> SP_CustomerOTP { get; set; }

        //public DbSet<SP_ValidateCustomerOTP> SP_ValidateCustomerOTP { get; set; }
        //#endregion

        //public DbSet<SP_GetTransactionID> SP_GetTransactionID { get; set; }

        //public DbSet<SP_GetTransactionIDWithorderId> SP_GetTransactionIDWithorderId { get; set; }

        #region Topup
        //public DbSet<SP_InsertTopUp> SP_InsertTopUp { get; set; }

        //public DbSet<SP_GetTopupInfo> SP_GetTopupInfo { get; set; }

        //public DbSet<SP_ApprovedTopUp> SP_ApprovedTopUp { get; set; }
        #endregion

        #region checkAmountWalletDMT
        //public DbSet<SP_CheckDMTWalletfundTransfer> SP_CheckDMTWalletfundTransfer { get; set; }
        #endregion

        #region UserWebHook
        //public DbSet<SP_GetUserWebhook> SP_GetUserWebhook { get; set; }

        #endregion

        #region Webhook
        //public DbSet<SP_GetWebhook> SP_GetWebhook { get; set; }
        //public DbSet<SP_InsertWebhook> SP_InsertWebhook { get; set; }
        //public DbSet<SP_UpdateWebhook> SP_UpdateWebhook { get; set; }
        #endregion

        #region Flight

        public DbSet<SP_FlightGetAgency> SP_FlightGetAgency { get; set; }

        public DbSet<SP_FlightGetCalender> SP_FlightGetCalender { get; set; }

        public DbSet<SP_FlightUpdateCalender> SP_FlightUpdateCalender { get; set; }

        public DbSet<SP_FlightPriceRBD> SP_FlightPriceRBD { get; set; }

        public DbSet<SP_FlightFareRule> SP_FlightFareRule { get; set; }

        public DbSet<SP_FlightFareQuote> SP_FlightFareQuote { get; set; }

        public DbSet<SP_FlightSSR> SP_FlightSSR { get; set; }

        public DbSet<SP_FlightTickets> SP_FlightTickets { get; set; }

        public DbSet<SP_GetBookingDetails> SP_GetBookingDetails { get; set; }

        public DbSet<SP_FlightSendChange> SP_FlightSendChange { get; set; }
        public DbSet<SP_FindAirports> SP_FindAirports { get; set; }

        public DbSet<SP_GetCountryFlight> SP_GetCountry { get; set; }

        #endregion
        #region HotelAPI

        public DbSet<sp_country> sp_country { get; set; }
        public DbSet<sp_topdestination> sp_topdestination { get; set; }
        public DbSet<sp_searchcity> sp_searchcity { get; set; }
        public DbSet<sp_searchhotel> sp_searchhotel { get; set; }
        public DbSet<sp_hotelsearches> sp_hotelsearches { get; set; }
        public DbSet<sp_hotelroom> sp_hotelroom { get; set; }
        public DbSet<sp_blockroom> sp_blockroom { get; set; }
        public DbSet<sp_bookhotel> sp_bookhotel { get; set; }
        public DbSet<sp_getbookingdetail> sp_getbookingdetail { get; set; }
        public DbSet<sp_SendChange> sp_SendChange { get; set; }
        //public DbSet<sp_SendChange> sp_SendChange { get; set; }


        #endregion
        #region HotelAAPI
        public DbSet<sp_staticdata> sp_staticdata { get; set; }
        #endregion

        #region SightSeen
        public DbSet<SP_SightSeenSearch> SP_SightSeenSearch { get; set; }

        //public DbSet<SP_SightSeenget> SP_SightSeenget { get; set; }
        public DbSet<SP_SightSeenblock> SP_SightSeenblock { get; set; }
        public DbSet<SP_SightSeenbook> SP_SightSeenbook { get; set; }
        public DbSet<SP_SightSeenGetDetails> SP_SightSeenGetDetails { get; set; }
        public DbSet<SP_SightSeenChange> SP_SightSeenChange { get; set; }
        #endregion

        #region Flight
        public DbSet<SP_GetCountryFlight> SP_GetCountryFlight { get; set; }
        public DbSet<SP_GetFlightToken> SP_GetFlightToken { get; set; }
        public DbSet<FlightLoginItem> sp_r_flight_login { get; set; }
        

        public DbSet<sp_insertTicketInfo> sp_insertTicketInfo { get; set; }

        public DbSet<sp_updateticketBooking> sp_updateticketBooking { get; set; }


        public DbSet<sp_GetTicketDetails> sp_GetTicketDetails { get; set; }

        public DbSet<SP_GetCityFlight> SP_GetCityFlight { get; set; }

        public DbSet<SP_InsertFlightToken> SP_InsertFlightToken { get; set; }

        public DbSet<SP_GetFlightBookingDetails> SP_GetFlightBookingDetails { get; set; }
        #endregion

        #region PMS
        public DbSet<PropertyMember> sp_r_pms_get_property_members { get; set; }

        public DbSet<SP_AddPropertyMember> sp_r_pms_add_property_members { get; set; }

        public DbSet<PropertyTower> sp_r_pms_get_towers { get; set; }

        public DbSet<AddPropertyTower> sp_r_pms_add_property_tower { get; set; }

        public DbSet<DeletePropertyTower> sp_r_pms_delete_property_tower { get; set; }

        public DbSet<EditPropertyTower> sp_r_pms_edit_property_tower { get; set; }

        public DbSet<PropertyCollection> sp_r_pms_get_collection { get; set; }
        public DbSet<MaintenanceByMember> sp_r_pms_get_all_maintenance_by_member { get; set; }
        public DbSet<PayPropertyDue> sp_r_pms_pay_due { get; set; }

        public DbSet<PayPropertyDueOffline> sp_r_pms_pay_due_offline { get; set; }

        public DbSet<GetAllPropertyDuePayment> sp_r_pms_all_due_payments { get; set; }
        public DbSet<PropertyAccountLedger> sp_r_pms_get_ledger_report { get; set; }
        public DbSet<AddPropertyCollection> sp_r_pms_add_collection { get; set; }
        public DbSet<GetAllPropertyType> sp_r_pms_get_property_types { get; set; }

        public DbSet<CollectionType> sp_r_pms_get_collection_type { get; set; }
        public DbSet<GetPropertyCollectionDataItem> sp_r_pms_get_all_property_data { get; set; }
        public DbSet<PropertyMemberAccessInfoItem> sp_r_pms_get_member_access_info { get; set; }
        public DbSet<PropertyMemberAccesMenuItem> sp_r_pms_get_member_access_menu { get; set; }
        public DbSet<AllDueByMemberItem> sp_r_pms_get_all_due_by_member { get; set; }
        public DbSet<PropertyMemberTransactionHistoryItem> sp_r_pms_get_user_property_transactions_v1 { get; set; }
        public DbSet<GetInOutAmountTowerItem> sp_r_pms_get_inout_amount { get; set; }
        public DbSet<GetAllPropertyExpensesItem> sp_r_pms_get_all_property_expenses { get; set; }
        public DbSet<GetAllPropertyExpenseCategoriesItem> sp_r_pms_get_all_property_expense_caterory { get; set; }
        public DbSet<AddPropertyExpenseItem> sp_r_pms_add_property_expense { get; set; }

        public DbSet<Sp_billerResponse> sp_r_pms_add_biller { get; set; }

        public DbSet<PropertyBillItem> sp_r_pms_get_biller { get; set; }

        public DbSet<updateBill> sp_r_pms_update_biller { get; set; }








        #endregion



        #region SALES

        public DbSet<SalesProfileUpdateItem> sp_r_sales_profile_update { get; set; }
        public DbSet<SalesLeaveSubmitItem> sp_r_sales_leave_submit { get; set; }
        public DbSet<SalesAttendenceCheckInCheckOutItem> sp_r_insert_track_location_v1 { get; set; }
        
        public DbSet<InsertSalesTrackItem> sp_r_sales_insert_track { get; set; }
        public DbSet<SalesUserLeaveItem> sp_r_sales_user_leave { get; set; }
        public DbSet<GetAllHolidaysItem> sp_r_get_all_holidays { get; set; }
        public DbSet<GetSalesUserProfileItem> sp_r_get_sales_profile { get; set; }
        public DbSet<SalesVisitLatestReportItem> sp_r_sales_visit_report_v1 { get; set; }
        public DbSet<SalesAppVisitCheckOutItem> sp_r_sales_visit_v1 { get; set; }
        public DbSet<SalesAppSessionCheckoutItem> sp_r_sales_session_checkout { get; set; }
        public DbSet<SalesAppEmployeeListItem> sp_r_get_employee_list_sales { get; set; }
        public DbSet<SalesAppUserListItem> sp_r_sales_user_list_v1 { get; set; }
        public DbSet<SalesAppUserReportItem> sp_r_get_sales_report_v9 { get; set; }
        public DbSet<GetAllAgentListSalesItem> sp_r_get_employee_list_sales_v1 { get; set; }
        







        #endregion

        #region PAYMENT

        public DbSet<PaymentGatewayChargesItem> sp_r_get_pg_charges { get; set; }
        public DbSet<GetServicesRequestListItem> sp_r_service_request_list { get; set; }
        public DbSet<CreditRequestSubmitItem> sp_r_create_credit_request { get; set; }
        public DbSet<GetAllCreditRequestReportItem> sp_r_get_all_credit_requests { get; set; }
        public DbSet<GetAllCreditRequestReportItem> sp_r_get_all_agent_credit_requests { get; set; }
        
        public DbSet<CreditRequestApproveItem> sp_r_accept_credit_request { get; set; }
        public DbSet<CreditRequestReverseAmountItem> sp_r_credit_request_reverse_amount { get; set; }
        public DbSet<ServiceRequestSubmitItem> sp_r_service_request_submit { get; set; }
        public DbSet<SendOtpItem> sp_r_mobile_verify { get; set; }
        public DbSet<SendOtpItem> sp_r_mobile_verify_2 { get; set; }
        public DbSet<AdminLoginItem> sp_r_admin_login { get; set; }
        public DbSet<AdminLoginItem> sp_anlook_admin_login { get; set; }
        public DbSet<SsoLoginSPResponse> sp_anlook_user_login { get; set; }
        public DbSet<SsoLoginSPResponse> sp_anlook_user_login_v1 { get; set; }
        public DbSet<ForgetPasswordV1SPItem> sp_anlook_forget_password_v1 { get; set; }
        public DbSet<AdminLoginItem> sp_r_developer_login { get; set; }
        
        public DbSet<SalesLoginItem> sp_r_sales_team_login { get; set; }
        public DbSet<GetAllPGReportItem> sp_r_pg_report { get; set; }
        public DbSet<TwoFactorReportItem> sp_r_two_factor_report { get; set; }
        public DbSet<TwoFactorStatusChangeItem> sp_r_two_factor_status_charge { get; set; }
        public DbSet<AdminForgetPasswordItem> sp_r_admin_forget_password { get; set; }
        public DbSet<AdminForgetPasswordItem> sp_r_sales_forget_password { get; set; }
        public DbSet<VerifyPinItem> sp_r_verifypin { get; set; }
        public DbSet<VerifyPinItem> sp_r_verifypin_sales { get; set; }
        
        public DbSet<AdminGetRoleDataItem> sp_r_get_admin_role_menu { get; set; }
        public DbSet<AdminGetRoleDataItem2> sp_r_get_admin_role_submenu { get; set; }
        public DbSet<AdminAppVersionChangeItem> sp_r_admin_app_version_change { get; set; }
        public DbSet<AdminDocKycInitiateItem> sp_r_doc_kyc_initiate { get; set; }
        public DbSet<ReinitiateAepsOnboardingItem> sp_r_aeps_onboarding_reinitiate { get; set; }
        public DbSet<AdminODRequestDocumentUploadItem> sp_r_od_request_doc_submit { get; set; }
        public DbSet<GetAllCreditRequestReportSalesItem> sp_r_get_all_credit_requests_sales { get; set; }
        public DbSet<BillPayOfflineSaveItemV1> sp_r_api_recharge { get; set; }
        public DbSet<BillPayOfflineSaveItemV1> sp_r_api_recharge_update_v1 { get; set; }
        public DbSet<BillPayOfflineSaveItemV1> sp_r_api_recharge_online { get; set; }
        public DbSet<TwoFactorUpdateItem> sp_r_aeps_two_factor_status_update_v1 { get; set; }
        public DbSet<TwoFactorCheckStatusItem> sp_r_get_aeps_two_factor_status_v1 { get; set; }
        public DbSet<GetUserConfigSettingsItem> sp_r_get_user_config { get; set; }
        public DbSet<GetAllServiceItem> sp_r_get_user_service_requests { get; set; }
        public DbSet<UserConfigSettingsUpdateItem> sp_r_user_config_update { get; set; }
        public DbSet<CurrentWalletBalanceItem> sp_r_get_agent_balance { get; set; }
        public DbSet<EpanTransactionStatusUpdateItem> sp_r_insert_epan_application { get; set; }
        public DbSet<GetAllODRequetsDocsItem> sp_r_od_request_docs_admin { get; set; }
        public DbSet<UserKycDocSubmitItem> sp_r_user_kyc_doc_submit { get; set; }
        public DbSet<GetAllVirtualTransactionsItem> sp_r_get_all_virtual_transactions { get; set; }
        public DbSet<BumppyCommonReportItem> sp_r_get_bumppyreport_v6 { get; set; }
        public DbSet<LoadRequestReportItem> sp_r_get_load_request_report { get; set; }
        public DbSet<SubmitRaiseTicketItem> sp_r_raise_ticket_submit { get; set; }
        public DbSet<GetAllBBPSOnlineOperatorSPItem> sp_r_bbps_online_operators { get; set; }
        public DbSet<GetAllBBPSOfflineOperatorsSPItem> sp_r_bbps_offline_operators { get; set; }
        public DbSet<AdminLoadRequestApproveItem> sp_r_admin_accept_load_request { get; set; }
        public DbSet<GetWebDeviceDriversItem> sp_r_get_web_drivers { get; set; }
        public DbSet<RequestMPinSalesItem> sp_r_sales_reset_mpin { get; set; }
        public DbSet<TransactionSavePipe1Item> sp_r_pg_transactions_save_pipe1 { get; set; }
        public DbSet<TransactionUpdatePipe1Item> sp_r_pg_transactions_update_pipe1 { get; set; }
        public DbSet<SalesVisitReportItem> sp_r_sales_visit_report { get; set; }

        public DbSet<GetAllPGSettlementAccountsItem> sp_r_bank_list_pg_settlement { get; set; }
        public DbSet<GetAllPGSettlementAccountsItem> sp_r_bank_list_pguser_settlement { get; set; }
        
        public DbSet<AddBankAccountPGSettlementItem> sp_r_add_bank_pg_settlement { get; set; }
        public DbSet<AddBankAccountPGSettlementItem> sp_r_add_bank_pguser_settlement { get; set; }
        
        public DbSet<SmsShootItem> sp_r_sms_shoot { get; set; }

        public DbSet<GetAllDashboardReportItem> sp_r_get_bumppyreport_v9 { get; set; }
        public DbSet<GetRetailerTDSReportItem> sp_r_retailer_tds_report { get; set; }
        public DbSet<GetTicketListSalesItem> sp_r_get_ticket_list_sales { get; set; }
        public DbSet<GetLocationReportSalesItem> sp_r_sales_location_report { get; set; }
        public DbSet<GetEpanReportRetailerItem> sp_r_epan_report_retailer { get; set; }
        public DbSet<GetPGSettlementReportItem> sp_r_pgsettlement_report { get; set; }
        public DbSet<PGSettlementRefundItem> sp_r_pg_settlement_failed_Refund_admin { get; set; }
        public DbSet<GetWalletBalanceItem> sp_r_get_agent_wallet_info { get; set; }
        public DbSet<GetAllTicketListAdminItem> sp_r_get_ticket_list_admin { get; set; }
        public DbSet<SupportTicketChatReplyAdminItem> sp_r_ticket_reply { get; set; }
        public DbSet<GetAllTicketResponsesListItem> sp_r_ticket_reply_list { get; set; }
        public DbSet<GetAllDashboardChartDataItem> sp_r_admin_dashboard_chart_data { get; set; }
        public DbSet<UpdateSettlementBankAccountStatusItem> sp_r_settlement_bank_status_update { get; set; }
        public DbSet<GetAllTariffPlansAdminItem> sp_r_get_all_tariff_plans { get; set; }
        public DbSet<SetTariffPlanAdminItem> sp_r_set_user_tariff_admin { get; set; }
        public DbSet<PgUserLoginItem> sp_r_pg_user_login { get; set; }
        public DbSet<PgUserRegisterItem> sp_r_pg_user_register { get; set; }
        public DbSet<GetAllPGUsersItem> sp_r_get_all_pg_user { get; set; }
        public DbSet<GetAllPGUserPGReportItem> sp_r_pguser_pg_report { get; set; }
        public DbSet<SPAdminNotifyItem> sp_r_admin_notify_sp { get; set; }
        public DbSet<ChangeTransactionStatusItem> sp_r_change_transaction_status { get; set; }
        public DbSet<GetAllCategoriesBBPSItem> sp_r_get_bbps_categories_v1 { get; set; }
        public DbSet<PayCreditCardBillV1Item> sp_r_pay_credit_card_bill { get; set; }

        public DbSet<GetAllCreditCardBanksItem> sp_r_get_credit_card_banks { get; set; }
        public DbSet<AepsResponseUpdateItem> sp_r_aeps_update_webhook_paynnow { get; set; }
        public DbSet<GetCreditCardBillPaymentReportItem> sp_r_credit_card_bill_report { get; set; }
        public DbSet<GetFundHoldPlansItem> sp_r_get_fund_hold_plans { get; set; }
        public DbSet<GetAllFundHoldsItem> sp_r_get_fund_hold { get; set; }
        public DbSet<AddFundHoldItem> sp_r_insert_fund_hold { get; set; }
        public DbSet<ReleaseHoldingAmountCronItem> sp_r_get_pending_hold { get; set; }
        public DbSet<ReleaseHoldingAmountCronResponse> sp_r_add_fund_hold_wallet { get; set; }
        public DbSet<GetAllSettlementPlansItem> sp_r_get_pg_fund_settle_plans { get; set; }
        public DbSet<GetAllFundHoldReportItem> sp_r_get_fund_hold_report { get; set; }
        public DbSet<AddEmployeeSalaryDetailsItem> sp_r_add_employee_suhas { get; set; }
        public DbSet<ProccessEmployeeSalaryItem> sp_r_pay_salary_employee_suhas { get; set; }
        public DbSet<GetAllEmployeeSalaryRecordsItem> sp_r_pay_salary_record_report { get; set; }
        public DbSet<TransactionRefundAdminItem> sp_r_transaction_refund_admin { get; set; }
        public DbSet<LoadRequestCancelItem> sp_r_load_request_cancel { get; set; }
        public DbSet<AddMerchantAccountItem> sp_r_add_merchant_bank { get; set; } 
        public DbSet<AddMerchantAccountItem> sp_r_add_merchant { get; set; }
        public DbSet<GetMerchantAccountItem> sp_r_get_merchant_bank { get; set; }
        public DbSet<MerchantPaymentPayItem> sp_r_merchant_payment_pay { get; set; }
        public DbSet<GetMerchantListItem> sp_r_get_merchant_list { get; set; }
        public DbSet<SDKClientSettlementItem> sp_r_sdk_client_settlement { get; set; }
        public DbSet<MerchantPaymentPayUpdateItem> dmt_insert_transaction { get; set; }
        public DbSet<GetVendorPaymentListItem> sp_r_get_vendor_payment_report { get; set; }
        public DbSet<AddBankAccountPGSettlementItem> sp_r_biller_seeder { get; set; }
        public DbSet<TopupAepsLimitItem> sp_r_topup_aeps_limit { get; set; }
        public DbSet<GetTransactionChargesItem> sp_r_get_transaction_charges { get; set; }
        public DbSet<UpiSettlementItem> sp_r_upi_settlement { get; set; }
        public DbSet<AddBankAccountPGSettlementItem> sp_r_service_activate { get; set; }
        public DbSet<GetAllServicesItem> sp_r_get_all_services { get; set; }

        public DbSet<AddBeneficiaryRazorPayItem> sp_r_add_beneficiary_razorpay { get; set; }
        public DbSet<GetBeneficiaryDetailsRazorpayItem> sp_r_get_beneficiary_details_razorpay { get; set; }
        public DbSet<FundTransferRazorPayItem> sp_r_payout_razorpay { get; set; }
        public DbSet<GetServicePipeInfoItem> sp_r_get_service_pipe_info { get; set; }
        public DbSet<AddEmployeeSalaryRecordItem> sp_r_add_salary_record { get; set; }
        public DbSet<GetAllSalaryEmployeesAdminItem> sp_r_get_salary_employees { get; set; }
        public DbSet<GetAllServicesReportAdminItem> sp_r_get_all_report_admin { get; set; }
        public DbSet<AepsSettlementTransferSPModal> sp_r_aeps_settlement { get; set; }
        public DbSet<WalletToWalletReportAdminItem> sp_r_admin_wallet_to_wallet_report { get; set; }

       // public DbSet<WalletToWalletReportAdminItem> sp_r_service_ad_report_2 { get; set; }
        
        public DbSet<AepsYesbankTransactionResponseSP> sp_r_aeps_transactions_save_pipe2 { get; set; }
        public DbSet<GetCreditCardDetailsItem> sp_r_get_credit_card_details { get; set; }
        public DbSet<CreditCardDetailsSaveItem> sp_r_credit_card_details_save { get; set; }
        public DbSet<AdminSuperAdminReportV1Item> sp_r_service_ad_report_2 { get; set; }
        public DbSet<CheckCreditCardVerifiedItem> sp_r_get_credit_card_verification { get; set; }
        public DbSet<ChargeAgentMappingItem> sp_r_agent_map { get; set; }
        public DbSet<AddBankAccountCreditCardKycItem> sp_r_add_bank_creditcard_kyc { get; set; }
        public DbSet<GetAllCreditCardKycReportItem> sp_r_get_all_credit_card_kyc_v1 { get; set; }
        public DbSet<GetAllKycReviewReportAdminItem> sp_r_get_kyc_review_details { get; set; }
        public DbSet<UpdateKycReviewDetailsAdminItem> sp_r_update_kyc_review_details { get; set; }
        public DbSet<AddBankAccountCreditCardKycItem> sp_r_update_creditcard_details { get; set; }
        public DbSet<GetAllChargeBackCasesAdminItem> sp_r_get_all_chargeback_v1 { get; set; }
        public DbSet<UpdateKycReviewDetailsAdminItem> sp_r_new_chargeback_insert { get; set; }
        public DbSet<UpdateKycReviewDetailsAdminItem> sp_r_insert_doc_esign { get; set; }

        #region AEPS

        public DbSet<YesBankAepsTransactionEncyptedUpdateSpItem> sp_r_update_aeps_response_pipe2 { get; set; }
        public DbSet<AEPSLoginResponse> sp_r_aeps_login { get; set; }




        #endregion








        // public DbSet<GenerateOrderIdItem> sp_r_insert_payout { get; set; }


        #endregion

        #region DMT

        public DbSet<GetBankListDmtItem> sp_r_dmt_get_bank_list { get; set; }
        public DbSet<GetPaynnowBasicAuthSPResponse> sp_r_get_paynnow_basic_auth { get; set; }
        public DbSet<GetBeneficiaryListDmtSPResponse> sp_r_insert_dmt_beneficiary { get; set; }
        public DbSet<GetBeneficiaryListDmtSPResponse> sp_r_insert_dmt_beneficiary_single { get; set; }
        public DbSet<VerifyAccountDmtSPResponse> sp_r_verify_dmt_beneficiary { get; set; }
        public DbSet<VerifyAccountDmtSPResponse> sp_r_verify_dmt_beneficiary_refund { get; set; }
        public DbSet<VerifyAccountDmtSPResponse> sp_r_verify_dmt_beneficiary_update { get; set; }
        public DbSet<SendMoneyDmtSaveSPResponse> sp_r_save_main_dmt_txn { get; set; }
        public DbSet<VerifyAccountDmtSPResponse> sp_r_dmt_insert_transaction { get; set; }
        public DbSet<SendMoneyPoolItem> sp_r_get_pending_pool_txn { get; set; }
        public DbSet<VerifyAccountDmtSPResponse> sp_r_update_pool_txn { get; set; }
        public DbSet<SendMoneyDmtSaveSPResponse> sp_r_save_dmt_pool_txnt { get; set; }
        public DbSet<VerifyAccountDmtSPResponse> sp_r_insert_hashkey { get; set; }
        public DbSet<GetUserActivityLogsResponse.Item> sp_r_get_user_activity_logs { get; set; }
        













        #endregion

        #region PG

        public DbSet<PGTransactionClaimItem> sp_r_pg_transactions_claim { get; set; }
        public DbSet<GetAllRewardsItem> sp_r_get_all_rewards { get; set; }
        public DbSet<UserRedeemRewardItem> sp_r_redeem_reward { get; set; }


        #endregion

        #region SALARY
        public DbSet<SP_AddEmployee> sp_r_salary_employee_details { get; set; }
        public DbSet<Add_Employee_Expense_Res> sp_r_salary_add_expense { get; set; }
        public DbSet<SP_SalaryFirm> sp_r_salary_add_salaryfirm { get; set; }
        public DbSet<SalaryDetails> sp_r_add_employee_salary_details { get; set; }
        public DbSet<firmlist> sp_r_salary_get_salaryfirm { get; set; }
        public DbSet<salaryResponse> sp_r_salary_get_generated_salary { get; set; }
        public DbSet<DeleteEmployee> sp_r_salary_delete_Employee { get; set; }
        public DbSet<Expenselist> sp_r_get_expense { get; set; }
        public DbSet<BillList> sp_r_salary_get_bill_details { get; set; }
        public DbSet<SP_EditEmployee> sp_r_salary_edit_employee { get; set; }
        public DbSet<Add_employee_bill> sp_r_salary_add_employee_bill { get; set; }

        public DbSet<Documentupload> sp_r_salary_upload_docs { get; set; }

        public DbSet<emplist> sp_r_salary_get_employee { get; set; }

       // public DbSet<SalaryList> sp_r_get_employee_salary_details { get; set; }

        public DbSet<genSalaryList> sp_r_salary_generate_salary { get; set; }

        public DbSet<SalaryList> sp_r_get_employee_salary_details { get; set; }
        public DbSet<Add_Employee_Leave> sp_r_salary_emp_leave { get; set; }
        public DbSet<firm_biller_response> sp_r_salary_add_biller { get; set; }

        public DbSet<SalaryBillItem> sp_r_salary_get_biller { get; set; }
        public DbSet<AttendanceRes> sp_r_salary_insert_or_update_attendance { get; set; }
        public DbSet<AttendanceReportResponse> sp_update_monthly_attendance_summary { get; set; }
        public DbSet<MarkList> sp_r_salary_get_attendance_mark { get; set; }
        public DbSet<AttendanceSummary> sp_r_salary_get_attendance_summary { get; set; }
        public DbSet<HolidayList> sp_r_salary_get_gazetted_holidays { get; set; }
        public DbSet<DepartmentList> sp_r_salary_get_emp_category { get; set; }
        public DbSet<nameList> sp_r_salary_get_emp_by_category { get; set; }
        public DbSet<LeaveResponse> sp_r_salary_add_leave { get; set; }
      //  public DbSet<LeaveSummary> sp_r_get_employee_leave { get; set; }
        public DbSet<EditEmployeeleave> sp_r_salary_edit_leave { get; set; }
        public DbSet<DeleteEmployeeLeave> sp_r_salary_delete_leave { get; set; }
        public DbSet<UpdateBiller> sp_r_salary_update_biller { get; set; }

        /* New Code */

        public DbSet<ManageWallet> sp_r_salary_manage_wallet { get; set; }
        public DbSet<FirmTransaction> sp_r_salary_ledger_history { get; set; }
        public DbSet<FirmExpenseCategories> sp_r_salary_get_firm_expense_categories { get; set; }
        public DbSet<UpdateSalary> sp_r_update_salary_details { get; set; }
        public DbSet<LoginSalaryDetails> sp_r_salary_validate_user { get; set; }

        public DbSet<Add_Employee_Leave> sp_r_salary_add_leave_request { get; set; }
        public DbSet<LeaveSummary> sp_r_get_employee_leave { get; set; }
        public DbSet<AllLeaveSummary> sp_r_get_all_employee_leave { get; set; }
        public DbSet<ApproveLeave> sp_r_salary_update_leave { get; set; }
        public DbSet<ProfileDetails> sp_r_get_perticular_employee_details { get; set; }

        public DbSet<AttendanceData> sp_insert_attendance_record { get; set; }
        public DbSet<GenerateSalaryRecord> sp_insert_salary_record_v1 { get; set; }
        public DbSet<FetchSalaryRecord> sp_fetch_salary_record { get; set; }
        public DbSet<FetchSalaryRecordEmployee> sp_get_employee_salary_info { get; set; }
        public DbSet<insertSalaryData> sp_insert_salary_by_employee { get; set; }
        public DbSet<updatetSalaryData> sp_update_salary_by_employee { get; set; }

        #endregion

        #region NOTIFICATION
        public DbSet<GetAllNotificationProvidersItem> sp_r_notification_providers { get; set; }
        public DbSet<GetAllNotificationTemplatesItem> sp_r_notification_templates { get; set; }
        public DbSet<GetAllNotificationLogsItem> sp_r_get_notification_logs { get; set; }
        public DbSet<AddNotificationTemplateItem> sp_r_add_notification_template { get; set; }
        public DbSet<AddNotificationTemplateItem> sp_r_edit_notification_template { get; set; }
        public DbSet<GetAllNotificationChannelsItem> sp_r_get_all_notification_channels { get; set; }
        public DbSet<GetAllNotificationTriggersItem> sp_r_get_all_notification_triggers { get; set; }
        public DbSet<AddNotificationTriggerItem> sp_r_add_notification_trigger { get; set; }
        public DbSet<EditNotificationTriggerItem> sp_r_edit_notification_trigger { get; set; }
        public DbSet<GetNotificationTemplatesByTriggerNameItem> sp_r_get_templates_by_trigger { get; set; }
        public DbSet<InsertNotificationLogsItem> sp_r_insert_notification_log { get; set; }
        public DbSet<ExecuteTemplateItem> sp_r_get_template_by_id { get; set; }
       
        public DbSet<SaveNotificationProvidersItem> sp_r_save_notification_providers { get; set; }
        public DbSet<GetWhatsappCredentialsSPResponse> sp_anlook_get_whatsapp_credetials { get; set; }
        public DbSet<GetWhatsappCredentialsV1SPResponse> sp_anlook_get_whatsapp_credentials_v1 { get; set; }
        public DbSet<GetWhatsappCredentialsSPResponse> sp_anlook_get_whatsapp_credetials_2 { get; set; }
        public DbSet<GetWhatsappCredentialsSPResponse> sp_anlook_get_whatsapp_credetials_v2 { get; set; }
        
        public DbSet<GetCatalogOrdersSPResponse> sp_anlook_get_catalog_order { get; set; }
        public DbSet<GetPosOrdersSPResponse> sp_anlook_get_pos_orders_v1 { get; set; }
        public DbSet<GetPosOrdersV2SPResponse> sp_anlook_get_pos_orders_v2 { get; set; }
        public DbSet<GetPosOrdersV3SPResponse> sp_anlook_get_pos_orders_v3 { get; set; }
        public DbSet<OrderDetailsSPResponse> sp_anlook_order_get_order_details_v1 { get; set; }
        public DbSet<GetCatalogOrdersSPResponse> sp_anlook_get_catalog_order_by_partner { get; set; }
        public DbSet<GetDashboardDataSPResponse> sp_anlook_dashboard_data { get; set; }
        public DbSet<GetWhatsappAnalyticsSPResponse> sp_anlook_get_whatsapp_analytics { get; set; }
        public DbSet<AddCatalogItemUploadSPResponse> sp_anlook_insert_catalog_item_upload { get; set; }
        public DbSet<AddCatalogItemUploadSPResponse> sp_anlook_generate_categolue_order_no { get; set; }
        public DbSet<AddCatalogItemUploadSPResponse> sp_anlook_generate_catalog_order_no_v1 { get; set; }
        public DbSet<AddCatalogItemUploadSPResponse> sp_anlook_order_get_dining_order_no_v1 { get; set; }
        
        public DbSet<AddCatalogItemUploadSPResponse> sp_anlook_delete_catalog_item_upload { get; set; }
        public DbSet<GetAllCatalogItemUploadSPResponse> sp_anlook_get_catalog_item_upload { get; set; }
        public DbSet<GetAllWhatsappLogsResponse> sp_anlook_get_all_whatsapp_logs { get; set; }
        public DbSet<GetAllWhatsappLogsV1Response> sp_anlook_get_all_whatsapp_logs_v1 { get; set; }
        public DbSet<GetLibraryTemplatesResponse> sp_anlook_get_library_templates { get; set; }
        public DbSet<GetWhastappMessageAnalyticsResponse> sp_anlook_get_whatsapp_messages_analytics { get; set; }

        public DbSet<AddCatalogItemUploadSPResponse> sp_anlook_order_attach_track_id { get; set; }

        public DbSet<SaveTemplateSPResponse> sp_anlook_save_whatsapp_template_v1 { get; set; }

        public DbSet<AddWhatsappCredentialsResponse.AddWhatsappCredentialsSPResponse> sp_anlook_add_wa_credentials { get; set; }
        
        public DbSet<SsoLoginSPResponse> sp_anlook_login_sso { get; set; }
        public DbSet<SsoLoginSPResponse> sp_anlook_switch_account_v1 { get; set; }

        public DbSet<AddCampaignContactSPResponse> sp_anlook_add_contacts_campaign { get; set; }
        public DbSet<AddCampaignContactSPResponse> sp_anlook_edit_contacts_campaign { get; set; }
        public DbSet<AddCampaignContactSPResponse> sp_anlook_delete_contacts_campaign { get; set; }
        public DbSet<GetContactsCampaignSPResponse> sp_anlook_get_contacts_campaign { get; set; }
        public DbSet<GetContactsCampaignSPResponse> sp_anlook_get_contacts_campaign_v1 { get; set; }

        public DbSet<AuthenticateResponse> sp_api_client_authenticate { get; set; }

        public DbSet<AddCampaignContactSPResponse> sp_anlook_add_campaign { get; set; }
        public DbSet<AddCampaignContactSPResponse> sp_anlook_create_campaign_v2 { get; set; }        
        public DbSet<AddCampaignContactSPResponse> sp_anlook_calculate_campaign_analytics { get; set; }
        public DbSet<InsertCampaignAnalyticsSPResponse> sp_anlook_insert_campaign_analytics_v1 { get; set; }
        public DbSet<GetCampaignAnalyticsV1SPResponse> sp_anlook_get_campaign_analytics_v1 { get; set; }
        public DbSet<AddCampaignContactSPResponse> sp_anlook_edit_campaign { get; set; }
        public DbSet<AddCampaignContactSPResponse> sp_anlook_delete_campaign { get; set; }
        public DbSet<AddCampaignContactSPResponse> sp_anlook_change_campaign_status { get; set; }
        public DbSet<AddCampaignContactSPResponse> sp_anlook_update_active_campaign { get; set; }
        public DbSet<AddCampaignContactSPResponse> sp_anlook_insert_whatsapp_logs { get; set; }
        public DbSet<AddCampaignContactSPResponse> sp_anlook_update_whatsapp_logs { get; set; }
        public DbSet<AddCampaignContactSPResponse> sp_anlook_update_whatsapp_logs_v1 { get; set; }
        public DbSet<AddCampaignContactSPResponse> sp_anlook_update_order_track_id { get; set; }
        public DbSet<AddCampaignContactSPResponse> sp_anlook_order_get_order_link_status_v1 { get; set; }
        public DbSet<AddCampaignContactSPResponse> sp_anlook_order_update_track_id_response { get; set; }
        public DbSet<AddCampaignContactSPResponse> sp_anlook_insert_contact_from_response { get; set; }
        public DbSet<UpdateDeliveryTypeSPResponse> sp_anlook_update_order_type { get; set; }
        public DbSet<UpdateCarNumberSPResponse> sp_anlook_order_update_car_number_v1 { get; set; }
        public DbSet<CheckOrderingStatusSPResponse> sp_anlook_check_ordering_status_v1 { get; set; }
        public DbSet<UpdateDeliveryTypeSPResponse> sp_anlook_order_place_order_v1 { get; set; }
        
        public DbSet<AddCampaignContactSPResponse> sp_anlook_get_catalogue_status { get; set; }
        public DbSet<AddCampaignContactSPResponse> sp_anlook_update_catalogue_status { get; set; }
        public DbSet<GetDashboardAnalyticsSPResponse> sp_anlook_get_dashboard_analytics { get; set; }
        public DbSet<AddCampaignContactSPResponse> sp_anlook_get_whatsapp_qr_code { get; set; }
        public DbSet<AddCampaignContactSPResponse> sp_anlook_r_generate_qr_v1 { get; set; }
        
        public DbSet<AddCampaignContactSPResponse> sp_anlook_order_reserve_table { get; set; }

        public DbSet<GetAllQueuedWAMessagesSPResponse> sp_anlook_get_all_queued_wa_messages { get; set; }
        public DbSet<AddCampaignContactSPResponse> sp_anlook_update_queued_wa_messages { get; set; }

        public DbSet<GetLibraryTemplatesSPResponse> sp_anlook_get_library_templates_v1 { get; set; }
        public DbSet<AddCampaignContactSPResponse> sp_anlook_assign_chat_label_to_whatsapp { get; set; }
        public DbSet<ChatLabelsDBModel> sp_anlook_get_chat_labels { get; set; }
        
        public DbSet<AddCampaignContactSPResponse> sp_anlook_assign_user_to_whatsapp_chat { get; set; }




        public DbSet<GetCampignsItem> sp_anlook_get_campaign { get; set; }
        public DbSet<GetCampignsV1SPItem> sp_anlook_get_campaign_v1 { get; set; }
        public DbSet<GetCampignsSuperAdminV1SPItem> sp_anlook_get_campaign_super_admin_v1 { get; set; }
        public DbSet<GetCampaignTemplatesSPResponse> sp_anlook_get_campaign_templates_for_analytics { get; set; }
        public DbSet<GetCampignsItem> sp_anlook_get_active_campaign { get; set; }
        public DbSet<GetCampignsSPItem> sp_anlook_get_active_campaign_v1 { get; set; }
        public DbSet<GetTodaysCampignsSPItem> sp_anlook_get_todays_campaign { get; set; }
        public DbSet<GetWhiteListedAudienceResponse> sp_anlook_get_whitelisted_audience { get; set; }
        public DbSet<GetTemplateFromLibraryResponse> sp_anlook_get_template_from_library { get; set; }
        public DbSet<GetOrderDetailsSPResponse> sp_anlook_get_order_details { get; set; }
        public DbSet<SendReceiptDetailsV1SPResponse> sp_anlook_order_send_receipt_details_v1 { get; set; }

        public DbSet<GetPricingPlansItem> sp_anlook_get_pricing_plans { get; set; }
        public DbSet<GetWhatsappConversationSPResponse> sp_anlook_insert_whatsapp_conversation { get; set; }
        public DbSet<GetWhatsappConversationSPResponse2> sp_anlook_insert_whatsapp_conversation_v1 { get; set; }
        public DbSet<InsertCatelogOrderSPResponse> sp_anlook_insert_catalog_order { get; set; }
        public DbSet<InsertCatelogOrderSPResponse> sp_anlook_insert_catalog_order_v1 { get; set; }
        public DbSet<InsertCatelogOrderSPResponse> sp_anlook_insert_catalog_order_v2 { get; set; }
        public DbSet<InsertCatelogOrderSPResponse> sp_anlook_order_place_pos_order_v1 { get; set; }
        public DbSet<InsertCatelogOrderSPResponse> sp_anlook_order_print_kot_v1 { get; set; }
        
        public DbSet<InsertCatelogOrderSPResponse> sp_anlook_order_place_pos_order_main_v1 { get; set; }
        public DbSet<InsertCatelogOrderSPResponse> sp_anlook_order_place_pos_order_main_v2 { get; set; }
        // public DbSet<GetPosOrderDetailsPlacePosOrdersSPResponse> sp_anlook_order_place_pos_order_main_v2 { get; set; }
        public DbSet<InsertCatelogOrderSPResponse> sp_anlook_order_generate_daily_order_id_v1 { get; set; }
        public DbSet<InsertCatelogOrderSPResponse> sp_anlook_order_pos_clear_cart_v1 { get; set; }
        public DbSet<InsertCatelogOrderSPResponse> sp_anlook_order_pos_insert_payment_record_v1 { get; set; }
        public DbSet<GetAllOrdersDataSPResponse> sp_anlook_order_get_order_data_v1 { get; set; }
        public DbSet<GetOrderAnalyticsSP3Response> sp_anlook_order_get_order_data_v2 { get; set; }
        public DbSet<InsertCatelogOrderSPResponse> sp_anlook_update_catalog_order_location { get; set; }
        public DbSet<InsertCatelogOrderSPResponse> sp_anlook_change_catalog_order_status { get; set; }

        public DbSet<InviteUserSPResponse> sp_anlook_insert_user_media { get; set; }
        public DbSet<GetUserUploadedSPMediaResponse> sp_anlook_get_user_media { get; set; }
        public DbSet<GetUserUploadedSPMediaResponse> sp_anlook_get_user_media_by_id { get; set; }
        public DbSet<WhatsappMessagesLogStatusSPResponse> sp_anlook_get_campaign_messages_status { get; set; }
        public DbSet<GetBillingLedgerDataItem> sp_anlook_get_billing_ledger_v1 { get; set; }
        public DbSet<InviteUserSPResponse> sp_anlook_order_count_order_messages_v1 { get; set; }
        public DbSet<GetWhatsappLanguagesSPResponse> sp_anlook_get_languages_v1 { get; set; }
        public DbSet<GetParentWalletSPResponse> sp_anlook_get_wallet_details_v1 { get; set; }
        


        public DbSet<GetWhatsappConversationSPResponse> sp_anlook_get_whatsapp_conversation { get; set; }
        public DbSet<GetWhatsappConversationSPResponse> sp_anlook_get_whatsapp_conversation_v1 { get; set; }
        public DbSet<InviteUserSPResponse> sp_anlook_invite_user { get; set; }
        public DbSet<InviteUserSPResponse> sp_anlook_invite_user_v1 { get; set; }
        public DbSet<GetUserRolesSPResponse> sp_anlook_get_user_roles { get; set; }
        public DbSet<GetUserAccountsSPResponse> sp_anlook_get_account_list_v1 { get; set; }
        
        public DbSet<GetAllUserListSPResponse> sp_anlook_get_all_users { get; set; }
        public DbSet<InviteUserSPResponse> sp_anlook_insert_lead_message { get; set; }
        public DbSet<GetUserAccessSPResponse> sp_anlook_get_user_access { get; set; }
        public DbSet<InviteUserSPResponse> sp_anlook_delete_user { get; set; }
        public DbSet<InviteUserSPResponse> sp_anlook_edit_organization_info { get; set; }
        public DbSet<InviteUserSPResponse> sp_anlook_add_delivery_person { get; set; }
        public DbSet<GetDeliveryPersonsSPResponse> sp_anlook_get_all_delivery_person { get; set; }
        public DbSet<GetOrganizationDetailsSPResponse> sp_anlook_get_organization_details { get; set; }
        public DbSet<InviteUserSPResponse> sp_anlook_change_user_status { get; set; }
        public DbSet<GeneratePaymentIntentSPResponse> sp_anlook_generate_payment_link { get; set; }
        public DbSet<GeneratePaymentIntentSPResponse> sp_anlook_order_pos_generate_payment_link { get; set; }
        public DbSet<GeneratePaymentIntentSPResponse> sp_anlook_order_delivery_details_v1 { get; set; }
        public DbSet<GeneratePaymentIntentSPResponse> sp_anlook_order_calculate_delivery_charges_and_discount_v1 { get; set; }
        public DbSet<GeneratePaymentIntentSPResponse> sp_anlook_update_payment_link { get; set; }
        public DbSet<GeneratePaymentIntentSPResponse> sp_anlook_order_payment_capture { get; set; }
        public DbSet<GetOrderDeliveryInfoSPResponse> sp_anlook_order_get_order_delivery_info_v1 { get; set; }
        public DbSet<GeneratePaymentIntentSPResponse> sp_anlook_assign_delivery_person { get; set; }
        public DbSet<GeneratePaymentIntentSPResponse> sp_anlook_delete_delivery_person { get; set; }
        public DbSet<GetReceiptDataSPResponse> sp_anlook_get_order_receipt_data { get; set; }
        public DbSet<GetPrintReceiptDataSPResponse> sp_anlook_get_catalog_order_details_by_id_v1 { get; set; }
        public DbSet<GetPrintReceiptDataSPResponseV2> sp_anlook_get_catalog_order_details_by_id_v2 { get; set; }
        public DbSet<GetCartDetailsSPResponse> sp_anlook_order_get_cart_details_v1 { get; set; }
        public DbSet<GetPosOrderDetailsSPResponse> sp_anlook_order_get_pos_order_details_v1 { get; set; }
        public DbSet<GetPosOrderItemsSPResponse> sp_anlook_order_get_pos_order_items_v1 { get; set; }
        public DbSet<GetPosOrderMainSPResponse> sp_anlook_order_get_pos_order_main_details_v1 { get; set; }

        public DbSet<GetOrderDetailsByOrderIdSPResponse> sp_anlook_get_order_details_by_orderid_v1 { get; set; }
        public DbSet<GetPrintReceiptDataSPResponseV2> sp_anlook_get_catalog_order_details_by_id_v3 { get; set; }


        public DbSet<GeneratePaymentIntentSPResponse> sp_anlook_edit_order_receipt_data { get; set; }
        public DbSet<GetOrderAnalyticsSP1Response> sp_anlook_get_order_analytics { get; set; }
        public DbSet<GetOrderAnalyticsSP2Response> sp_anlook_get_order_analytics_v1 { get; set; }
        public DbSet<GetOrderSummaryDataSPResponse> sp_anlook_get_order_summary_report { get; set; }
        public DbSet<GetOrderSummaryDataV1SPResponse> sp_anlook_get_order_summary_report_v1 { get; set; }
        public DbSet<GetOrderSummaryDataV1SPResponse> sp_anlook_pos_get_order_summary_report_v1 { get; set; }

        public DbSet<BlockWhatsappUserSPResponse> sp_anlook_block_wa_user { get; set; }
        public DbSet<BlockWhatsappUserSPResponse> sp_anlook_unblock_wa_user { get; set; }
        public DbSet<GetBlockWhatsappUserSPResponse> sp_anlook_get_block_wa_user { get; set; }

        public DbSet<BlockWhatsappUserSPResponse> sp_anlook_check_wa_blocked_user { get; set; }
        public DbSet<BlockWhatsappUserSPResponse> sp_anlook_send_support_chat { get; set; }
        public DbSet<GetSupportChatSPResponse> sp_anlook_get_all_support_chats { get; set; }
        public DbSet<GetAppVersionSPResponse> sp_anlook_app_version_response { get; set; }
        public DbSet<BlockWhatsappUserSPResponse> sp_anlook_trial_plan_form_submission { get; set; }



        public DbSet<AddRestaurantTableSPResponse> sp_anlook_restaurant_add_table { get; set; }
        public DbSet<GetRestaurantTableSPResponse> sp_anlook_restaurant_get_tables { get; set; }

        public DbSet<AddRestaurantTableSPResponse> sp_anlook_update_configuration { get; set; }
        public DbSet<GetCustomerListSPResponse> sp_anlook_order_get_customer_list_v1 { get; set; }
        public DbSet<FetchCustomerDetailsSPResponse> sp_anlook_order_fetch_customer_details_v1 { get; set; }
        public DbSet<FetchCustomerAddressSPResponse> sp_anlook_order_fetch_customer_address_v1 { get; set; }
        public DbSet<AddRestaurantTableSPResponse> sp_anlook_order_update_pending_orders_status_v1 { get; set; }
        public DbSet<AddRestaurantTableSPResponse> sp_anlook_order_delivery_partner_details_update_v1 { get; set; }
        public DbSet<AddRestaurantTableSPResponse> sp_anlook_order_apply_coupon_code_v1 { get; set; }
        public DbSet<AddRestaurantTableSPResponse> sp_anlook_order_add_free_items_v1 { get; set; }
        public DbSet<AddRestaurantTableSPResponse> sp_anlook_order_apply_loyalty_points_v1 { get; set; }
        public DbSet<AddRestaurantTableSPResponse> sp_anlook_order_change_catalog_item_availability_v1 { get; set; }
        public DbSet<AddRestaurantTableSPResponse> sp_anlook_order_update_stock_v1 { get; set; }
        public DbSet<AddRestaurantTableSPResponse> sp_anlook_order_update_customization_v1 { get; set; }
        public DbSet<AddRestaurantTableSPResponse> sp_anlook_order_add_customer_address_v1 { get; set; }
        public DbSet<AddRestaurantTableSPResponse> sp_anlook_order_update_payment_status_v1 { get; set; }
        public DbSet<AddRestaurantTableSPResponse> sp_anlook_order_update_order_type_options_v1 { get; set; }
        public DbSet<GetOrderTypeOptionsSPResponse> sp_anlook_order_get_order_type_options_v1 { get; set; }
        public DbSet<GetBestSellingProductsSPResponse> sp_anlook_order_get_best_selling_products_v1 { get; set; }
        public DbSet<GetRestaurantRoomsSPResponse> sp_anlook_order_get_rooms_v1 { get; set; }
        public DbSet<GetPosPaymentMethodsSPResponse> sp_anlook_order_pos_get_payment_method_v1 { get; set; }
        public DbSet<GetPosOrderCustomizationsSPResponse> sp_anlook_order_get_pos_customization_v1 { get; set; }

        public DbSet<AddRestaurantTableSPResponse> sp_anlook_order_update_customer_details_v1 { get; set; }
        public DbSet<AddRestaurantTableSPResponse> sp_anlook_order_cancel_order_v1 { get; set; }
        public DbSet<AddRestaurantTableSPResponse> sp_anlook_order_add_printer_code_v1 { get; set; }
        public DbSet<AddRestaurantTableSPResponse> sp_anlook_order_pos_update_order_discount_v1 { get; set; }
        public DbSet<AddRestaurantTableSPResponse> sp_anlook_order_pos_delete_order_discount_v1 { get; set; }
        public DbSet<AddRestaurantTableSPResponse> sp_anlook_order_pos_insert_payment_method_v1 { get; set; }
        public DbSet<AddRestaurantTableSPResponse> sp_anlook_order_pos_delete_payment_method_v1 { get; set; }
        public DbSet<AddRestaurantTableSPResponse> sp_anlook_order_pos_insert_customization_v1 { get; set; }
        public DbSet<AddRestaurantTableSPResponse> sp_anlook_order_pos_delete_customization_v1 { get; set; }
        public DbSet<AddRestaurantTableSPResponse> sp_anlook_order_change_customer_v1 { get; set; }
        public DbSet<AddRestaurantTableSPResponse> sp_anlook_order_add_printer_v1 { get; set; }
        public DbSet<GetOrderPrintersSPResponse> sp_anlook_order_get_printers_v1 { get; set; }
        public DbSet<AddRestaurantTableSPResponse> sp_anlook_order_add_room_v1 { get; set; }
        public DbSet<AddRestaurantTableSPResponse> sp_anlook_order_pos_add_payment_method_v1 { get; set; }
        

        public DbSet<AddRestaurantTableSPResponse> sp_anlook_order_set_default_address_v1 { get; set; }
        public DbSet<AddRestaurantTableSPResponse> sp_anlook_order_apply_pos_discount_v1 { get; set; }
        public DbSet<AddRestaurantTableSPResponse> sp_anlook_order_clear_pos_discount_v1 { get; set; }
        public DbSet<GetPosDiscountListSPResponse> sp_anlook_order_get_pos_discount_v1 { get; set; }
        public DbSet<GetPosDiscountListV2SPResponse> sp_anlook_order_get_pos_discount_v2 { get; set; }

        public DbSet<AddRestaurantTableSPResponse> sp_anlook_order_insert_catalog_item_v1 { get; set; }
        public DbSet<GetCatalogItemSPResponse> sp_anlook_order_get_catalog_item_v1 { get; set; }
        public DbSet<AddRestaurantTableSPResponse> sp_anlook_order_insert_catalog_item_v2 { get; set; }
        public DbSet<AddRestaurantTableSPResponse> sp_anlook_order_update_catalog_item_v2 { get; set; }
        public DbSet<GetCatalogItemDetailsSPResponse> sp_anlook_order_get_catalog_item_details_v1 { get; set; }

        public DbSet<AddRestaurantTableSPResponse> sp_anlook_order_create_coupon_code_v1 { get; set; }
        public DbSet<AddRestaurantTableSPResponse> sp_anlook_order_disable_coupon_code_v1 { get; set; }
        public DbSet<AddRestaurantTableSPResponse> sp_anlook_order_update_loyalty_points_config_v1 { get; set; }
        public DbSet<AddRestaurantTableSPResponse> sp_anlook_order_update_retaurant_timing_v1 { get; set; }
        public DbSet<AddRestaurantTableSPResponse> sp_anlook_get_configuration { get; set; }
        public DbSet<GetPendingOrdersSPResponse> sp_anlook_order_get_pending_orders_v1 { get; set; }

        public DbSet<GetRestaurantTimingSPResponse> sp_anlook_order_get_retaurant_timing_v1 { get; set; }

        public DbSet<AddRestaurantTableSPResponse> sp_anlook_order_update_order_delivery_charges_v1 { get; set; }
        public DbSet<AddRestaurantTableSPResponse> sp_anlook_order_update_order_discount_v1 { get; set; }
        public DbSet<AddRestaurantTableSPResponse> sp_anlook_order_update_charges_configuration_v1 { get; set; }
        public DbSet<GetOrderChargesSPResponse> sp_anlook_order_get_charges_configuration_v1 { get; set; }
        public DbSet<GetDeliveryChargesSPResponse> sp_anlook_order_get_order_charges_v1 { get; set; }
        public DbSet<GetOrderDiscountSPResponse> sp_anlook_order_get_order_discount_v1 { get; set; }
        public DbSet<GetMerchantOffersSPResponse> sp_anlook_order_get_merchant_offers_v1 { get; set; }
        public DbSet<GetCouponCodeSPResponse> sp_anlook_order_get_coupon_codes_v2 { get; set; }
        public DbSet<GetMerchantLoyaltyPointsConfigSPResponse> sp_anlook_order_get_loyalty_points_config_v1 { get; set; }
        public DbSet<GetLoyaltyPointsSPResponse> sp_anlook_order_get_loyalty_points_v1 { get; set; }


        public DbSet<AddRestaurantTableSPResponse> sp_anlook_order_delete_order_discount_v1 { get; set; }
        public DbSet<AddRestaurantTableSPResponse> sp_anlook_order_delete_delivery_charges_v1 { get; set; }

        public DbSet<GetSettlementConfigurationSPResponse> sp_anlook_get_settlement_config_v1 { get; set; }
        public DbSet<GetFreeItemSPResponse> sp_anlook_order_get_free_items_v1 { get; set; }
        public DbSet<GetCouponCodesSPResponse> sp_anlook_order_get_coupon_codes_v1 { get; set; }

        public DbSet<AddRestaurantTableSPResponse> sp_anlook_order_change_payment_mode_v1 { get; set; }

        public DbSet<GetMediaGallarySPResponse> sp_anlook_media_get_gallery_images_v1 { get; set; }
        public DbSet<GetOrderReceiptDetailsV1SPResponse> sp_anlook_order_get_receipt_details_v1 { get; set; }
        public DbSet<GetOrderReceiptDetailsItemV1SPResponse> sp_anlook_order_get_receipt_details_items_v1 { get; set; }

        public DbSet<AddRestaurantTableSPResponse> sp_anlook_gallery_insert_file_v1 { get; set; }
        public DbSet<AddRestaurantTableSPResponse> sp_anlook_gallery_update_file_v1 { get; set; }



        #region DOORDASH

        public DbSet<GetBusinessInfoResponse> sp_anlook_get_business_info { get; set; }
        public DbSet<GetOrderDetailsDoordashResponse> sp_anlook_doordash_get_order_details { get; set; }
        public DbSet<AddRestaurantTableSPResponse> sp_anlook_order_delivery_partner_status_update { get; set; }

        public DbSet<InsertCatelogOrderSPResponse> sp_anlook_change_catalog_order_status_v1 { get; set; }


        #endregion

        #region INVENTORY

        public DbSet<AddInventoryVendorSPResponse> sp_anlook_inventory_add_vendor_v1 { get; set; }
        public DbSet<AddInventoryVendorSPResponse> sp_anlook_inventory_edit_vendor_v1 { get; set; }
        public DbSet<AddInventoryVendorSPResponse> sp_anlook_inventory_delete_vendor_v1 { get; set; }
        public DbSet<GetInventoryVendorsSPResponse> sp_anlook_inventory_get_vendor_v1 { get; set; }

        public DbSet<AddInventoryVendorSPResponse> sp_anlook_inventory_create_purchase_v1 { get; set; }
        public DbSet<AddInventoryVendorSPResponse> sp_anlook_inventory_master_insert_item_v1 { get; set; }

        public DbSet<GetMasterInventoryItemSPResponse> sp_anlook_inventory_master_get_item_v1 { get; set; }
        public DbSet<GetMasterInventoryCategoriesSPResponse> sp_anlook_inventory_master_get_categories_v1 { get; set; }
        public DbSet<GetRecipeIngredientSPResponse> sp_anlook_recipe_get_ingredients_v1 { get; set; }

        public DbSet<AddInventoryVendorSPResponse> sp_anlook_inventory_add_item_to_catalog_v1 { get; set; }
        public DbSet<AddInventoryVendorSPResponse> sp_anlook_inventory_add_item_barcode_v1 { get; set; }
        public DbSet<AddInventoryVendorSPResponse> sp_anlook_recipe_add_ingredients_v1 { get; set; }

        public DbSet<GetInventoryCategorySPResponse> sp_anlook_inventory_get_category_v1 { get; set; }
        public DbSet<GetInventorySubCategorySPResponse> sp_anlook_inventory_get_sub_category_v1 { get; set; }

        public DbSet<AddInventoryVendorSPResponse> sp_anlook_inventory_insert_sub_category_v1 { get; set; }
        public DbSet<AddInventoryVendorSPResponse> sp_anlook_inventory_insert_category_v1 { get; set; }

        public DbSet<GetMasterInventoryItemSPResponse> sp_anlook_inventory_master_search_item_v1 { get; set; }

        #endregion





        #region TRANSACTIONS

        public DbSet<GetTransactionsReportSPResponse> sp_anlook_get_transaction_report { get; set; }
        public DbSet<GetTransactionsReportV1SPResponse> sp_anlook_get_transaction_report_v1 { get; set; }
        public DbSet<GetSettlementReportSPResponse> sp_anlook_admin_get_settlement_report_v1 { get; set; }
        public DbSet<AddSettlementBankAccountResponse> sp_anlook_admin_process_settlement_v1 { get; set; }
        public DbSet<GetProcessedSettlementsReportSPResponse> sp_anlook_admin_get_settlements_v1 { get; set; }
        
        public DbSet<GetTransactionsAnalyticsSPResponse> sp_anlook_order_get_transaction_analytics_v1 { get; set; }
        public DbSet<GetWalletDetailsSPResponse> sp_anlook_get_wallet_details { get; set; }
        public DbSet<GetAllSettlementBankAccountsSPResponse> sp_anlook_get_all_settlement_accounts { get; set; }
        public DbSet<GetAllPayoutsSPResponse> sp_anlook_get_payout_report { get; set; }
        public DbSet<SettlementProccessSPResponse> sp_anlook_process_settlement { get; set; }
        public DbSet<SettlementProccessSPResponse> sp_anlook_order_refund_process_v1 { get; set; }

        public DbSet<AddSettlementBankAccountResponse> sp_anlook_add_settlement_account { get; set; }


        #endregion


        public DbSet<GetCampaignLeadsSPResponse> sp_anlook_get_campaign_leads { get; set; }
        public DbSet<CreateAudienceSPResponse> sp_anlook_create_audience { get; set; }
        public DbSet<GetAudienceGroupSPResponse> sp_anlook_get_audience_groups { get; set; }
        public DbSet<GetCampaignAnalyticsSPResponse2> sp_anlook_get_campaign_analytics { get; set; }




        #endregion

        #region ENTITLEMENT

        public DbSet<FetchSubscriptionDetailsResponse> sp_anlook_pricing_check_subscription { get; set; }
        public DbSet<FetchSubscriptionDetailsSPResponse> sp_anlook_pricing_get_subscription_details { get; set; }
        public DbSet<FetchEntitlementDetailsSPResponse> sp_anlook_pricing_get_user_entitlement { get; set; }
        public DbSet<FetchEntitlementDetailsV2SPResponse> sp_anlook_pricing_get_user_entitlement_v2 { get; set; }
        public DbSet<FetchEntitlementDetailsSPV1Response> sp_anlook_pricing_get_user_entitlement_v1 { get; set; }
        // public DbSet<FetchEntitlementDetailsSPV2Response> sp_anlook_pricing_get_user_entitlement_v2 { get; set; }
        public DbSet<FetchEntitlementDetailsGetAllModulesSPResponse> sp_anlook_pricing_get_all_modules { get; set; }
        public DbSet<FetchEntitlementDetailsGetAllServicesSPResponse> sp_anlook_pricing_get_all_services { get; set; }
        public DbSet<BuySubscriptionPlanSPResponse> sp_anlook_buy_subscription_plan { get; set; }
        public DbSet<BuyAddOnsSPResponse> sp_anlook_buy_add_on_module { get; set; }
        public DbSet<BuySubscriptionPlanSPResponse> sp_anlook_upgrade_subscription_plan { get; set; }
        public DbSet<StartTrialPlanSPResponse> sp_anlook_start_trial_plan { get; set; }
        public DbSet<GetPosAccessSPResponse> sp_anlook_pos_get_access_v1 { get; set; }
        public DbSet<StartTrialPlanSPResponse> sp_anlook_cancel_subscription_plan { get; set; }
        
        public DbSet<GeneratePayinLinkSPResponse> sp_anlook_generate_payment_link_v1 { get; set; }
        public DbSet<UpdatePayinLinkSPResponse> sp_anlook_update_payment_link_v1 { get; set; }
        
        public DbSet<FetchSubscriptionPlansFeaturesSPResponse> sp_anlook_pricing_get_plan_features { get; set; }
        public DbSet<FetchSubscriptionPlansSPResponse> sp_anlook_pricing_get_plans { get; set; }
        public DbSet<FetchAlaCarteItemSpResponse> sp_anlook_pricing_get_add_on_services { get; set; }
        public DbSet<GetUserSuSubscriptionsSPResponse> sp_anlook_get_user_subscriptions { get; set; }

        public DbSet<UpdatePayinLinkSPResponse> sp_anlook_update_wa_credentials_techprovider { get; set; }


        #endregion


        #region ADMIN

        public DbSet<GetAllVendorAccountsAdminItem> sp_r_get_all_vendor_accounts_admin { get; set; }
        public DbSet<GetAllVendorTopupItem> sp_r_get_all_vendor_topup_admin { get; set; }
        public DbSet<AdminVendorTopupItem> sp_r_admin_vendor_topup { get; set; }
        public DbSet<GetAllCommissionChartResponse.Data> sp_r_get_commission_chart_info { get; set; }
        public DbSet<GetAllClientListSPResponse> sp_anlook_admin_get_all_clients { get; set; }
        public DbSet<AdminActivitySPResponse> sp_anlook_admin_user_activity { get; set; }
        public DbSet<AdminChangeUserDetailsSPResponse> sp_anlook_admin_change_client_details { get; set; }
        public DbSet<AllClientsCatalogueOrdersSPResponse> sp_anlook_admin_get_catalog_order { get; set; }
        public DbSet<ConfigureWhatsappCredentialsSPResponse> sp_anlook_admin_configure_wa_credentials { get; set; }
        public DbSet<ChangeOrderStatusResponse> sp_anlook_admin_change_catalog_order_status { get; set; }
        public DbSet<GetAllPayoutsAdminSPResponse> sp_anlook_admin_get_payout_report { get; set; }
        public DbSet<GetAllPayoutsAnalyticsAdminSPResponse> sp_anlook_admin_get_payout_analytics { get; set; }
        public DbSet<GetDashboardAnaltyticsSPResponse> sp_anlook_admin_get_dashboard_analytics { get; set; }

        public DbSet<GetAllWhatsappLogsResponse> sp_anlook_get_all_whatsapp_logs_admin { get; set; }
        public DbSet<GetAllTransactionReportSPResponse> sp_anlook_admin_get_transaction_report { get; set; }

        public DbSet<AdminAccessSPResponse> sp_anlook_admin_get_access { get; set; }

        public DbSet<ChangeOrderStatusResponse> sp_anlook_update_settlement_config_v1 { get; set; }






        #endregion


        #region SUPER ADMIN

        public DbSet<GetClientListResponse> sp_anlook_super_admin_get_user_list { get; set; }
        public DbSet<GetWhitelistedAudienceResponse> sp_anlook_get_whitelisted_audience_v1 { get; set; }
        public DbSet<AddWhitelistedAudienceSPResponse> sp_anlook_add_whitelisted_audience_v1 { get; set; }
        public DbSet<AddWhitelistedAudienceSPResponse> sp_anlook_remove_whitelisted_audience_v1 { get; set; }
        public DbSet<GetClientConfigurationsSPResponse> sp_anlook_admin_get_client_configurations { get; set; }
        public DbSet<EditClientConfigurationsSPResponse> sp_anlook_admin_edit_client_configurations { get; set; }
        public DbSet<EditClientConfigurationsSPResponse> sp_anlook_super_admin_edit_user_details { get; set; }
        public DbSet<EditClientConfigurationsSPResponse> sp_anlook_admin_create_client { get; set; }
        public DbSet<GetSupportChatUserSPResponse> sp_anlook_support_get_chat_users { get; set; }
        public DbSet<EditClientConfigurationsSPResponse> sp_anlook_support_submit_chat_user_details { get; set; }

        public DbSet<AddWhitelistedAudienceSPResponse> sp_anlook_super_admin_credit_topup_v1 { get; set; }
        public DbSet<CreditTopupReportV1SPResponse> sp_anlook_super_admin_credit_topup_report_v1 { get; set; }

        public DbSet<EditClientConfigurationsSPResponse> sp_anlook_super_admin_change_user_status_v1 { get; set; }




        #endregion


        #region BLOG
        public DbSet<BlogPost> sp_r_seo_publish_blog_post_v1 { get; set; }

        public DbSet<EditedBlog> sp_r_seo_save_blog_editing { get; set; }

        public DbSet<PublishedBlogPost> sp_r_seo_get_published_blog_post { get; set; }

        public DbSet<EditingBlogPost> sp_r_seo_get_published_blog_post_editing { get; set; }

        public DbSet<ProductBlogs> sp_r_seo_get_all_blog_post { get; set; }

        public DbSet<ProductBlogsEditing> sp_r_seo_get_all_blog_post_editing { get; set; }

        public DbSet<GetEditBlog> sp_r_seo_get_blog_for_editing { get; set; }

        public DbSet<AuthorsBlog> sp_r_seo_get_authors { get; set; }

        public DbSet<BlogKeywords> sp_r_seo_get_blog_keywords { get; set; }

        public DbSet<BlogCategories> sp_r_seo_get_blog_categories { get; set; }

        public DbSet<NewAuthors> sp_r_seo_creare_authors { get; set; }

        public DbSet<CreateKeywordBlog> sp_r_seo_insert_keywords { get; set; }

        public DbSet<BlogSubCategories> sp_r_seo_get_blog_sub_categories { get; set; }

        public DbSet<BlogsByAuthors> sp_r_seo_get_blog_post_by_authors { get; set; }

        #endregion

    }
}
