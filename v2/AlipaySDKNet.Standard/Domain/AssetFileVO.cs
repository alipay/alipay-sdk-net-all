using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// AssetFileVO Data Structure.
    /// </summary>
    [Serializable]
    public class AssetFileVO : AopObject
    {
        /// <summary>
        /// OSS桶名称
        /// </summary>
        [XmlElement("bucket")]
        public string Bucket { get; set; }

        /// <summary>
        /// OSS文件系统中的文件key
        /// </summary>
        [XmlElement("file_key")]
        public string FileKey { get; set; }

        /// <summary>
        /// 文件MD5
        /// </summary>
        [XmlElement("file_md_5")]
        public string FileMd5 { get; set; }

        /// <summary>
        /// 文件大小（byte）
        /// </summary>
        [XmlElement("file_size")]
        public string FileSize { get; set; }

        /// <summary>
        /// 文件来源类型，一般为OSS，接入资产前把文件传入数资平台OSS内，接入流程传参数
        /// </summary>
        [XmlElement("file_type")]
        public string FileType { get; set; }

        /// <summary>
        /// 文件url
        /// </summary>
        [XmlElement("file_url")]
        public string FileUrl { get; set; }

        /// <summary>
        /// 原始文件名称
        /// </summary>
        [XmlElement("name")]
        public string Name { get; set; }

        /// <summary>
        /// 四性检测里面需要
        /// </summary>
        [XmlElement("sha_256")]
        public string Sha256 { get; set; }

        /// <summary>
        /// 附件排序号
        /// </summary>
        [XmlElement("sort_order")]
        public string SortOrder { get; set; }
    }
}
