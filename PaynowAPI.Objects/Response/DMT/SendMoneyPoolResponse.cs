using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.DMT
{
    public class SendMoneyPoolItem
    {
        [Key]
        public string pk_pool_id { get; set; }
        public string fk_transaction_id { get; set; }
        public string fk_user_id { get; set; }
        public string beneficiaryid { get; set; }
        public string mobile { get; set; }
        public string dmt_amount { get; set; }
        public string dmt_type { get; set; }
        public string uid { get; set; }
        public string bank_name { get; set; }
        public string dmt_route { get; set; }
        public string dmt_accountno { get; set; }
        public string customer_no { get; set; }
        public string beneficiary_no { get; set; }
        public string beneficiary_name { get; set; }
        public string paynnow_agentid { get; set; }
    }
    public class SendMoneyPoolSPItem
    {
        public string PoolId { get; set; }
        public string BeneficiaryId { get; set; }
        public string MobileNumber { get; set; }
        public string RechargeAmount { get; set; }
        public string TransactionType { get; set; }
        public string LoginID { get; set; }
        public string Customernumber { get; set; }
        public string BeneMobileNumber { get; set; }
        public string BeneficiaryName { get; set; }
        public string UserType { get; set; }
        public string AgentPaynnowId { get; set; }
        public string BankId { get; set; }
        public string BeneAccountNumber { get; set; }
        public string DMTRoute { get; set; }
    }

}
