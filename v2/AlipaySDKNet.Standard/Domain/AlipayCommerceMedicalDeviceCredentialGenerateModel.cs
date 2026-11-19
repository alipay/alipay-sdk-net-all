using System;
using System.Xml.Serialization;
using System.Collections.Generic;

namespace Aop.Api.Domain
{
    /// <summary>
    /// AlipayCommerceMedicalDeviceCredentialGenerateModel Data Structure.
    /// </summary>
    [Serializable]
    public class AlipayCommerceMedicalDeviceCredentialGenerateModel : AopObject
    {
        /// <summary>
        /// null
        /// </summary>
        [XmlArray("devices")]
        [XmlArrayItem("device_identity_credential_open_api_device")]
        public List<DeviceIdentityCredentialOpenApiDevice> Devices { get; set; }

        /// <summary>
        /// 分配的物料ID
        /// </summary>
        [XmlElement("item_id")]
        public string ItemId { get; set; }

        /// <summary>
        /// 厂商编码 当前字段已废弃(内部产品确认不需要这个参数来透传到服务端处理)
        /// </summary>
        [XmlElement("role_source")]
        public string RoleSource { get; set; }
    }
}
