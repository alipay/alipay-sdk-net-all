using System;
using System.Xml.Serialization;

namespace Aop.Api.Response
{
    /// <summary>
    /// AlipayCommerceMedicalAttachBucketSyncResponse.
    /// </summary>
    public class AlipayCommerceMedicalAttachBucketSyncResponse : AopResponse
    {
        /// <summary>
        /// 同步标识
        /// </summary>
        [XmlElement("sync_flag")]
        public bool SyncFlag { get; set; }
    }
}
