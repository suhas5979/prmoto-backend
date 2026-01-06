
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
using PaynowAPI.Objects.Response.SalesRes;
using PaynowAPI.Objects.Request.PaymentReq;
using static PaynowAPI.Objects.Response.SalesRes.SalesAppVisitCheckOutResponse;

namespace PaynowAPI.BusinessService.Services.Sales
{
    public class SalesServices : ISales
    {
        public PaynowAPIDbContext _context { get; }
        private readonly IOptions<ConfigKeys> _configKeys;
        public SalesServices(PaynowAPIDbContext context, IOptions<ConfigKeys> configKeys)
        {
            this._context = context;
            this._configKeys = configKeys;
        }

        public async Task<IEnumerable<SalesProfileUpdateItem>> salesProfileUpdate(SalesProfileUpdateRequest req)
        {
            /*
            _userid VARCHAR(20),_name VARCHAR(20),_email VARCHAR(20),_image VARCHAR(20),_pan VARCHAR(20),_aadhaar VARCHAR(20),
	        _designation VARCHAR(20),_department VARCHAR(20),_region VARCHAR(20),_reporting_manager VARCHAR(20),_home_address VARCHAR(20),_office_address VARCHAR(20),
	        _dob VARCHAR(20),_maritial_status VARCHAR(20),_gender VARCHAR(20),_blood_group VARCHAR(20),_vaccination_status VARCHAR(20),_emergency_name VARCHAR(20),
	        _emergency_mobile VARCHAR(20),_emergency_region VARCHAR(20)
             * */
            object[] parameters = { req.userid, req.name, req.email, req.profile_image, req.pan_card, req.aadhaar_card,req.designation, req.department,req.region,req.reporting_manager,req.home_address,
            req.office_address,req.dob, req.maritial_status, req.gender,req.blood_group,req.vaccination_status,req.emergency_name,req.emergency_mobile,req.emergency_region
            };
            string sqlQuery = "Call sp_r_sales_profile_update({0},{1},{2},{3},{4},{5},{6},{7},{8},{9},{10},{11},{12},{13},{14},{15},{16},{17},{18},{19});";
            return (await _context.sp_r_sales_profile_update.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }
        public async Task<IEnumerable<SalesLeaveSubmitItem>> salesLeaveSubmit(SalesLeaveSubmitRequest req)
        {
            object[] parameters = { req.userid, req.reason, req.fromDate, req.toDate,req.description};
            string sqlQuery = "Call sp_r_sales_leave_submit({0},{1},{2},{3},{4});";
            return (await _context.sp_r_sales_leave_submit.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<InsertSalesTrackItem>> insertSalesTrack(InsertSalesTrackRequest req)
        {
            object[] parameters = { req.userid, req.latitude, req.longitude};
            string sqlQuery = "Call sp_r_sales_insert_track({0},{1},{2});";
            return (await _context.sp_r_sales_insert_track.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<SalesUserLeaveItem>> getAllSalesUserLeave(SalesUserLeaveRequest req)
        {
            object[] parameters = { req.userid };
            string sqlQuery = "Call sp_r_sales_user_leave({0});";
            return (await _context.sp_r_sales_user_leave.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }
        public async Task<IEnumerable<GetAllHolidaysItem>> getAllHolidays(GetAllHolidaysRequest req)
        {
            object[] parameters = { req.userid };
            string sqlQuery = "Call sp_r_get_all_holidays({0});";
            return (await _context.sp_r_get_all_holidays.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<GetSalesUserProfileItem>> getSalesUserProfile(GetSalesUserProfileRequest req)
        {
            object[] parameters = { req.userid };
            string sqlQuery = "Call sp_r_get_sales_profile({0});";
            return (await _context.sp_r_get_sales_profile.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<SalesVisitLatestReportItem>> getAllLatestSalesVisit(SalesVisitLatestReportRequest req)
        {
            object[] parameters = { req.userid,req.limit };
            string sqlQuery = "Call sp_r_sales_visit_report_v1({0},{1});";
            return (await _context.sp_r_sales_visit_report_v1.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }
        public async Task<IEnumerable<SalesAppVisitCheckOutItem>> salesAppVisitCheckOut(SalesAppVisitCheckOutRequest req)
        {
           /* 
            * _userid VARCHAR(20), _state VARCHAR(20), _zone_name VARCHAR(20), 
_prospect_business_name VARCHAR(200), _contact_person_name VARCHAR(200), _contact_person_mobile VARCHAR(20), _business_nature VARCHAR(20), _prospect_status VARCHAR(20),
 _email_id VARCHAR(200), _present_business_nature VARCHAR(200), _mbnk_interested VARCHAR(20), _mbnk_interested_prospect VARCHAR(200),
 _upfront_payment_due VARCHAR(20), _lead_follow_update VARCHAR(200), _remarks VARCHAR(200), _prospect_outlet_pic VARCHAR(200), _mbnk_demo VARCHAR(20),_latitude VARCHAR(200), _longitude VARCHAR(20)

            */
            object[] parameters = { req.userid, req.state,req.zone_name,req.prospect_business_name,req.contact_person_name,req.contact_person_mobile,req.business_nature,req.prospect_status,req.email_id,
                req.present_business_nature,req.mbnk_interested
            ,req.mbnk_interested_prospect,req.upfront_payment_due,req.lead_follow_update,req.remarks,req.prospect_outlet_pic,req.mbnk_demo,req.latitude,req.longitude};
            string sqlQuery = "Call sp_r_sales_visit_v1({0},{1},{2},{3},{4},{5},{6},{7},{8},{9},{10},{11},{12},{13},{14},{15},{16},{17},{18});";
            return (await _context.sp_r_sales_visit_v1.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<SalesAttendenceCheckInCheckOutItem>> salesAttendenceCheckInCheckOut(SalesAttendenceCheckInCheckOutRequest req)
        {
            // _userid VARCHAR(20),_latitude DOUBLE,_longitude DOUBLE, _type VARCHAR(20)
            object[] parameters = { req.userid, req.latitude, req.longitude, req.type };
            string sqlQuery = "Call sp_r_insert_track_location_v1({0},{1},{2},{3});";
            return (await _context.sp_r_insert_track_location_v1.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<SalesAppSessionCheckoutItem>> salesAppSessionCheckout(SalesAppSessionCheckoutRequest req)
        {
            // _userid VARCHAR(20),_latitude DOUBLE,_longitude DOUBLE, _type VARCHAR(20)
            object[] parameters = { req.userid };
            string sqlQuery = "Call sp_r_sales_session_checkout({0});";
            return (await _context.sp_r_sales_session_checkout.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<SalesAppEmployeeListItem>> salesAppEmployeeList(SalesAppEmployeeListRequest req)
        {
            // _userid VARCHAR(20),_latitude DOUBLE,_longitude DOUBLE, _type VARCHAR(20)
            object[] parameters = { req.userid };
            string sqlQuery = "Call sp_r_get_employee_list_sales({0});";
            return (await _context.sp_r_get_employee_list_sales.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<SalesAppUserListItem>> salesAppUserList(SalesAppUserListRequest req)
        {
            // dmt    dmt_express              pg        aeps_cw      aeps_ap  aeps_settlement   pg_settlement  bbps_online  bbps_offline
            // qr  total_onboarding  total_active  total_inactive  total_visit  total_kyc_approved  total_kyc_rejected  total_kyc_pending
            object[] parameters = { req.employeeId,req.userid,req.type };
            string sqlQuery = "Call sp_r_sales_user_list_v1({0},{1},{2});";
            return (await _context.sp_r_sales_user_list_v1.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<SalesAppUserReportItem>> salesAppUserReport(SalesAppUserReportRequest req)
        {
            // dmt    dmt_express              pg        aeps_cw      aeps_ap  aeps_settlement   pg_settlement  bbps_online  bbps_offline
            // qr  total_onboarding  total_active  total_inactive  total_visit  total_kyc_approved  total_kyc_rejected  total_kyc_pending
            object[] parameters = { req.employeeId, req.userid, req.interval,req.type };
            string sqlQuery = "Call sp_r_get_sales_report_v9({0},{1},{2},{3});";
            return (await _context.sp_r_get_sales_report_v9.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<GetAllAgentListSalesItem>> getAllAgentListSales(GetAllAgentListSalesRequest req)
        {
            // dmt    dmt_express              pg        aeps_cw      aeps_ap  aeps_settlement   pg_settlement  bbps_online  bbps_offline
            // qr  total_onboarding  total_active  total_inactive  total_visit  total_kyc_approved  total_kyc_rejected  total_kyc_pending
            object[] parameters = { req.userid, req.type };
            string sqlQuery = "Call sp_r_get_employee_list_sales_v1({0},{1});";
            return (await _context.sp_r_get_employee_list_sales_v1.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        //





    }
}






