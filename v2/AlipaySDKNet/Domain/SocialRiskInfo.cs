using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// SocialRiskInfo Data Structure.
    /// </summary>
    [Serializable]
    public class SocialRiskInfo : AopObject
    {
        /// <summary>
        /// 是否涉案
        /// </summary>
        [XmlElement("has_cases")]
        public bool HasCases { get; set; }

        /// <summary>
        /// 风险描述原始文本
        /// </summary>
        [XmlElement("risk_desc")]
        public string RiskDesc { get; set; }

        /// <summary>
        /// 风险检测明细项
        /// </summary>
        [XmlElement("risk_detail")]
        public SocialRiskDetail RiskDetail { get; set; }
    }
}
