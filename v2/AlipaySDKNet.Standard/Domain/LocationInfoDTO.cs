using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// LocationInfoDTO Data Structure.
    /// </summary>
    [Serializable]
    public class LocationInfoDTO : AopObject
    {
        /// <summary>
        /// 纬度
        /// </summary>
        [XmlElement("latitude")]
        public string Latitude { get; set; }

        /// <summary>
        /// 经度
        /// </summary>
        [XmlElement("longitude")]
        public string Longitude { get; set; }

        /// <summary>
        /// 上报时间
        /// </summary>
        [XmlElement("up_time")]
        public string UpTime { get; set; }
    }
}
