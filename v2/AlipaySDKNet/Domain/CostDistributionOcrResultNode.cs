using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// CostDistributionOcrResultNode Data Structure.
    /// </summary>
    [Serializable]
    public class CostDistributionOcrResultNode : AopObject
    {
        /// <summary>
        /// 全部演员片酬占制作总成本比例（%），识别自图片中的总片酬占总投资比例
        /// </summary>
        [XmlElement("actor_salary_ratio")]
        public string ActorSalaryRatio { get; set; }

        /// <summary>
        /// 主要演员片酬占总片酬比例（%），识别自图片中的主要演员片酬占总片酬比例
        /// </summary>
        [XmlElement("main_actor_salary_ratio")]
        public string MainActorSalaryRatio { get; set; }

        /// <summary>
        /// 制作费用（元），识别自图片中的总投资额
        /// </summary>
        [XmlElement("playlet_production_cost")]
        public string PlayletProductionCost { get; set; }
    }
}
