using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// SalesforceCouponInstanceResponse Data Structure.
    /// </summary>
    [Serializable]
    public class SalesforceCouponInstanceResponse : AopObject
    {
        /// <summary>
        /// BOSS返回的可选扩展属性映射，可为空；不作为实例选择标识
        /// </summary>
        [XmlElement("attributes")]
        public SalesforceCouponInstanceAttributes Attributes { get; set; }

        /// <summary>
        /// 实例显示文本，当前BOSS实现与实例ID一致
        /// </summary>
        [XmlElement("label")]
        public string Label { get; set; }

        /// <summary>
        /// 候选实例ID，提交申请时使用
        /// </summary>
        [XmlElement("value")]
        public string Value { get; set; }
    }
}
