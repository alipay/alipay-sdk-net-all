using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// OpenApiGreenBehaviorItem Data Structure.
    /// </summary>
    [Serializable]
    public class OpenApiGreenBehaviorItem : AopObject
    {
        /// <summary>
        /// 行为ID
        /// </summary>
        [XmlElement("behavior_id")]
        public string BehaviorId { get; set; }

        /// <summary>
        /// 行为名称
        /// </summary>
        [XmlElement("behavior_name")]
        public string BehaviorName { get; set; }

        /// <summary>
        /// 行为发生时间
        /// </summary>
        [XmlElement("behavior_time")]
        public string BehaviorTime { get; set; }

        /// <summary>
        /// 行为类型: 包含但不限于:巴士(BUS)/地铁(SUBWAY)等, 仅用作分类, 无强制绑定
        /// </summary>
        [XmlElement("behavior_type")]
        public string BehaviorType { get; set; }

        /// <summary>
        /// 业务单编号
        /// </summary>
        [XmlElement("biz_order_id")]
        public string BizOrderId { get; set; }

        /// <summary>
        /// 碳排放值, 单位：g
        /// </summary>
        [XmlElement("carbon_value")]
        public long CarbonValue { get; set; }

        /// <summary>
        /// 平台编码
        /// </summary>
        [XmlElement("platform_code")]
        public string PlatformCode { get; set; }

        /// <summary>
        /// 建议积分
        /// </summary>
        [XmlElement("suggest_score")]
        public long SuggestScore { get; set; }
    }
}
