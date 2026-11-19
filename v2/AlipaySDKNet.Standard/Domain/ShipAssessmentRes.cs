using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// ShipAssessmentRes Data Structure.
    /// </summary>
    [Serializable]
    public class ShipAssessmentRes : AopObject
    {
        /// <summary>
        /// 商户自定义的因子，创建定制发货评估方案时选择的商户自有因子
        /// </summary>
        [XmlElement("custom_factors")]
        public string CustomFactors { get; set; }

        /// <summary>
        /// 在租安盾发货评估后台获取
        /// </summary>
        [XmlElement("risk_scheme_id")]
        public string RiskSchemeId { get; set; }
    }
}
