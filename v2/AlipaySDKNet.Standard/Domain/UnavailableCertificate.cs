using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// UnavailableCertificate Data Structure.
    /// </summary>
    [Serializable]
    public class UnavailableCertificate : AopObject
    {
        /// <summary>
        /// 凭证ID
        /// </summary>
        [XmlElement("certificate_id")]
        public string CertificateId { get; set; }

        /// <summary>
        /// 不可用原因
        /// </summary>
        [XmlElement("reason")]
        public string Reason { get; set; }
    }
}
