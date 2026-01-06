using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using PaynowAPI.BusinessService.Interfaces.DMT;
using PaynowAPI.DataAccess.DAL;
using PaynowAPI.Objects.Model;
using PaynowAPI.Objects.Request.DMT;
using PaynowAPI.Objects.Response.DMT;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace PaynowAPI.BusinessService.Services.DMT
{
    public class DMTServices : IDMT
    {
        public PaynowAPIDbContext _context { get; }
        private readonly IOptions<ConfigKeys> _configKeys;
        public DMTServices(PaynowAPIDbContext context, IOptions<ConfigKeys> configKeys)
        {
            this._context = context;
            this._configKeys = configKeys;
        }


        public async Task<IEnumerable<GetBankListDmtItem>> getBankListDmt(GetBankListDmtRequest req , string ip)
        {
            // _userid VARCHAR(50),_txnType VARCHAR(100) , _txnAmount VARCHAR(100) , 
            // _refId VARCHAR(100),_response TEXT
            object[] parameters = { req.userid, req.device, req.latitude, req.longitude, ip };
            string sqlQuery = "Call sp_r_dmt_get_bank_list({0},{1},{2},{3},{4});";
            return (await _context.sp_r_dmt_get_bank_list.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<GetPaynnowBasicAuthSPResponse>> getPaynnowAgentAuth(string userid)
        {
            // _userid VARCHAR(50),_txnType VARCHAR(100) , _txnAmount VARCHAR(100) , 
            // _refId VARCHAR(100),_response TEXT
            object[] parameters = { userid };
            string sqlQuery = "Call sp_r_get_paynnow_basic_auth({0});";
            return (await _context.sp_r_get_paynnow_basic_auth.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<GetBeneficiaryListDmtSPResponse>> inesrtDmtBeneficiary(GetBeneficiaryListDmtSPRequest req , string ip)
        {
    
            object[] parameters = { req.unidueId,req.userid, req.remitterNo , req.bnName,req.bnMobile , req.bnIfsc,req.bnAccNo , req.bnBankid , req.BeneficiaryId , req.ifscType , ip  };
            string sqlQuery = "Call sp_r_insert_dmt_beneficiary({0},{1},{2},{3},{4},{5},{6},{7},{8},{9},{10});";
            return (await _context.sp_r_insert_dmt_beneficiary.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }


        public async Task<IEnumerable<GetBeneficiaryListDmtSPResponse>> paynnowinsertBeneficiary(AddBeneficiaryDmtSPRequest req, PaynnowCreateBeneficiary.Root objBn , string ip)
        {

            object[] parameters = { req.unidueId, req.userid, objBn.data.customerMob, req.bnName, req.bnMobile, req.bnIfsc, req.bnAccNo, req.bnBankid, objBn.data.beneAccountNo, "0", ip };
            string sqlQuery = "Call sp_r_insert_dmt_beneficiary_single({0},{1},{2},{3},{4},{5},{6},{7},{8},{9},{10});";
            return (await _context.sp_r_insert_dmt_beneficiary_single.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        /*
         * public Property verifyMultyDetail(Property prop)
        {
            try
            {
                //_userid VARCHAR(50),_accono VARCHAR(80),_ifsc VARCHAR(50),_bankid
                prop.Query = "bankit_insert_verify_new";
                MySqlParameter[] para = new MySqlParameter[5];
                para[0] = new MySqlParameter("_userid", prop.LoginID);
                para[1] = new MySqlParameter("_accono", prop.BeneAccountNumber);
                para[2] = new MySqlParameter("_ifsc", prop.BankIFSC);
                para[3] = new MySqlParameter("_bankid", prop.BankId);
                para[4] = new MySqlParameter("_remitterno", prop.RechargeID);
                //LogWrite(" CALL bankit_insert_verify('" + prop.LoginID + "','" + prop.BeneAccountNumber + "','" + prop.BankIFSC + "' ,'" + prop.BankId + "','" + "','" + prop.RechargeID + "')", "_DATALAYER");
                prop.Result = Convert.ToString(DataLayer.ExecuteScalar(ConfigurationManager.ConnectionStrings["myDB"].ToString(), CommandType.StoredProcedure, prop.Query, para));
                //LogWrite("DBRESPONSE " + prop.Result, "_DATALAYER");
            }
            catch (Exception ex)
            {
                prop.Result = "2"; prop.CodeError = ex.ToString(); LogWrite(" VERIFY ERROR " + prop.CodeError, objSv.LogError);
            }
            return prop;
        }
        */

        public async Task<IEnumerable<VerifyAccountDmtSPResponse>> verifyBeneficiary(VerifyAccountDmtRequest req , string ip)
        {

            // _userid VARCHAR(50),_accono VARCHAR(80),_ifsc VARCHAR(50),_bankid VARCHAR(20),_remitterno VARCHAR(15) , 
            // _ip VARCHAR(20),_latitude VARCHAR(15),_longitude VARCHAR(15)

            object[] parameters = { req.userid, req.accountno, req.ifsc, req.ifsc, req.remitterNumber, ip, req.latitude, req.longitude };
            string sqlQuery = "Call sp_r_verify_dmt_beneficiary({0},{1},{2},{3},{4},{5},{6},{7});";
            return (await _context.sp_r_verify_dmt_beneficiary.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        /*
         * 
         *  public Property verifyDetailRefund(Property prop)
        {
            try
            {
                //_userid VARCHAR(50),_accono VARCHAR(80),_ifsc VARCHAR(50),_bankid
                prop.Query = "dmt_refund_verify";
                MySqlParameter[] para = new MySqlParameter[4];
                para[0] = new MySqlParameter("_userid", prop.LoginID);
                para[1] = new MySqlParameter("_accono", prop.BeneAccountNumber);
                para[2] = new MySqlParameter("_transid", prop.TransactionId);
                para[3] = new MySqlParameter("_finalMessage", prop.FinalResponse);
                prop.Result = Convert.ToString(DataLayer.ExecuteScalar(ConfigurationManager.ConnectionStrings["myDB"].ToString(), CommandType.StoredProcedure, prop.Query, para));
            }
            catch (Exception ex)
            {
                prop.Result = "2"; prop.CodeError = ex.ToString(); LogWrite(prop.CodeError, objSv.LogError);
            }
            return prop;
        }

        */

        public async Task<IEnumerable<VerifyAccountDmtSPResponse>> verifyBeneficiaryRefund(VerifyAccountDmtRequest req, string txnId, string response)
        {

            // _userid VARCHAR(50),_accono VARCHAR(80),_ifsc VARCHAR(50),_bankid VARCHAR(20),_remitterno VARCHAR(15) , 
            // _ip VARCHAR(20),_latitude VARCHAR(15),_longitude VARCHAR(15)

            object[] parameters = { req.userid, req.accountno, txnId , response};
            string sqlQuery = "Call sp_r_verify_dmt_beneficiary_refund({0},{1},{2},{3});";
            return (await _context.sp_r_verify_dmt_beneficiary_refund.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        /*
         * public Property updateAccounHolderName(Property prop)
        {
            try
            {
                //_userid VARCHAR(50),_accono VARCHAR(80),_ifsc VARCHAR(50),_bankid
                prop.Query = "paytm_update_verify_status";
                MySqlParameter[] para = new MySqlParameter[2];
                para[0] = new MySqlParameter("_bene_name", prop.BeneficiaryName);
                para[1] = new MySqlParameter("_accono", prop.BeneAccountNumber);
                LogWrite("call paytm_update_verify_status ('" + prop.BeneficiaryName + "','" + prop.BeneAccountNumber + "')", objSv.LogError);
                prop.Result = Convert.ToString(DataLayer.ExecuteScalar(ConfigurationManager.ConnectionStrings["myDB"].ToString(), CommandType.StoredProcedure, prop.Query, para));
                LogWrite("call Success paytm_update_verify_status ('" + prop.BeneficiaryName + "','" + prop.BeneAccountNumber + "'", objSv.LogError);

            }
            catch (Exception ex)
            {
                //prop.Result = "2";//
                prop.CodeError = ex.ToString(); LogWrite(prop.CodeError, objSv.LogError);
            }
            return prop;
        }

        */

        public async Task<IEnumerable<VerifyAccountDmtSPResponse>> verifyBeneficiaryUpdate(VerifyAccountDmtRequest req, string beneName,string rrn,string txnId)
        {

            // _bene_name VARCHAR(200),_accono VARCHAR(200)

            object[] parameters = { beneName , req.accountno , rrn, txnId };
            string sqlQuery = "Call sp_r_verify_dmt_beneficiary_update({0},{1},{2},{3});";
            return (await _context.sp_r_verify_dmt_beneficiary_update.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        /*
         * 
         *     public RechargeResponse Bumppysendmoney(Property objProp)
    {
        RechargeResponse objRecharge = new RechargeResponse();
        try
        {
            DataTable dtTable = new DataTable();
            LogWrite("DLRecharge Enter", "_Recharge_Update_Log");
            objProp.ServiceType = "DMT";
            objProp.Query = "Bumppy_api_dmt_main_new";
            LogWrite("DLRecharge Bankit " + objProp.Query + "|" + objProp.LoginID, "_Recharge_Update_Log");
            MySqlParameter[] para = new MySqlParameter[15];
            para[0] = new MySqlParameter("_userid", objProp.LoginID);
            para[1] = new MySqlParameter("_provider", objProp.BankName);
            para[2] = new MySqlParameter("_amount", objProp.RechargeAmount);
            para[3] = new MySqlParameter("_service", objProp.ServiceType);
            para[4] = new MySqlParameter("_ttype", objProp.ChallengeType);
            para[5] = new MySqlParameter("_mobileno", objProp.MobileNumber);
            para[6] = new MySqlParameter("_ipaddress", ConfigurationManager.AppSettings["WHITELISTIP"]);
            para[7] = new MySqlParameter("_rechType", objProp.UserType);
            para[8] = new MySqlParameter("_dmttype", objProp.DMTRoute);
            para[9] = new MySqlParameter("_tpin", objProp.Tpin);
            para[10] = new MySqlParameter("_beneId", objProp.BeneficiaryId);
            para[11] = new MySqlParameter("_benfaccountno", objProp.BeneAccountNumber);
            para[12] = new MySqlParameter("_benfno", objProp.BeneMobileNumber);
            para[13] = new MySqlParameter("_benfname", objProp.BeneficiaryName);
            para[14] = new MySqlParameter("_device", objProp.DeviceName);


            objProp.DataReader = DataLayer.ExecuteReader(ConfigurationManager.ConnectionStrings["myDB"].ToString(), CommandType.StoredProcedure, objProp.Query, para);
            if (objProp.DataReader.HasRows)
            {
                while (objProp.DataReader.Read())
                {
                    objRecharge.Id = Convert.ToString(objProp.DataReader["id"]);
                    objRecharge.Result = Convert.ToString(objProp.DataReader["result"]);
                }
                objProp.DataReader.Close();
                LogWrite("DLRecharge IN Pipe reader - " + objRecharge.Id, "_Recharge_Update_Log");
            }
            if (objRecharge.Id.Contains("|"))
            {
                objRecharge.TransactionId = objRecharge.Id.Split('|')[1].ToString();
            }
            LogWrite("DLRecharge EXIT - " + objRecharge.Result, "_Recharge_Update_Log");

        }
        catch (Exception ex)
        {
            // objProp.DataReader.Close();
            objProp.Result = "2"; objProp.CodeError = ex.ToString(); LogWrite(objProp.CodeError, "_Recharge_Update_Log");
        }
        return objRecharge;
    }

        */

        public async Task<IEnumerable<SendMoneyDmtSaveSPResponse>> saveDmtTransaction(SendMoneyDmtRequest req, string challengeType, string ip,string amount2)
        {

            /*
             *  para[0] = new MySqlParameter("_userid", objProp.LoginID);
            para[1] = new MySqlParameter("_provider", objProp.BankName);
            para[2] = new MySqlParameter("_amount", objProp.RechargeAmount);
            para[3] = new MySqlParameter("_service", objProp.ServiceType);
            para[4] = new MySqlParameter("_ttype", objProp.ChallengeType);
            para[5] = new MySqlParameter("_mobileno", objProp.MobileNumber);
            para[6] = new MySqlParameter("_ipaddress", ConfigurationManager.AppSettings["WHITELISTIP"]);
            para[7] = new MySqlParameter("_rechType", objProp.UserType);
            para[8] = new MySqlParameter("_dmttype", objProp.DMTRoute);
            para[9] = new MySqlParameter("_tpin", objProp.Tpin);
            para[10] = new MySqlParameter("_beneId", objProp.BeneficiaryId);
            para[11] = new MySqlParameter("_benfaccountno", objProp.BeneAccountNumber);
            para[12] = new MySqlParameter("_benfno", objProp.BeneMobileNumber);
            para[13] = new MySqlParameter("_benfname", objProp.BeneficiaryName);
            para[14] = new MySqlParameter("_device", objProp.DeviceName);
            */

            /*
                              * objProp.BeneficiaryId = objProp.SplitValueEncode[1].Split('=')[1].ToString().Trim();
                                 objProp.MobileNumber = objProp.SplitValueEncode[14].Split('=')[1].ToString().Trim();
                                 objProp.RechargeAmount = objProp.SplitValueEncode[3].Split('=')[1].ToString().Trim();
                                 objProp.TransactionType = objProp.SplitValueEncode[4].Split('=')[1].ToString().Trim().ToUpper();
                                 objProp.LoginID = objProp.SplitValueEncode[5].Split('=')[1].ToString().Trim();
                                 objProp.UserType = objProp.SplitValueEncode[6].Split('=')[1].ToString().Trim();
                                 objProp.BankId = objProp.SplitValueEncode[7].Split('=')[1].ToString().Trim();
                                 objProp.Tpin = objProp.SplitValueEncode[8].Split('=')[1].ToString().Trim();
                                 // string Route = objProp.SplitValueEncode[9].Split('=')[1].ToString().Trim() == "" ? "1" : "0";
                                 objProp.DMTRoute = Convert.ToInt16(objProp.SplitValueEncode[9].Split('=')[1].ToString().Trim());
                                 objProp.BeneAccountNumber = objProp.SplitValueEncode[10].Split('=')[1].ToString().Trim();
                                 objProp.BeneficiaryName = objProp.SplitValueEncode[13].Split('=')[1].ToString().Trim();
                                 objProp.Customernumber = objProp.SplitValueEncode[2].Split('=')[1].ToString().Trim();

                                 objProp.BeneMobileNumber = objProp.SplitValueEncode[2].Split('=')[1].ToString().Trim();

                             */

            object[] parameters = { req.userid, req.ifsc, amount2, "DMT", challengeType, req.remitterNumber, "35.200.161.138", req.device, "DMT", 
                req.tpin, req.accountno , req.accountno , req.beneMobile , req.beneName , req.device , ip, req.latitude , req.longitude  };
            string sqlQuery = "Call sp_r_save_main_dmt_txn({0},{1},{2},{3},{4},{5},{6},{7},{8},{9},{10},{11},{12},{13},{14},{15},{16},{17});";
            return (await _context.sp_r_save_main_dmt_txn.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        /*
         * public Property rnfiInsertTransaction(SendMoney.Data prop)
    {
        Property objProp = new Property();
        try
        {


            objProp.Query = "dmt_insert_transaction";
            MySqlParameter[] para = new MySqlParameter[22];
            para[0] = new MySqlParameter("_trans_id", prop.tid);
            para[1] = new MySqlParameter("_recipient_id", prop.recipient_id);
            para[2] = new MySqlParameter("_customer_id", prop.customer_id);
            para[3] = new MySqlParameter("_amount", prop.amount);
            para[4] = new MySqlParameter("_fee", prop.fee);
            para[5] = new MySqlParameter("_tax", "0");//prop.service_tax == 
            para[6] = new MySqlParameter("_status", prop.tx_status);
            para[7] = new MySqlParameter("_trans_desc", prop.txstatus_desc);
            para[8] = new MySqlParameter("_cliend_id", prop.client_ref_id);
            para[9] = new MySqlParameter("_response", prop.eko_response);
            para[10] = new MySqlParameter("_totalamt", prop.amount);//prop.collectable_amount
            para[11] = new MySqlParameter("_remitter_number", prop.utility_acc_no);
            para[12] = new MySqlParameter("_remitter_name", prop.sender_name);
            para[13] = new MySqlParameter("_client_name", prop.recipient_name);
            para[14] = new MySqlParameter("_client_number", prop.account);
            para[15] = new MySqlParameter("_api_balance", prop.balance);
            para[16] = new MySqlParameter("_trans_bank", prop.bank);
            para[17] = new MySqlParameter("_remitter_limit", prop.remaining_limit_before_pan_required);
            para[18] = new MySqlParameter("_trans_type", prop.channel);
            para[19] = new MySqlParameter("_trans_channel", prop.channel_desc);
            para[20] = new MySqlParameter("_bank_ref_id", prop.bank_ref_num);
            para[21] = new MySqlParameter("_ekoResponse", prop.mdr);
            objProp.Result = Convert.ToString(DataLayer.ExecuteScalar(ConfigurationManager.ConnectionStrings["myDB"].ToString(), CommandType.StoredProcedure, objProp.Query, para));
            LogWrite("CALL dmt_insert_transaction ('" + prop.tid + "','" + prop.recipient_id + "','" + prop.customer_id + "','" + prop.amount + "','" + prop.fee + "','" + prop.service_tax + "'" +
               "'" + prop.tx_status + "','" + prop.txstatus_desc + "','" + prop.client_ref_id + "','" + prop.eko_response + "'" +
               ",'" + prop.collectable_amount + "','" + prop.utility_acc_no + "','" + prop.sender_name + "','" + prop.recipient_name + "','" + prop.account + "'" +
               ",'" + prop.balance + "','" + prop.bank + "','" + prop.remaining_limit_before_pan_required + "','" + prop.channel + "','" + prop.channel_desc + "','" + prop.bank_ref_num + "','" + prop.mdr + "')" + prop.tid, "_UVA");

        }
        catch (Exception ex)
        {
            objProp.Result = "2"; objProp.CodeError = ex.ToString(); LogWrite(objProp.CodeError, objSv.LogError);
        }
        return objProp;
    }
        */

        public async Task<IEnumerable<VerifyAccountDmtSPResponse>> updateDmtTransaction(SendMoney.Data prop)
        {

            /*
             * objProp.Query = "dmt_insert_transaction";
            MySqlParameter[] para = new MySqlParameter[22];
            para[0] = new MySqlParameter("_trans_id", prop.tid);
            para[1] = new MySqlParameter("_recipient_id", prop.recipient_id);
            para[2] = new MySqlParameter("_customer_id", prop.customer_id);
            para[3] = new MySqlParameter("_amount", prop.amount);
            para[4] = new MySqlParameter("_fee", prop.fee);
            para[5] = new MySqlParameter("_tax", "0");//prop.service_tax == 
            para[6] = new MySqlParameter("_status", prop.tx_status);
            para[7] = new MySqlParameter("_trans_desc", prop.txstatus_desc);
            para[8] = new MySqlParameter("_cliend_id", prop.client_ref_id);
            para[9] = new MySqlParameter("_response", prop.eko_response);
            para[10] = new MySqlParameter("_totalamt", prop.amount);//prop.collectable_amount
            para[11] = new MySqlParameter("_remitter_number", prop.utility_acc_no);
            para[12] = new MySqlParameter("_remitter_name", prop.sender_name);
            para[13] = new MySqlParameter("_client_name", prop.recipient_name);
            para[14] = new MySqlParameter("_client_number", prop.account);
            para[15] = new MySqlParameter("_api_balance", prop.balance);
            para[16] = new MySqlParameter("_trans_bank", prop.bank);
            para[17] = new MySqlParameter("_remitter_limit", prop.remaining_limit_before_pan_required);
            para[18] = new MySqlParameter("_trans_type", prop.channel);
            para[19] = new MySqlParameter("_trans_channel", prop.channel_desc);
            para[20] = new MySqlParameter("_bank_ref_id", prop.bank_ref_num);
            para[21] = new MySqlParameter("_ekoResponse", prop.mdr);
            */

           // object[] parameters = { req.userid, req.ifsc, req.amount, "DMT", challengeType, req.remitterNumber, "35.200.161.138", req.device, "DMT",
           //     req.tpin, req.accountno , req.accountno , req.beneMobile , req.beneName , req.device , ip, req.latitude , req.longitude  };

            object[] parameters = {
                            prop.tid,
                            prop.recipient_id,
                            prop.customer_id,
                            prop.amount,
                            prop.fee,
                            "0", // Assuming this is supposed to be a string as per your comment
                            prop.tx_status,
                            prop.txstatus_desc,
                            prop.client_ref_id,
                            prop.eko_response,
                            prop.amount, // or prop.collectable_amount, if needed
                            prop.utility_acc_no,
                            prop.sender_name,
                            prop.recipient_name,
                            prop.account,
                            prop.balance,
                            prop.bank,
                            prop.remaining_limit_before_pan_required,
                            prop.channel,
                            prop.channel_desc,
                            prop.bank_ref_num,
                            prop.mdr
};

            string sqlQuery = "Call sp_r_dmt_insert_transaction({0},{1},{2},{3},{4},{5},{6},{7},{8},{9},{10},{11},{12},{13},{14},{15},{16},{17},{18},{19},{20},{21});";
            return (await _context.sp_r_dmt_insert_transaction.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<SendMoneyPoolItem>> getPoolTransactions()
        {

            object[] parameters = { };
            string sqlQuery = "Call sp_r_get_pending_pool_txn();";
            return (await _context.sp_r_get_pending_pool_txn.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<VerifyAccountDmtSPResponse>> updatePoolTransactions(string poolid,string status)
        {

            object[] parameters = { poolid ,status };
            string sqlQuery = "Call sp_r_update_pool_txn({0},{1});";
            return (await _context.sp_r_update_pool_txn.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        /*
         *  public RechargeResponse dmtMultiRechargePool(Property objProp)
    {
        RechargeResponse objRecharge = new RechargeResponse();
        try
        {
            DataTable dtTable = new DataTable();
            LogWrite("DLRecharge Enter:HHH " + objProp.BeneficiaryId, "_POOL");
            objProp.ServiceType = "DMT";
            objProp.Query = "bankit_api_dmt_pool";

            string ipadd = ConfigurationManager.AppSettings["WHITELISTIP"];

            //objProp.Query = "sp_api_dmt_rbi_rules";
          
            LogWrite("CALL bankit_api_dmt_pool ('" + objProp.LoginID + "','" + objProp.BankName + "','"+ objProp.RechargeAmount + "','" 
                + objProp.ServiceType + "'," + objProp.ChallengeType + "','" + objProp.MobileNumber + "','" + ipadd  + "','" + objProp.UserType + "','" + objProp.Tpin + "','" + objProp.BeneficiaryId+"');", "_POOL");
            objProp.DataReader = DataLayer.ExecuteReader(ConfigurationManager.ConnectionStrings["myDB"].ToString(), CommandType.StoredProcedure, objProp.Query, para);
            if (objProp.DataReader.HasRows)
            {
                while (objProp.DataReader.Read())
                {
                    objRecharge.Id = Convert.ToString(objProp.DataReader["id"]);
                    objRecharge.Result = Convert.ToString(objProp.DataReader["result"]);
                }
                objProp.DataReader.Close();
                LogWrite("DLRecharge IN Pipe reader - " + objRecharge.Id + " | Result "+ objRecharge.Result, "_POOL");
            }
             
            LogWrite("DLRecharge EXIT - " + objRecharge.Result, "_POOL");

        }
        catch (Exception ex)
        {
            // objProp.DataReader.Close();
            objProp.Result = "2"; objProp.CodeError = ex.ToString(); LogWrite(objProp.CodeError, "_POOL");
        }
        return objRecharge;
    }

        */

        public async Task<IEnumerable<SendMoneyDmtSaveSPResponse>> savePoolDmtTransaction(SendMoneyPoolSPItem objProp)
        {

            /*
              MySqlParameter[] para = new MySqlParameter[11];
                para[0] = new MySqlParameter("_userid", objProp.LoginID);
                para[1] = new MySqlParameter("_provider", objProp.BankName);
                para[2] = new MySqlParameter("_amount", objProp.RechargeAmount);
                para[3] = new MySqlParameter("_service", objProp.ServiceType);
                para[4] = new MySqlParameter("_ttype", objProp.ChallengeType);
                para[5] = new MySqlParameter("_mobileno", objProp.MobileNumber);
                para[6] = new MySqlParameter("_ipaddress", ConfigurationManager.AppSettings["WHITELISTIP"]);
                para[7] = new MySqlParameter("_rechType", objProp.UserType);
                para[8] = new MySqlParameter("_dmttype", objProp.DMTRoute);
                para[9] = new MySqlParameter("_tpin", objProp.Tpin);
                para[10] = new MySqlParameter("_beneId", objProp.BeneficiaryId);

            */

            object[] parameters = { objProp.LoginID , objProp.BankId , objProp.RechargeAmount, objProp.UserType, "2", objProp.MobileNumber , "35.200.161.138",
            objProp.UserType , objProp.DMTRoute , "", objProp.BeneficiaryId };
            string sqlQuery = "Call sp_r_save_dmt_pool_txnt({0},{1},{2},{3},{4},{5},{6},{7},{8},{9},{10});";
            return (await _context.sp_r_save_dmt_pool_txnt.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        /*
         *     public Property updatePoolUsers(Property prop)
    {
        try
        {
            prop.Query = "SELECT pool_status FROM `aks_pool_status` LIMIT 1";
            prop.State = Convert.ToString(DataLayer.ExecuteScalar(ConfigurationManager.ConnectionStrings["myDB"].ToString(), CommandType.Text, prop.Query));
            if (prop.State == "1")
            {
                prop.Query = "UPDATE aks_money_transfer_pool set dmt_status='Y' WHERE  pk_pool_id='" + prop.PoolId + "'";
                prop.CountInstalls = DataLayer.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["myDB"].ToString(), CommandType.Text, prop.Query);
            }
        }
        catch (Exception ex)
        {
            prop.Result = "2"; prop.CodeError = "MAHA ERROR - " + ex.ToString(); LogWrite(prop.CodeError, objSv.LogError);
        }
        return prop;
    }

        */

        public async Task<IEnumerable<VerifyAccountDmtSPResponse>> insertHashKey(string req , string userid, string hash,string activity , string ip , string latitude , string longitude , string checksum, string device)
        {

            // `sp_r_insert_hashkey`(_userid VARCHAR(2000),_hashkey VARCHAR(2000),_request TEXT,_activity VARCHAR(200),
            // _ip VARCHAR(20) , _latitude VARCHAR(200),_longitude VARCHAR(200),_device VARCHAR(200) , _requestChecksum VARCHAR(2000) )

            object[] parameters = { userid, hash , req  , activity , ip , latitude , longitude , device , checksum};
            string sqlQuery = "Call sp_r_insert_hashkey({0},{1},{2},{3},{4},{5},{6},{7},{8});";
            return (await _context.sp_r_insert_hashkey.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<GetUserActivityLogsResponse.Item>> getAllUserActivityLogs(GetUserActivityLogsRequest req)
        {

            // _adminid VARCHAR(20),_userid VARCHAR(20), _fromdate VARCHAR(20) ,_todate VARCHAR(20)

            object[] parameters = { req.adminid, req.userid, req.fromdate, req.todate };
            string sqlQuery = "Call sp_r_get_user_activity_logs({0},{1},{2},{3});";
            return (await _context.sp_r_get_user_activity_logs.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }




    }
}








