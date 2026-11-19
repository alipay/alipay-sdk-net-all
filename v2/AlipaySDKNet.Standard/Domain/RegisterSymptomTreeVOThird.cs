using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// RegisterSymptomTreeVOThird Data Structure.
    /// </summary>
    [Serializable]
    public class RegisterSymptomTreeVOThird : AopObject
    {
        /// <summary>
        /// 等级
        /// </summary>
        [XmlElement("level")]
        public long Level { get; set; }

        /// <summary>
        /// 名称
        /// </summary>
        [XmlElement("name")]
        public string Name { get; set; }
    }
}
