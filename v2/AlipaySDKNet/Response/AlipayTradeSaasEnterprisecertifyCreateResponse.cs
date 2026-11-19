using System;
using System.Xml.Serialization;

namespace Aop.Api.Response
{
    /// <summary>
    /// AlipayTradeSaasEnterprisecertifyCreateResponse.
    /// </summary>
    public class AlipayTradeSaasEnterprisecertifyCreateResponse : AopResponse
    {
        /// <summary>
        /// 平台认证单号
        /// </summary>
        [XmlElement("certify_order_no")]
        public string CertifyOrderNo { get; set; }

        /// <summary>
        /// 企业认证页面失效时间
        /// </summary>
        [XmlElement("expire_time")]
        public string ExpireTime { get; set; }

        /// <summary>
        /// 企业认证页面链接
        /// </summary>
        [XmlElement("page_url")]
        public string PageUrl { get; set; }
    }
}
