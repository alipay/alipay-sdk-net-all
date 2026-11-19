using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// AlipayTradeSubscriptionMigrationQueryModel Data Structure.
    /// </summary>
    [Serializable]
    public class AlipayTradeSubscriptionMigrationQueryModel : AopObject
    {
        /// <summary>
        /// 支付宝系统中用以唯一标识用户签约记录的编号
        /// </summary>
        [XmlElement("agreement_no")]
        public string AgreementNo { get; set; }

        /// <summary>
        /// 客户id，客户创建接口（alipay.trade.customer.create）返回的客户id
        /// </summary>
        [XmlElement("customer_id")]
        public string CustomerId { get; set; }
    }
}
