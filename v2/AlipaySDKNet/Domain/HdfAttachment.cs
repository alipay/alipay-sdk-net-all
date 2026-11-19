using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// HdfAttachment Data Structure.
    /// </summary>
    [Serializable]
    public class HdfAttachment : AopObject
    {
        /// <summary>
        /// 附件ID
        /// </summary>
        [XmlElement("attachment_id")]
        public string AttachmentId { get; set; }

        /// <summary>
        /// 路径
        /// </summary>
        [XmlElement("file_path")]
        public string FilePath { get; set; }

        /// <summary>
        /// 持有者
        /// </summary>
        [XmlElement("owner_id")]
        public string OwnerId { get; set; }
    }
}
