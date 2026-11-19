using System;
using System.Xml.Serialization;
using System.Collections.Generic;
using Aop.Api.Domain;

namespace Aop.Api.Response
{
    /// <summary>
    /// AlipayAipayNowpayProductBatchqueryResponse.
    /// </summary>
    public class AlipayAipayNowpayProductBatchqueryResponse : AopResponse
    {
        /// <summary>
        /// null
        /// </summary>
        [XmlArray("items")]
        [XmlArrayItem("nowpay_product")]
        public List<NowpayProduct> Items { get; set; }
    }
}
