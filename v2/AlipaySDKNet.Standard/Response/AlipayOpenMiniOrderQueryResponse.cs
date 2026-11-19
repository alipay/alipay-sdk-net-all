using System;
using System.Xml.Serialization;
using System.Collections.Generic;
using Aop.Api.Domain;

namespace Aop.Api.Response
{
    /// <summary>
    /// AlipayOpenMiniOrderQueryResponse.
    /// </summary>
    public class AlipayOpenMiniOrderQueryResponse : AopResponse
    {
        /// <summary>
        /// 订单受理信息，租赁类型订单且通过快捷下单场景特有
        /// </summary>
        [XmlElement("accept_info")]
        public AcceptInfoVO AcceptInfo { get; set; }

        /// <summary>
        /// 收货地址
        /// </summary>
        [XmlElement("address_info")]
        public AddressInfoVO AddressInfo { get; set; }

        /// <summary>
        /// 酒店预订信息
        /// </summary>
        [XmlElement("booking_info")]
        public BookingInfoDTO BookingInfo { get; set; }

        /// <summary>
        /// 买家联系人信息，本地生活商品使用
        /// </summary>
        [XmlElement("contact_info")]
        public ContactInfoVO ContactInfo { get; set; }

        /// <summary>
        /// 创建时间，yyyy-MM-dd HH:mm:ss
        /// </summary>
        [XmlElement("create_time")]
        public string CreateTime { get; set; }

        /// <summary>
        /// 默认退货地址
        /// </summary>
        [XmlElement("default_receiving_address")]
        public AddressInfoVO DefaultReceivingAddress { get; set; }

        /// <summary>
        /// 履约信息
        /// </summary>
        [XmlElement("delivery_detail")]
        public DeliveryDetailInfoVO DeliveryDetail { get; set; }

        /// <summary>
        /// 扩展信息
        /// </summary>
        [XmlElement("ext_info")]
        public MiniOrderExtInfoVO ExtInfo { get; set; }

        /// <summary>
        /// 订单来源渠道信息
        /// </summary>
        [XmlElement("landing_channel_info")]
        public LandingChannelInfoVO LandingChannelInfo { get; set; }

        /// <summary>
        /// 订单类型
        /// </summary>
        [XmlElement("merchant_biz_type")]
        public string MerchantBizType { get; set; }

        /// <summary>
        /// 用户openId
        /// </summary>
        [XmlElement("open_id")]
        public string OpenId { get; set; }

        /// <summary>
        /// 订单取消信息
        /// </summary>
        [XmlElement("order_cancel_info")]
        public OrderCancelInfo OrderCancelInfo { get; set; }

        /// <summary>
        /// 订单详细数据
        /// </summary>
        [XmlElement("order_detail")]
        public OrderDetailInfoVO OrderDetail { get; set; }

        /// <summary>
        /// 平台订单号
        /// </summary>
        [XmlElement("order_id")]
        public string OrderId { get; set; }

        /// <summary>
        /// 商家自定义订单ID(字符仅支持下划线字母数字，长度小于128个字符）
        /// </summary>
        [XmlElement("out_order_id")]
        public string OutOrderId { get; set; }

        /// <summary>
        /// 商家小程序对应的订单详情页路径地址
        /// </summary>
        [XmlElement("path")]
        public string Path { get; set; }

        /// <summary>
        /// 确认收货时间
        /// </summary>
        [XmlElement("receive_time")]
        public string ReceiveTime { get; set; }

        /// <summary>
        /// 退款信息
        /// </summary>
        [XmlElement("refund_info")]
        public RefundInfoVO RefundInfo { get; set; }

        /// <summary>
        /// 租赁信息
        /// </summary>
        [XmlElement("rent_info")]
        public RentInfoVO RentInfo { get; set; }

        /// <summary>
        /// 发货地址信息
        /// </summary>
        [XmlElement("send_address_info")]
        public MiniOrderAddressInfoDTO SendAddressInfo { get; set; }

        /// <summary>
        /// 结算方式
        /// </summary>
        [XmlElement("settle_type")]
        public string SettleType { get; set; }

        /// <summary>
        /// 门店信息
        /// </summary>
        [XmlElement("shop_info")]
        public ShopInfoDTO ShopInfo { get; set; }

        /// <summary>
        /// 阶段付款计划列表
        /// </summary>
        [XmlArray("stage_pay_plans")]
        [XmlArrayItem("stage_pay_plan_v_o")]
        public List<StagePayPlanVO> StagePayPlans { get; set; }

        /// <summary>
        /// 订单状态
        /// </summary>
        [XmlElement("status")]
        public string Status { get; set; }

        /// <summary>
        /// 店铺信息
        /// </summary>
        [XmlElement("store_info")]
        public BizUnitInfoVO StoreInfo { get; set; }

        /// <summary>
        /// 支付单号，支付成功后会该字段会有值
        /// </summary>
        [XmlElement("trade_no")]
        public string TradeNo { get; set; }

        /// <summary>
        /// 蚂蚁统一会员ID
        /// </summary>
        [XmlElement("user_id")]
        public string UserId { get; set; }

        /// <summary>
        /// 虚拟履约账户信息
        /// </summary>
        [XmlElement("virtual_deliver_info")]
        public VirtualDeliverInfoVO VirtualDeliverInfo { get; set; }
    }
}
