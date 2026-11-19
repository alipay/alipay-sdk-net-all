using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// DeductionInfoList Data Structure.
    /// </summary>
    [Serializable]
    public class DeductionInfoList : AopObject
    {
        /// <summary>
        /// 是否为本次买单时新购的凭证。
        /// </summary>
        [XmlElement("can_one_time_buy")]
        public bool CanOneTimeBuy { get; set; }

        /// <summary>
        /// 来源代金券商品类型
        /// </summary>
        [XmlElement("item_type")]
        public string ItemType { get; set; }

        /// <summary>
        /// 商家优惠金额。货币单位固定为"CNY"。
        /// </summary>
        [XmlElement("merchant_discount_amount")]
        public string MerchantDiscountAmount { get; set; }

        /// <summary>
        /// 商家减收优惠金额。货币单位固定为"CNY"。
        /// </summary>
        [XmlElement("merchant_no_fund_amount")]
        public string MerchantNoFundAmount { get; set; }

        /// <summary>
        /// 第三方优惠金额。货币单位固定为"CNY"。
        /// </summary>
        [XmlElement("other_discount_amount")]
        public string OtherDiscountAmount { get; set; }

        /// <summary>
        /// 支付宝优惠金额。货币单位固定为"CNY"。
        /// </summary>
        [XmlElement("platform_discount_amount")]
        public string PlatformDiscountAmount { get; set; }

        /// <summary>
        /// 商家实收金额。货币单位固定为"CNY"。
        /// </summary>
        [XmlElement("receipt_amount")]
        public string ReceiptAmount { get; set; }

        /// <summary>
        /// 本次抵扣金额。货币单位固定为"CNY"。
        /// </summary>
        [XmlElement("source_amount")]
        public string SourceAmount { get; set; }

        /// <summary>
        /// 本次使用的来源凭证码
        /// </summary>
        [XmlElement("source_certificate_code")]
        public string SourceCertificateCode { get; set; }

        /// <summary>
        /// 本次使用的来源凭证ID
        /// </summary>
        [XmlElement("source_certificate_id")]
        public string SourceCertificateId { get; set; }

        /// <summary>
        /// 来源订单ID
        /// </summary>
        [XmlElement("source_order_id")]
        public string SourceOrderId { get; set; }

        /// <summary>
        /// 来源代金券售价。货币单位固定为"CNY"。
        /// </summary>
        [XmlElement("source_selling_price")]
        public string SourceSellingPrice { get; set; }

        /// <summary>
        /// 来源代金券商品SKU ID
        /// </summary>
        [XmlElement("source_sku_id")]
        public string SourceSkuId { get; set; }

        /// <summary>
        /// 来源代金券商品名称
        /// </summary>
        [XmlElement("source_sku_name")]
        public string SourceSkuName { get; set; }

        /// <summary>
        /// 用户购买来源代金券的实付金额。货币单位固定为"CNY"。
        /// </summary>
        [XmlElement("source_user_pay_amount")]
        public string SourceUserPayAmount { get; set; }

        /// <summary>
        /// 操作单号
        /// </summary>
        [XmlElement("use_order_no")]
        public string UseOrderNo { get; set; }
    }
}
