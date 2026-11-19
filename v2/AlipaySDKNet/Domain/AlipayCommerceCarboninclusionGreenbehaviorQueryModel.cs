using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// AlipayCommerceCarboninclusionGreenbehaviorQueryModel Data Structure.
    /// </summary>
    [Serializable]
    public class AlipayCommerceCarboninclusionGreenbehaviorQueryModel : AopObject
    {
        /// <summary>
        /// 查询时间终点(包含); 需要传yyyy-MM-dd HH:mm:ss格式时间
        /// </summary>
        [XmlElement("end_time")]
        public string EndTime { get; set; }

        /// <summary>
        /// 分页大小
        /// </summary>
        [XmlElement("page_size")]
        public long PageSize { get; set; }

        /// <summary>
        /// 分页游标. 首次查询可以为空
        /// </summary>
        [XmlElement("page_token")]
        public string PageToken { get; set; }

        /// <summary>
        /// 幂等ID长度必须在1到64之间
        /// </summary>
        [XmlElement("request_id")]
        public string RequestId { get; set; }

        /// <summary>
        /// 查询时间起点(包含); 需要传yyyy-MM-dd HH:mm:ss格式时间
        /// </summary>
        [XmlElement("start_time")]
        public string StartTime { get; set; }

        /// <summary>
        /// 用户ID; 业务系统自定的用户标识
        /// </summary>
        [XmlElement("user_code")]
        public string UserCode { get; set; }
    }
}
