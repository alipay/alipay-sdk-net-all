using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// AlipayCommerceTransportPaymentLabelQueryModel Data Structure.
    /// </summary>
    [Serializable]
    public class AlipayCommerceTransportPaymentLabelQueryModel : AopObject
    {
        /// <summary>
        /// 标签类型枚举,本期固定 LOW_PAYMENT(低支付力人群)
        /// </summary>
        [XmlElement("label_type")]
        public string LabelType { get; set; }

        /// <summary>
        /// 目标支付宝用户 UID(2088 开头),商户发起查询的目标用户;需多用户时由调用方循环调用
        /// </summary>
        [XmlElement("target_uid")]
        public string TargetUid { get; set; }
    }
}
