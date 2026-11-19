using System;
using System.Xml.Serialization;
using System.Collections.Generic;

namespace Aop.Api.Domain
{
    /// <summary>
    /// AlipayAipayNowpayProductBatchqueryModel Data Structure.
    /// </summary>
    [Serializable]
    public class AlipayAipayNowpayProductBatchqueryModel : AopObject
    {
        /// <summary>
        /// 外部平台资源归属账号
        /// </summary>
        [XmlElement("external_owner_id")]
        public string ExternalOwnerId { get; set; }

        /// <summary>
        /// null
        /// </summary>
        [XmlArray("out_product_ids")]
        [XmlArrayItem("string")]
        public List<string> OutProductIds { get; set; }
    }
}
