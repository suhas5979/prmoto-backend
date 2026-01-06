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

using PaynowAPI.Objects.Response.PG;
using PaynowAPI.Objects.Request.PG;
using PaynowAPI.BusinessService.Interfaces.Admin;
using PaynowAPI.Objects.Response.Admin;
using PaynowAPI.Objects.Request.Admin;

namespace PaynowAPI.BusinessService.Services.Admin
{
    public class AuthServices : IAuth
    {
        public PaynowAPIDbContext _context { get; }
        private readonly IOptions<ConfigKeys> _configKeys;
        public AuthServices(PaynowAPIDbContext context, IOptions<ConfigKeys> configKeys)
        {
            this._context = context;
            this._configKeys = configKeys;
        }


        public async Task<IEnumerable<GetAllVendorAccountsAdminItem>> getAllVendorAccountsAdmin(GetAllVendorTopupAdminRequest req)
        {
            // _usercode VARCHAR(100),_orderid VARCHAR(100),_status VARCHAR(100) , _custName VARCHAR(200) , 
            // _cardNo VARCHAR(20), _aadhaarNo VARCHAR(20)
            object[] parameters = { req.userid };
            string sqlQuery = "Call sp_r_get_all_vendor_accounts({0});";
            return (await _context.sp_r_get_all_vendor_accounts_admin.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }


    }
}








