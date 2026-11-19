using System;
using System.Xml.Serialization;
using System.Collections.Generic;

namespace Aop.Api.Domain
{
    /// <summary>
    /// CertificateSimpleInfo Data Structure.
    /// </summary>
    [Serializable]
    public class CertificateSimpleInfo : AopObject
    {
        /// <summary>
        /// 凭证ID
        /// </summary>
        [XmlElement("certificate_id")]
        public string CertificateId { get; set; }

        /// <summary>
        /// 核销准备加密数据
        /// </summary>
        [XmlElement("encrypted_data")]
        public string EncryptedData { get; set; }

        /// <summary>
        /// null
        /// </summary>
        [XmlArray("goods")]
        [XmlArrayItem("certificate_goods_info")]
        public List<CertificateGoodsInfo> Goods { get; set; }

        /// <summary>
        /// 用于标记支付宝用户在应用下的唯一标识
        /// </summary>
        [XmlElement("open_id")]
        public string OpenId { get; set; }

        /// <summary>
        /// 支付宝用户的userId。
        /// </summary>
        [XmlElement("user_id")]
        public string UserId { get; set; }
    }
}
