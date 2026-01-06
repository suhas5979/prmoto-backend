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
using PaynowAPI.Objects.Response.PaymentRes;
using PaynowAPI.BusinessService.Interfaces.AEPS;
using PaynowAPI.Objects.Request.AEPS;

namespace PaynowAPI.BusinessService.Services.AEPS
{
    public class AEPSServices : IAEPS
    {
        public PaynowAPIDbContext _context { get; }
        private readonly IOptions<ConfigKeys> _configKeys;
        public AEPSServices(PaynowAPIDbContext context, IOptions<ConfigKeys> configKeys)
        {
            this._context = context;
            this._configKeys = configKeys;
        }


        public async Task<IEnumerable<YesBankAepsTransactionEncyptedUpdateSpItem>> yesBankAepsTransactionEncyptedResponseUpdate(string userid, string txnType, string txnAmount, string refId, string response)
        {
            // _userid VARCHAR(50),_txnType VARCHAR(100) , _txnAmount VARCHAR(100) , 
            // _refId VARCHAR(100),_response TEXT
            object[] parameters = { userid, txnType, txnAmount, refId, response };
            string sqlQuery = "Call sp_r_update_aeps_response_pipe2({0},{1},{2},{3},{4});";
            return (await _context.sp_r_update_aeps_response_pipe2.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<AEPSLoginResponse>> login(string mobile, string password)
        {
            // _userid VARCHAR(50),_txnType VARCHAR(100) , _txnAmount VARCHAR(100) , 
            // _refId VARCHAR(100),_response TEXT
            object[] parameters = { mobile, password };
            string sqlQuery = "Call sp_r_aeps_login({0},{1});";
            return (await _context.sp_r_aeps_login.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

    }
}








