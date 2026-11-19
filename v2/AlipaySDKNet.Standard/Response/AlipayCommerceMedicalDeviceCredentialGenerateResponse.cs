using System;
using System.Xml.Serialization;
using System.Collections.Generic;
using Aop.Api.Domain;

namespace Aop.Api.Response
{
    /// <summary>
    /// AlipayCommerceMedicalDeviceCredentialGenerateResponse.
    /// </summary>
    public class AlipayCommerceMedicalDeviceCredentialGenerateResponse : AopResponse
    {
        /// <summary>
        /// 剩余额度(个)
        /// </summary>
        [XmlElement("remaining_quota")]
        public long RemainingQuota { get; set; }

        /// <summary>
        /// null
        /// </summary>
        [XmlArray("results")]
        [XmlArrayItem("device_identity_credential_open_api_generate_result")]
        public List<DeviceIdentityCredentialOpenApiGenerateResult> Results { get; set; }
    }
}
