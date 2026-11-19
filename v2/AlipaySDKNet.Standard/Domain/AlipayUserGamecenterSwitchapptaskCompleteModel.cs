using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// AlipayUserGamecenterSwitchapptaskCompleteModel Data Structure.
    /// </summary>
    [Serializable]
    public class AlipayUserGamecenterSwitchapptaskCompleteModel : AopObject
    {
        /// <summary>
        /// 支付宝通过跳转链接传递的活动标识，用于定位用户参与的换端活动。合作方原样回传，无默认值。
        /// </summary>
        [XmlElement("activity_id")]
        public string ActivityId { get; set; }

        /// <summary>
        /// 支付宝通过跳转链接传递的任务标识，用于定位用户完成的换端任务。合作方原样回传，无默认值。
        /// </summary>
        [XmlElement("task_id")]
        public string TaskId { get; set; }

        /// <summary>
        /// 支付宝生成并通过跳转链接传递给合作方的用户令牌，用于识别本次换端任务对应的用户。合作方在任务完成后原样回传，无默认值。
        /// </summary>
        [XmlElement("user_token")]
        public string UserToken { get; set; }
    }
}
