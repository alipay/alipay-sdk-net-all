using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// GrandsecurityBizrisksOpinionAlarmQueryModel Data Structure.
    /// </summary>
    [Serializable]
    public class GrandsecurityBizrisksOpinionAlarmQueryModel : AopObject
    {
        /// <summary>
        /// 具体项目参数
        /// </summary>
        [XmlElement("alarm_query")]
        public Object AlarmQuery { get; set; }

        /// <summary>
        /// 结束时间，用于时间范围取值
        /// </summary>
        [XmlElement("end_time_str")]
        public string EndTimeStr { get; set; }

        /// <summary>
        /// 排序方式
        /// </summary>
        [XmlElement("order_bykey")]
        public string OrderBykey { get; set; }

        /// <summary>
        /// 请求id
        /// </summary>
        [XmlElement("request_id")]
        public string RequestId { get; set; }

        /// <summary>
        /// 开始时间，用于时间范围取值
        /// </summary>
        [XmlElement("start_time_str")]
        public string StartTimeStr { get; set; }

        /// <summary>
        /// 舆情平台对应生成的对外开放的团队hashId
        /// </summary>
        [XmlElement("teamhash_id")]
        public string TeamhashId { get; set; }
    }
}
