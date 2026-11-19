using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// AiPayConsultBizOrderRequest Data Structure.
    /// </summary>
    [Serializable]
    public class AiPayConsultBizOrderRequest : AopObject
    {
        /// <summary>
        /// 商户优惠后的订单金额，元为单位，两位小数
        /// </summary>
        [XmlElement("amount")]
        public string Amount { get; set; }

        /// <summary>
        /// 合作方标识
        /// </summary>
        [XmlElement("partner_id")]
        public string PartnerId { get; set; }

        /// <summary>
        /// 卖方标识
        /// </summary>
        [XmlElement("seller_id")]
        public string SellerId { get; set; }
    }
}
