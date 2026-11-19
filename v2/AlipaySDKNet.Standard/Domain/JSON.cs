using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// JSON Data Structure.
    /// </summary>
    [Serializable]
    public class JSON : AopObject
    {
        /// <summary>
        /// 数据列表
        /// </summary>
        [XmlElement("pages")]
        public string Pages { get; set; }

        /// <summary>
        /// 数据总数
        /// </summary>
        [XmlElement("total_count")]
        public long TotalCount { get; set; }
    }
}
