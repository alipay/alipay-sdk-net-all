using System;
using System.Xml.Serialization;

namespace Aop.Api.Response
{
    /// <summary>
    /// AlipayTradeSubscriptionMigrationQueryResponse.
    /// </summary>
    public class AlipayTradeSubscriptionMigrationQueryResponse : AopResponse
    {
        /// <summary>
        /// 迁移状态，迁移成功返回MIGRATED，失败返回FAILED，失败后支持发起迁移重试。
        /// </summary>
        [XmlElement("status")]
        public string Status { get; set; }

        /// <summary>
        /// 支付宝订阅id，用于标识本次迁移成功后生效的订阅，可用于查询订阅详情。
        /// </summary>
        [XmlElement("subscription_id")]
        public string SubscriptionId { get; set; }
    }
}
