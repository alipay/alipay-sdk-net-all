using System;
using System.Xml.Serialization;
using System.Collections.Generic;

namespace Aop.Api.Domain
{
    /// <summary>
    /// RegisterSymptomTreeVOSecond Data Structure.
    /// </summary>
    [Serializable]
    public class RegisterSymptomTreeVOSecond : AopObject
    {
        /// <summary>
        /// 子节点
        /// </summary>
        [XmlArray("children")]
        [XmlArrayItem("register_symptom_tree_v_o_third")]
        public List<RegisterSymptomTreeVOThird> Children { get; set; }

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
