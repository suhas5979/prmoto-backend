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
using PaynowAPI.BusinessService.Interfaces.EServices;
using PaynowAPI.Objects.Request.PayoutReq;
using PaynowAPI.Objects.Response.PayoutRes;
using PaynowAPI.BusinessService.Interfaces.AEPS;
using PaynowAPI.Objects.Response.PG;
using PaynowAPI.Objects.Request.PG;

namespace PaynowAPI.BusinessService.Services.AEPS
{
    public class PGServices : IPG
    {
        public PaynowAPIDbContext _context { get; }
        private readonly IOptions<ConfigKeys> _configKeys;
        public PGServices(PaynowAPIDbContext context, IOptions<ConfigKeys> configKeys)
        {
            this._context = context;
            this._configKeys = configKeys;
        }


        public async Task<IEnumerable<PGTransactionClaimItem>> pgTransactionClaim(PGTransactionClaimRequest req)
        {
            // _usercode VARCHAR(100),_orderid VARCHAR(100),_status VARCHAR(100) , _custName VARCHAR(200) , 
            // _cardNo VARCHAR(20), _aadhaarNo VARCHAR(20)
            object[] parameters = { req.userid, req.orderid, req.status, req.custName, req.cardNo,req.aadhaarNo };
            string sqlQuery = "Call sp_r_pg_transactions_claim({0},{1},{2},{3},{4},{5});";
            return (await _context.sp_r_pg_transactions_claim.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<GetAllRewardsItem>> getAllRewards(GetAllRewardsRequest req)
        {
            // _usercode VARCHAR(100),_orderid VARCHAR(100),_status VARCHAR(100) , _custName VARCHAR(200) , 
            // _cardNo VARCHAR(20), _aadhaarNo VARCHAR(20)
            object[] parameters = { req.userid };
            string sqlQuery = "Call sp_r_get_all_rewards({0});";
            return (await _context.sp_r_get_all_rewards.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<UserRedeemRewardItem>> userRedeemReward(UserRedeemRewardRequest req)
        {
            // _usercode VARCHAR(100),_orderid VARCHAR(100),_status VARCHAR(100) , _custName VARCHAR(200) , 
            // _cardNo VARCHAR(20), _aadhaarNo VARCHAR(20)
            object[] parameters = { req.rewardid };
            string sqlQuery = "Call sp_r_redeem_reward({0});";
            return (await _context.sp_r_redeem_reward.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

    }
}








