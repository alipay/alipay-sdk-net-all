using System;
using System.Xml.Serialization;
using System.Collections.Generic;
using Aop.Api.Domain;

namespace Aop.Api.Response
{
    /// <summary>
    /// ZhimaCreditEpAssistantCustomerRecommendResponse.
    /// </summary>
    public class ZhimaCreditEpAssistantCustomerRecommendResponse : AopResponse
    {
        /// <summary>
        /// 可核实的数据口径截止日期，格式为yyyy-MM-dd。多源数据无法确定统一截止日期时为null，不使用推荐生成日期代替。示例仅说明日期格式，不代表实际数据截止日期。 无值时字段可省略或返回null；调用方统一按未知处理，不补0或空字符串。
        /// </summary>
        [XmlElement("data_as_of")]
        public string DataAsOf { get; set; }

        /// <summary>
        /// 当前携带结果的原始生成时间，含时区；生成中展示旧结果保留原时间，无可用结果时为null。 无值时字段可省略或返回null；调用方统一按未知处理，不补0或空字符串。
        /// </summary>
        [XmlElement("generated_at")]
        public string GeneratedAt { get; set; }

        /// <summary>
        /// 当前携带推荐结果的批次ID；生成中携带旧结果时返回旧批次ID，无可用结果时为null。不是登录或授权凭证。 无值时字段可省略或返回null；调用方统一按未知处理，不补0或空字符串。
        /// </summary>
        [XmlElement("recommendation_batch_id")]
        public string RecommendationBatchId { get; set; }

        /// <summary>
        /// null
        /// </summary>
        [XmlArray("recommendations")]
        [XmlArrayItem("customer_recommendation")]
        public List<CustomerRecommendation> Recommendations { get; set; }

        /// <summary>
        /// GENERATING状态建议重查等待时间，单位毫秒；即使携带旧结果也返回。READY及EMPTY为null。间隔不保证等待结束后任务完成，具体参数待联调确认。 无值时字段可省略或返回null；调用方统一按未知处理，不补0或空字符串。
        /// </summary>
        [XmlElement("retry_after_ms")]
        public long RetryAfterMs { get; set; }

        /// <summary>
        /// 推荐结果状态：READY表示当前有可展示结果且没有在途更新；GENERATING表示生成中，可以同时携带上一批可展示结果；EMPTY表示生成成功但没有匹配结果。GENERATING时按retry_after_ms有界重查。
        /// </summary>
        [XmlElement("status")]
        public string Status { get; set; }
    }
}
