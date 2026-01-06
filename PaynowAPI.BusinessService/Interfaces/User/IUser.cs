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
using PaynowAPI.Objects.Response.Entitlement;
using PaynowAPI.Objects.Response.FlightsRes;
using PaynowAPI.Objects.Response.NotificationRes;
using PaynowAPI.Objects.Response.PaymentRes;
using PaynowAPI.Objects.Response.PmsRes;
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
    public interface IUser
    {

        Task<IEnumerable<AuthenticateResponse>> authorization(string authHeader, string ip);
        Task<IEnumerable<SsoLoginSPResponse>> ssoLogin(SSOVerifyTokenResponse.Profile req, string token);

        Task<IEnumerable<SsoLoginSPResponse>> userLogin(string mobile, string password, string step, string ip, string otp, string latitude, string longitude);

        Task<IEnumerable<SsoLoginSPResponse>> userLoginV1(string mobile, string password, string step, string ip, string otp, string latitude, string longitude);

        Task<IEnumerable<ForgetPasswordV1SPItem>> forgetPasswordV1(string mobile, string password, string otp, string step);
        Task<IEnumerable<InviteUserSPResponse>> inviteUser(InviteUserRequest req);
        Task<IEnumerable<GetUserRolesSPResponse>> getUserRoles(GetUserRolesRequest req);

        Task<IEnumerable<GetUserAccountsSPResponse>> getUserAccountsV1(string mobile);

        Task<IEnumerable<SsoLoginSPResponse>> switchUserAccountV1(string mobile, string accountId);

        Task<IEnumerable<GetAllUserListSPResponse>> getAllUserList(GetAllUserListRequest req);

        Task<IEnumerable<InviteUserSPResponse>> insertLeadMessage(InsertLeadMessageRequest req);
        Task<IEnumerable<GetUserAccessSPResponse>> getUserAccess(GetUserAccessRequest req);

        Task<IEnumerable<InviteUserSPResponse>> changeUserStatus(ChangeUserStatusRequest req);
        Task<IEnumerable<InviteUserSPResponse>> deleteUser(DeleteUserRequest req);

        Task<IEnumerable<InviteUserSPResponse>> editOrganizationInfo(string userid, string orgName, string gst, string panNo, string brand_image, string payment_gateway);

        Task<IEnumerable<GetDeliveryPersonsSPResponse>> getDeliveryPersons(string userid);

        Task<IEnumerable<GetOrganizationDetailsSPResponse>> getOrganizationDetails(string userid);

        Task<IEnumerable<InviteUserSPResponse>> addDeliveryPersons(string userid, string contactName, string contactNumber, string location);

        Task<IEnumerable<BlockWhatsappUserSPResponse>> blockWhatsappUser(string userid, string mobile,string name);

        Task<IEnumerable<BlockWhatsappUserSPResponse>> unBlockWhatsappUser(string userid, string mobile);

        Task<IEnumerable<GetBlockWhatsappUserSPResponse>> getBlockedWhatsappUser(string userid);

        Task<IEnumerable<BlockWhatsappUserSPResponse>> sendSupportChatUser(string mobile, string message, string type);

        Task<IEnumerable<GetSupportChatSPResponse>> getSupportChatUser(string mobile, string user);
        Task<IEnumerable<GetAppVersionSPResponse>> getAppVersion(string userid);

        Task<IEnumerable<BlockWhatsappUserSPResponse>> submitFreeTrialPlanForm(string firstName, string lastName, string countryCode, string mobileNo, string emailId, string businessName, string website, string location, string industry, string employeeSize);

        Task<IEnumerable<StartTrialPlanSPResponse>> startTrialPlan(string userid);

        Task<IEnumerable<GetPosAccessSPResponse>> getPosAccessV1(string userid, string role);

    }
}




