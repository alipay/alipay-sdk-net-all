using System;
using System.Xml.Serialization;
using System.Collections.Generic;

namespace Aop.Api.Domain
{
    /// <summary>
    /// AnttechOceanbaseObglobalSfcloudfeereductionCreateModel Data Structure.
    /// </summary>
    [Serializable]
    public class AnttechOceanbaseObglobalSfcloudfeereductionCreateModel : AopObject
    {
        /// <summary>
        /// 申请理由
        /// </summary>
        [XmlElement("apply_reason")]
        public string ApplyReason { get; set; }

        /// <summary>
        /// 申请BD工号
        /// </summary>
        [XmlElement("bd_work_no")]
        public string BdWorkNo { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        [XmlElement("comment")]
        public string Comment { get; set; }

        /// <summary>
        /// null
        /// </summary>
        [XmlArray("competitor_list")]
        [XmlArrayItem("sale_force_competitor_d_t_o")]
        public List<SaleForceCompetitorDTO> CompetitorList { get; set; }

        /// <summary>
        /// 券结束时间
        /// </summary>
        [XmlElement("coupon_end_time")]
        public string CouponEndTime { get; set; }

        /// <summary>
        /// 券名称
        /// </summary>
        [XmlElement("coupon_name")]
        public string CouponName { get; set; }

        /// <summary>
        /// 券开始时间
        /// </summary>
        [XmlElement("coupon_start_time")]
        public string CouponStartTime { get; set; }

        /// <summary>
        /// 券有效期计算方式，沿用现有取值：AbsoluteTime为自定义起止时间，RelativeTime为券到账后按天计算有效期。
        /// </summary>
        [XmlElement("coupon_validity_type")]
        public string CouponValidityType { get; set; }

        /// <summary>
        /// 商机累计年度经常性收入金额，入参单位为美元（USD），不是美分；国内非SLA场景由海图按现有逻辑换算为人民币元。
        /// </summary>
        [XmlElement("cumulative_arr")]
        public string CumulativeArr { get; set; }

        /// <summary>
        /// 券面值金额，以所选预算池及渠道对应币种的主币单位传入，例如人民币元或美元，不传分或美分；币种沿用现有发券配置。
        /// </summary>
        [XmlElement("denomination")]
        public string Denomination { get; set; }

        /// <summary>
        /// null
        /// </summary>
        [XmlArray("instance_id_list")]
        [XmlArrayItem("string")]
        public List<string> InstanceIdList { get; set; }

        /// <summary>
        /// 商机编码，取Salesforce已同步海图商机的Opportunity_Code__c字段。
        /// </summary>
        [XmlElement("leads_code")]
        public string LeadsCode { get; set; }

        /// <summary>
        /// OB的uid
        /// </summary>
        [XmlElement("ob_passport_id")]
        public string ObPassportId { get; set; }

        /// <summary>
        /// null
        /// </summary>
        [XmlArray("pain_spot_list")]
        [XmlArrayItem("string")]
        public List<string> PainSpotList { get; set; }

        /// <summary>
        /// 管理风险与客户预期
        /// </summary>
        [XmlElement("poc_risks_and_expectations")]
        public string PocRisksAndExpectations { get; set; }

        /// <summary>
        /// 测试计划的价值主张
        /// </summary>
        [XmlElement("poc_value_propositions")]
        public string PocValuePropositions { get; set; }

        /// <summary>
        /// 赢单信心程度评估
        /// </summary>
        [XmlElement("poc_win_confidence")]
        public string PocWinConfidence { get; set; }

        /// <summary>
        /// 减免理由
        /// </summary>
        [XmlElement("reduction_reason")]
        public string ReductionReason { get; set; }

        /// <summary>
        /// 站点，沿用现有取值DOMESTIC（国内站）或OVERSEAS（海外站）。
        /// </summary>
        [XmlElement("region")]
        public string Region { get; set; }

        /// <summary>
        /// salesForce侧唯一幂等键
        /// </summary>
        [XmlElement("sales_force_id")]
        public string SalesForceId { get; set; }

        /// <summary>
        /// sf商机项目阶段
        /// </summary>
        [XmlElement("sales_stage")]
        public string SalesStage { get; set; }

        /// <summary>
        /// 三方uid
        /// </summary>
        [XmlElement("third_party_passport_id")]
        public string ThirdPartyPassportId { get; set; }

        /// <summary>
        /// 选择券发至账户时间当日开始时天数
        /// </summary>
        [XmlElement("time_value")]
        public long TimeValue { get; set; }
    }
}
