using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// QianfanCardComponent Data Structure.
    /// </summary>
    [Serializable]
    public class QianfanCardComponent : AopObject
    {
        /// <summary>
        /// 参数映射
        /// </summary>
        [XmlElement("param_mapping")]
        public string ParamMapping { get; set; }

        /// <summary>
        /// 后置引导语
        /// </summary>
        [XmlElement("post_guide")]
        public string PostGuide { get; set; }

        /// <summary>
        /// 前置引导语
        /// </summary>
        [XmlElement("pre_guide")]
        public string PreGuide { get; set; }

        /// <summary>
        /// 模版内容
        /// </summary>
        [XmlElement("template_content")]
        public string TemplateContent { get; set; }
    }
}
