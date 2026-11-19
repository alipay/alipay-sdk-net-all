using System;
using System.Xml.Serialization;

namespace Aop.Api.Response
{
    /// <summary>
    /// AlipayCommerceRetailCashbackcrowdSyncResponse.
    /// </summary>
    public class AlipayCommerceRetailCashbackcrowdSyncResponse : AopResponse
    {
        /// <summary>
        /// 已接受
        /// </summary>
        [XmlElement("accepted")]
        public bool Accepted { get; set; }
    }
}
