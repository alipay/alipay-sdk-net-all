using System;
using System.Xml.Serialization;
using System.Collections.Generic;

namespace Aop.Api.Domain
{
    /// <summary>
    /// AbilityItem Data Structure.
    /// </summary>
    [Serializable]
    public class AbilityItem : AopObject
    {
        /// <summary>
        /// 能力编码
        /// </summary>
        [XmlElement("ability_code")]
        public string AbilityCode { get; set; }

        /// <summary>
        /// 能力英文名称
        /// </summary>
        [XmlElement("ability_name_en")]
        public string AbilityNameEn { get; set; }

        /// <summary>
        /// 能力类型
        /// </summary>
        [XmlElement("ability_type")]
        public string AbilityType { get; set; }

        /// <summary>
        /// 能力版本
        /// </summary>
        [XmlElement("ability_version")]
        public string AbilityVersion { get; set; }

        /// <summary>
        /// null
        /// </summary>
        [XmlArray("cards")]
        [XmlArrayItem("qianfan_card_item")]
        public List<QianfanCardItem> Cards { get; set; }

        /// <summary>
        /// MCP schema 信息
        /// </summary>
        [XmlElement("mcp_schema")]
        public McpAbility McpSchema { get; set; }

        /// <summary>
        /// SKILL schema 信息
        /// </summary>
        [XmlElement("skill_schema")]
        public SkillAbility SkillSchema { get; set; }
    }
}
