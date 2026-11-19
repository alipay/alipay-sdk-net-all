using System;
using System.Xml.Serialization;

namespace Aop.Api.Response
{
    /// <summary>
    /// AlipayCommerceCareerOpenbaseFollowupQueryResponse.
    /// </summary>
    public class AlipayCommerceCareerOpenbaseFollowupQueryResponse : AopResponse
    {
        /// <summary>
        /// 由支付宝的对接人提供的 版本ID标识
        /// </summary>
        [XmlElement("artifact_id")]
        public string ArtifactId { get; set; }

        /// <summary>
        /// 终态分类：status=ENDED 时必填(恒有值,回告仅随终态推送)。取值 ENDED=自然完成 / TIMEOUT=超时 / CANCELLED=客户取消(预留,当前抑制不推送) / REJECTED=执行域拒收。与   status/executionNo 正交。
        /// </summary>
        [XmlElement("ended_type")]
        public string EndedType { get; set; }

        /// <summary>
        /// 平台任务号，用于回告与计费对账。查询、取消以 outBizNo 定位。
        /// </summary>
        [XmlElement("order_no")]
        public string OrderNo { get; set; }

        /// <summary>
        /// 原样回传客户业务单号。
        /// </summary>
        [XmlElement("out_biz_no")]
        public string OutBizNo { get; set; }

        /// <summary>
        /// 由支付宝的对接人提供的 跟进场景ID标识
        /// </summary>
        [XmlElement("plan_id")]
        public string PlanId { get; set; }

        /// <summary>
        /// 跟进任务的状态
        /// </summary>
        [XmlElement("status")]
        public string Status { get; set; }
    }
}
