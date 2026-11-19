using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// ScanTradeItem Data Structure.
    /// </summary>
    [Serializable]
    public class ScanTradeItem : AopObject
    {
        /// <summary>
        /// IOT加密信息
        /// </summary>
        [XmlElement("encrypt_info")]
        public string EncryptInfo { get; set; }

        /// <summary>
        /// 支付宝扫码交易订单号
        /// </summary>
        [XmlElement("trade_no")]
        public string TradeNo { get; set; }
    }
}
