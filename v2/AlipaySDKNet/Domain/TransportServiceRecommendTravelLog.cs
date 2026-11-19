using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// TransportServiceRecommendTravelLog Data Structure.
    /// </summary>
    [Serializable]
    public class TransportServiceRecommendTravelLog : AopObject
    {
        /// <summary>
        /// 乘车金额，单位元
        /// </summary>
        [XmlElement("amount")]
        public string Amount { get; set; }

        /// <summary>
        /// 乘车时间
        /// </summary>
        [XmlElement("biz_time")]
        public string BizTime { get; set; }

        /// <summary>
        /// 出行类型：0-消费，1-公交，2-地铁进站，3-地铁出站，4-公交上车，5-公交下车。
        /// </summary>
        [XmlElement("biz_type")]
        public string BizType { get; set; }

        /// <summary>
        /// 行程记录ID
        /// </summary>
        [XmlElement("log_id")]
        public string LogId { get; set; }
    }
}
