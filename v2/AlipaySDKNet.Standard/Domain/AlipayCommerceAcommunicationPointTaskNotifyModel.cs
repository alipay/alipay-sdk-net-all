using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// AlipayCommerceAcommunicationPointTaskNotifyModel Data Structure.
    /// </summary>
    [Serializable]
    public class AlipayCommerceAcommunicationPointTaskNotifyModel : AopObject
    {
        /// <summary>
        /// 夺宝任务渠道来源
        /// </summary>
        [XmlElement("chinfo")]
        public string Chinfo { get; set; }

        /// <summary>
        /// 幂等ID
        /// </summary>
        [XmlElement("idp_biz_no")]
        public string IdpBizNo { get; set; }

        /// <summary>
        /// 支付宝用户ID
        /// </summary>
        [XmlElement("open_id")]
        public string OpenId { get; set; }

        /// <summary>
        /// 订单号
        /// </summary>
        [XmlElement("order_no")]
        public string OrderNo { get; set; }

        /// <summary>
        /// 场景值
        /// </summary>
        [XmlElement("scene")]
        public string Scene { get; set; }

        /// <summary>
        /// TELECOM_SMALL 场景：表示面额，传正整数 10、20、30； 夺宝场景：表示奖励数量，单位为个，传正整数
        /// </summary>
        [XmlElement("task_value")]
        public string TaskValue { get; set; }

        /// <summary>
        /// 支付宝用户ID
        /// </summary>
        [XmlElement("user_id")]
        public string UserId { get; set; }
    }
}
