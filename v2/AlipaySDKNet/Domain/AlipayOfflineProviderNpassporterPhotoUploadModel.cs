using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// AlipayOfflineProviderNpassporterPhotoUploadModel Data Structure.
    /// </summary>
    [Serializable]
    public class AlipayOfflineProviderNpassporterPhotoUploadModel : AopObject
    {
        /// <summary>
        /// encrypted=true 是加密的证件号，false是明文证件号
        /// </summary>
        [XmlElement("cert_no")]
        public string CertNo { get; set; }

        /// <summary>
        /// 是否加密
        /// </summary>
        [XmlElement("encrypted")]
        public bool Encrypted { get; set; }

        /// <summary>
        /// 支付宝用户openid
        /// </summary>
        [XmlElement("open_id")]
        public string OpenId { get; set; }

        /// <summary>
        /// encrypted=true 是加密的照片url，false是明文照片url
        /// </summary>
        [XmlElement("photo_url")]
        public string PhotoUrl { get; set; }

        /// <summary>
        /// 支付宝用户id
        /// </summary>
        [XmlElement("user_id")]
        public string UserId { get; set; }
    }
}
