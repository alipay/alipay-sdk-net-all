using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// DeviceIdentityCredentialOpenApiGenerateResult Data Structure.
    /// </summary>
    [Serializable]
    public class DeviceIdentityCredentialOpenApiGenerateResult : AopObject
    {
        /// <summary>
        /// 加密后的凭证信息
        /// </summary>
        [XmlElement("credential_hex")]
        public string CredentialHex { get; set; }

        /// <summary>
        /// 设备的SN或MAC地址
        /// </summary>
        [XmlElement("device_id")]
        public string DeviceId { get; set; }

        /// <summary>
        /// 设备的凭证生成状态
        /// </summary>
        [XmlElement("status")]
        public string Status { get; set; }
    }
}
