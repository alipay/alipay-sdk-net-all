using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// InvoiceGasStationInfoDTO Data Structure.
    /// </summary>
    [Serializable]
    public class InvoiceGasStationInfoDTO : AopObject
    {
        /// <summary>
        /// 支付渠道
        /// </summary>
        [XmlElement("channel_type")]
        public string ChannelType { get; set; }

        /// <summary>
        /// 加油枪号
        /// </summary>
        [XmlElement("gas_gun_no")]
        public string GasGunNo { get; set; }

        /// <summary>
        /// 加油油站的名称
        /// </summary>
        [XmlElement("gas_station_name")]
        public string GasStationName { get; set; }

        /// <summary>
        /// 加油油站的税号
        /// </summary>
        [XmlElement("gas_station_tax_no")]
        public string GasStationTaxNo { get; set; }

        /// <summary>
        /// 开票触发方式
        /// </summary>
        [XmlElement("invoice_trigger_type")]
        public string InvoiceTriggerType { get; set; }

        /// <summary>
        /// 不含税总额，单位元
        /// </summary>
        [XmlElement("item_amount")]
        public string ItemAmount { get; set; }

        /// <summary>
        /// 商品数量
        /// </summary>
        [XmlElement("item_num")]
        public string ItemNum { get; set; }

        /// <summary>
        /// 开票订单状态
        /// </summary>
        [XmlElement("order_status")]
        public string OrderStatus { get; set; }

        /// <summary>
        /// 支付时间
        /// </summary>
        [XmlElement("pay_time")]
        public string PayTime { get; set; }

        /// <summary>
        /// 加油车辆车牌号
        /// </summary>
        [XmlElement("plate_no")]
        public string PlateNo { get; set; }

        /// <summary>
        /// 对应的商品明细序号
        /// </summary>
        [XmlElement("related_item_serial_no")]
        public long RelatedItemSerialNo { get; set; }

        /// <summary>
        /// 成品油明细序号
        /// </summary>
        [XmlElement("serial_no")]
        public long SerialNo { get; set; }

        /// <summary>
        /// 交易流水号（商户订单号）
        /// </summary>
        [XmlElement("trade_biz_no")]
        public string TradeBizNo { get; set; }

        /// <summary>
        /// 交易（支付）单号
        /// </summary>
        [XmlElement("trade_no")]
        public string TradeNo { get; set; }

        /// <summary>
        /// 交易产品
        /// </summary>
        [XmlElement("trade_product")]
        public string TradeProduct { get; set; }

        /// <summary>
        /// 不含税单价，单位元
        /// </summary>
        [XmlElement("unit_price")]
        public string UnitPrice { get; set; }
    }
}
