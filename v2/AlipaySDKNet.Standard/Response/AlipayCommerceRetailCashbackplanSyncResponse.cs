using System;
using System.Xml.Serialization;

namespace Aop.Api.Response
{
    /// <summary>
    /// AlipayCommerceRetailCashbackplanSyncResponse.
    /// </summary>
    public class AlipayCommerceRetailCashbackplanSyncResponse : AopResponse
    {
        /// <summary>
        /// 分众侧投放计划ID
        /// </summary>
        [XmlElement("delivery_plan_id")]
        public string DeliveryPlanId { get; set; }
    }
}
