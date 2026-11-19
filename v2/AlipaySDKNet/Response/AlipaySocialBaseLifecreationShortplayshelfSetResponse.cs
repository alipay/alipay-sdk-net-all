using System;
using System.Xml.Serialization;

namespace Aop.Api.Response
{
    /// <summary>
    /// AlipaySocialBaseLifecreationShortplayshelfSetResponse.
    /// </summary>
    public class AlipaySocialBaseLifecreationShortplayshelfSetResponse : AopResponse
    {
        /// <summary>
        /// 短剧唯一标识（剧库 ID，即 LCC ID）
        /// </summary>
        [XmlElement("album_id")]
        public string AlbumId { get; set; }

        /// <summary>
        /// 短剧上架操作审核拒绝原因
        /// </summary>
        [XmlElement("reason")]
        public string Reason { get; set; }

        /// <summary>
        /// 上/下架操作状态
        /// </summary>
        [XmlElement("status")]
        public string Status { get; set; }
    }
}
