using System;
using System.Xml.Serialization;
using System.Collections.Generic;

namespace Aop.Api.Domain
{
    /// <summary>
    /// AlipayOfflineProviderCollaborateDevicebindwhitelistBatchcreateModel Data Structure.
    /// </summary>
    [Serializable]
    public class AlipayOfflineProviderCollaborateDevicebindwhitelistBatchcreateModel : AopObject
    {
        /// <summary>
        /// 设备SN集合
        /// </summary>
        [XmlArray("device_sn_list")]
        [XmlArrayItem("string")]
        public List<string> DeviceSnList { get; set; }

        /// <summary>
        /// 用于判断当次操作是加白还是取消加白
        /// </summary>
        [XmlElement("operate_type")]
        public string OperateType { get; set; }
    }
}
