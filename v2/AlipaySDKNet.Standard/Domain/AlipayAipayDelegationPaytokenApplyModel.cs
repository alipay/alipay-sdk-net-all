using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// AlipayAipayDelegationPaytokenApplyModel Data Structure.
    /// </summary>
    [Serializable]
    public class AlipayAipayDelegationPaytokenApplyModel : AopObject
    {
        /// <summary>
        /// 智能体唯一标识
        /// </summary>
        [XmlElement("agent_id")]
        public string AgentId { get; set; }

        /// <summary>
        /// 对话历史
        /// </summary>
        [XmlElement("conversation_history")]
        public PayTokenConversationHistory ConversationHistory { get; set; }

        /// <summary>
        /// 用户授权的委托任务唯一标识
        /// </summary>
        [XmlElement("delegation_id")]
        public string DelegationId { get; set; }

        /// <summary>
        /// 用户申请dpt的商户订单信息
        /// </summary>
        [XmlElement("order_params")]
        public OrderParams OrderParams { get; set; }
    }
}
