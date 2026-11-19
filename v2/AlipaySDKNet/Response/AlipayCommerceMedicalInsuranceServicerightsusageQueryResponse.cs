using System;
using System.Xml.Serialization;

namespace Aop.Api.Response
{
    /// <summary>
    /// AlipayCommerceMedicalInsuranceServicerightsusageQueryResponse.
    /// </summary>
    public class AlipayCommerceMedicalInsuranceServicerightsusageQueryResponse : AopResponse
    {
        /// <summary>
        /// 服务剩余次数，-1为无限次
        /// </summary>
        [XmlElement("available_stock")]
        public string AvailableStock { get; set; }

        /// <summary>
        /// 回传事件ID
        /// </summary>
        [XmlElement("event_id")]
        public string EventId { get; set; }

        /// <summary>
        /// 服务首次使用时间
        /// </summary>
        [XmlElement("first_use_time")]
        public string FirstUseTime { get; set; }

        /// <summary>
        /// 履约数据集
        /// </summary>
        [XmlElement("fulfillment_data")]
        public string FulfillmentData { get; set; }

        /// <summary>
        /// 履约单ID
        /// </summary>
        [XmlElement("fulfillment_id")]
        public string FulfillmentId { get; set; }

        /// <summary>
        /// 服务项名称
        /// </summary>
        [XmlElement("fulfillment_name")]
        public string FulfillmentName { get; set; }

        /// <summary>
        /// 履约状态
        /// </summary>
        [XmlElement("fulfillment_status")]
        public string FulfillmentStatus { get; set; }

        /// <summary>
        /// 履约类型
        /// </summary>
        [XmlElement("fulfillment_type")]
        public string FulfillmentType { get; set; }

        /// <summary>
        /// 事件发生时间
        /// </summary>
        [XmlElement("occur_time")]
        public string OccurTime { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        [XmlElement("open_id")]
        public string OpenId { get; set; }

        /// <summary>
        /// 权益流水号
        /// </summary>
        [XmlElement("out_unique_biz_no")]
        public string OutUniqueBizNo { get; set; }

        /// <summary>
        /// 服务项ID
        /// </summary>
        [XmlElement("service_item_id")]
        public string ServiceItemId { get; set; }

        /// <summary>
        /// 业务唯一单号
        /// </summary>
        [XmlElement("unique_biz_no")]
        public string UniqueBizNo { get; set; }

        /// <summary>
        /// 服务已使用次数
        /// </summary>
        [XmlElement("used_times")]
        public string UsedTimes { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        [XmlElement("user_id")]
        public string UserId { get; set; }
    }
}
