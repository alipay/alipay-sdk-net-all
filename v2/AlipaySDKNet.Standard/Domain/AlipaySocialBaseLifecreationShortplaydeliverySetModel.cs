using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// AlipaySocialBaseLifecreationShortplaydeliverySetModel Data Structure.
    /// </summary>
    [Serializable]
    public class AlipaySocialBaseLifecreationShortplaydeliverySetModel : AopObject
    {
        /// <summary>
        /// 短剧唯一标识（剧库 ID，即 LCC ID）
        /// </summary>
        [XmlElement("album_id")]
        public string AlbumId { get; set; }

        /// <summary>
        /// 投放渠道。0: 商家小程序
        /// </summary>
        [XmlElement("channel")]
        public long Channel { get; set; }

        /// <summary>
        /// 短剧免费集数，取值范围：1～当前剧的总集数
        /// </summary>
        [XmlElement("iaa_free_count")]
        public long IaaFreeCount { get; set; }

        /// <summary>
        /// 当前广告创意投放商家小程序中商家侧剧 ID（bookid），用于关联线上在投创意。例：bookid = '4001462'
        /// </summary>
        [XmlElement("merchant_album_id")]
        public string MerchantAlbumId { get; set; }
    }
}
