using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// AlipayCommerceRetailCashbackrelationBatchqueryModel Data Structure.
    /// </summary>
    [Serializable]
    public class AlipayCommerceRetailCashbackrelationBatchqueryModel : AopObject
    {
        /// <summary>
        /// 投放计划ID
        /// </summary>
        [XmlElement("delivery_plan_id")]
        public string DeliveryPlanId { get; set; }

        /// <summary>
        /// 页码
        /// </summary>
        [XmlElement("page_no")]
        public long PageNo { get; set; }

        /// <summary>
        /// 页大小(条)
        /// </summary>
        [XmlElement("page_size")]
        public long PageSize { get; set; }
    }
}
