using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// RainyComplexTypesTheSixth Data Structure.
    /// </summary>
    [Serializable]
    public class RainyComplexTypesTheSixth : AopObject
    {
        /// <summary>
        /// 引用第四个复杂类型
        /// </summary>
        [XmlElement("complextype_01")]
        public RainyComplexTypesTheFourth Complextype01 { get; set; }
    }
}
