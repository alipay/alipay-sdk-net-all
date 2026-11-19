using System;
using System.Xml.Serialization;
using System.Collections.Generic;

namespace Aop.Api.Domain
{
    /// <summary>
    /// McpAbility Data Structure.
    /// </summary>
    [Serializable]
    public class McpAbility : AopObject
    {
        /// <summary>
        /// null
        /// </summary>
        [XmlArray("authorization")]
        [XmlArrayItem("mcp_authorization")]
        public List<McpAuthorization> Authorization { get; set; }

        /// <summary>
        /// 开放平台网关调用地址
        /// </summary>
        [XmlElement("opengw_url")]
        public string OpengwUrl { get; set; }

        /// <summary>
        /// 服务发现编码
        /// </summary>
        [XmlElement("server_discovery_code")]
        public string ServerDiscoveryCode { get; set; }

        /// <summary>
        /// null
        /// </summary>
        [XmlArray("tool_list")]
        [XmlArrayItem("mcp_tool")]
        public List<McpTool> ToolList { get; set; }
    }
}
