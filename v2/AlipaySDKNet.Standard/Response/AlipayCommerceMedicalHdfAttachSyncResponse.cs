using System;
using System.Xml.Serialization;

namespace Aop.Api.Response
{
    /// <summary>
    /// AlipayCommerceMedicalHdfAttachSyncResponse.
    /// </summary>
    public class AlipayCommerceMedicalHdfAttachSyncResponse : AopResponse
    {
        /// <summary>
        /// 附件id
        /// </summary>
        [XmlElement("attachment_id")]
        public string AttachmentId { get; set; }
    }
}
