using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Request.Meta
{
    public class ReviewOrderMetaFlow
    {
        public string messaging_product { get; set; }
        public string recipient_type { get; set; }
        public string to { get; set; }
        public string type { get; set; }
        public ReviewOrderMetaFlowInteractive interactive { get; set; }
    }
    public class ReviewOrderMetaFlowAction
    {
        public string name { get; set; }
        public ReviewOrderMetaFlowParameters parameters { get; set; }
    }

    public class ReviewOrderMetaFlowAmount
    {
        public string value { get; set; }
        public int offset { get; set; }
    }

    public class ReviewOrderMetaFlowBody
    {
        public string text { get; set; }
    }

    public class ReviewOrderMetaFlowDiscount
    {
        public int value { get; set; }
        public int offset { get; set; }
        public string description { get; set; }
        public string discount_program_name { get; set; }
    }

    public class ReviewOrderMetaFlowHeader
    {
        public string type { get; set; }
        public ReviewOrderMetaFlowImage image { get; set; }
    }

    public class ReviewOrderMetaFlowImage
    {
        public string link { get; set; }
    }

    public class ReviewOrderMetaFlowInteractive
    {
        public string type { get; set; }
        public ReviewOrderMetaFlowHeader header { get; set; }
        public ReviewOrderMetaFlowBody body { get; set; }
        public ReviewOrderMetaFlowAction action { get; set; }
    }

    public class ReviewOrderMetaFlowItem
    {
        public string retailer_id { get; set; }
        public string name { get; set; }
        public ReviewOrderMetaFlowAmount amount { get; set; }
        public ReviewOrderMetaFlowSaleAmount sale_amount { get; set; }
        public string quantity { get; set; }
    }

    public class ReviewOrderMetaFlowOrder
    {
        public string status { get; set; }
        public List<ReviewOrderMetaFlowItem> items { get; set; }
        public ReviewOrderMetaFlowSubtotal subtotal { get; set; }
        public ReviewOrderMetaFlowTax tax { get; set; }
        public ReviewOrderMetaFlowShipping shipping { get; set; }
        public ReviewOrderMetaFlowDiscount discount { get; set; }
    }

    public class ReviewOrderMetaFlowParameters
    {
        public string reference_id { get; set; }
        public string type { get; set; }
        public string payment_type { get; set; }
        public List<ReviewOrderMetaFlowPaymentSetting> payment_settings { get; set; }
        public string currency { get; set; }
        public ReviewOrderMetaFlowTotalAmount total_amount { get; set; }
        public ReviewOrderMetaFlowOrder order { get; set; }
    }

    public class ReviewOrderMetaFlowPaymentLink
    {
        public string uri { get; set; }
    }

    public class ReviewOrderMetaFlowPaymentSetting
    {
        public string type { get; set; }
        public ReviewOrderMetaFlowPaymentLink payment_link { get; set; }
    }

    public class ReviewOrderMetaFlowSaleAmount
    {
        public string value { get; set; }
        public int offset { get; set; }
    }

    public class ReviewOrderMetaFlowShipping
    {
        public string value { get; set; }
        public int offset { get; set; }
        public string description { get; set; }
    }

    public class ReviewOrderMetaFlowSubtotal
    {
        public string value { get; set; }
        public int offset { get; set; }
    }

    public class ReviewOrderMetaFlowTax
    {
        public string value { get; set; }
        public int offset { get; set; }
        public string description { get; set; }
    }

    public class ReviewOrderMetaFlowTotalAmount
    {
        public string value { get; set; }
        public int offset { get; set; }
    }
}
