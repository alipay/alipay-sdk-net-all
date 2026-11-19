using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// McpToolDefinitionInfo Data Structure.
    /// </summary>
    [Serializable]
    public class McpToolDefinitionInfo : AopObject
    {
        /// <summary>
        /// 工具入参
        /// </summary>
        [XmlElement("input_schema")]
        public string InputSchema { get; set; }

        /// <summary>
        /// 工具出参
        /// </summary>
        [XmlElement("output_schema")]
        public string OutputSchema { get; set; }

        /// <summary>
        /// 是否必选
        /// </summary>
        [XmlElement("required")]
        public bool Required { get; set; }

        /// <summary>
        /// 工具描述
        /// </summary>
        [XmlElement("tool_desc")]
        public string ToolDesc { get; set; }

        /// <summary>
        /// 工具展示名称
        /// </summary>
        [XmlElement("tool_label")]
        public string ToolLabel { get; set; }

        /// <summary>
        /// 工具英文名
        /// </summary>
        [XmlElement("tool_name")]
        public string ToolName { get; set; }
    }
}
