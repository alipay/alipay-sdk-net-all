using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// AlipayCommerceMedicalDeviceSosSendModel Data Structure.
    /// </summary>
    [Serializable]
    public class AlipayCommerceMedicalDeviceSosSendModel : AopObject
    {
        /// <summary>
        /// 本次求助的详细文字地址
        /// </summary>
        [XmlElement("address")]
        public string Address { get; set; }

        /// <summary>
        /// 当前厂商应用下的用户授权标识 aqOpenId；取消时传原求助用户
        /// </summary>
        [XmlElement("aq_user_id")]
        public string AqUserId { get; set; }

        /// <summary>
        /// START 不传；CANCEL 使用原求助返回的援助单号
        /// </summary>
        [XmlElement("assistance_id")]
        public string AssistanceId { get; set; }

        /// <summary>
        /// 与设备绑定时使用的设备标识一致；CANCEL 可不传，传入时须与原援助设备一致
        /// </summary>
        [XmlElement("device_id")]
        public string DeviceId { get; set; }

        /// <summary>
        /// 十进制度数，取值范围为 -90～90
        /// </summary>
        [XmlElement("latitude")]
        public string Latitude { get; set; }

        /// <summary>
        /// 本次定位发生时间，采用带时区的 ISO 8601 格式
        /// </summary>
        [XmlElement("location_at")]
        public string LocationAt { get; set; }

        /// <summary>
        /// 01：WGS84；02：GCJ02；03：BD09
        /// </summary>
        [XmlElement("location_type")]
        public string LocationType { get; set; }

        /// <summary>
        /// 十进制度数，取值范围为 -180～180
        /// </summary>
        [XmlElement("longitude")]
        public string Longitude { get; set; }

        /// <summary>
        /// 带时区的 ISO 8601 时间
        /// </summary>
        [XmlElement("occurred_at")]
        public string OccurredAt { get; set; }

        /// <summary>
        /// START：发起求助；CANCEL：取消求助
        /// </summary>
        [XmlElement("operation_type")]
        public string OperationType { get; set; }
    }
}
