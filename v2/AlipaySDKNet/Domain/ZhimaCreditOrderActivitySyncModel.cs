using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// ZhimaCreditOrderActivitySyncModel Data Structure.
    /// </summary>
    [Serializable]
    public class ZhimaCreditOrderActivitySyncModel : AopObject
    {
        /// <summary>
        /// 活动标识，必须命中当前服务对应的活动配置
        /// </summary>
        [XmlElement("activity_code")]
        public string ActivityCode { get; set; }

        /// <summary>
        /// 格式建议北京时间 yyyy-MM-dd HH:mm:ss
        /// </summary>
        [XmlElement("expected_deduct_time")]
        public string ExpectedDeductTime { get; set; }

        /// <summary>
        /// 中签为 true，未中签为 false
        /// </summary>
        [XmlElement("lottery_result")]
        public string LotteryResult { get; set; }

        /// <summary>
        /// 用户openid
        /// </summary>
        [XmlElement("open_id")]
        public string OpenId { get; set; }

        /// <summary>
        /// 原预授权下单的外部单号
        /// </summary>
        [XmlElement("out_order_no")]
        public string OutOrderNo { get; set; }

        /// <summary>
        /// 用户uid
        /// </summary>
        [XmlElement("user_id")]
        public string UserId { get; set; }
    }
}
