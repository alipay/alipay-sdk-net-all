using System;
using System.Xml.Serialization;

namespace Aop.Api.Response
{
    /// <summary>
    /// AlipayTradeSaasBankverifyCreateResponse.
    /// </summary>
    public class AlipayTradeSaasBankverifyCreateResponse : AopResponse
    {
        /// <summary>
        /// 平台认证单号
        /// </summary>
        [XmlElement("bank_verify_order_no")]
        public string BankVerifyOrderNo { get; set; }

        /// <summary>
        /// 平台认证表单链接失效时间
        /// </summary>
        [XmlElement("expire_time")]
        public string ExpireTime { get; set; }

        /// <summary>
        /// 平台认证表单链接
        /// </summary>
        [XmlElement("page_url")]
        public string PageUrl { get; set; }
    }
}
