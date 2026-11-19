using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// AiPayTemplateData Data Structure.
    /// </summary>
    [Serializable]
    public class AiPayTemplateData : AopObject
    {
        /// <summary>
        /// 模板内容
        /// </summary>
        [XmlElement("data")]
        public string Data { get; set; }

        /// <summary>
        /// 模板发布版本
        /// </summary>
        [XmlElement("publish_version")]
        public string PublishVersion { get; set; }

        /// <summary>
        /// 模板内容校验值
        /// </summary>
        [XmlElement("tpl_hash")]
        public string TplHash { get; set; }

        /// <summary>
        /// 模板资源地址
        /// </summary>
        [XmlElement("tpl_url")]
        public string TplUrl { get; set; }

        /// <summary>
        /// 模板协议版本
        /// </summary>
        [XmlElement("tpl_version")]
        public string TplVersion { get; set; }
    }
}
