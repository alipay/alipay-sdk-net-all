using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// HkFileItem Data Structure.
    /// </summary>
    [Serializable]
    public class HkFileItem : AopObject
    {
        /// <summary>
        /// 文件类别:医疗收据/医疗报告等
        /// </summary>
        [XmlElement("doc_type")]
        public string DocType { get; set; }

        /// <summary>
        /// Base64格式的文件内容
        /// </summary>
        [XmlElement("file_content")]
        public string FileContent { get; set; }

        /// <summary>
        /// 由合作伙伴分配的唯一文件标识
        /// </summary>
        [XmlElement("file_id")]
        public string FileId { get; set; }

        /// <summary>
        /// 文件合并顺序
        /// </summary>
        [XmlElement("file_index")]
        public long FileIndex { get; set; }

        /// <summary>
        /// 原始文件名,以.pdf结尾且不含路径字符
        /// </summary>
        [XmlElement("file_name")]
        public string FileName { get; set; }

        /// <summary>
        /// 合作伙伴提供的可选hash(64字符hex)
        /// </summary>
        [XmlElement("file_sha_256")]
        public string FileSha256 { get; set; }

        /// <summary>
        /// 预期PDF字节大小
        /// </summary>
        [XmlElement("file_size")]
        public long FileSize { get; set; }

        /// <summary>
        /// 文件类型,必须为pdf
        /// </summary>
        [XmlElement("file_type")]
        public string FileType { get; set; }

        /// <summary>
        /// URL格式的文件内容
        /// </summary>
        [XmlElement("file_url")]
        public string FileUrl { get; set; }

        /// <summary>
        /// 是否由医院提交的原始件(Yes/No)
        /// </summary>
        [XmlElement("original_copy_indicator")]
        public string OriginalCopyIndicator { get; set; }
    }
}
