using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// FieldList Data Structure.
    /// </summary>
    [Serializable]
    public class FieldList : AopObject
    {
        /// <summary>
        /// 姓名
        /// </summary>
        [XmlElement("key")]
        public string Key { get; set; }

        /// <summary>
        /// 导入数据字段对应值
        /// </summary>
        [XmlElement("value")]
        public string Value { get; set; }
    }
}
