using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// DeviceIdentityCredentialOpenApiDevice Data Structure.
    /// </summary>
    [Serializable]
    public class DeviceIdentityCredentialOpenApiDevice : AopObject
    {
        /// <summary>
        /// 设备的SN或MAC地址
        /// </summary>
        [XmlElement("device_id")]
        public string DeviceId { get; set; }
    }
}
