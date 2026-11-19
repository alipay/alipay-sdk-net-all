using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// AlipaySecurityRiskRiskagentSessionQueryModel Data Structure.
    /// </summary>
    [Serializable]
    public class AlipaySecurityRiskRiskagentSessionQueryModel : AopObject
    {
        /// <summary>
        /// createSession 返回的 session_id(灵矍 store.id)
        /// </summary>
        [XmlElement("session_id")]
        public string SessionId { get; set; }
    }
}
