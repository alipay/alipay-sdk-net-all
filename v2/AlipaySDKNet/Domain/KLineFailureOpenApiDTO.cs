using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// KLineFailureOpenApiDTO Data Structure.
    /// </summary>
    [Serializable]
    public class KLineFailureOpenApiDTO : AopObject
    {
        /// <summary>
        /// 批量查询中当前symbol对应的局部失败类型，非整次接口调用的错误码。SYMBOL_NOT_FOUND表示该标的不存在，不重试；UPSTREAM_ERROR表示该标的下游查询异常，可有限重试。未知值按可有限重试处理；旧响应可能不返回。请求级异常使用平台统一错误码。
        /// </summary>
        [XmlElement("failure_type")]
        public string FailureType { get; set; }

        /// <summary>
        /// 批量查询中当前symbol对应的局部失败诊断说明，仅描述该证券的查询结果，不表示整次接口调用失败；成功证券仍在data返回。该文本仅供诊断，重试决策以同条failure_type为准；请求级异常使用平台统一错误码。
        /// </summary>
        [XmlElement("reason")]
        public string Reason { get; set; }

        /// <summary>
        /// 查询失败的证券代码
        /// </summary>
        [XmlElement("symbol")]
        public string Symbol { get; set; }
    }
}
