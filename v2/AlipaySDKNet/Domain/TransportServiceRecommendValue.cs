using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// TransportServiceRecommendValue Data Structure.
    /// </summary>
    [Serializable]
    public class TransportServiceRecommendValue : AopObject
    {
        /// <summary>
        /// 服务推荐值名称
        /// </summary>
        [XmlElement("name")]
        public string Name { get; set; }

        /// <summary>
        /// 服务推荐值内容
        /// </summary>
        [XmlElement("value")]
        public string Value { get; set; }
    }
}
