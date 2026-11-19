using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// AlipayMarketingPointOrderQueryModel Data Structure.
    /// </summary>
    [Serializable]
    public class AlipayMarketingPointOrderQueryModel : AopObject
    {
        /// <summary>
        /// 会员卡模板id
        /// </summary>
        [XmlElement("card_template_id")]
        public string CardTemplateId { get; set; }

        /// <summary>
        /// 用户信息
        /// </summary>
        [XmlElement("card_user_info")]
        public CardUserInfo CardUserInfo { get; set; }

        /// <summary>
        /// 支付宝域内兑换订单号
        /// </summary>
        [XmlElement("exchange_order_id")]
        public string ExchangeOrderId { get; set; }
    }
}
