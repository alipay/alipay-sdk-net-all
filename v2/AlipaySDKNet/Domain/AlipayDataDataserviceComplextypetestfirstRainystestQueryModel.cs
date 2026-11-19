using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// AlipayDataDataserviceComplextypetestfirstRainystestQueryModel Data Structure.
    /// </summary>
    [Serializable]
    public class AlipayDataDataserviceComplextypetestfirstRainystestQueryModel : AopObject
    {
        /// <summary>
        /// 引用嵌套复杂类型
        /// </summary>
        [XmlElement("demo_case")]
        public RainyComplexTypesTheSixth DemoCase { get; set; }
    }
}
