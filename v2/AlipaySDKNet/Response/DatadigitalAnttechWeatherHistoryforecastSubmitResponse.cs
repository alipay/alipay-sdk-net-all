using System;
using System.Xml.Serialization;

namespace Aop.Api.Response
{
    /// <summary>
    /// DatadigitalAnttechWeatherHistoryforecastSubmitResponse.
    /// </summary>
    public class DatadigitalAnttechWeatherHistoryforecastSubmitResponse : AopResponse
    {
        /// <summary>
        /// 受理成功后原样返回客户请求ID。此时不等待数据读取或文件生成，请使用该ID调用结果查询接口。
        /// </summary>
        [XmlElement("request_id")]
        public string RequestId { get; set; }
    }
}
