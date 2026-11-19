using System;
using System.Xml.Serialization;
using System.Collections.Generic;
using Aop.Api.Domain;

namespace Aop.Api.Response
{
    /// <summary>
    /// AlipayCommerceRetailCashbackplanBatchqueryResponse.
    /// </summary>
    public class AlipayCommerceRetailCashbackplanBatchqueryResponse : AopResponse
    {
        /// <summary>
        /// null
        /// </summary>
        [XmlArray("delivery_plan_list")]
        [XmlArrayItem("cashback_delivery_plan_v_o")]
        public List<CashbackDeliveryPlanVO> DeliveryPlanList { get; set; }

        /// <summary>
        /// 总数据量（条）
        /// </summary>
        [XmlElement("total_num")]
        public long TotalNum { get; set; }
    }
}
