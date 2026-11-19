using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// AlipayCommerceCareerJobinterviewNotifyModel Data Structure.
    /// </summary>
    [Serializable]
    public class AlipayCommerceCareerJobinterviewNotifyModel : AopObject
    {
        /// <summary>
        /// 对AI面试结果的人工复核说明。
        /// </summary>
        [XmlElement("ai_interview_review_reason")]
        public string AiInterviewReviewReason { get; set; }

        /// <summary>
        /// PASS 通过，NOT_PASS 不通过，PENDING 待定。
        /// </summary>
        [XmlElement("ai_interview_review_result")]
        public string AiInterviewReviewResult { get; set; }

        /// <summary>
        /// ONBOARDED：已入职；NOT_ONBOARDED：未入职。
        /// </summary>
        [XmlElement("entry_status")]
        public string EntryStatus { get; set; }

        /// <summary>
        /// 人工面试结果的补充说明。
        /// </summary>
        [XmlElement("manual_interview_reason")]
        public string ManualInterviewReason { get; set; }

        /// <summary>
        /// PASS 通过，NOT_PASS 不通过，PENDING 待定。
        /// </summary>
        [XmlElement("manual_interview_result")]
        public string ManualInterviewResult { get; set; }

        /// <summary>
        /// 平台面试订单号，由AI面试系统生成，与out_biz_no一对一关联。
        /// </summary>
        [XmlElement("order_no")]
        public string OrderNo { get; set; }

        /// <summary>
        /// 由商户系统提供，一场面试固定使用一个值。
        /// </summary>
        [XmlElement("out_biz_no")]
        public string OutBizNo { get; set; }
    }
}
