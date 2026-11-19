using System;
using System.Xml.Serialization;
using System.Collections.Generic;

namespace Aop.Api.Domain
{
    /// <summary>
    /// AlipayTradeCrowdConsultModel Data Structure.
    /// </summary>
    [Serializable]
    public class AlipayTradeCrowdConsultModel : AopObject
    {
        /// <summary>
        /// 单位元
        /// </summary>
        [XmlElement("average_amount")]
        public string AverageAmount { get; set; }

        /// <summary>
        /// 定义咨询人群场景，如花呗、Z1
        /// </summary>
        [XmlArray("consult_crowd_list")]
        [XmlArrayItem("string")]
        public List<string> ConsultCrowdList { get; set; }

        /// <summary>
        /// 人群推送接口淘侧ab实验切流标识
        /// </summary>
        [XmlArray("experiment_flag")]
        [XmlArrayItem("experiment_object")]
        public List<ExperimentObject> ExperimentFlag { get; set; }

        /// <summary>
        /// 用于标记支付宝用户在应用下的唯一标识
        /// </summary>
        [XmlElement("open_id")]
        public string OpenId { get; set; }

        /// <summary>
        /// 表明这笔请求的场景，目前只支持aacProspectMarketing一个值，表示该场景为AAC潜客营销场景
        /// </summary>
        [XmlElement("scene")]
        public string Scene { get; set; }

        /// <summary>
        /// 表明着笔请求的场景，可以同时包含多个场景，目前支持 AAC潜客营销-aacProspectMarketing 未绑卡人群首绑营销-bindCard
        /// </summary>
        [XmlArray("scene_list")]
        [XmlArrayItem("string")]
        public List<string> SceneList { get; set; }

        /// <summary>
        /// 支付宝用户的userId。
        /// </summary>
        [XmlElement("user_id")]
        public string UserId { get; set; }
    }
}
