using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// AlipayTradeSubscriptionMigrateModel Data Structure.
    /// </summary>
    [Serializable]
    public class AlipayTradeSubscriptionMigrateModel : AopObject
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

        /// <summary>
        /// 待迁移的订阅当期结束时间，格式为yyyy-MM-dd HH:mm:ss。月维度下，当期结束后续费的下一期订阅到期时间，统一按照23:59:59进行默认处理。
        /// </summary>
        [XmlElement("period_end")]
        public string PeriodEnd { get; set; }

        /// <summary>
        /// 当期实际扣款金额，单位分；用于迁移后在订阅侧进行升降机/退款时计算出对应的残值
        /// </summary>
        [XmlElement("period_paid_amount")]
        public long PeriodPaidAmount { get; set; }

        /// <summary>
        /// 待迁移的订阅当期开始时间，格式为yyyy-MM-dd HH:mm:ss
        /// </summary>
        [XmlElement("period_start")]
        public string PeriodStart { get; set; }

        /// <summary>
        /// 当期扣款在支付宝的交易号，用于迁移后在订阅侧进行退款时能关联到原付款订单号
        /// </summary>
        [XmlElement("period_trade_no")]
        public string PeriodTradeNo { get; set; }

        /// <summary>
        /// 价格创建接口（alipay.trade.price.create）返回的价格id，代表本次操作的目标价格信息
        /// </summary>
        [XmlElement("price_id")]
        public string PriceId { get; set; }

        /// <summary>
        /// 迁移目标商户appId，涉及主体变更时需传
        /// </summary>
        [XmlElement("target_app_id")]
        public string TargetAppId { get; set; }

        /// <summary>
        /// 迁移目标商户pid，涉及主体变更时需传
        /// </summary>
        [XmlElement("target_pid")]
        public string TargetPid { get; set; }
    }
}
