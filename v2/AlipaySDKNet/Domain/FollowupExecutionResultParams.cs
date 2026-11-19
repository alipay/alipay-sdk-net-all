using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// FollowupExecutionResultParams Data Structure.
    /// </summary>
    [Serializable]
    public class FollowupExecutionResultParams : AopObject
    {
        /// <summary>
        /// 具体见产品线下定义的字段 当前字段已废弃(线下实际字段产品线下提供)
        /// </summary>
        [XmlElement("params_data")]
        public string ParamsData { get; set; }
    }
}
