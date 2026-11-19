using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// WhiteListFailDetail Data Structure.
    /// </summary>
    [Serializable]
    public class WhiteListFailDetail : AopObject
    {
        /// <summary>
        /// 设备SN
        /// </summary>
        [XmlElement("device_sn")]
        public string DeviceSn { get; set; }

        /// <summary>
        /// 失败原因描述
        /// </summary>
        [XmlElement("fail_msg")]
        public string FailMsg { get; set; }
    }
}
