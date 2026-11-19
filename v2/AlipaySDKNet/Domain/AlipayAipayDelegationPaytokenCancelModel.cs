using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// AlipayAipayDelegationPaytokenCancelModel Data Structure.
    /// </summary>
    [Serializable]
    public class AlipayAipayDelegationPaytokenCancelModel : AopObject
    {
        /// <summary>
        /// 智能体唯一标识，须与Token绑定的父委托所属智能体一致。
        /// </summary>
        [XmlElement("agent_id")]
        public string AgentId { get; set; }

        /// <summary>
        /// 基于Token推进支付的实际商户支付宝PID，须与申请Token时绑定的merchant_pid一致。
        /// </summary>
        [XmlElement("merchant_pid")]
        public string MerchantPid { get; set; }

        /// <summary>
        /// 委托支付token申请接口返回的凭证，用于取消单个DPT。NORMAL状态可取消，重复取消幂等成功；FINISH状态不允许取消。
        /// </summary>
        [XmlElement("pay_token")]
        public string PayToken { get; set; }
    }
}
