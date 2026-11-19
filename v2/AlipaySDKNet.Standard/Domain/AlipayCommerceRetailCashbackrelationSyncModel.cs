using System;
using System.Xml.Serialization;
using System.Collections.Generic;

namespace Aop.Api.Domain
{
    /// <summary>
    /// AlipayCommerceRetailCashbackrelationSyncModel Data Structure.
    /// </summary>
    [Serializable]
    public class AlipayCommerceRetailCashbackrelationSyncModel : AopObject
    {
        /// <summary>
        /// 批次ID
        /// </summary>
        [XmlElement("batch_id")]
        public string BatchId { get; set; }

        /// <summary>
        /// 投放计划ID
        /// </summary>
        [XmlElement("delivery_plan_id")]
        public string DeliveryPlanId { get; set; }

        /// <summary>
        /// 添加或移除
        /// </summary>
        [XmlElement("operate_type")]
        public string OperateType { get; set; }

        /// <summary>
        /// null
        /// </summary>
        [XmlArray("product_relation_list")]
        [XmlArrayItem("product_relation_d_t_o")]
        public List<ProductRelationDTO> ProductRelationList { get; set; }
    }
}
