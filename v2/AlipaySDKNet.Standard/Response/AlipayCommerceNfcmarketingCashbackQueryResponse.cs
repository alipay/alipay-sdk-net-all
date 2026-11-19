using System;
using System.Xml.Serialization;

namespace Aop.Api.Response
{
    /// <summary>
    /// AlipayCommerceNfcmarketingCashbackQueryResponse.
    /// </summary>
    public class AlipayCommerceNfcmarketingCashbackQueryResponse : AopResponse
    {
        /// <summary>
        /// 待提现金额允许转为可提现的日期
        /// </summary>
        [XmlElement("available_date")]
        public string AvailableDate { get; set; }

        /// <summary>
        /// 业务发生时间
        /// </summary>
        [XmlElement("business_time")]
        public string BusinessTime { get; set; }

        /// <summary>
        /// 最终计算返现金额
        /// </summary>
        [XmlElement("calculated_cashback_amount")]
        public long CalculatedCashbackAmount { get; set; }

        /// <summary>
        /// 返现资格或金额计算原因
        /// </summary>
        [XmlElement("calculated_cashback_amount_reason")]
        public string CalculatedCashbackAmountReason { get; set; }

        /// <summary>
        /// 返现活动业务编码
        /// </summary>
        [XmlElement("campaign_code")]
        public string CampaignCode { get; set; }

        /// <summary>
        /// 活动配置版本号
        /// </summary>
        [XmlElement("campaign_config_version")]
        public long CampaignConfigVersion { get; set; }

        /// <summary>
        /// 用户返现单全局业务编号
        /// </summary>
        [XmlElement("cashback_id")]
        public string CashbackId { get; set; }

        /// <summary>
        /// 返现资金状态
        /// </summary>
        [XmlElement("cashback_status")]
        public string CashbackStatus { get; set; }

        /// <summary>
        /// 返现发放时间
        /// </summary>
        [XmlElement("cashback_time")]
        public string CashbackTime { get; set; }

        /// <summary>
        /// 预计失效时间
        /// </summary>
        [XmlElement("expect_expire_time")]
        public string ExpectExpireTime { get; set; }

        /// <summary>
        /// 扩展参数
        /// </summary>
        [XmlElement("ext_info")]
        public string ExtInfo { get; set; }

        /// <summary>
        /// 已失效返现金额
        /// </summary>
        [XmlElement("invalid_cashback_amount")]
        public long InvalidCashbackAmount { get; set; }

        /// <summary>
        /// 金额失效或关闭原因
        /// </summary>
        [XmlElement("invalid_cashback_amount_reason")]
        public string InvalidCashbackAmountReason { get; set; }

        /// <summary>
        /// 支付宝用户id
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
        /// 订单付款完成时间
        /// </summary>
        [XmlElement("order_paid_time")]
        public string OrderPaidTime { get; set; }

        /// <summary>
        /// 合作方标识
        /// </summary>
        [XmlElement("partner")]
        public string Partner { get; set; }

        /// <summary>
        /// 商品id
        /// </summary>
        [XmlElement("product_id")]
        public string ProductId { get; set; }

        /// <summary>
        /// 商品供给类型
        /// </summary>
        [XmlElement("product_type")]
        public string ProductType { get; set; }

        /// <summary>
        /// 支付宝用户id
        /// </summary>
        [XmlElement("user_id")]
        public string UserId { get; set; }

        /// <summary>
        /// 用户跳转商品时间
        /// </summary>
        [XmlElement("user_jump_time")]
        public string UserJumpTime { get; set; }
    }
}
