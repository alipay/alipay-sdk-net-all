using System;
using System.Xml.Serialization;

namespace Aop.Api.Response
{
    /// <summary>
    /// AlipayCommerceCareerJobinterviewAuthResponse.
    /// </summary>
    public class AlipayCommerceCareerJobinterviewAuthResponse : AopResponse
    {
        /// <summary>
        /// 面试报告访问凭证
        /// </summary>
        [XmlElement("ctoken")]
        public string Ctoken { get; set; }

        /// <summary>
        /// 凭证到期时间
        /// </summary>
        [XmlElement("expire_time")]
        public string ExpireTime { get; set; }
    }
}
