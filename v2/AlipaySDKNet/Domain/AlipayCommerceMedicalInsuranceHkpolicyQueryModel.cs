using System;
using System.Xml.Serialization;
using System.Collections.Generic;

namespace Aop.Api.Domain
{
    /// <summary>
    /// AlipayCommerceMedicalInsuranceHkpolicyQueryModel Data Structure.
    /// </summary>
    [Serializable]
    public class AlipayCommerceMedicalInsuranceHkpolicyQueryModel : AopObject
    {
        /// <summary>
        /// 申请人证件编号
        /// </summary>
        [XmlElement("cert_no")]
        public string CertNo { get; set; }

        /// <summary>
        /// 申请人证件类型
        /// </summary>
        [XmlElement("cert_type")]
        public string CertType { get; set; }

        /// <summary>
        /// 保司类型
        /// </summary>
        [XmlElement("company_type")]
        public string CompanyType { get; set; }

        /// <summary>
        /// HK场景
        /// </summary>
        [XmlElement("hk_scene")]
        public string HkScene { get; set; }

        /// <summary>
        /// 被保人证件编号
        /// </summary>
        [XmlElement("insured_cert_no")]
        public string InsuredCertNo { get; set; }

        /// <summary>
        /// 被保人证件类型
        /// </summary>
        [XmlElement("insured_cert_type")]
        public string InsuredCertType { get; set; }

        /// <summary>
        /// 被保人用户姓名
        /// </summary>
        [XmlElement("insured_name")]
        public string InsuredName { get; set; }

        /// <summary>
        /// 申请人用户姓名
        /// </summary>
        [XmlElement("name")]
        public string Name { get; set; }

        /// <summary>
        /// null
        /// </summary>
        [XmlArray("policy_no_list")]
        [XmlArrayItem("string")]
        public List<string> PolicyNoList { get; set; }

        /// <summary>
        /// 交易来源
        /// </summary>
        [XmlElement("source")]
        public string Source { get; set; }

        /// <summary>
        /// TPA编号
        /// </summary>
        [XmlElement("tpa_id")]
        public string TpaId { get; set; }

        /// <summary>
        /// 申请人支付宝user_id
        /// </summary>
        [XmlElement("user_id")]
        public string UserId { get; set; }
    }
}
