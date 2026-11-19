using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// AlipayCommerceTransportTaxiTripinvoiceApplyModel Data Structure.
    /// </summary>
    [Serializable]
    public class AlipayCommerceTransportTaxiTripinvoiceApplyModel : AopObject
    {
        /// <summary>
        /// 购买方地址
        /// </summary>
        [XmlElement("buyer_address")]
        public string BuyerAddress { get; set; }

        /// <summary>
        /// 购买方开户行及账号
        /// </summary>
        [XmlElement("buyer_bank_name")]
        public string BuyerBankName { get; set; }

        /// <summary>
        /// 发票抬头名称(购买方名称)，不传默认"个人"
        /// </summary>
        [XmlElement("buyer_name")]
        public string BuyerName { get; set; }

        /// <summary>
        /// 购买方税号(企业抬头时使用)
        /// </summary>
        [XmlElement("buyer_tax_no")]
        public string BuyerTaxNo { get; set; }

        /// <summary>
        /// 城市编码，如 330100
        /// </summary>
        [XmlElement("city_code")]
        public string CityCode { get; set; }

        /// <summary>
        /// 18 位身份证号，用于反查司机账号信息
        /// </summary>
        [XmlElement("driver_id_card")]
        public string DriverIdCard { get; set; }

        /// <summary>
        /// 司机姓名
        /// </summary>
        [XmlElement("driver_name")]
        public string DriverName { get; set; }

        /// <summary>
        /// 支付宝订单号；无则传行程号，服务端生成 outerApplyId 占位
        /// </summary>
        [XmlElement("order_no")]
        public string OrderNo { get; set; }

        /// <summary>
        /// 接收发票的手机号，11 位
        /// </summary>
        [XmlElement("passenger_phone")]
        public string PassengerPhone { get; set; }

        /// <summary>
        /// 销方税号，15/18/20 位
        /// </summary>
        [XmlElement("tax_no")]
        public string TaxNo { get; set; }

        /// <summary>
        /// 抬头类型，不传按默认"个人"开票；CORPORATION 视为企业抬头，税号类型推导为营业执照
        /// </summary>
        [XmlElement("title_type")]
        public string TitleType { get; set; }

        /// <summary>
        /// 行程金额，精确到分，5200(表示 52.00 元)
        /// </summary>
        [XmlElement("trip_amount")]
        public string TripAmount { get; set; }

        /// <summary>
        /// 行程到达地(写入开票 到达地)
        /// </summary>
        [XmlElement("trip_end_location")]
        public string TripEndLocation { get; set; }

        /// <summary>
        /// 行程结束时间(毫秒时间戳，同时作为开票的 receivePay)
        /// </summary>
        [XmlElement("trip_end_time")]
        public string TripEndTime { get; set; }

        /// <summary>
        /// 行程号，无 order_no 时作幂等键
        /// </summary>
        [XmlElement("trip_id")]
        public string TripId { get; set; }

        /// <summary>
        /// 行程出发地(写入开票 出发地)
        /// </summary>
        [XmlElement("trip_start_location")]
        public string TripStartLocation { get; set; }

        /// <summary>
        /// 行程开始时间(毫秒时间戳)
        /// </summary>
        [XmlElement("trip_start_time")]
        public string TripStartTime { get; set; }
    }
}
