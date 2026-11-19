using System;
using System.Xml.Serialization;

namespace Aop.Api.Response
{
    /// <summary>
    /// AlipayTradeSubscriptionPaymentsettingSetResponse.
    /// </summary>
    public class AlipayTradeSubscriptionPaymentsettingSetResponse : AopResponse
    {
        /// <summary>
        /// 订阅ID
        /// </summary>
        [XmlElement("subscription_id")]
        public string SubscriptionId { get; set; }
    }
}
