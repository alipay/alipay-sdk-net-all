using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// ExperimentObject Data Structure.
    /// </summary>
    [Serializable]
    public class ExperimentObject : AopObject
    {
        /// <summary>
        /// 实验活动id
        /// </summary>
        [XmlElement("activity_id")]
        public string ActivityId { get; set; }

        /// <summary>
        /// 实验的分组id
        /// </summary>
        [XmlElement("experiment_group_id")]
        public string ExperimentGroupId { get; set; }

        /// <summary>
        /// 实验id
        /// </summary>
        [XmlElement("experiment_id")]
        public string ExperimentId { get; set; }

        /// <summary>
        /// 是否命中实验组
        /// </summary>
        [XmlElement("expose")]
        public bool Expose { get; set; }
    }
}
