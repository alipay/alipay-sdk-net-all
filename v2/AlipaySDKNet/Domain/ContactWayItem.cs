using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// ContactWayItem Data Structure.
    /// </summary>
    [Serializable]
    public class ContactWayItem : AopObject
    {
        /// <summary>
        /// 联系方式，手机号，邮箱地址等
        /// </summary>
        [XmlElement("contact_value")]
        public string ContactValue { get; set; }

        /// <summary>
        /// 联系类型
        /// </summary>
        [XmlElement("contect_type")]
        public string ContectType { get; set; }
    }
}
