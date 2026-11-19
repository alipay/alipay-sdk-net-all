using System;
using System.Xml.Serialization;

namespace Aop.Api.Response
{
    /// <summary>
    /// AlipayMarketingPointOrderQueryResponse.
    /// </summary>
    public class AlipayMarketingPointOrderQueryResponse : AopResponse
    {
        /// <summary>
        /// 订单发奖状态，发奖成功：SUCCESS，未发奖：NOT_AWARDED
        /// </summary>
        [XmlElement("award_status")]
        public string AwardStatus { get; set; }

        /// <summary>
        /// 积分兑换活动id
        /// </summary>
        [XmlElement("benefit_id")]
        public string BenefitId { get; set; }

        /// <summary>
        /// 订单卡模板id
        /// </summary>
        [XmlElement("card_template_id")]
        public string CardTemplateId { get; set; }

        /// <summary>
        /// 根兑换订单号
        /// </summary>
        [XmlElement("exchange_order_id")]
        public string ExchangeOrderId { get; set; }

        /// <summary>
        /// 处理中：PROCESSING ； 处理完成 ：COMPLETED
        /// </summary>
        [XmlElement("order_status")]
        public string OrderStatus { get; set; }

        /// <summary>
        /// 订单积分数量，单位：点数
        /// </summary>
        [XmlElement("point_amount")]
        public string PointAmount { get; set; }

        /// <summary>
        /// 优惠券活动id
        /// </summary>
        [XmlElement("voucher_activity_id")]
        public string VoucherActivityId { get; set; }

        /// <summary>
        /// 优惠券模板id
        /// </summary>
        [XmlElement("voucher_template_id")]
        public string VoucherTemplateId { get; set; }

        /// <summary>
        /// 商家优惠券:MERCHANT_ACTIVITY ; 平台优惠券:PLATFORM_ACTIVITY;
        /// </summary>
        [XmlElement("voucher_type")]
        public string VoucherType { get; set; }
    }
}
