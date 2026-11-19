using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// AiPayConsultTemplate Data Structure.
    /// </summary>
    [Serializable]
    public class AiPayConsultTemplate : AopObject
    {
        /// <summary>
        /// 模板内容及元数据
        /// </summary>
        [XmlElement("tpl")]
        public AiPayTemplateData Tpl { get; set; }

        /// <summary>
        /// 组件模板标识
        /// </summary>
        [XmlElement("tpl_id")]
        public string TplId { get; set; }
    }
}
