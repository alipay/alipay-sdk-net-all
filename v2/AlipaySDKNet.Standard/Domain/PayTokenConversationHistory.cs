using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// PayTokenConversationHistory Data Structure.
    /// </summary>
    [Serializable]
    public class PayTokenConversationHistory : AopObject
    {
        /// <summary>
        /// 对话内容
        /// </summary>
        [XmlElement("content")]
        public string Content { get; set; }

        /// <summary>
        /// 对话时间
        /// </summary>
        [XmlElement("create_time")]
        public string CreateTime { get; set; }

        /// <summary>
        /// 对话描述
        /// </summary>
        [XmlElement("role")]
        public string Role { get; set; }
    }
}
