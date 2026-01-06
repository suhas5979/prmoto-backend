using PaynowAPI.Objects.DbModel.SP_Flights;
using PaynowAPI.Objects.Entities.Flight;
using PaynowAPI.Objects.Request;
using PaynowAPI.Objects.Request.FlightsReq;
using PaynowAPI.Objects.Request.NotificationReq;
using PaynowAPI.Objects.Request.PaymentReq;
using PaynowAPI.Objects.Request.PmsReq;
using PaynowAPI.Objects.Request.SalesReq;
using PaynowAPI.Objects.Response;
using PaynowAPI.Objects.Response.FlightsRes;
using PaynowAPI.Objects.Response.NotificationRes;
using PaynowAPI.Objects.Response.PaymentRes;
using PaynowAPI.Objects.Response.PmsRes;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using static PaynowAPI.Objects.Response.SalesRes.InsertSalesTrackResponse;
using static PaynowAPI.Objects.Response.SalesRes.SalesLeaveSubmitResponse;
using static PaynowAPI.Objects.Response.SalesRes.SalesProfileUpdateResponse;

namespace PaynowAPI.BusinessService.Interfaces
{
    public interface INotification
    {
        Task<IEnumerable<PaymentGatewayChargesItem>> getPaymentGatewayCharges(GetPaymentGatewayChargesRequest req);
        Task<IEnumerable<GetAllNotificationProvidersItem>> getAllNotificationProviders(GetAllNotificationProvidersRequest req);
        Task<IEnumerable<SaveNotificationProvidersItem>> saveNotificationProviders(SaveNotificationProvidersRequest req);
        Task<IEnumerable<GetAllNotificationTemplatesItem>> getAllNotificationTemplates(GetAllNotificationTemplatesRequest req);
        Task<IEnumerable<GetAllNotificationLogsItem>> getAllNotificationLogs(GetAllNotificationLogsRequest req);
        Task<IEnumerable<AddNotificationTemplateItem>> addNotificationTemplate(AddNotificationTemplateRequest req);
        Task<IEnumerable<AddNotificationTemplateItem>> editNotificationTemplate(EditNotificatonTemplateRequest req);
        Task<IEnumerable<GetAllNotificationChannelsItem>> getAllNotificationChannels(GetAllNotificationChannelsRequest req);
        Task<IEnumerable<GetAllNotificationTriggersItem>> getAllNotificationTriggers(GetAllNotificationTriggersRequest req);
        Task<IEnumerable<AddNotificationTriggerItem>> addNotificationTrigger(AddNotificationTriggerRequest req);
        Task<IEnumerable<EditNotificationTriggerItem>> editNotificationTrigger(EditNotificationTriggerRequest req);
        Task<IEnumerable<GetNotificationTemplatesByTriggerNameItem>> getNotificationTemplatesByTriggerName(GetNotificationTemplatesByTriggerNameRequest req);
        Task<IEnumerable<GetNotificationTemplatesByTriggerNameItem>> executeTrigger(GetNotificationTemplatesByTriggerNameRequest req);
        Task<IEnumerable<ExecuteTemplateItem>> executeTemplate(GetTemplateByIdRequest req);

    }
}




