using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// AlipayDigitalmgmtEmbenefitVideoplayinfoQueryModel Data Structure.
    /// </summary>
    [Serializable]
    public class AlipayDigitalmgmtEmbenefitVideoplayinfoQueryModel : AopObject
    {
        /// <summary>
        /// 附件ID
        /// </summary>
        [XmlElement("attachment_id")]
        public long AttachmentId { get; set; }
    }
}
