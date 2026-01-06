using PaynowAPI.Objects.DbModel.SP_Flights;
using PaynowAPI.Objects.Entities.Flight;
using PaynowAPI.Objects.Request;
using PaynowAPI.Objects.Request.FlightsReq;
using PaynowAPI.Objects.Request.NotificationReq;
using PaynowAPI.Objects.Request.PaymentReq;
using PaynowAPI.Objects.Request.PmsReq;
using PaynowAPI.Objects.Request.SalesReq;
using PaynowAPI.Objects.Request.Whatsapp;
using PaynowAPI.Objects.Response;
using PaynowAPI.Objects.Response.Admin;
using PaynowAPI.Objects.Response.Doordash;
using PaynowAPI.Objects.Response.FlightsRes;
using PaynowAPI.Objects.Response.NotificationRes;
using PaynowAPI.Objects.Response.Order;
using PaynowAPI.Objects.Response.PaymentRes;
using PaynowAPI.Objects.Response.PmsRes;
using PaynowAPI.Objects.Response.Template;
using PaynowAPI.Objects.Response.User;
using PaynowAPI.Objects.Response.Whatsapp;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using static PaynowAPI.Objects.Response.SalesRes.InsertSalesTrackResponse;
using static PaynowAPI.Objects.Response.SalesRes.SalesLeaveSubmitResponse;
using static PaynowAPI.Objects.Response.SalesRes.SalesProfileUpdateResponse;

namespace PaynowAPI.BusinessService.Interfaces
{
    public interface IWhatsapp
    {

        Task<IEnumerable<GetWhatsappCredentialsSPResponse>> getWhatsappCredentials(string userid , string secret);

        Task<IEnumerable<GetWhatsappCredentialsV1SPResponse>> getWhatsappCredentialsV1(string userid, string secret);

        Task<IEnumerable<GetWhatsappCredentialsSPResponse>> getWhatsappCredentials2(string userid);

        Task<IEnumerable<GetWhatsappCredentialsSPResponse>> getWhatsappCredentialsV2(string userid, string phoneNumberId);
        Task<IEnumerable<GetCatalogOrdersSPResponse>> getCatalogOrders(string userid, string secret, string status, string fromDate, string toDate);

        Task<IEnumerable<GetCatalogOrdersSPResponse>> getCatalogOrdersByPartner(string userid, string partner, string fromDate, string toDate);
        Task<IEnumerable<GetDashboardDataSPResponse>> getDashboardData(string userid , string secret);
        Task<IEnumerable<GetWhatsappAnalyticsSPResponse>> getWhatsappAnalytics(string userid , string secret);
        Task<IEnumerable<AddCatalogItemUploadSPResponse>> insertCatalogItemUpload(AddCatalogItemUploadRequest req);
        Task<IEnumerable<AddCatalogItemUploadSPResponse>> deleteCatalogItemUpload(DeleteCatalogItemUploadRequest req);
        Task<IEnumerable<GetAllCatalogItemUploadSPResponse>> getAllCatalogItemUpload(GetAllCatalogItemUploadRequest req);

        Task<IEnumerable<AuthenticateResponse>> authorization(string authHeader, string ip);
        Task<IEnumerable<GetPricingPlansItem>> getPricingPlans(GetPricingPlansRequest req);
        Task<IEnumerable<AddWhatsappCredentialsResponse.AddWhatsappCredentialsSPResponse>> addWhatsappCredentials(AddWhatsappCredentialsRequest req);
        Task<IEnumerable<SsoLoginSPResponse>> ssoLogin(SSOVerifyTokenResponse.Profile  req ,string token);

        Task<IEnumerable<GetWhatsappConversationSPResponse>> insertWhatsappConversation(InsertWhatsappConversationRequest req);

        Task<IEnumerable<GetWhatsappConversationSPResponse>> insertWhatsappConversationV2(string userid, string contact, string message, string meta, string sender);

        Task<IEnumerable<GetWhatsappConversationSPResponse2>> insertWhatsappConversationV3(string userid, string contact, string message, string messageId, string sender, string messageType, string replyTo);
        Task<IEnumerable<InsertCatelogOrderSPResponse>> insertCatelogOrder(string userid, string catalogid, string productid, string quantity, string itemPrice, string currency, string custMobile, string custName, string apiRes , string orderId,string phoneNumberId, string trackId);
        Task<IEnumerable<AddCatalogItemUploadSPResponse>> generateOrder(string userid, string custMobile);
        Task<IEnumerable<AddCatalogItemUploadSPResponse>> generateOrderV1(string userid, string custMobile, string orderType, string orderTrack);

        Task<IEnumerable<AddCatalogItemUploadSPResponse>> getDinningOrderNumber(string phoneNumberId, string custMobile);

        // Task<IEnumerable<UpdateDeliveryTypeSPResponse>> updateOrderType(string messageId, string type);
        Task<IEnumerable<UpdateDeliveryTypeSPResponse>> updateOrderType(string messageId, string type, string p1 = "", string p2 = "", string p3 = "");

        Task<IEnumerable<UpdateCarNumberSPResponse>> updateCarNumberV1(string userId, string orderId, string carNumber);

        Task<IEnumerable<CheckOrderingStatusSPResponse>> checkOrderingStatusV1(string userId);

        Task<IEnumerable<GeneratePaymentIntentSPResponse>> deliveryDetailsV1(string orderId, string type, string p1 = "", string p2 = "", string p3 = "");

        Task<IEnumerable<UpdateDeliveryTypeSPResponse>> placeOrderV1(string orderId, string type, string p1 = "", string p2 = "", string p3 = "");
        Task<IEnumerable<InsertCatelogOrderSPResponse>> updateCatelogOrderLocation(string userid, string custMobile, string latitude, string longitude,string type, string custName = "");
        Task<IEnumerable<GetWhatsappConversationSPResponse>> getWhatsappConversation(GetWhatsappConversationRequest req);

        Task<IEnumerable<GetWhatsappConversationSPResponse>> getWhatsappConversationV1(string userid, string contact, string pageIndex, string recordPerPage);

        Task<IEnumerable<GetAllWhatsappLogsResponse>> getAllWhatsappLogs(string userid, string fromDate, string toDate, string page, string offset);

        Task<IEnumerable<GetAllWhatsappLogsV1Response>> getAllWhatsappLogsV1(string userid, string campaignId,string status);
        Task<IEnumerable<InsertCatelogOrderSPResponse>> changeCatelogOrderStatus(string userid, string orderid, string productid, string status, string time, string payment,string remark);

        Task<IEnumerable<GetTemplateFromLibraryResponse>> getTemplateFromLibrary(string userid, string eventName);

        Task<IEnumerable<GetOrderDetailsSPResponse>> getOrderDetails(string orderid);

        Task<IEnumerable<SendReceiptDetailsV1SPResponse>> setReceiptDetailsV1(string orderid);

        Task<IEnumerable<GetLibraryTemplatesResponse>> getLibraryTemplates(string userid);

        Task<IEnumerable<AddCampaignContactSPResponse>> insertWhatsappLogs(string userid, string contact, string messageStatus, string messageId, string product, string category, string campaign_id, string template_name, string actualStatus, string error = "", string errorCode = "", string businessId = "", string phoneNumberId = "");

        Task<IEnumerable<AddCampaignContactSPResponse>> updateWhatsappLogs(string userid, string contact, string messageStatus, string messageId, string error, string messageType,string errorCode);

        Task<IEnumerable<AddCampaignContactSPResponse>> updateWhatsappLogsV1(string userid, string contact, string messageStatus, string messageId, string error, string messageType, string errorCode);

        Task<IEnumerable<GetWhastappMessageAnalyticsResponse>> getWhastappMessageAnalytics(string userid);

        Task<IEnumerable<AddCampaignContactSPResponse>> updateOrderTrackId(string orderId, string trackId, string response);

        Task<IEnumerable<AddCampaignContactSPResponse>> getCatelogueStatus(string userid);

        Task<IEnumerable<AddCampaignContactSPResponse>> updateCatelogueStatus(string userid, string status);

        Task<IEnumerable<BlockWhatsappUserSPResponse>> checkForBlockedUser(string userid, string mobile);

        Task<IEnumerable<GetDashboardAnalyticsSPResponse>> getDashboardAnalytics(string userid, string interval);

        Task<IEnumerable<GetLibraryTemplatesSPResponse>> getLibraryTemplatesV1(string userid);

        Task<IEnumerable<AddCampaignContactSPResponse>> assignLabelToChat(string userid, string contactId, string contactNumber, string label);

        Task<IEnumerable<ChatLabelsDBModel>> getChatLabelsV1(string userid);

        Task<IEnumerable<AddCampaignContactSPResponse>> assignTeamMemberToChat(string userid, string contactId, string teamMemberId);

        Task<IEnumerable<AddCampaignContactSPResponse>> getWhatsappQrCode(string userid, string qr);

        Task<IEnumerable<AddCampaignContactSPResponse>> generateWhatsappQrCode(string userid, string qrLink, string deepLink);

        Task<IEnumerable<AddCampaignContactSPResponse>> reserveOrderTable(string userid, string contactNo, string tableNo);

        Task<IEnumerable<AddCatalogItemUploadSPResponse>> attachOrderTrackingId(string orderid, string trackId, string type);

        Task<IEnumerable<AddCampaignContactSPResponse>> updateOrderTrackIdResponse(string trackId, string type, string response);

        Task<IEnumerable<AddCampaignContactSPResponse>> insertContactFromWhatsappResponse(string userid, string custMobile, string custName);

        Task<IEnumerable<GetOrderDetailsDoordashResponse>> getOrderDetailsForDoordash(string orderid);

        Task<IEnumerable<GetAllQueuedWAMessagesSPResponse>> getQueuedWhatsappMessages();

        Task<IEnumerable<AddCampaignContactSPResponse>> updateQueuedWhatsappMessages(string messageId, string status);

        Task<IEnumerable<InviteUserSPResponse>> insertMedia(string userid, string mediaUrl, string mediaId, string mediaType, string metaId, string step);

        Task<IEnumerable<GetUserUploadedSPMediaResponse>> getUploadedMediaById(string userid, string mediaId);

        Task<IEnumerable<GetUserUploadedSPMediaResponse>> getUploadedMedia(string userid, string page, string offset);

        Task<IEnumerable<WhatsappMessagesLogStatusSPResponse>> getWhatsappMessagesStatusLogs(string userid, string interval);

        Task<IEnumerable<GetParentWalletSPResponse>> getParentWallet(string userid);

        Task<IEnumerable<GetWhatsappLanguagesSPResponse>> getLanguagesV1(string userid, string secret);

        Task<IEnumerable<SaveTemplateSPResponse>> saveWhatsappTemplate(string userid, string phoneNumberId, string templateName, string templateData);

        Task<IEnumerable<GetBillingLedgerDataItem>> getBillingLedgerV1(string userid, string fromDate, string toDate);

        Task<IEnumerable<InviteUserSPResponse>> orderMessagesCountV1(string phoneNumberId, string custMobile);

    }
}




