using System;
using System.Xml.Serialization;
using System.Collections.Generic;
using Aop.Api.Domain;

namespace Aop.Api.Response
{
    /// <summary>
    /// AlipayOpenSpNordercateringCertificatesQueryResponse.
    /// </summary>
    public class AlipayOpenSpNordercateringCertificatesQueryResponse : AopResponse
    {
        /// <summary>
        /// null
        /// </summary>
        [XmlArray("certificate_list")]
        [XmlArrayItem("certificate_simple_info")]
        public List<CertificateSimpleInfo> CertificateList { get; set; }

        /// <summary>
        /// 聚合完成状态
        /// </summary>
        [XmlElement("completion_status")]
        public string CompletionStatus { get; set; }

        /// <summary>
        /// 原始凭证列表是否还有下一页，与本页补齐结果数量无关
        /// </summary>
        [XmlElement("has_more")]
        public bool HasMore { get; set; }

        /// <summary>
        /// 当前页码
        /// </summary>
        [XmlElement("page_no")]
        public long PageNo { get; set; }

        /// <summary>
        /// 当前分页大小
        /// </summary>
        [XmlElement("page_size")]
        public long PageSize { get; set; }

        /// <summary>
        /// 凭证中心返回的总记录数
        /// </summary>
        [XmlElement("total_size")]
        public long TotalSize { get; set; }

        /// <summary>
        /// null
        /// </summary>
        [XmlArray("unavailable_certificates")]
        [XmlArrayItem("unavailable_certificate")]
        public List<UnavailableCertificate> UnavailableCertificates { get; set; }
    }
}
