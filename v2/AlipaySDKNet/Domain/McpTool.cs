using System;
using System.Xml.Serialization;
using System.Collections.Generic;

namespace Aop.Api.Domain
{
    /// <summary>
    /// McpTool Data Structure.
    /// </summary>
    [Serializable]
    public class McpTool : AopObject
    {
        /// <summary>
        /// null
        /// </summary>
        [XmlArray("input_schema_examples")]
        [XmlArrayItem("string")]
        public List<string> InputSchemaExamples { get; set; }

        /// <summary>
        /// null
        /// </summary>
        [XmlArray("output_schema_examples")]
        [XmlArrayItem("string")]
        public List<string> OutputSchemaExamples { get; set; }

        /// <summary>
        /// 工具编码
        /// </summary>
        [XmlElement("tool_code")]
        public string ToolCode { get; set; }

        /// <summary>
        /// 工具名称
        /// </summary>
        [XmlElement("tool_name")]
        public string ToolName { get; set; }

        /// <summary>
        /// 工具schema
        /// </summary>
        [XmlElement("tool_schema")]
        public string ToolSchema { get; set; }

        /// <summary>
        /// 工具版本
        /// </summary>
        [XmlElement("tool_version")]
        public string ToolVersion { get; set; }
    }
}
