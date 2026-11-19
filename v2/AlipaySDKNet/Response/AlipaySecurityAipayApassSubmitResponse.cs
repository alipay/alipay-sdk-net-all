using System;
using System.Xml.Serialization;

namespace Aop.Api.Response
{
    /// <summary>
    /// AlipaySecurityAipayApassSubmitResponse.
    /// </summary>
    public class AlipaySecurityAipayApassSubmitResponse : AopResponse
    {
        /// <summary>
        /// agent注册的身份token，若为空则说明设备注册失败
        /// </summary>
        [XmlElement("agent_token")]
        public string AgentToken { get; set; }

        /// <summary>
        /// 设备注册的身份token，若为空则说明设备注册失败
        /// </summary>
        [XmlElement("device_token")]
        public string DeviceToken { get; set; }
    }
}
