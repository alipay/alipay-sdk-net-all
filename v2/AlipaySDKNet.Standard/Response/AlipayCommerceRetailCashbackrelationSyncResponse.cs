using System;
using System.Xml.Serialization;

namespace Aop.Api.Response
{
    /// <summary>
    /// AlipayCommerceRetailCashbackrelationSyncResponse.
    /// </summary>
    public class AlipayCommerceRetailCashbackrelationSyncResponse : AopResponse
    {
        /// <summary>
        /// 当前批次成功条数
        /// </summary>
        [XmlElement("affected_count")]
        public long AffectedCount { get; set; }
    }
}
