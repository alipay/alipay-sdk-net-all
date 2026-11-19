using System;
using System.Xml.Serialization;
using System.Collections.Generic;
using Aop.Api.Domain;

namespace Aop.Api.Response
{
    /// <summary>
    /// AlipayCommerceMedicalHdfAttachBatchqueryResponse.
    /// </summary>
    public class AlipayCommerceMedicalHdfAttachBatchqueryResponse : AopResponse
    {
        /// <summary>
        /// null
        /// </summary>
        [XmlArray("items")]
        [XmlArrayItem("url_item")]
        public List<UrlItem> Items { get; set; }
    }
}
