using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// Promo Data Structure.
    /// </summary>
    [Serializable]
    public class Promo : AopObject
    {
        /// <summary>
        /// 营销描述文案
        /// </summary>
        [XmlElement("description")]
        public string Description { get; set; }

        /// <summary>
        /// 折扣结算金额（含币种 currency 与数值 value）
        /// </summary>
        [XmlElement("discount_amount")]
        public Moneyq DiscountAmount { get; set; }

        /// <summary>
        /// 营销描述文案
        /// </summary>
        [XmlElement("discount_rate")]
        public string DiscountRate { get; set; }

        /// <summary>
        /// 活动/权益生效时间（ISO 8601格式，如 2026-06-11T12:00:00+08:00）
        /// </summary>
        [XmlElement("effective_time")]
        public string EffectiveTime { get; set; }

        /// <summary>
        /// 活动/权益过期时间（ISO 8601格式，如 2026-06-11T12:00:00+08:00）
        /// </summary>
        [XmlElement("expiry_time")]
        public string ExpiryTime { get; set; }

        /// <summary>
        /// 营销活动/权益唯一标识
        /// </summary>
        [XmlElement("promo_id")]
        public string PromoId { get; set; }

        /// <summary>
        /// 营销咨询请求唯一标识，须关联 igtp_promo_consult_record
        /// </summary>
        [XmlElement("promo_request_id")]
        public string PromoRequestId { get; set; }
    }
}
