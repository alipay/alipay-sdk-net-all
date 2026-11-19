using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// ShipVerticalRiskVO Data Structure.
    /// </summary>
    [Serializable]
    public class ShipVerticalRiskVO : AopObject
    {
        /// <summary>
        /// 履约能力等级
        /// </summary>
        [XmlElement("fulfillment_capacity_level")]
        public string FulfillmentCapacityLevel { get; set; }

        /// <summary>
        /// 中介风险等级
        /// </summary>
        [XmlElement("mediary_risk_level")]
        public string MediaryRiskLevel { get; set; }

        /// <summary>
        /// 当前在租等级
        /// </summary>
        [XmlElement("ongoing_rent_level")]
        public string OngoingRentLevel { get; set; }
    }
}
