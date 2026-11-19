using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// AlipayCommerceNfcmarketingCashbackQueryModel Data Structure.
    /// </summary>
    [Serializable]
    public class AlipayCommerceNfcmarketingCashbackQueryModel : AopObject
    {
        /// <summary>
        /// 用户返现单全局业务编号
        /// </summary>
        [XmlElement("cashback_id")]
        public string CashbackId { get; set; }

        /// <summary>
        /// 开放平台用户id
        /// </summary>
        [XmlElement("open_id")]
        public string OpenId { get; set; }

        /// <summary>
        /// 订单来源
        /// </summary>
        [XmlElement("order_business")]
        public string OrderBusiness { get; set; }

        /// <summary>
        /// 订单id
        /// </summary>
        [XmlElement("order_id")]
        public string OrderId { get; set; }

        /// <summary>
        /// 支付宝用户id
        /// </summary>
        [XmlElement("user_id")]
        public string UserId { get; set; }
    }
}
