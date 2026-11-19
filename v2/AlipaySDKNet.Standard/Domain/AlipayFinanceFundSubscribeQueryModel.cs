using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// AlipayFinanceFundSubscribeQueryModel Data Structure.
    /// </summary>
    [Serializable]
    public class AlipayFinanceFundSubscribeQueryModel : AopObject
    {
        /// <summary>
        /// 查询股票、基金编码
        /// </summary>
        [XmlElement("code")]
        public string Code { get; set; }

        /// <summary>
        /// QWEN_GLASSES
        /// </summary>
        [XmlElement("device_channel")]
        public string DeviceChannel { get; set; }

        /// <summary>
        /// 设备编码
        /// </summary>
        [XmlElement("device_sn")]
        public string DeviceSn { get; set; }

        /// <summary>
        /// 用户支付宝openid
        /// </summary>
        [XmlElement("open_id")]
        public string OpenId { get; set; }

        /// <summary>
        /// 查询股票、基金类型
        /// </summary>
        [XmlElement("type")]
        public string Type { get; set; }

        /// <summary>
        /// 用户支付宝2088uid
        /// </summary>
        [XmlElement("user_id")]
        public string UserId { get; set; }
    }
}
