
using PaynowAPI.Objects.DbModel.SP_Flights;
using PaynowAPI.Objects.Entities.Flight;
using PaynowAPI.Objects.Request;
using PaynowAPI.Objects.Request.FlightsReq;
using PaynowAPI.Objects.Request.PaymentReq;
using PaynowAPI.Objects.Request.PmsReq;
using PaynowAPI.Objects.Request.SalesReq;
using PaynowAPI.Objects.Response;
using PaynowAPI.Objects.Response.FlightsRes;
using PaynowAPI.Objects.Response.PmsRes;
using PaynowAPI.Objects.Response.SalesRes;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using static PaynowAPI.Objects.Response.SalesRes.InsertSalesTrackResponse;
using static PaynowAPI.Objects.Response.SalesRes.SalesAppVisitCheckOutResponse;
using static PaynowAPI.Objects.Response.SalesRes.SalesLeaveSubmitResponse;
using static PaynowAPI.Objects.Response.SalesRes.SalesProfileUpdateResponse;

namespace PaynowAPI.BusinessService.Interfaces.Sales
{
    public interface ISales
    {
        Task<IEnumerable<SalesProfileUpdateItem>> salesProfileUpdate(SalesProfileUpdateRequest req);
        Task<IEnumerable<SalesLeaveSubmitItem>> salesLeaveSubmit(SalesLeaveSubmitRequest req);
        Task<IEnumerable<SalesAttendenceCheckInCheckOutItem>> salesAttendenceCheckInCheckOut(SalesAttendenceCheckInCheckOutRequest req);
        Task<IEnumerable<InsertSalesTrackItem>> insertSalesTrack(InsertSalesTrackRequest req);
        Task<IEnumerable<SalesUserLeaveItem>> getAllSalesUserLeave(SalesUserLeaveRequest req);
        Task<IEnumerable<GetAllHolidaysItem>> getAllHolidays(GetAllHolidaysRequest req);
        Task<IEnumerable<GetSalesUserProfileItem>> getSalesUserProfile(GetSalesUserProfileRequest req);
        Task<IEnumerable<SalesVisitLatestReportItem>> getAllLatestSalesVisit(SalesVisitLatestReportRequest req);
        Task<IEnumerable<SalesAppVisitCheckOutItem>> salesAppVisitCheckOut(SalesAppVisitCheckOutRequest req);
        Task<IEnumerable<SalesAppSessionCheckoutItem>> salesAppSessionCheckout(SalesAppSessionCheckoutRequest req);
        Task<IEnumerable<SalesAppEmployeeListItem>> salesAppEmployeeList(SalesAppEmployeeListRequest req);
        Task<IEnumerable<SalesAppUserListItem>> salesAppUserList(SalesAppUserListRequest req);
        Task<IEnumerable<SalesAppUserReportItem>> salesAppUserReport(SalesAppUserReportRequest req);
        Task<IEnumerable<GetAllAgentListSalesItem>> getAllAgentListSales(GetAllAgentListSalesRequest req);
        








    }
}


