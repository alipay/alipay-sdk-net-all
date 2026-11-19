using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// AlipaySocialBaseLifecreationShortplayshelfSetModel Data Structure.
    /// </summary>
    [Serializable]
    public class AlipaySocialBaseLifecreationShortplayshelfSetModel : AopObject
    {
        /// <summary>
        /// 操作类型，ON 上架 / OFF 下架
        /// </summary>
        [XmlElement("action")]
        public string Action { get; set; }

        /// <summary>
        /// 短剧唯一标识（剧库 ID，即 LCC ID）
        /// </summary>
        [XmlElement("album_id")]
        public string AlbumId { get; set; }

        /// <summary>
        /// 三方小程序短剧的页面路径
        /// </summary>
        [XmlElement("page")]
        public string Page { get; set; }

        /// <summary>
        /// 入参 Query，选填
        /// </summary>
        [XmlElement("query")]
        public string Query { get; set; }
    }
}
