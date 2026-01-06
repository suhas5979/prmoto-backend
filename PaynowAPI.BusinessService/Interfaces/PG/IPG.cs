
using PaynowAPI.Objects.DbModel.SP_Flights;
using PaynowAPI.Objects.Entities.Flight;
using PaynowAPI.Objects.Request;
using PaynowAPI.Objects.Request.FlightsReq;
using PaynowAPI.Objects.Request.PaymentReq;
using PaynowAPI.Objects.Request.PayoutReq;
using PaynowAPI.Objects.Request.PG;
using PaynowAPI.Objects.Request.PmsReq;
using PaynowAPI.Objects.Request.SalesReq;
using PaynowAPI.Objects.Response;
using PaynowAPI.Objects.Response.FlightsRes;
using PaynowAPI.Objects.Response.PaymentRes;
using PaynowAPI.Objects.Response.PayoutRes;
using PaynowAPI.Objects.Response.PG;
using PaynowAPI.Objects.Response.PmsRes;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using static PaynowAPI.Objects.Response.SalesRes.InsertSalesTrackResponse;
using static PaynowAPI.Objects.Response.SalesRes.SalesLeaveSubmitResponse;
using static PaynowAPI.Objects.Response.SalesRes.SalesProfileUpdateResponse;

namespace PaynowAPI.BusinessService.Interfaces.AEPS
{
    public interface IPG
    {

        Task<IEnumerable<PGTransactionClaimItem>> pgTransactionClaim(PGTransactionClaimRequest req);
        Task<IEnumerable<GetAllRewardsItem>> getAllRewards(GetAllRewardsRequest req);
        Task<IEnumerable<UserRedeemRewardItem>> userRedeemReward(UserRedeemRewardRequest req);


    }
}




