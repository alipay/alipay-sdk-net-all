using System;
using System.Xml.Serialization;
using System.Collections.Generic;

namespace Aop.Api.Domain
{
    /// <summary>
    /// Object Data Structure.
    /// </summary>
    [Serializable]
    public class Object : AopObject
    {
        /// <summary>
        /// null
        /// </summary>
        [XmlArray("doc_ids")]
        [XmlArrayItem("string")]
        public List<string> DocIds { get; set; }

        /// <summary>
        /// null
        /// </summary>
        [XmlArray("doc_media_type")]
        [XmlArrayItem("string")]
        public List<string> DocMediaType { get; set; }

        /// <summary>
        /// null
        /// </summary>
        [XmlArray("ids")]
        [XmlArrayItem("number")]
        public List<long> Ids { get; set; }

        /// <summary>
        /// 是否限制三天查询
        /// </summary>
        [XmlElement("is_query_update_time")]
        public bool IsQueryUpdateTime { get; set; }

        /// <summary>
        /// null
        /// </summary>
        [XmlArray("levels")]
        [XmlArrayItem("string")]
        public List<string> Levels { get; set; }

        /// <summary>
        /// 开始页码
        /// </summary>
        [XmlElement("page_now")]
        public long PageNow { get; set; }

        /// <summary>
        /// 每页行数
        /// </summary>
        [XmlElement("page_size")]
        public long PageSize { get; set; }

        /// <summary>
        /// null
        /// </summary>
        [XmlArray("project_ids")]
        [XmlArrayItem("number")]
        public List<long> ProjectIds { get; set; }

        /// <summary>
        /// null
        /// </summary>
        [XmlArray("status")]
        [XmlArrayItem("string")]
        public List<string> Status { get; set; }

        /// <summary>
        /// null
        /// </summary>
        [XmlArray("tag_ids")]
        [XmlArrayItem("number")]
        public List<long> TagIds { get; set; }

        /// <summary>
        /// 预警消息类型
        /// </summary>
        [XmlElement("type")]
        public string Type { get; set; }
    }
}
