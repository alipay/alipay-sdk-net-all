using System;
using System.Xml.Serialization;

namespace Aop.Api.Response
{
    /// <summary>
    /// AlipayAipayDelegationPaytokenApplyResponse.
    /// </summary>
    public class AlipayAipayDelegationPaytokenApplyResponse : AopResponse
    {
        /// <summary>
        /// 委托支付token，用于推进支付
        /// </summary>
        [XmlElement("pay_token")]
        public string PayToken { get; set; }

        /// <summary>
        /// 有效截止时间
        /// </summary>
        [XmlElement("valid_end_time")]
        public string ValidEndTime { get; set; }
    }
}
