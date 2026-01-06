
using PaynowAPI.Objects.DbModel.SP_Flights;
using PaynowAPI.Objects.Request.DMT;
using PaynowAPI.Objects.Response.DMT;
using PaynowAPI.Objects.Response.PaymentRes;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace PaynowAPI.BusinessService.Interfaces.DMT
{
    public interface IDMT
    {

        Task<IEnumerable<GetBankListDmtItem>> getBankListDmt(GetBankListDmtRequest req, string ip);
        Task<IEnumerable<GetPaynnowBasicAuthSPResponse>> getPaynnowAgentAuth(string userid);
        Task<IEnumerable<GetBeneficiaryListDmtSPResponse>> inesrtDmtBeneficiary(GetBeneficiaryListDmtSPRequest req, string ip);
        Task<IEnumerable<GetBeneficiaryListDmtSPResponse>> paynnowinsertBeneficiary(AddBeneficiaryDmtSPRequest req, PaynnowCreateBeneficiary.Root objBn, string ip);
        Task<IEnumerable<VerifyAccountDmtSPResponse>> verifyBeneficiary(VerifyAccountDmtRequest req, string ip);
        Task<IEnumerable<VerifyAccountDmtSPResponse>> verifyBeneficiaryRefund(VerifyAccountDmtRequest req, string txnId, string response);
        Task<IEnumerable<VerifyAccountDmtSPResponse>> verifyBeneficiaryUpdate(VerifyAccountDmtRequest req, string beneName,string rrn,string txnId);
        Task<IEnumerable<SendMoneyDmtSaveSPResponse>> saveDmtTransaction(SendMoneyDmtRequest req, string challengeType, string ip,string amount2);
        Task<IEnumerable<VerifyAccountDmtSPResponse>> updateDmtTransaction(SendMoney.Data prop);
        Task<IEnumerable<SendMoneyPoolItem>> getPoolTransactions();
        Task<IEnumerable<VerifyAccountDmtSPResponse>> updatePoolTransactions(string poolid,string status);

        Task<IEnumerable<SendMoneyDmtSaveSPResponse>> savePoolDmtTransaction(SendMoneyPoolSPItem req);
        Task<IEnumerable<GetUserActivityLogsResponse.Item>> getAllUserActivityLogs(GetUserActivityLogsRequest req);

        Task<IEnumerable<VerifyAccountDmtSPResponse>> insertHashKey(string req, string userid, string hash, string activity, string ip, string latitude, string longitude, string checksum, string device);
        











    }
}




