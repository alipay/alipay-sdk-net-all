using System;
using System.Xml.Serialization;
using System.Collections.Generic;
using Aop.Api.Domain;

namespace Aop.Api.Response
{
    /// <summary>
    /// AlipayCommerceCareerJobinterviewQueryResponse.
    /// </summary>
    public class AlipayCommerceCareerJobinterviewQueryResponse : AopResponse
    {
        /// <summary>
        /// 候选人基本信息
        /// </summary>
        [XmlElement("basic_info")]
        public BasicInfo BasicInfo { get; set; }

        /// <summary>
        /// null
        /// </summary>
        [XmlArray("elimination_rule_detail")]
        [XmlArrayItem("elimination_rule_detail_item")]
        public List<EliminationRuleDetailItem> EliminationRuleDetail { get; set; }

        /// <summary>
        /// 发起本次候选人邀约的时间
        /// </summary>
        [XmlElement("initiate_start_time")]
        public string InitiateStartTime { get; set; }

        /// <summary>
        /// 面试状态为FINISHED 时返回，面试详情信息
        /// </summary>
        [XmlElement("interview_detail")]
        public InterviewDetail InterviewDetail { get; set; }

        /// <summary>
        /// 候选人完成作答的时间，不等同于报告生成时间。
        /// </summary>
        [XmlElement("interview_end_time")]
        public string InterviewEndTime { get; set; }

        /// <summary>
        /// 面试状态为FINISHED 时返回，PASS 通过，NOT_PASS 不通过，PENDINGAI 待定。
        /// </summary>
        [XmlElement("interview_qualified")]
        public string InterviewQualified { get; set; }

        /// <summary>
        /// 候选人开始面试的时间。
        /// </summary>
        [XmlElement("interview_start_time")]
        public string InterviewStartTime { get; set; }

        /// <summary>
        /// 面试状态为FINISHED 时返回，面试表现的总体评价。
        /// </summary>
        [XmlElement("interview_summary")]
        public string InterviewSummary { get; set; }

        /// <summary>
        /// 查询到订单时返回；status=NOT_CREATED 时不返回。
        /// </summary>
        [XmlElement("order_no")]
        public string OrderNo { get; set; }

        /// <summary>
        /// 原样返回查询请求中的商户业务流水号。
        /// </summary>
        [XmlElement("out_biz_no")]
        public string OutBizNo { get; set; }

        /// <summary>
        /// 面试状态为FINISHED 时返回，报告有效截止时间。
        /// </summary>
        [XmlElement("report_expire_time")]
        public string ReportExpireTime { get; set; }

        /// <summary>
        /// 面试状态为FINISHED 时返回，报告生成时间。
        /// </summary>
        [XmlElement("report_generation_time")]
        public string ReportGenerationTime { get; set; }

        /// <summary>
        /// null
        /// </summary>
        [XmlArray("report_url_list")]
        [XmlArrayItem("report_url_item")]
        public List<ReportUrlItem> ReportUrlList { get; set; }

        /// <summary>
        /// 面试状态为FINISHED 时返回，面试得分。
        /// </summary>
        [XmlElement("score")]
        public long Score { get; set; }

        /// <summary>
        /// 面试状态为FINISHED 时返回，社会风险信息
        /// </summary>
        [XmlElement("social_risk_info")]
        public SocialRiskInfo SocialRiskInfo { get; set; }

        /// <summary>
        /// AI面试状态。
        /// </summary>
        [XmlElement("status")]
        public string Status { get; set; }
    }
}
