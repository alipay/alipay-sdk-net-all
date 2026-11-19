using System;
using System.Xml.Serialization;
using System.Collections.Generic;

namespace Aop.Api.Domain
{
    /// <summary>
    /// RegisterIsvDisplayVO Data Structure.
    /// </summary>
    [Serializable]
    public class RegisterIsvDisplayVO : AopObject
    {
        /// <summary>
        /// 端样式要求，默认传column
        /// </summary>
        [XmlElement("layout")]
        public string Layout { get; set; }

        /// <summary>
        /// ISV链接
        /// </summary>
        [XmlElement("link")]
        public string Link { get; set; }

        /// <summary>
        /// ISV头像
        /// </summary>
        [XmlElement("logo")]
        public string Logo { get; set; }

        /// <summary>
        /// null
        /// </summary>
        [XmlArray("tags")]
        [XmlArrayItem("string")]
        public List<string> Tags { get; set; }

        /// <summary>
        /// ISV名称
        /// </summary>
        [XmlElement("title")]
        public string Title { get; set; }
    }
}
