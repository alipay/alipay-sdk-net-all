using System;
using System.Xml.Serialization;

namespace Aop.Api.Response
{
    /// <summary>
    /// AlipaySecurityRiskRiskagentSessionCreateResponse.
    /// </summary>
    public class AlipaySecurityRiskRiskagentSessionCreateResponse : AopResponse
    {
        /// <summary>
        /// 灵矍 store.id,作 session_id;仅 result_code=SUCCESS 时返回,商户保留用于 query 接口
        /// </summary>
        [XmlElement("session_id")]
        public string SessionId { get; set; }
    }
}
