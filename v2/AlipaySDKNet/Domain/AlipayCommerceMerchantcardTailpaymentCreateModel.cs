using System;
using System.Xml.Serialization;
using System.Collections.Generic;

namespace Aop.Api.Domain
{
    /// <summary>
    /// AlipayCommerceMerchantcardTailpaymentCreateModel Data Structure.
    /// </summary>
    [Serializable]
    public class AlipayCommerceMerchantcardTailpaymentCreateModel : AopObject
    {
        /// <summary>
        /// 预约品必填； 非预约品，不用填
        /// </summary>
        [XmlElement("main_booking_order_id")]
        public string MainBookingOrderId { get; set; }

        /// <summary>
        /// 原始订单id
        /// </summary>
        [XmlElement("main_order_id")]
        public string MainOrderId { get; set; }

        /// <summary>
        /// 尾款的yuan's单类型 LF：表示main_order_id字段需要传入商户在安心生活的订单id MERCHANT：表示main_order_id是商户自己的订单id
        /// </summary>
        [XmlElement("main_order_type")]
        public string MainOrderType { get; set; }

        /// <summary>
        /// 外部订单号
        /// </summary>
        [XmlElement("out_order_id")]
        public string OutOrderId { get; set; }

        /// <summary>
        /// 单位：小时，默认为24小时
        /// </summary>
        [XmlElement("pay_invalid_hours")]
        public long PayInvalidHours { get; set; }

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
        /// 当尾款核销后需要结算到指定门店的时候，传入该值；不传默认按照商户pid结算
        /// </summary>
        [XmlElement("settle_shop_id")]
        public string SettleShopId { get; set; }

        /// <summary>
        /// 单位：元
        /// </summary>
        [XmlElement("tail_payment_order_price_yuan")]
        public string TailPaymentOrderPriceYuan { get; set; }

        /// <summary>
        /// 当main_order_type=MERCHANT的时候必传，传入的值必须是已经开通的类目的三级类目节点code
        /// </summary>
        [XmlElement("third_category_code")]
        public string ThirdCategoryCode { get; set; }
    }
}
