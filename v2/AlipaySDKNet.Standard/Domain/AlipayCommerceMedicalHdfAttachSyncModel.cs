using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// AlipayCommerceMedicalHdfAttachSyncModel Data Structure.
    /// </summary>
    [Serializable]
    public class AlipayCommerceMedicalHdfAttachSyncModel : AopObject
    {
        /// <summary>
        /// 操作类型
        /// </summary>
        [XmlElement("action")]
        public string Action { get; set; }

        /// <summary>
        /// 附件id，改调用点后不能指定附件id
        /// </summary>
        [XmlElement("attachment_id")]
        public long AttachmentId { get; set; }

        /// <summary>
        /// 文件名
        /// </summary>
        [XmlElement("file_name")]
        public string FileName { get; set; }

        /// <summary>
        /// 文件路径
        /// </summary>
        [XmlElement("file_path")]
        public string FilePath { get; set; }

        /// <summary>
        /// 是否格式化
        /// </summary>
        [XmlElement("is_format")]
        public bool IsFormat { get; set; }

        /// <summary>
        /// 媒体类型
        /// </summary>
        [XmlElement("mime")]
        public string Mime { get; set; }

        /// <summary>
        /// 所属id，userId等
        /// </summary>
        [XmlElement("owner_id")]
        public long OwnerId { get; set; }

        /// <summary>
        /// 拥有者
        /// </summary>
        [XmlElement("owner_type")]
        public string OwnerType { get; set; }

        /// <summary>
        /// 关联id
        /// </summary>
        [XmlElement("related_id")]
        public long RelatedId { get; set; }

        /// <summary>
        /// 关联类型
        /// </summary>
        [XmlElement("related_type")]
        public string RelatedType { get; set; }

        /// <summary>
        /// 文件大小单位为kb
        /// </summary>
        [XmlElement("size")]
        public string Size { get; set; }

        /// <summary>
        /// 文件类型
        /// </summary>
        [XmlElement("type")]
        public string Type { get; set; }
    }
}
