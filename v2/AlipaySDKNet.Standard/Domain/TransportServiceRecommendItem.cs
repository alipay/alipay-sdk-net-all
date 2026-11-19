using System;
using System.Xml.Serialization;
using System.Collections.Generic;

namespace Aop.Api.Domain
{
    /// <summary>
    /// TransportServiceRecommendItem Data Structure.
    /// </summary>
    [Serializable]
    public class TransportServiceRecommendItem : AopObject
    {
        /// <summary>
        /// 服务展示名称
        /// </summary>
        [XmlElement("service_name")]
        public string ServiceName { get; set; }

        /// <summary>
        /// 服务类型，调用方据此选择服务
        /// </summary>
        [XmlElement("service_type")]
        public string ServiceType { get; set; }

        /// <summary>
        /// 服务模板ID
        /// </summary>
        [XmlElement("template_id")]
        public string TemplateId { get; set; }

        /// <summary>
        /// 服务推荐值列表
        /// </summary>
        [XmlArray("value_list")]
        [XmlArrayItem("transport_service_recommend_value")]
        public List<TransportServiceRecommendValue> ValueList { get; set; }
    }
}
