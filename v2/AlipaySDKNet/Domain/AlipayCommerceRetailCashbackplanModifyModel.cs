using System;
using System.Xml.Serialization;
using System.Collections.Generic;

namespace Aop.Api.Domain
{
    /// <summary>
    /// AlipayCommerceRetailCashbackplanModifyModel Data Structure.
    /// </summary>
    [Serializable]
    public class AlipayCommerceRetailCashbackplanModifyModel : AopObject
    {
        /// <summary>
        /// 投放计划ID
        /// </summary>
        [XmlElement("delivery_plan_id")]
        public string DeliveryPlanId { get; set; }

        /// <summary>
        /// 目标推送状态
        /// </summary>
        [XmlElement("target_status")]
        public string TargetStatus { get; set; }

        /// <summary>
        /// null
        /// </summary>
        [XmlArray("white_list_users")]
        [XmlArrayItem("string")]
        public List<string> WhiteListUsers { get; set; }
    }
}
