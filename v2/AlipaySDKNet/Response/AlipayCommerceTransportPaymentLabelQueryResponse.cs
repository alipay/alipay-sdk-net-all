using System;
using System.Xml.Serialization;

namespace Aop.Api.Response
{
    /// <summary>
    /// AlipayCommerceTransportPaymentLabelQueryResponse.
    /// </summary>
    public class AlipayCommerceTransportPaymentLabelQueryResponse : AopResponse
    {
        /// <summary>
        /// 是否命中该标签。true=命中;对 LOW_PAYMENT 即为低支付力人群;false=未命中(含查无标签/空 value/fail-safe 异常兜底)
        /// </summary>
        [XmlElement("is_hit")]
        public bool IsHit { get; set; }
    }
}
