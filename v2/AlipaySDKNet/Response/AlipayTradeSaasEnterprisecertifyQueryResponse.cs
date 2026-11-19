using System;
using System.Xml.Serialization;

namespace Aop.Api.Response
{
    /// <summary>
    /// AlipayTradeSaasEnterprisecertifyQueryResponse.
    /// </summary>
    public class AlipayTradeSaasEnterprisecertifyQueryResponse : AopResponse
    {
        /// <summary>
        /// 认证时间
        /// </summary>
        [XmlElement("certify_end_time")]
        public string CertifyEndTime { get; set; }

        /// <summary>
        /// 平台企业认证单号
        /// </summary>
        [XmlElement("certify_order_no")]
        public string CertifyOrderNo { get; set; }

        /// <summary>
        /// 统一社会信用代码
        /// </summary>
        [XmlElement("credit_code")]
        public string CreditCode { get; set; }

        /// <summary>
        /// 认证企业名称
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
        /// 外部业务单号
        /// </summary>
        [XmlElement("out_request_no")]
        public string OutRequestNo { get; set; }

        /// <summary>
        /// 认证状态
        /// </summary>
        [XmlElement("status")]
        public string Status { get; set; }

        /// <summary>
        /// 根据本地状态即时映射的安全描述
        /// </summary>
        [XmlElement("status_desc")]
        public string StatusDesc { get; set; }
    }
}
