using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// VideoItem Data Structure.
    /// </summary>
    [Serializable]
    public class VideoItem : AopObject
    {
        /// <summary>
        /// afts文件ID
        /// </summary>
        [XmlElement("afts_id")]
        public string AftsId { get; set; }

        /// <summary>
        /// 视频时长（秒）
        /// </summary>
        [XmlElement("duration")]
        public long Duration { get; set; }

        /// <summary>
        /// 视频大小（px）
        /// </summary>
        [XmlElement("height")]
        public string Height { get; set; }

        /// <summary>
        /// 视频大小（byte）
        /// </summary>
        [XmlElement("size")]
        public long Size { get; set; }

        /// <summary>
        /// 封面链接
        /// </summary>
        [XmlElement("thumb_url")]
        public string ThumbUrl { get; set; }

        /// <summary>
        /// 视频ID
        /// </summary>
        [XmlElement("video_id")]
        public long VideoId { get; set; }

        /// <summary>
        /// 视频格式
        /// </summary>
        [XmlElement("video_pattern")]
        public string VideoPattern { get; set; }

        /// <summary>
        /// 视频链接
        /// </summary>
        [XmlElement("video_url")]
        public string VideoUrl { get; set; }

        /// <summary>
        /// 视频宽度（px）
        /// </summary>
        [XmlElement("width")]
        public long Width { get; set; }
    }
}
