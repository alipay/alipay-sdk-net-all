using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// IndustryInvoiceTradeInfo Data Structure.
    /// </summary>
    [Serializable]
    public class IndustryInvoiceTradeInfo : AopObject
    {
        /// <summary>
        /// 交易渠道
        /// </summary>
        [XmlElement("channel_type")]
        public string ChannelType { get; set; }

        /// <summary>
        /// 交易流水号： 销售管理系统或者相关业务系统中的业务订单号，需长期保存用以支持税务事后抽查。支付宝收单交易建议使用账单信息中的商家订单号
        /// </summary>
        [XmlElement("trade_biz_no")]
        public string TradeBizNo { get; set; }

        /// <summary>
        /// 交易（支付）单号： 支付机构的支付流水号，支付宝交易请使用账单详情中的订单号
        /// </summary>
        [XmlElement("trade_no")]
        public string TradeNo { get; set; }

        /// <summary>
        /// 交易产品
        /// </summary>
        [XmlElement("trade_product")]
        public string TradeProduct { get; set; }
    }
}
