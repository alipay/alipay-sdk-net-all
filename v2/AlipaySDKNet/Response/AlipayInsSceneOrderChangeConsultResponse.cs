using System;
using System.Xml.Serialization;

namespace Aop.Api.Response
{
    /// <summary>
    /// AlipayInsSceneOrderChangeConsultResponse.
    /// </summary>
    public class AlipayInsSceneOrderChangeConsultResponse : AopResponse
    {
        /// <summary>
        /// 收费类型
        /// </summary>
        [XmlElement("charge_type")]
        public string ChargeType { get; set; }

        /// <summary>
        /// 咨询单号
        /// </summary>
        [XmlElement("consult_order_id")]
        public string ConsultOrderId { get; set; }

        /// <summary>
        /// 批改费用（单位：分）
        /// </summary>
        [XmlElement("endorse_price")]
        public long EndorsePrice { get; set; }
    }
}
