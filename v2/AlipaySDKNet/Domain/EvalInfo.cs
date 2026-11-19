using System;
using System.Xml.Serialization;
using System.Collections.Generic;

namespace Aop.Api.Domain
{
    /// <summary>
    /// EvalInfo Data Structure.
    /// </summary>
    [Serializable]
    public class EvalInfo : AopObject
    {
        /// <summary>
        /// null
        /// </summary>
        [XmlArray("custom_queries")]
        [XmlArrayItem("string")]
        public List<string> CustomQueries { get; set; }

        /// <summary>
        /// 评测集描述
        /// </summary>
        [XmlElement("eval_desc")]
        public string EvalDesc { get; set; }

        /// <summary>
        /// 评测集名称
        /// </summary>
        [XmlElement("eval_name")]
        public string EvalName { get; set; }

        /// <summary>
        /// null
        /// </summary>
        [XmlArray("preset_queries")]
        [XmlArrayItem("string")]
        public List<string> PresetQueries { get; set; }
    }
}
