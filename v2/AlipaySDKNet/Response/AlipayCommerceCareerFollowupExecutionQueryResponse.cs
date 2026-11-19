using System;
using System.Xml.Serialization;
using System.Collections.Generic;
using Aop.Api.Domain;

namespace Aop.Api.Response
{
    /// <summary>
    /// AlipayCommerceCareerFollowupExecutionQueryResponse.
    /// </summary>
    public class AlipayCommerceCareerFollowupExecutionQueryResponse : AopResponse
    {
        /// <summary>
        /// 终态描述：status=ENDED 时必填(恒有值,回告仅随终态推送)。取值 ENDED=自然完成 / TIMEOUT=超时 / CANCELLED=客户取消(预留,当前抑制不推送) / REJECTED=执行域拒收。与 status/executionNo 正交。
        /// </summary>
        [XmlElement("ended_type")]
        public string EndedType { get; set; }

        /// <summary>
        /// null
        /// </summary>
        [XmlArray("executions")]
        [XmlArrayItem("followup_execution")]
        public List<FollowupExecution> Executions { get; set; }

        /// <summary>
        /// 平台任务号（18 位纯数字，按字符串处理，勿解析内部结构）；用于回告与计费对账。查询、取消以 outBizNo 定位。
        /// </summary>
        [XmlElement("order_no")]
        public string OrderNo { get; set; }

        /// <summary>
        /// 原样回传三方业务单号。
        /// </summary>
        [XmlElement("out_biz_no")]
        public string OutBizNo { get; set; }

        /// <summary>
        /// 跟进任务状态
        /// </summary>
        [XmlElement("status")]
        public string Status { get; set; }
    }
}
