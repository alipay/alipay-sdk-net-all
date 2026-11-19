using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// AlipayCommerceNfcmarketingOrdermessageSyncModel Data Structure.
    /// </summary>
    [Serializable]
    public class AlipayCommerceNfcmarketingOrdermessageSyncModel : AopObject
    {
        /// <summary>
        /// 订单或退款状态原值
        /// </summary>
        [XmlElement("event_status")]
        public string EventStatus { get; set; }

        /// <summary>
        /// 消息方向
        /// </summary>
        [XmlElement("event_type")]
        public string EventType { get; set; }

        /// <summary>
        /// 消息ID
        /// </summary>
        [XmlElement("message_id")]
        public string MessageId { get; set; }

        /// <summary>
        /// 消息内容
        /// </summary>
        [XmlElement("message_info")]
        public string MessageInfo { get; set; }

        /// <summary>
        /// 正向订单ID
        /// </summary>
        [XmlElement("order_no")]
        public string OrderNo { get; set; }

        /// <summary>
        /// 分众唯一标识
        /// </summary>
        [XmlElement("out_biz_no")]
        public string OutBizNo { get; set; }

        /// <summary>
        /// 退款订单ID
        /// </summary>
        [XmlElement("refund_order_no")]
        public string RefundOrderNo { get; set; }

        /// <summary>
        /// 商品营销ID
        /// </summary>
        [XmlElement("session_product_id")]
        public string SessionProductId { get; set; }

        /// <summary>
        /// 消息Topic
        /// </summary>
        [XmlElement("topic")]
        public string Topic { get; set; }
    }
}
