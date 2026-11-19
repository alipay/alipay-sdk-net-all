using System;
using System.Xml.Serialization;
using System.Collections.Generic;

namespace Aop.Api.Domain
{
    /// <summary>
    /// OutAgentRiskInfo Data Structure.
    /// </summary>
    [Serializable]
    public class OutAgentRiskInfo : AopObject
    {
        /// <summary>
        /// 被委托方数量
        /// </summary>
        [XmlElement("busi_pid_count")]
        public string BusiPidCount { get; set; }

        /// <summary>
        /// null
        /// </summary>
        [XmlArray("order_list")]
        [XmlArrayItem("order_list")]
        public List<OrderList> OrderList { get; set; }
    }
}
