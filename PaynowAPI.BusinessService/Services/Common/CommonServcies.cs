using Microsoft.EntityFrameworkCore;
using PaynowAPI.BusinessService.Interfaces.Common;
using PaynowAPI.DataAccess.DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PaynowAPI.BusinessService.Services.Common
{
    public  class CommonServcies : ICommon
    {
        public PaynowAPIDbContext _context { get; }
        public CommonServcies(PaynowAPIDbContext context)
        {
            this._context = context;
        }
        //public async Task<string> GetTransactionIDWithorderId(string apiName, long? userId)
        //{
        //    string txtId = string.Empty;
        //    object[] parameters = {
        //                            apiName,
        //                            userId,
        //                            DateTime.Now
        //                           };
        //    string sqlQuery = "Call sp_GetTransactionIDWithOrderId({0},{1},{2});";
        //    var obj = (await _context.SP_GetTransactionIDWithorderId.FromSqlRaw(sqlQuery, parameters).ToListAsync()).FirstOrDefault();
        //    if (obj.SCode > 0)
        //    {
        //        txtId = Convert.ToString(obj.txtId);
        //        return txtId;
        //    }
        //    else
        //    {
        //        return txtId;
        //    }
        //}
        //public async Task<string> GetTransactionID(string apiName, long? userId)
        //{
        //    string txtId = string.Empty;
        //    object[] parameters = {
        //                            apiName,
        //                            userId,
        //                            DateTime.Now
        //                           };
        //    string sqlQuery = "Call sp_GetTransactionID({0},{1},{2});";
        //    var obj = (await _context.SP_GetTransactionID.FromSqlRaw(sqlQuery, parameters).ToListAsync()).FirstOrDefault();
        //    if (obj.SCode > 0)
        //    {
        //        txtId = Convert.ToString(obj.SCode);
        //        return txtId;
        //    }
        //    else
        //    {
        //        return txtId;
        //    }
        //}
    }
}
