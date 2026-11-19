using System;
using System.Xml.Serialization;

namespace Aop.Api.Response
{
    /// <summary>
    /// AlipayCommerceCareerOpenbaseEsignConsultResponse.
    /// </summary>
    public class AlipayCommerceCareerOpenbaseEsignConsultResponse : AopResponse
    {
        /// <summary>
        /// 校验是否通过
        /// </summary>
        [XmlElement("check_passed")]
        public bool CheckPassed { get; set; }

        /// <summary>
        /// 支付宝内部核销单据号
        /// </summary>
        [XmlElement("order_no")]
        public string OrderNo { get; set; }

        /// <summary>
        /// 电子签服务商单据号
        /// </summary>
        [XmlElement("out_biz_no")]
        public string OutBizNo { get; set; }

        /// <summary>
        /// 是否通过原因 SUCCESS：成功；SUBSCRIPTION_UNAVAILABLE：订阅不可用 ；FUND_INSUFFICIENT：余额不足
        /// </summary>
        [XmlElement("reason_code")]
        public string ReasonCode { get; set; }
    }
}
