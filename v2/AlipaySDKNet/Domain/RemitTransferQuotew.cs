using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// RemitTransferQuotew Data Structure.
    /// </summary>
    [Serializable]
    public class RemitTransferQuotew : AopObject
    {
        /// <summary>
        /// 基础币种
        /// </summary>
        [XmlElement("base_currency")]
        public string BaseCurrency { get; set; }

        /// <summary>
        /// 币种对
        /// </summary>
        [XmlElement("quote_currency_pair")]
        public string QuoteCurrencyPair { get; set; }

        /// <summary>
        /// 汇率过期时间
        /// </summary>
        [XmlElement("quote_expiry_time")]
        public string QuoteExpiryTime { get; set; }

        /// <summary>
        /// 汇率ID
        /// </summary>
        [XmlElement("quote_id")]
        public string QuoteId { get; set; }

        /// <summary>
        /// 汇率价格，单位为每单位基础币种对应的报价币种金额
        /// </summary>
        [XmlElement("quote_price")]
        public string QuotePrice { get; set; }

        /// <summary>
        /// 汇率生生效的起始时间
        /// </summary>
        [XmlElement("quote_start_time")]
        public string QuoteStartTime { get; set; }

        /// <summary>
        /// 单位
        /// </summary>
        [XmlElement("quote_unit")]
        public string QuoteUnit { get; set; }
    }
}
