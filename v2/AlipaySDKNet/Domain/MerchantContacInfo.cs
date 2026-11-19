using System;
using System.Xml.Serialization;
using System.Collections.Generic;

namespace Aop.Api.Domain
{
    /// <summary>
    /// MerchantContacInfo Data Structure.
    /// </summary>
    [Serializable]
    public class MerchantContacInfo : AopObject
    {
        /// <summary>
        /// null
        /// </summary>
        [XmlArray("contact_ways")]
        [XmlArrayItem("contact_way_item")]
        public List<ContactWayItem> ContactWays { get; set; }

        /// <summary>
        /// 联系人姓名
        /// </summary>
        [XmlElement("name")]
        public string Name { get; set; }

        /// <summary>
        /// 联系人类型
        /// </summary>
        [XmlElement("type")]
        public string Type { get; set; }
    }
}
