using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// InboundContactDetail Data Structure.
    /// </summary>
    [Serializable]
    public class InboundContactDetail : AopObject
    {
        /// <summary>
        /// 联系方式脱敏名称，如果无公开的，则可能为空
        /// </summary>
        [XmlElement("contact_name")]
        public string ContactName { get; set; }

        /// <summary>
        /// 该联系在当前企业公开的职位信息
        /// </summary>
        [XmlElement("occupation_decision")]
        public string OccupationDecision { get; set; }

        /// <summary>
        /// 企业公开的联系方式
        /// </summary>
        [XmlElement("phone_number")]
        public string PhoneNumber { get; set; }
    }
}
