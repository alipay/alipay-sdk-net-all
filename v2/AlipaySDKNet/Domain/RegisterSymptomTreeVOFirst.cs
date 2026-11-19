using System;
using System.Xml.Serialization;
using System.Collections.Generic;

namespace Aop.Api.Domain
{
    /// <summary>
    /// RegisterSymptomTreeVOFirst Data Structure.
    /// </summary>
    [Serializable]
    public class RegisterSymptomTreeVOFirst : AopObject
    {
        /// <summary>
        /// 子节点
        /// </summary>
        [XmlArray("children")]
        [XmlArrayItem("register_symptom_tree_v_o_second")]
        public List<RegisterSymptomTreeVOSecond> Children { get; set; }

        /// <summary>
        /// 等级
        /// </summary>
        [XmlElement("level")]
        public long Level { get; set; }

        /// <summary>
        /// 部位
        /// </summary>
        [XmlElement("name")]
        public string Name { get; set; }
    }
}
