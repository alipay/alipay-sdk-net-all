using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// Compliance Data Structure.
    /// </summary>
    [Serializable]
    public class Compliance : AopObject
    {
        /// <summary>
        /// 检查结果，枚举参考 com.alipay.igtransferprod.common.service.facade.enums.ComplianceCheckStatus
        /// </summary>
        [XmlElement("compliance_check_status")]
        public string ComplianceCheckStatus { get; set; }

        /// <summary>
        /// 风控详情code，枚举参考 com.alipay.igtransferprod.common.service.facade.enums.ComplianceDetailEnum
        /// </summary>
        [XmlElement("compliance_detail_code")]
        public string ComplianceDetailCode { get; set; }

        /// <summary>
        /// 风控详情msg，枚举参考 com.alipay.igtransferprod.common.service.facade.enums.ComplianceDetailEnum
        /// </summary>
        [XmlElement("compliance_detail_msg")]
        public string ComplianceDetailMsg { get; set; }

        /// <summary>
        /// 举证类型，枚举参考 com.alipay.igtransferprod.common.service.facade.enums.EvidenceType
        /// </summary>
        [XmlElement("evidence_type")]
        public string EvidenceType { get; set; }
    }
}
