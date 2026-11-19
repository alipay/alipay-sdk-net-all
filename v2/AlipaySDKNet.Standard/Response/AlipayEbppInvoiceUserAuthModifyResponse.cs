using System;
using System.Xml.Serialization;

namespace Aop.Api.Response
{
    /// <summary>
    /// AlipayEbppInvoiceUserAuthModifyResponse.
    /// </summary>
    public class AlipayEbppInvoiceUserAuthModifyResponse : AopResponse
    {
        /// <summary>
        /// 用户签约协议链接，成功时返回，失败时不返回
        /// </summary>
        [XmlElement("protocol_url")]
        public string ProtocolUrl { get; set; }
    }
}
