using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// SocialRiskDetail Data Structure.
    /// </summary>
    [Serializable]
    public class SocialRiskDetail : AopObject
    {
        /// <summary>
        /// 风险数量
        /// </summary>
        [XmlElement("count")]
        public long Count { get; set; }

        /// <summary>
        /// 淘汰结论
        /// </summary>
        [XmlElement("elimination_rule_result")]
        public string EliminationRuleResult { get; set; }

        /// <summary>
        /// 是否存在该风险
        /// </summary>
        [XmlElement("has")]
        public bool Has { get; set; }

        /// <summary>
        /// 风险名称
        /// </summary>
        [XmlElement("name")]
        public string Name { get; set; }
    }
}
