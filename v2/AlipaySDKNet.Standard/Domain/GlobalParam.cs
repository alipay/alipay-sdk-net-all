using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// GlobalParam Data Structure.
    /// </summary>
    [Serializable]
    public class GlobalParam : AopObject
    {
        /// <summary>
        /// 描述
        /// </summary>
        [XmlElement("description")]
        public string Description { get; set; }

        /// <summary>
        /// 示例
        /// </summary>
        [XmlElement("example")]
        public string Example { get; set; }

        /// <summary>
        /// 最大长度
        /// </summary>
        [XmlElement("max_length")]
        public long MaxLength { get; set; }

        /// <summary>
        /// 参数名称
        /// </summary>
        [XmlElement("param_name")]
        public string ParamName { get; set; }

        /// <summary>
        /// 参数类型
        /// </summary>
        [XmlElement("param_type")]
        public string ParamType { get; set; }

        /// <summary>
        /// 参数值类型
        /// </summary>
        [XmlElement("param_value_type")]
        public string ParamValueType { get; set; }

        /// <summary>
        /// 是否必填
        /// </summary>
        [XmlElement("required")]
        public bool Required { get; set; }
    }
}
