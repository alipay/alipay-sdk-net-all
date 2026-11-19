using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// AmountPartInfo Data Structure.
    /// </summary>
    [Serializable]
    public class AmountPartInfo : AopObject
    {
        /// <summary>
        /// 小数点后（小数部分）
        /// </summary>
        [XmlElement("after_dot")]
        public string AfterDot { get; set; }

        /// <summary>
        /// 小数点前
        /// </summary>
        [XmlElement("before_dot")]
        public string BeforeDot { get; set; }
    }
}
