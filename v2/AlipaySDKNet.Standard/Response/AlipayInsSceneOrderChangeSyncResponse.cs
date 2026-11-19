using System;
using System.Xml.Serialization;

namespace Aop.Api.Response
{
    /// <summary>
    /// AlipayInsSceneOrderChangeSyncResponse.
    /// </summary>
    public class AlipayInsSceneOrderChangeSyncResponse : AopResponse
    {
        /// <summary>
        /// 受理单号
        /// </summary>
        [XmlElement("accept_order_id")]
        public string AcceptOrderId { get; set; }
    }
}
