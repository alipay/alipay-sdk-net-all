using System;
using System.Xml.Serialization;
using System.Collections.Generic;
using Aop.Api.Domain;

namespace Aop.Api.Response
{
    /// <summary>
    /// AlipayCommerceMedicalHdfVideoBatchqueryResponse.
    /// </summary>
    public class AlipayCommerceMedicalHdfVideoBatchqueryResponse : AopResponse
    {
        /// <summary>
        /// null
        /// </summary>
        [XmlArray("items")]
        [XmlArrayItem("video_item")]
        public List<VideoItem> Items { get; set; }
    }
}
