using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// PlaceInfo Data Structure.
    /// </summary>
    [Serializable]
    public class PlaceInfo : AopObject
    {
        /// <summary>
        /// 学校id
        /// </summary>
        [XmlElement("inst_id")]
        public string InstId { get; set; }

        /// <summary>
        /// 地点编码
        /// </summary>
        [XmlElement("out_biz_no")]
        public string OutBizNo { get; set; }

        /// <summary>
        /// 父地点编码-宿舍楼编码
        /// </summary>
        [XmlElement("parent_out_biz_no")]
        public string ParentOutBizNo { get; set; }

        /// <summary>
        /// 父地点id-宿舍楼
        /// </summary>
        [XmlElement("parent_place_id")]
        public string ParentPlaceId { get; set; }

        /// <summary>
        /// 父地点名称
        /// </summary>
        [XmlElement("parent_place_name")]
        public string ParentPlaceName { get; set; }

        /// <summary>
        /// 地点唯一id
        /// </summary>
        [XmlElement("place_id")]
        public string PlaceId { get; set; }

        /// <summary>
        /// 地点名称-宿舍名称
        /// </summary>
        [XmlElement("place_name")]
        public string PlaceName { get; set; }
    }
}
