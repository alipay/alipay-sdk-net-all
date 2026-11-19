using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// InsOpenSimplestIssueCustomParamDTO Data Structure.
    /// </summary>
    [Serializable]
    public class InsOpenSimplestIssueCustomParamDTO : AopObject
    {
        /// <summary>
        /// 市
        /// </summary>
        [XmlElement("city")]
        public string City { get; set; }

        /// <summary>
        /// 职业名称
        /// </summary>
        [XmlElement("job")]
        public string Job { get; set; }

        /// <summary>
        /// 职业类别
        /// </summary>
        [XmlElement("job_category")]
        public string JobCategory { get; set; }

        /// <summary>
        /// 省份
        /// </summary>
        [XmlElement("province")]
        public string Province { get; set; }

        /// <summary>
        /// 是否跳过风控核保
        /// </summary>
        [XmlElement("skip_risk_underwrite")]
        public bool SkipRiskUnderwrite { get; set; }
    }
}
