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
using PaynowAPI.Objects.Response.Entitlement;

namespace PaynowAPI.BusinessService.Services.Whatsapp
{
    public class UserServices : IUser
    {
        public PaynowAPIDbContext _context { get; }
        private readonly IOptions<ConfigKeys> _configKeys;
        public UserServices(PaynowAPIDbContext context, IOptions<ConfigKeys> configKeys)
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

                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, "User", " DELETE USER REQUEST " + " User ID: " + " " + System.DateTime.Now.ToString() + " IP: " + "  <................>\r\n" + JsonConvert.SerializeObject(credentials));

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

        public async Task<IEnumerable<SsoLoginSPResponse>> userLogin(string mobile, string password, string step, string ip, string otp, string latitude, string longitude)
        {
            // _loginid VARCHAR(100),_password VARCHAR(100),_ipaddress VARCHAR(30),_step VARCHAR(20),_otp VARCHAR(20)
            object[] parameters = { mobile, password, "", step, otp, ip, latitude, longitude };
            string sqlQuery = "Call sp_anlook_user_login({0},{1},{2},{3},{4},{5},{6},{7});";
            return (await _context.sp_anlook_user_login.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<SsoLoginSPResponse>> userLoginV1(string mobile, string password, string step, string ip, string otp, string latitude, string longitude)
        {
            // _loginid VARCHAR(100),_password VARCHAR(100),_ipaddress VARCHAR(30),_step VARCHAR(20),_otp VARCHAR(20)
            object[] parameters = { mobile, password, "", step, otp, ip, latitude, longitude };
            string sqlQuery = "Call sp_anlook_user_login_v1({0},{1},{2},{3},{4},{5},{6},{7});";
            return (await _context.sp_anlook_user_login_v1.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<ForgetPasswordV1SPItem>> forgetPasswordV1(string mobile, string password, string otp, string step)
        {
            // `sp_anlook_forget_password_v1`(_loginid VARCHAR(100),_password VARCHAR(100),_otp VARCHAR(30),_step VARCHAR(20))
            object[] parameters = { mobile, password, otp, step };
            string sqlQuery = "Call sp_anlook_forget_password_v1({0},{1},{2},{3});";
            return (await _context.sp_anlook_forget_password_v1.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }
        public async Task<IEnumerable<SsoLoginSPResponse>> ssoLogin(SSOVerifyTokenResponse.Profile req, string token)
        {
            // _userid VARCHAR(20) , _secret VARCHAR(2000), _usermobile VARCHAR(20) , 
            // _useremail VARCHAR(2000), _profileUrl VARCHAR(2000) , _username VARCHAR(2000)
            object[] parameters = { req.parentAccountId, token, req.user_phone, req.user_email, "", req.user_name, req.country_code , req.parentAccountId };
            string sqlQuery = "Call sp_anlook_login_sso({0},{1},{2},{3},{4},{5},{6},{7});";
            return (await _context.sp_anlook_login_sso.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<InviteUserSPResponse>> inviteUser(InviteUserRequest req)
        {
            // `sp_anlook_invite_user`(_userid VARCHAR(20), _email VARCHAR(20), _mobile VARCHAR(20),  _username VARCHAR(20) , _role VARCHAR(20) )
            object[] parameters = { req.userid, req.email, req.mobile, req.username, req.role };
            string sqlQuery = "Call sp_anlook_invite_user_v1({0},{1},{2},{3},{4});";
            return (await _context.sp_anlook_invite_user_v1.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }


        public async Task<IEnumerable<GetUserRolesSPResponse>> getUserRoles(GetUserRolesRequest req)
        {
            // `sp_anlook_invite_user`(_userid VARCHAR(20), _email VARCHAR(20), _mobile VARCHAR(20),  _username VARCHAR(20) , _role VARCHAR(20) )
            object[] parameters = { req.userid };
            string sqlQuery = "Call sp_anlook_get_user_roles({0});";
            return (await _context.sp_anlook_get_user_roles.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }


        public async Task<IEnumerable<GetUserAccountsSPResponse>> getUserAccountsV1(string mobile)
        {
            // `sp_anlook_invite_user`(_userid VARCHAR(20), _email VARCHAR(20), _mobile VARCHAR(20),  _username VARCHAR(20) , _role VARCHAR(20) )
            object[] parameters = { mobile };
            string sqlQuery = "Call sp_anlook_get_account_list_v1({0});";
            return (await _context.sp_anlook_get_account_list_v1.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<SsoLoginSPResponse>> switchUserAccountV1(string mobile, string accountId)
        {
            // _userid VARCHAR(20) , _secret VARCHAR(2000), _usermobile VARCHAR(20) , 
            // _useremail VARCHAR(2000), _profileUrl VARCHAR(2000) , _username VARCHAR(2000)
            object[] parameters = { mobile, accountId };
            string sqlQuery = "Call sp_anlook_switch_account_v1({0},{1});";
            return (await _context.sp_anlook_switch_account_v1.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<GetAllUserListSPResponse>> getAllUserList(GetAllUserListRequest req)
        {
            // `sp_anlook_invite_user`(_userid VARCHAR(20), _email VARCHAR(20), _mobile VARCHAR(20),  _username VARCHAR(20) , _role VARCHAR(20) )
            object[] parameters = { req.userid };
            string sqlQuery = "Call sp_anlook_get_all_users({0});";
            return (await _context.sp_anlook_get_all_users.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<InviteUserSPResponse>> insertLeadMessage(InsertLeadMessageRequest req)
        {
            // `sp_anlook_invite_user`(_userid VARCHAR(20), _email VARCHAR(20), _mobile VARCHAR(20),  _username VARCHAR(20) , _role VARCHAR(20) )
            object[] parameters = { req.mobile, req.email, req.name, req.message, req.source , req.callback };
            string sqlQuery = "Call sp_anlook_insert_lead_message({0},{1},{2},{3},{4},{5});";
            return (await _context.sp_anlook_insert_lead_message.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<GetUserAccessSPResponse>> getUserAccess(GetUserAccessRequest req)
        {
            // `sp_anlook_invite_user`(_userid VARCHAR(20), _email VARCHAR(20), _mobile VARCHAR(20),  _username VARCHAR(20) , _role VARCHAR(20) )
            object[] parameters = { req.userid };
            string sqlQuery = "Call sp_anlook_get_user_access({0});";
            return (await _context.sp_anlook_get_user_access.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<InviteUserSPResponse>> changeUserStatus(ChangeUserStatusRequest req)
        {
            // `sp_anlook_invite_user`(_userid VARCHAR(20), _email VARCHAR(20), _mobile VARCHAR(20),  _username VARCHAR(20) , _role VARCHAR(20) )
            object[] parameters = { req.userid, req.adminId, req.status };
            string sqlQuery = "Call sp_anlook_change_user_status({0},{1},{2});";
            return (await _context.sp_anlook_change_user_status.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<InviteUserSPResponse>> deleteUser(DeleteUserRequest req)
        {
            // `sp_anlook_invite_user`(_userid VARCHAR(20), _email VARCHAR(20), _mobile VARCHAR(20),  _username VARCHAR(20) , _role VARCHAR(20) )
            object[] parameters = { req.userid, req.adminId };
            string sqlQuery = "Call sp_anlook_delete_user({0},{1});";
            return (await _context.sp_anlook_delete_user.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<InviteUserSPResponse>> editOrganizationInfo(string userid , string orgName , string gst , string panNo , string brand_image , string payment_gateway)
        {
            // `sp_anlook_invite_user`(_userid VARCHAR(20), _email VARCHAR(20), _mobile VARCHAR(20),  _username VARCHAR(20) , _role VARCHAR(20) )
            object[] parameters = { userid,  orgName,  gst,  panNo , brand_image,  payment_gateway };
            string sqlQuery = "Call sp_anlook_edit_organization_info({0},{1},{2},{3},{4},{5});";
            return (await _context.sp_anlook_edit_organization_info.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<GetDeliveryPersonsSPResponse>> getDeliveryPersons(string userid)
        {
            // `sp_anlook_invite_user`(_userid VARCHAR(20), _email VARCHAR(20), _mobile VARCHAR(20),  _username VARCHAR(20) , _role VARCHAR(20) )
            object[] parameters = { userid};
            string sqlQuery = "Call sp_anlook_get_all_delivery_person({0});";
            return (await _context.sp_anlook_get_all_delivery_person.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<GetOrganizationDetailsSPResponse>> getOrganizationDetails(string userid)
        {
            // `sp_anlook_invite_user`(_userid VARCHAR(20), _email VARCHAR(20), _mobile VARCHAR(20),  _username VARCHAR(20) , _role VARCHAR(20) )
            object[] parameters = { userid };
            string sqlQuery = "Call sp_anlook_get_organization_details({0});";
            return (await _context.sp_anlook_get_organization_details.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<InviteUserSPResponse>> addDeliveryPersons(string userid, string contactName, string contactNumber, string location)
        {
            // `sp_anlook_invite_user`(_userid VARCHAR(20), _email VARCHAR(20), _mobile VARCHAR(20),  _username VARCHAR(20) , _role VARCHAR(20) )
            object[] parameters = { userid, contactName,  contactNumber, location };
            string sqlQuery = "Call sp_anlook_add_delivery_person({0},{1},{2},{3});";
            return (await _context.sp_anlook_add_delivery_person.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<BlockWhatsappUserSPResponse>> blockWhatsappUser(string userid, string mobile,string name)
        {
            // `sp_anlook_invite_user`(_userid VARCHAR(20), _email VARCHAR(20), _mobile VARCHAR(20),  _username VARCHAR(20) , _role VARCHAR(20) )
            object[] parameters = { userid, mobile,name};
            string sqlQuery = "Call sp_anlook_block_wa_user({0},{1},{2});";
            return (await _context.sp_anlook_block_wa_user.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }


        public async Task<IEnumerable<BlockWhatsappUserSPResponse>> unBlockWhatsappUser(string userid, string mobile)
        {
            // `sp_anlook_invite_user`(_userid VARCHAR(20), _email VARCHAR(20), _mobile VARCHAR(20),  _username VARCHAR(20) , _role VARCHAR(20) )
            object[] parameters = { userid, mobile };
            string sqlQuery = "Call sp_anlook_unblock_wa_user({0},{1});";
            return (await _context.sp_anlook_unblock_wa_user.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }
        public async Task<IEnumerable<GetBlockWhatsappUserSPResponse>> getBlockedWhatsappUser(string userid)
        {
            // `sp_anlook_invite_user`(_userid VARCHAR(20), _email VARCHAR(20), _mobile VARCHAR(20),  _username VARCHAR(20) , _role VARCHAR(20) )
            object[] parameters = { userid };
            string sqlQuery = "Call sp_anlook_get_block_wa_user({0});";
            return (await _context.sp_anlook_get_block_wa_user.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<BlockWhatsappUserSPResponse>> sendSupportChatUser(string mobile, string message , string type)
        {
            // `sp_anlook_invite_user`(_userid VARCHAR(20), _email VARCHAR(20), _mobile VARCHAR(20),  _username VARCHAR(20) , _role VARCHAR(20) )
            object[] parameters = { mobile,  message,  type };
            string sqlQuery = "Call sp_anlook_send_support_chat({0},{1},{2});";
            return (await _context.sp_anlook_send_support_chat.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<GetSupportChatSPResponse>> getSupportChatUser(string mobile, string user)
        {
            // `sp_anlook_invite_user`(_userid VARCHAR(20), _email VARCHAR(20), _mobile VARCHAR(20),  _username VARCHAR(20) , _role VARCHAR(20) )
            object[] parameters = { mobile, user };
            string sqlQuery = "Call sp_anlook_get_all_support_chats({0},{1});";
            return (await _context.sp_anlook_get_all_support_chats.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<GetAppVersionSPResponse>> getAppVersion(string userid)
        {
            // `sp_anlook_invite_user`(_userid VARCHAR(20), _email VARCHAR(20), _mobile VARCHAR(20),  _username VARCHAR(20) , _role VARCHAR(20) )
            object[] parameters = { userid };
            string sqlQuery = "Call sp_anlook_app_version_response({0});";
            return (await _context.sp_anlook_app_version_response.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<BlockWhatsappUserSPResponse>> submitFreeTrialPlanForm(string firstName, string lastName, string countryCode,   string mobileNo,    string emailId,   string businessName,   string website,   string location,   string industry,   string employeeSize)
        {
            // `sp_anlook_trial_plan_form_submission`( _firstName VARCHAR(100),    _lastName VARCHAR(100),   _countryCode VARCHAR(10),   _mobileNo VARCHAR(15), 
            // _emailId VARCHAR(100),   _businessName VARCHAR(100),   _website VARCHAR(255),   _location VARCHAR(100),   _industry VARCHAR(100),   _employeeSize VARCHAR(50))
            object[] parameters = { firstName , lastName, countryCode, mobileNo , emailId, businessName , website , location , industry , employeeSize };
            string sqlQuery = "Call sp_anlook_trial_plan_form_submission({0},{1},{2},{3},{4},{5},{6},{7},{8},{9});";
            return (await _context.sp_anlook_trial_plan_form_submission.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<StartTrialPlanSPResponse>> startTrialPlan(string userid)
        {
            object[] parameters = { userid };
            string sqlQuery = "Call sp_anlook_start_trial_plan({0});";
            return (await _context.sp_anlook_start_trial_plan.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<GetPosAccessSPResponse>> getPosAccessV1(string userid,string role)
        {
            object[] parameters = { userid , role };
            string sqlQuery = "Call sp_anlook_pos_get_access_v1({0},{1});";
            return (await _context.sp_anlook_pos_get_access_v1.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }


    }
}








