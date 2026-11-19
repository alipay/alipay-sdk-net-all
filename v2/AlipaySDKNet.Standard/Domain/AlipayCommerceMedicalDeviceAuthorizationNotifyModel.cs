using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// AlipayCommerceMedicalDeviceAuthorizationNotifyModel Data Structure.
    /// </summary>
    [Serializable]
    public class AlipayCommerceMedicalDeviceAuthorizationNotifyModel : AopObject
    {
        /// <summary>
        /// 阿福 OAuth 授权换码获取的用户标识，用于识别设备所属用户。
        /// </summary>
        [XmlElement("aq_user_id")]
        public string AqUserId { get; set; }

        /// <summary>
        /// 设备实际绑定或解绑时间，采用 ISO 8601 格式，必须携带时区。
        /// </summary>
        [XmlElement("change_at")]
        public string ChangeAt { get; set; }

        /// <summary>
        /// 设备类别：SMART_WATCH 表示智能手表，SMART_BAND 表示手环。
        /// </summary>
        [XmlElement("device_category")]
        public string DeviceCategory { get; set; }

        /// <summary>
        /// 厂商侧设备唯一标识，授权、取消授权及指标数据上报时保持一致。
        /// </summary>
        [XmlElement("device_id")]
        public string DeviceId { get; set; }

        /// <summary>
        /// 厂商定义的设备产品型号。
        /// </summary>
        [XmlElement("device_model")]
        public string DeviceModel { get; set; }

        /// <summary>
        /// 设备的名称，用于设备信息展示。
        /// </summary>
        [XmlElement("device_name")]
        public string DeviceName { get; set; }

        /// <summary>
        /// 设备的蜂窝通信识别码，通常为15位数字，不支持蜂窝通信的设备可不传。
        /// </summary>
        [XmlElement("imei")]
        public string Imei { get; set; }

        /// <summary>
        /// 设备授权操作类型：AUTHORIZE 表示授权，CANCEL 表示取消授权。
        /// </summary>
        [XmlElement("operation_type")]
        public string OperationType { get; set; }
    }
}
