using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// YXTAttachmentDTO Data Structure.
    /// </summary>
    [Serializable]
    public class YXTAttachmentDTO : AopObject
    {
        /// <summary>
        /// 附件id
        /// </summary>
        [XmlElement("attachment_id")]
        public long AttachmentId { get; set; }

        /// <summary>
        /// 课程附件的资源名
        /// </summary>
        [XmlElement("attachment_name")]
        public string AttachmentName { get; set; }

        /// <summary>
        /// 视频时长，单位s
        /// </summary>
        [XmlElement("duration")]
        public long Duration { get; set; }

        /// <summary>
        /// 附件序号
        /// </summary>
        [XmlElement("sort")]
        public long Sort { get; set; }
    }
}
