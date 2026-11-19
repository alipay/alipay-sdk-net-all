using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// EnterpriseCertifyDetailInfo Data Structure.
    /// </summary>
    [Serializable]
    public class EnterpriseCertifyDetailInfo : AopObject
    {
        /// <summary>
        /// 认证完成时间
        /// </summary>
        [XmlElement("certify_end_time")]
        public string CertifyEndTime { get; set; }

        /// <summary>
        /// 企业认证单号
        /// </summary>
        [XmlElement("certify_order_no")]
        public string CertifyOrderNo { get; set; }

        /// <summary>
        /// 统一社会信用代码
        /// </summary>
        [XmlElement("credit_code")]
        public string CreditCode { get; set; }

        /// <summary>
        /// 企业名称
        /// </summary>
        [XmlElement("enterprise_name")]
        public string EnterpriseName { get; set; }

        /// <summary>
        /// 法人身份证尾号
        /// </summary>
        [XmlElement("legal_representative_id_no_postfix")]
        public string LegalRepresentativeIdNoPostfix { get; set; }

        /// <summary>
        /// 法人姓名
        /// </summary>
        [XmlElement("legal_representative_name")]
        public string LegalRepresentativeName { get; set; }

        /// <summary>
        /// 客户请求号，外部请求幂等号
        /// </summary>
        [XmlElement("out_request_no")]
        public string OutRequestNo { get; set; }

        /// <summary>
        /// 认证状态
        /// </summary>
        [XmlElement("status")]
        public string Status { get; set; }

        /// <summary>
        /// 认证状态描述
        /// </summary>
        [XmlElement("status_desc")]
        public string StatusDesc { get; set; }
    }
}
