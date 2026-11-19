using System;
using System.Xml.Serialization;
using System.Collections.Generic;

namespace Aop.Api.Domain
{
    /// <summary>
    /// PolicyInfo Data Structure.
    /// </summary>
    [Serializable]
    public class PolicyInfo : AopObject
    {
        /// <summary>
        /// 蚂蚁保单号，销售渠道是蚂蚁保出单时，该字段必填
        /// </summary>
        [XmlElement("ant_policy_no")]
        public string AntPolicyNo { get; set; }

        /// <summary>
        /// 直付标识
        /// </summary>
        [XmlElement("can_direct_pay")]
        public string CanDirectPay { get; set; }

        /// <summary>
        /// 直付备注
        /// </summary>
        [XmlElement("can_direct_pay_msg")]
        public string CanDirectPayMsg { get; set; }

        /// <summary>
        /// 保司类型
        /// </summary>
        [XmlElement("company_type")]
        public string CompanyType { get; set; }

        /// <summary>
        /// 产品编码
        /// </summary>
        [XmlElement("dplan_code")]
        public string DplanCode { get; set; }

        /// <summary>
        /// 产品名称
        /// </summary>
        [XmlElement("dplan_name")]
        public string DplanName { get; set; }

        /// <summary>
        /// null
        /// </summary>
        [XmlArray("duty_residue_amount_list")]
        [XmlArrayItem("duty_residue_amount")]
        public List<DutyResidueAmount> DutyResidueAmountList { get; set; }

        /// <summary>
        /// 电子保单详情，URL链接
        /// </summary>
        [XmlElement("electronic_policy_url")]
        public string ElectronicPolicyUrl { get; set; }

        /// <summary>
        /// 保单起期，格式：yyyy-MM-dd HH:mm:ss
        /// </summary>
        [XmlElement("end_date")]
        public string EndDate { get; set; }

        /// <summary>
        /// 是否退保标识
        /// </summary>
        [XmlElement("end_ind")]
        public string EndInd { get; set; }

        /// <summary>
        /// 用于理赔理算时的扩展信息透传
        /// </summary>
        [XmlElement("ext_json")]
        public string ExtJson { get; set; }

        /// <summary>
        /// Y-是  N-否
        /// </summary>
        [XmlElement("hang_ind")]
        public string HangInd { get; set; }

        /// <summary>
        /// 挂起原因
        /// </summary>
        [XmlElement("hang_reason")]
        public string HangReason { get; set; }

        /// <summary>
        /// 是否存在在途理赔
        /// </summary>
        [XmlElement("has_claims")]
        public string HasClaims { get; set; }

        /// <summary>
        /// 是否在途Y-是  N-否
        /// </summary>
        [XmlElement("has_preservation")]
        public string HasPreservation { get; set; }

        /// <summary>
        /// null
        /// </summary>
        [XmlArray("person_list")]
        [XmlArrayItem("policy_person_info")]
        public List<PolicyPersonInfo> PersonList { get; set; }

        /// <summary>
        /// 保单号
        /// </summary>
        [XmlElement("policy_no")]
        public string PolicyNo { get; set; }

        /// <summary>
        /// 保单类型
        /// </summary>
        [XmlElement("policy_type")]
        public string PolicyType { get; set; }

        /// <summary>
        /// 是否续保标识
        /// </summary>
        [XmlElement("renewed_ind")]
        public string RenewedInd { get; set; }

        /// <summary>
        /// 当前生效保单剩余免赔额，单位：元，保留俩位小数
        /// </summary>
        [XmlElement("res_deductible_excess")]
        public string ResDeductibleExcess { get; set; }

        /// <summary>
        /// 权益同步流水号
        /// </summary>
        [XmlElement("serial_no")]
        public string SerialNo { get; set; }

        /// <summary>
        /// 主保单号，加油包场景会有主子保单
        /// </summary>
        [XmlElement("source_policy_no")]
        public string SourcePolicyNo { get; set; }

        /// <summary>
        /// 保单起期，格式：yyyy-MM-dd HH:mm:ss
        /// </summary>
        [XmlElement("start_date")]
        public string StartDate { get; set; }

        /// <summary>
        /// 保单状态
        /// </summary>
        [XmlElement("status")]
        public string Status { get; set; }

        /// <summary>
        /// 退保原因，按照:「退保类型-退保原因」的格式
        /// </summary>
        [XmlElement("surrender_reason")]
        public string SurrenderReason { get; set; }

        /// <summary>
        /// 退保时间
        /// </summary>
        [XmlElement("surrender_time")]
        public string SurrenderTime { get; set; }

        /// <summary>
        /// 中止原因文本描述
        /// </summary>
        [XmlElement("suspended_reason")]
        public string SuspendedReason { get; set; }

        /// <summary>
        /// 中止时间
        /// </summary>
        [XmlElement("suspended_time")]
        public string SuspendedTime { get; set; }

        /// <summary>
        /// 保单生效标识
        /// </summary>
        [XmlElement("valid_ind")]
        public string ValidInd { get; set; }
    }
}
