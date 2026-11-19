using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// ShipAssessmentResultVO Data Structure.
    /// </summary>
    [Serializable]
    public class ShipAssessmentResultVO : AopObject
    {
        /// <summary>
        /// 是否为定制版优质订单 true-优质订单 false-非优质订单
        /// </summary>
        [XmlElement("custom_ship_quality_flag")]
        public bool CustomShipQualityFlag { get; set; }

        /// <summary>
        /// 错误原因，当发货评估结果为null时返回
        /// </summary>
        [XmlElement("error_reason")]
        public string ErrorReason { get; set; }

        /// <summary>
        /// 发货建议 true-建议发货，false-不建议发货 当前字段已废弃(字段名称需要修改，将之前的字段废弃)
        /// </summary>
        [XmlElement("ship_advice")]
        public bool ShipAdvice { get; set; }

        /// <summary>
        /// 发货评估风险等级
        /// </summary>
        [XmlElement("ship_assessment_results_level")]
        public string ShipAssessmentResultsLevel { get; set; }

        /// <summary>
        /// 发货评估综合风险等级
        /// </summary>
        [XmlElement("ship_comprehensive_risk_level")]
        public string ShipComprehensiveRiskLevel { get; set; }

        /// <summary>
        /// 是否为优质订单 true-优质订单 false-非优质订单
        /// </summary>
        [XmlElement("ship_quality_flag")]
        public bool ShipQualityFlag { get; set; }

        /// <summary>
        /// 专项风险
        /// </summary>
        [XmlElement("vertical_risk")]
        public ShipVerticalRiskVO VerticalRisk { get; set; }
    }
}
