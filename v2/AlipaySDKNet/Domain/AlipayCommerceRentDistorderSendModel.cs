using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// AlipayCommerceRentDistorderSendModel Data Structure.
    /// </summary>
    [Serializable]
    public class AlipayCommerceRentDistorderSendModel : AopObject
    {
        /// <summary>
        /// 分销订单号
        /// </summary>
        [XmlElement("biz_order_id")]
        public string BizOrderId { get; set; }

        /// <summary>
        /// 渠道买家ID
        /// </summary>
        [XmlElement("channel_buyer_id")]
        public string ChannelBuyerId { get; set; }

        /// <summary>
        /// 渠道订单号
        /// </summary>
        [XmlElement("channel_order_id")]
        public string ChannelOrderId { get; set; }

        /// <summary>
        /// 快递公司编码。传真实快递公司编码（如 SF，可经 alibaba.idle.logistics.companies.query 查询）走快递发货；传固定值 SELF_PICKUP 走自提、INTRA_CITY 走同城配送（均为无需物流发货/虚拟发货）
        /// </summary>
        [XmlElement("delivery_id")]
        public string DeliveryId { get; set; }

        /// <summary>
        /// 分销渠道
        /// </summary>
        [XmlElement("distribution_channel")]
        public string DistributionChannel { get; set; }

        /// <summary>
        /// 发货人地址
        /// </summary>
        [XmlElement("sender_address")]
        public string SenderAddress { get; set; }

        /// <summary>
        /// 行政区划编码 最小行政单位code，若是地区级别，则为地区级别的id；否则为城市级别的id(long型，6位)
        /// </summary>
        [XmlElement("sender_district_code")]
        public string SenderDistrictCode { get; set; }

        /// <summary>
        /// 张三
        /// </summary>
        [XmlElement("sender_name")]
        public string SenderName { get; set; }

        /// <summary>
        /// 发货人手机号
        /// </summary>
        [XmlElement("sender_phone")]
        public string SenderPhone { get; set; }

        /// <summary>
        /// 快递单号。delivery_id 为真实快递公司编码时必填；为 SELF_PICKUP/INTRA_CITY 时可不传。示例：SF123123
        /// </summary>
        [XmlElement("waybill_id")]
        public string WaybillId { get; set; }
    }
}
