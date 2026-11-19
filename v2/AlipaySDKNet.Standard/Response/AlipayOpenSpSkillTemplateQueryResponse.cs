using System;
using System.Xml.Serialization;
using System.Collections.Generic;
using Aop.Api.Domain;

namespace Aop.Api.Response
{
    /// <summary>
    /// AlipayOpenSpSkillTemplateQueryResponse.
    /// </summary>
    public class AlipayOpenSpSkillTemplateQueryResponse : AopResponse
    {
        /// <summary>
        /// null
        /// </summary>
        [XmlArray("global_param_list")]
        [XmlArrayItem("global_param")]
        public List<GlobalParam> GlobalParamList { get; set; }

        /// <summary>
        /// null
        /// </summary>
        [XmlArray("mcp_tool_list")]
        [XmlArrayItem("mcp_tool_definition_info")]
        public List<McpToolDefinitionInfo> McpToolList { get; set; }

        /// <summary>
        /// null
        /// </summary>
        [XmlArray("preset_query_list")]
        [XmlArrayItem("string")]
        public List<string> PresetQueryList { get; set; }

        /// <summary>
        /// 模板基础信息
        /// </summary>
        [XmlElement("template_info")]
        public TemplateInfoVO TemplateInfo { get; set; }
    }
}
