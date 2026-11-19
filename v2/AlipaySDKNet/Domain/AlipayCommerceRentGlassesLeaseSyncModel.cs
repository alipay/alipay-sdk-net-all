using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// AlipayCommerceRentGlassesLeaseSyncModel Data Structure.
    /// </summary>
    [Serializable]
    public class AlipayCommerceRentGlassesLeaseSyncModel : AopObject
    {
        /// <summary>
        /// 设备名称
        /// </summary>
        [XmlElement("device_name")]
        public string DeviceName { get; set; }

        /// <summary>
        /// 设备SN，眼镜厂商唯一设备号
        /// </summary>
        [XmlElement("device_sn")]
        public string DeviceSn { get; set; }

        /// <summary>
        /// 设备类型
        /// </summary>
        [XmlElement("device_type")]
        public string DeviceType { get; set; }

        /// <summary>
        /// 归还时间，yyyy-MM-dd HH:mm:ss 格式（北京时间）；lease_status=RETURNED 时必填
        /// </summary>
        [XmlElement("end_time")]
        public string EndTime { get; set; }

        /// <summary>
        /// 租赁状态 LEASED 或 RETURNED
        /// </summary>
        [XmlElement("lease_status")]
        public string LeaseStatus { get; set; }

        /// <summary>
        /// 用户支付宝openid
        /// </summary>
        [XmlElement("open_id")]
        public string OpenId { get; set; }

        /// <summary>
        /// 外部租赁订单ID
        /// </summary>
        [XmlElement("order_id")]
        public string OrderId { get; set; }

        /// <summary>
        /// 用户手机号
        /// </summary>
        [XmlElement("phone_no")]
        public string PhoneNo { get; set; }

        /// <summary>
        /// 景区编码
        /// </summary>
        [XmlElement("scenic_area_code")]
        public string ScenicAreaCode { get; set; }

        /// <summary>
        /// 租赁开始时间，yyyy-MM-dd HH:mm:ss 格式（北京时间，如 2026-10-16 09:00:00）
        /// </summary>
        [XmlElement("start_time")]
        public string StartTime { get; set; }

        /// <summary>
        /// 用户支付宝uid
        /// </summary>
        [XmlElement("user_id")]
        public string UserId { get; set; }
    }
}
