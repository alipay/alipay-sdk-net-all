using System;
using System.Xml.Serialization;
using System.Collections.Generic;

namespace Aop.Api.Domain
{
    /// <summary>
    /// LifeServiceTailPaymentOrder Data Structure.
    /// </summary>
    [Serializable]
    public class LifeServiceTailPaymentOrder : AopObject
    {
        /// <summary>
        /// 取消原因
        /// </summary>
        [XmlElement("cancel_reason")]
        public string CancelReason { get; set; }

        /// <summary>
        /// 原始预约单id
        /// </summary>
        [XmlElement("main_booking_order_id")]
        public string MainBookingOrderId { get; set; }

        /// <summary>
        /// 原始订单id
        /// </summary>
        [XmlElement("main_order_id")]
        public string MainOrderId { get; set; }

        /// <summary>
        /// 尾款的主单类型 LF：表示main_order_id字段需要传入商户在安心生活的订单id MERCHANT：表示main_order_id是商户自己的订单id
        /// </summary>
        [XmlElement("main_order_type")]
        public string MainOrderType { get; set; }

        /// <summary>
        /// 支付宝openid,和payee_uid二选一
        /// </summary>
        [XmlElement("open_id")]
        public string OpenId { get; set; }

        /// <summary>
        /// 格式：yyyy-MM-dd HH:mm:ss
        /// </summary>
        [XmlElement("order_success_time")]
        public string OrderSuccessTime { get; set; }

        /// <summary>
        /// 尾款外部单号，创建尾款单传入的
        /// </summary>
        [XmlElement("out_order_id")]
        public string OutOrderId { get; set; }

        /// <summary>
        /// 格式：yyyy-MM-dd HH:mm:ss
        /// </summary>
        [XmlElement("pay_invalid_time")]
        public string PayInvalidTime { get; set; }

        /// <summary>
        /// 尾款支付人uid，用户支付有值
        /// </summary>
        [XmlElement("payee_uid")]
        public string PayeeUid { get; set; }

        /// <summary>
        /// 服务描述
        /// </summary>
        [XmlElement("service_desc")]
        public string ServiceDesc { get; set; }

        /// <summary>
        /// null
        /// </summary>
        [XmlArray("service_programs")]
        [XmlArrayItem("life_service_tail_payment_service_program")]
        public List<LifeServiceTailPaymentServiceProgram> ServicePrograms { get; set; }

        /// <summary>
        /// 尾款结算门店，为空默认按商户结算
        /// </summary>
        [XmlElement("settle_shop_id")]
        public string SettleShopId { get; set; }

        /// <summary>
        /// 尾款id
        /// </summary>
        [XmlElement("tail_payment_id")]
        public string TailPaymentId { get; set; }

        /// <summary>
        /// 尾款单id
        /// </summary>
        [XmlElement("tail_payment_order_id")]
        public string TailPaymentOrderId { get; set; }

        /// <summary>
        /// 尾款单金额，单位：元
        /// </summary>
        [XmlElement("tail_payment_order_price_yuan")]
        public string TailPaymentOrderPriceYuan { get; set; }

        /// <summary>
        /// 尾款单状态
        /// </summary>
        [XmlElement("tail_payment_order_status")]
        public string TailPaymentOrderStatus { get; set; }

        /// <summary>
        /// 当main_order_type=MERCHANT的时候必传，传入的值必须是已经开通的类目的三级类目节点code
        /// </summary>
        [XmlElement("third_category_code")]
        public string ThirdCategoryCode { get; set; }
    }
}
