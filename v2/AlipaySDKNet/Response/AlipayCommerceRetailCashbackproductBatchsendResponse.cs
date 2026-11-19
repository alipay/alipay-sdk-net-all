using System;
using System.Xml.Serialization;
using System.Collections.Generic;

namespace Aop.Api.Response
{
    /// <summary>
    /// AlipayCommerceRetailCashbackproductBatchsendResponse.
    /// </summary>
    public class AlipayCommerceRetailCashbackproductBatchsendResponse : AopResponse
    {
        /// <summary>
        /// null
        /// </summary>
        [XmlArray("products")]
        [XmlArrayItem("string")]
        public List<string> Products { get; set; }
    }
}
