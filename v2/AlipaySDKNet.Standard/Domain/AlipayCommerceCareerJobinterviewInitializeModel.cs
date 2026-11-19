using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// AlipayCommerceCareerJobinterviewInitializeModel Data Structure.
    /// </summary>
    [Serializable]
    public class AlipayCommerceCareerJobinterviewInitializeModel : AopObject
    {
        /// <summary>
        /// 用于报告上岗位展示。不传则默认展示用户面试过程中授权的身份证ID。枚举：MALE（男）、FEMALE（女）
        /// </summary>
        [XmlElement("candidate_gender")]
        public string CandidateGender { get; set; }

        /// <summary>
        /// 用于报告上岗位展示。不传则默认展示用户面试过程中授权的身份证ID。传入后可用于配置与用户面试过程中授权的身份证ID一致性校验
        /// </summary>
        [XmlElement("candidate_id_card")]
        public string CandidateIdCard { get; set; }

        /// <summary>
        /// 用于报告上岗位展示。不传则默认展示用户面试过程中授权的姓名。
        /// </summary>
        [XmlElement("candidate_name")]
        public string CandidateName { get; set; }

        /// <summary>
        /// 用于报告上岗位展示。不传则默认展示用户面试过程中授权的手机号。
        /// </summary>
        [XmlElement("candidate_phone")]
        public string CandidatePhone { get; set; }

        /// <summary>
        /// 区分候选人来源，用于按渠道统计分析
        /// </summary>
        [XmlElement("channel")]
        public string Channel { get; set; }

        /// <summary>
        /// 岗位所在城市的行政区划编码，传入后可用于面试题目配置，不同的城市配置不同的面试题。
        /// </summary>
        [XmlElement("job_city_code")]
        public string JobCityCode { get; set; }

        /// <summary>
        /// 商户侧岗位标识。
        /// </summary>
        [XmlElement("job_id")]
        public string JobId { get; set; }

        /// <summary>
        /// 用于报告上岗位展示，应与候选人实际面试岗位保持一致。
        /// </summary>
        [XmlElement("job_name")]
        public string JobName { get; set; }

        /// <summary>
        /// 由商户系统提供，一场面试固定使用一个值。
        /// </summary>
        [XmlElement("out_biz_no")]
        public string OutBizNo { get; set; }

        /// <summary>
        /// 面试流程、面试题和评估策略的配置集合ID，建议与岗位一对一关联。
        /// </summary>
        [XmlElement("room_id")]
        public string RoomId { get; set; }
    }
}
