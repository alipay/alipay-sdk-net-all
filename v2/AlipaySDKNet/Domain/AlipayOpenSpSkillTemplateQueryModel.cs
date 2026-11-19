using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// AlipayOpenSpSkillTemplateQueryModel Data Structure.
    /// </summary>
    [Serializable]
    public class AlipayOpenSpSkillTemplateQueryModel : AopObject
    {
        /// <summary>
        /// 行业模板code
        /// </summary>
        [XmlElement("template_code")]
        public string TemplateCode { get; set; }
    }
}
