using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Request.Transactions
{
    public class PaypalWebhookV1Request
    {
        public string id { get; set; }
        public string create_time { get; set; }
        public string resource_type { get; set; }
        public string event_type { get; set; }
        public string summary { get; set; }
        public PaypalWebhookV1Resource resource { get; set; }
        public List<PaypalWebhookV1Link> links { get; set; }
        public string event_version { get; set; }
        public string resource_version { get; set; }
    }
    public class PaypalWebhookV1Amount
    {
        public string currency_code { get; set; }
        public string value { get; set; }
    }

    public class PaypalWebhookV1GrossAmount
    {
        public string currency_code { get; set; }
        public string value { get; set; }
    }

    public class PaypalWebhookV1Link
    {
        public string href { get; set; }
        public string rel { get; set; }
        public string method { get; set; }
        public string encType { get; set; }
    }

    public class PaypalWebhookV1NetAmount
{
        public string currency_code { get; set; }
        public string value { get; set; }
    }

    public class PaypalWebhookV1Payee
{
        public string merchant_id { get; set; }
    }

    public class PaypalWebhookV1PaypalFee
{
        public string currency_code { get; set; }
        public string value { get; set; }
    }

    public class PaypalWebhookV1PlatformFee
{
        public PaypalWebhookV1Amount amount { get; set; }
        public PaypalWebhookV1Payee payee { get; set; }
    }

    public class PaypalWebhookV1RelatedIds
{
        public string order_id { get; set; }
    }

    public class PaypalWebhookV1Resource
{
        public string disbursement_mode { get; set; }
        public PaypalWebhookV1Amount amount { get; set; }
        public SellerProtection seller_protection { get; set; }
        public DateTime create_time { get; set; }
        public string custom_id { get; set; }
        public SupplementaryData supplementary_data { get; set; }
        public DateTime update_time { get; set; }
        public bool final_capture { get; set; }
        public SellerReceivableBreakdown seller_receivable_breakdown { get; set; }
        public string invoice_id { get; set; }
        public List<PaypalWebhookV1Link> links { get; set; }
        public string id { get; set; }
        public string status { get; set; }
    }



    public class SellerProtection
    {
        public string status { get; set; }
        public List<string> dispute_categories { get; set; }
    }

    public class SellerReceivableBreakdown
    {
        public PaypalWebhookV1GrossAmount gross_amount { get; set; }
        public PaypalWebhookV1PaypalFee paypal_fee { get; set; }
        public List<PaypalWebhookV1PlatformFee> platform_fees { get; set; }
        public PaypalWebhookV1NetAmount net_amount { get; set; }
    }

    public class SupplementaryData
    {
        public PaypalWebhookV1RelatedIds related_ids { get; set; }
    }
}
