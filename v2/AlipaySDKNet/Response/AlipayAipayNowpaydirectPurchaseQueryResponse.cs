using System;
using System.Xml.Serialization;

namespace Aop.Api.Response
{
    /// <summary>
    /// AlipayAipayNowpaydirectPurchaseQueryResponse.
    /// </summary>
    public class AlipayAipayNowpaydirectPurchaseQueryResponse : AopResponse
    {
        /// <summary>
        /// 购买结果
        /// </summary>
        [XmlElement("purchase_status")]
        public string PurchaseStatus { get; set; }

        /// <summary>
        /// 支付宝订单号
        /// </summary>
        [XmlElement("trade_no")]
        public string TradeNo { get; set; }
    }
}
