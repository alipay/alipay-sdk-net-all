using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// LandingChannelInfoVO Data Structure.
    /// </summary>
    [Serializable]
    public class LandingChannelInfoVO : AopObject
    {
        /// <summary>
        /// 订单已保存的场景标识，供约定业务识别具体业务场景；不擅自将其等同于交易渠道枚举。仅限特定合作场景使用，非约定接入方请勿误用。
        /// </summary>
        [XmlElement("scene_id")]
        public string SceneId { get; set; }

        /// <summary>
        /// 订单已保存的来源场景上下文，用于约定业务获取店转归因所需信息；本次示例采用 Base64 编码，内容协议由业务约定。仅限特定合作场景使用，非约定接入方请勿误用。
        /// </summary>
        [XmlElement("source_scenario_context")]
        public string SourceScenarioContext { get; set; }

        /// <summary>
        /// 订单已保存的来源场景类型，用于约定业务识别店员推广等成交场景。仅限特定合作场景使用，非约定接入方请勿误用。
        /// </summary>
        [XmlElement("source_scenario_type")]
        public string SourceScenarioType { get; set; }

        /// <summary>
        /// 是否来自闪租频道，标记为联营，值为Y/N
        /// </summary>
        [XmlElement("union_rent_tag")]
        public string UnionRentTag { get; set; }
    }
}
