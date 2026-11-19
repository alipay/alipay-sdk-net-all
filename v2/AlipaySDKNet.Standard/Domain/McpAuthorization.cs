using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// McpAuthorization Data Structure.
    /// </summary>
    [Serializable]
    public class McpAuthorization : AopObject
    {
        /// <summary>
        /// apiKey 授权
        /// </summary>
        [XmlElement("api_key_authorization")]
        public string ApiKeyAuthorization { get; set; }
    }
}
