using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// CaCertApplyUser Data Structure.
    /// </summary>
    [Serializable]
    public class CaCertApplyUser : AopObject
    {
        /// <summary>
        /// 用户证件号码
        /// </summary>
        [XmlElement("cert_no")]
        public string CertNo { get; set; }

        /// <summary>
        /// 枚举值,含义,适用用户类型;ID_CARD,居民身份证,个人;MILITARY_ID,军官证,个人;PASSPORT,护照,个人;BUSINESS_LICENSE,营业执照,企业
        /// </summary>
        [XmlElement("cert_type")]
        public string CertType { get; set; }

        /// <summary>
        /// 法人身份证号；企业使用法人人脸核身产品时必填，其他场景按产品要求校验
        /// </summary>
        [XmlElement("legal_person_id_no")]
        public string LegalPersonIdNo { get; set; }

        /// <summary>
        /// 法人姓名；企业使用法人人脸核身产品时必填，其他场景按产品要求校验
        /// </summary>
        [XmlElement("legal_person_name")]
        public string LegalPersonName { get; set; }

        /// <summary>
        /// 个人姓名或企业名称
        /// </summary>
        [XmlElement("user_name")]
        public string UserName { get; set; }

        /// <summary>
        /// 用户的user号
        /// </summary>
        [XmlElement("user_no")]
        public string UserNo { get; set; }

        /// <summary>
        /// 用户类型：PERSON（个人）、ENTERPRISE（企业）
        /// </summary>
        [XmlElement("user_type")]
        public string UserType { get; set; }
    }
}
