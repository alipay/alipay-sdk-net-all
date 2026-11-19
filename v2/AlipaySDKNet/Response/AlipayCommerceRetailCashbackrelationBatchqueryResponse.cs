using System;
using System.Xml.Serialization;
using System.Collections.Generic;
using Aop.Api.Domain;

namespace Aop.Api.Response
{
    /// <summary>
    /// AlipayCommerceRetailCashbackrelationBatchqueryResponse.
    /// </summary>
    public class AlipayCommerceRetailCashbackrelationBatchqueryResponse : AopResponse
    {
        /// <summary>
        /// null
        /// </summary>
        [XmlArray("product_relation_list")]
        [XmlArrayItem("product_relation_d_t_o")]
        public List<ProductRelationDTO> ProductRelationList { get; set; }

        /// <summary>
        /// 总条数
        /// </summary>
        [XmlElement("total_num")]
        public long TotalNum { get; set; }
    }
}
