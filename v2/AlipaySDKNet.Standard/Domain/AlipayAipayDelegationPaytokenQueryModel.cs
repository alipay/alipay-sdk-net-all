using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// AlipayAipayDelegationPaytokenQueryModel Data Structure.
    /// </summary>
    [Serializable]
    public class AlipayAipayDelegationPaytokenQueryModel : AopObject
    {
        /// <summary>
        /// 智能体唯一标识，须与Token绑定的父委托所属智能体一致。
        /// </summary>
        [XmlElement("agent_id")]
        public string AgentId { get; set; }

        /// <summary>
        /// 基于token推进支付的实际调用方
        /// </summary>
        [XmlElement("merchant_pid")]
        public string MerchantPid { get; set; }

        /// <summary>
        /// 委托支付token申请接口返回的凭证，用于查询其绑定信息、状态及有效截止时间。
        /// </summary>
        [XmlElement("pay_token")]
        public string PayToken { get; set; }
    }
}
