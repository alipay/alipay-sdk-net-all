using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// CertificateInfoItem Data Structure.
    /// </summary>
    [Serializable]
    public class CertificateInfoItem : AopObject
    {
        /// <summary>
        /// 证照号
        /// </summary>
        [XmlElement("cert_no")]
        public string CertNo { get; set; }

        /// <summary>
        /// 证照类型
        /// </summary>
        [XmlElement("cert_type")]
        public string CertType { get; set; }
    }
}
