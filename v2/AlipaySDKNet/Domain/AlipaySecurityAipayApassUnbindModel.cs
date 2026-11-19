using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// AlipaySecurityAipayApassUnbindModel Data Structure.
    /// </summary>
    [Serializable]
    public class AlipaySecurityAipayApassUnbindModel : AopObject
    {
        /// <summary>
        /// JWT，payload 的 `extensions` 含 appName / appSign / resourceId / deviceId / clawType
        /// </summary>
        [XmlElement("agent_auth_token")]
        public string AgentAuthToken { get; set; }

        /// <summary>
        /// 业务场景，当前仅 `WYCLOUD`（可扩展）
        /// </summary>
        [XmlElement("scene")]
        public string Scene { get; set; }
    }
}
