using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// AlipayCommerceMedicalCommonReflowCreateormodifyModel Data Structure.
    /// </summary>
    [Serializable]
    public class AlipayCommerceMedicalCommonReflowCreateormodifyModel : AopObject
    {
        /// <summary>
        /// 69码（明细 barcode，取命中订单明细条码）
        /// </summary>
        [XmlElement("bar_code")]
        public string BarCode { get; set; }

        /// <summary>
        /// 渠道（shop_name；如需店铺编码 shop_no 另加字段）
        /// </summary>
        [XmlElement("channel")]
        public string Channel { get; set; }

        /// <summary>
        /// 发货完成时间
        /// </summary>
        [XmlElement("consign_time")]
        public string ConsignTime { get; set; }

        /// <summary>
        /// mac_id（sn_list 口径）
        /// </summary>
        [XmlElement("mac_id")]
        public string MacId { get; set; }

        /// <summary>
        /// 订单创建时间（trade_time）
        /// </summary>
        [XmlElement("order_create_time")]
        public string OrderCreateTime { get; set; }

        /// <summary>
        /// 订单号（明细 src_tid
        /// </summary>
        [XmlElement("order_id")]
        public string OrderId { get; set; }

        /// <summary>
        /// 订单状态
        /// </summary>
        [XmlElement("order_status")]
        public string OrderStatus { get; set; }

        /// <summary>
        /// 订单类型
        /// </summary>
        [XmlElement("order_type")]
        public string OrderType { get; set; }

        /// <summary>
        /// 拼接字段
        /// </summary>
        [XmlElement("param_info")]
        public string ParamInfo { get; set; }

        /// <summary>
        /// 订单支付时间
        /// </summary>
        [XmlElement("pay_time")]
        public string PayTime { get; set; }

        /// <summary>
        /// 订单退款时间
        /// </summary>
        [XmlElement("refund_time")]
        public string RefundTime { get; set; }
    }
}
