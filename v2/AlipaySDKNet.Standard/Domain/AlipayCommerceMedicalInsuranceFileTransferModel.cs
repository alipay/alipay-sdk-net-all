using System;
using System.Xml.Serialization;
using System.Collections.Generic;

namespace Aop.Api.Domain
{
    /// <summary>
    /// AlipayCommerceMedicalInsuranceFileTransferModel Data Structure.
    /// </summary>
    [Serializable]
    public class AlipayCommerceMedicalInsuranceFileTransferModel : AopObject
    {
        /// <summary>
        /// 业务单号(理赔单号/预授权单号)
        /// </summary>
        [XmlElement("biz_no")]
        public string BizNo { get; set; }

        /// <summary>
        /// 事件类型(PA_REQUEST/CLAIM_SUBMIT/PA_FOLLOW_UP/CLAIM_FOLLOW_UP)
        /// </summary>
        [XmlElement("biz_type")]
        public string BizType { get; set; }

        /// <summary>
        /// 保司类型
        /// </summary>
        [XmlElement("company_type")]
        public string CompanyType { get; set; }

        /// <summary>
        /// null
        /// </summary>
        [XmlArray("file_items")]
        [XmlArrayItem("hk_file_item")]
        public List<HkFileItem> FileItems { get; set; }

        /// <summary>
        /// 是否还有后续文件批次
        /// </summary>
        [XmlElement("has_more_files")]
        public bool HasMoreFiles { get; set; }

        /// <summary>
        /// HK场景
        /// </summary>
        [XmlElement("hk_scene")]
        public string HkScene { get; set; }

        /// <summary>
        /// open_id
        /// </summary>
        [XmlElement("open_id")]
        public string OpenId { get; set; }

        /// <summary>
        /// 商保码关联的coverageKey
        /// </summary>
        [XmlElement("policy_no")]
        public string PolicyNo { get; set; }

        /// <summary>
        /// 唯一标识本次请求
        /// </summary>
        [XmlElement("request_no")]
        public string RequestNo { get; set; }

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
        /// user_id
        /// </summary>
        [XmlElement("user_id")]
        public string UserId { get; set; }
    }
}
