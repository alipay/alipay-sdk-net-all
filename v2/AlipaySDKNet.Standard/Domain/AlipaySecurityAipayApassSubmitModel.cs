using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// AlipaySecurityAipayApassSubmitModel Data Structure.
    /// </summary>
    [Serializable]
    public class AlipaySecurityAipayApassSubmitModel : AopObject
    {
        /// <summary>
        /// JWT，payload 的 `extensions` 含 appName / appSign / resourceId / deviceId / clawType
        /// </summary>
        [XmlElement("agent_auth_token")]
        public string AgentAuthToken { get; set; }

        /// <summary>
        /// 业务场景，当前仅 `QWEN`（可扩展）
        /// </summary>
        [XmlElement("scene")]
        public string Scene { get; set; }

        /// <summary>
        /// JWT，用于 EdDSA/RS256 签名验证 
        /// </summary>
        [XmlElement("security_token")]
        public string SecurityToken { get; set; }
    }
}
