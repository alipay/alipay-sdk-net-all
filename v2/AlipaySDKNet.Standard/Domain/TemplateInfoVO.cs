using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// TemplateInfoVO Data Structure.
    /// </summary>
    [Serializable]
    public class TemplateInfoVO : AopObject
    {
        /// <summary>
        /// 介绍文档URL
        /// </summary>
        [XmlElement("intro_url")]
        public string IntroUrl { get; set; }

        /// <summary>
        /// 模板编码
        /// </summary>
        [XmlElement("template_code")]
        public string TemplateCode { get; set; }

        /// <summary>
        /// 模板描述
        /// </summary>
        [XmlElement("template_desc")]
        public string TemplateDesc { get; set; }

        /// <summary>
        /// 模板md示例
        /// </summary>
        [XmlElement("template_md")]
        public string TemplateMd { get; set; }

        /// <summary>
        /// 模板名称
        /// </summary>
        [XmlElement("template_name")]
        public string TemplateName { get; set; }

        /// <summary>
        /// 模板版本
        /// </summary>
        [XmlElement("template_version")]
        public string TemplateVersion { get; set; }
    }
}
