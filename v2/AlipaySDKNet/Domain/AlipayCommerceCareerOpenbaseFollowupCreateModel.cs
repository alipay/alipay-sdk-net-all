using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// AlipayCommerceCareerOpenbaseFollowupCreateModel Data Structure.
    /// </summary>
    [Serializable]
    public class AlipayCommerceCareerOpenbaseFollowupCreateModel : AopObject
    {
        /// <summary>
        /// 由支付宝的对接人提供的 版本ID标识
        /// </summary>
        [XmlElement("artifact_id")]
        public string ArtifactId { get; set; }

        /// <summary>
        /// 候选人姓名
        /// </summary>
        [XmlElement("candidate_name")]
        public string CandidateName { get; set; }

        /// <summary>
        /// 候选人手机号
        /// </summary>
        [XmlElement("candidate_phone")]
        public string CandidatePhone { get; set; }

        /// <summary>
        /// 场景扩展变量，类型为 Map<String, String>，键和值均为字符串。调用方可根据场景传入键值对；具体支持的字段及其含义，以对应场景的线下 DSL 配置为准。
        /// </summary>
        [XmlElement("context")]
        public FollowupCreateContext Context { get; set; }

        /// <summary>
        /// 任务截止时间
        /// </summary>
        [XmlElement("deadline")]
        public string Deadline { get; set; }

        /// <summary>
        /// 三方业务单号,appId 下唯一,作为创建幂等键;1~64 位英文字母与数字(纯数字可用、不强制),勿用下划线等符号。
        /// </summary>
        [XmlElement("out_biz_no")]
        public string OutBizNo { get; set; }

        /// <summary>
        /// 由支付宝的对接人提供的 跟进场景ID标识
        /// </summary>
        [XmlElement("plan_id")]
        public string PlanId { get; set; }
    }
}
