using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// UrlItem Data Structure.
    /// </summary>
    [Serializable]
    public class UrlItem : AopObject
    {
        /// <summary>
        /// 附件 ID
        /// </summary>
        [XmlElement("attachment_id")]
        public long AttachmentId { get; set; }

        /// <summary>
        /// 文件路径
        /// </summary>
        [XmlElement("file_path")]
        public string FilePath { get; set; }

        /// <summary>
        /// t链接
        /// </summary>
        [XmlElement("murl")]
        public string Murl { get; set; }

        /// <summary>
        /// nm链接
        /// </summary>
        [XmlElement("nurl")]
        public string Nurl { get; set; }

        /// <summary>
        /// 是否带签名
        /// </summary>
        [XmlElement("signed")]
        public bool Signed { get; set; }

        /// <summary>
        /// t链接
        /// </summary>
        [XmlElement("turl")]
        public string Turl { get; set; }

        /// <summary>
        /// 主链接
        /// </summary>
        [XmlElement("url")]
        public string Url { get; set; }
    }
}
