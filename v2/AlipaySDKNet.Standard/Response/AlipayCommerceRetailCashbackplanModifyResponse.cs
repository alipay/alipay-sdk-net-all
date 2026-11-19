using System;
using System.Xml.Serialization;

namespace Aop.Api.Response
{
    /// <summary>
    /// AlipayCommerceRetailCashbackplanModifyResponse.
    /// </summary>
    public class AlipayCommerceRetailCashbackplanModifyResponse : AopResponse
    {
        /// <summary>
        /// 投放计划ID
        /// </summary>
        [XmlElement("delivery_plan_id")]
        public string DeliveryPlanId { get; set; }
    }
}
