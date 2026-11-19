using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// AlipayTradeSubscriptionPaymentsettingSetModel Data Structure.
    /// </summary>
    [Serializable]
    public class AlipayTradeSubscriptionPaymentsettingSetModel : AopObject
    {
        /// <summary>
        /// 付款人的customer_id
        /// </summary>
        [XmlElement("payer_customer_id")]
        public string PayerCustomerId { get; set; }

        /// <summary>
        /// 订阅ID
        /// </summary>
        [XmlElement("subscription_id")]
        public string SubscriptionId { get; set; }
    }
}
