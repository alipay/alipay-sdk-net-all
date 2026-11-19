using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// SosInfo Data Structure.
    /// </summary>
    [Serializable]
    public class SosInfo : AopObject
    {
        /// <summary>
        /// 报警文字地址
        /// </summary>
        [XmlElement("alert_address_info")]
        public string AlertAddressInfo { get; set; }

        /// <summary>
        /// 固定值 03：第三方系统用户id
        /// </summary>
        [XmlElement("id_type")]
        public string IdType { get; set; }

        /// <summary>
        /// 呼救设备IMEI
        /// </summary>
        [XmlElement("imei")]
        public string Imei { get; set; }

        /// <summary>
        /// 是否本人（0本人 1非本人，默认本人）
        /// </summary>
        [XmlElement("is_self")]
        public string IsSelf { get; set; }

        /// <summary>
        /// 维度
        /// </summary>
        [XmlElement("latitude")]
        public string Latitude { get; set; }

        /// <summary>
        /// 坐标类型：01:"wgs84"; 02:" gcj02"; 03: "bd09"
        /// </summary>
        [XmlElement("location_type")]
        public string LocationType { get; set; }

        /// <summary>
        /// 经度
        /// </summary>
        [XmlElement("longitude")]
        public string Longitude { get; set; }

        /// <summary>
        /// 用户填写地址
        /// </summary>
        [XmlElement("user_address_info")]
        public string UserAddressInfo { get; set; }
    }
}
