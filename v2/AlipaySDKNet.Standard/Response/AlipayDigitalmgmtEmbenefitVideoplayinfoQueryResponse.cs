using System;
using System.Xml.Serialization;

namespace Aop.Api.Response
{
    /// <summary>
    /// AlipayDigitalmgmtEmbenefitVideoplayinfoQueryResponse.
    /// </summary>
    public class AlipayDigitalmgmtEmbenefitVideoplayinfoQueryResponse : AopResponse
    {
        /// <summary>
        /// 附件ID
        /// </summary>
        [XmlElement("attachment_id")]
        public long AttachmentId { get; set; }

        /// <summary>
        /// 附件名称
        /// </summary>
        [XmlElement("attachment_name")]
        public string AttachmentName { get; set; }

        /// <summary>
        /// 视频时长，单位：s
        /// </summary>
        [XmlElement("duration")]
        public long Duration { get; set; }

        /// <summary>
        /// 播放地址
        /// </summary>
        [XmlElement("play_url")]
        public string PlayUrl { get; set; }

        /// <summary>
        /// 视频大小 单位：B
        /// </summary>
        [XmlElement("size")]
        public long Size { get; set; }

        /// <summary>
        /// 视频id
        /// </summary>
        [XmlElement("video_id")]
        public string VideoId { get; set; }
    }
}
