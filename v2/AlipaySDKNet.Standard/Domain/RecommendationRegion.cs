using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// RecommendationRegion Data Structure.
    /// </summary>
    [Serializable]
    public class RecommendationRegion : AopObject
    {
        /// <summary>
        /// 经营地城市名称，最多64个Unicode码点，缺失时为null。 无值时字段可省略或返回null；调用方统一按未知处理，不补0或空字符串。
        /// </summary>
        [XmlElement("city")]
        public string City { get; set; }

        /// <summary>
        /// 经营地区县名称，最多64个Unicode码点，缺失时为null。 无值时字段可省略或返回null；调用方统一按未知处理，不补0或空字符串。
        /// </summary>
        [XmlElement("district")]
        public string District { get; set; }

        /// <summary>
        /// 经营地省级名称，最多64个Unicode码点，缺失时为null。 无值时字段可省略或返回null；调用方统一按未知处理，不补0或空字符串。
        /// </summary>
        [XmlElement("province")]
        public string Province { get; set; }
    }
}
