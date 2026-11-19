using System;
using System.Xml.Serialization;
using System.Collections.Generic;
using Aop.Api.Domain;

namespace Aop.Api.Response
{
    /// <summary>
    /// AlipayCommerceTransportServiceRecommendResponse.
    /// </summary>
    public class AlipayCommerceTransportServiceRecommendResponse : AopResponse
    {
        /// <summary>
        /// 原样返回商户请求号
        /// </summary>
        [XmlElement("out_request_no")]
        public string OutRequestNo { get; set; }

        /// <summary>
        /// 请求链路ID，便于问题排查
        /// </summary>
        [XmlElement("request_trace_id")]
        public string RequestTraceId { get; set; }

        /// <summary>
        /// 可推荐的服务列表
        /// </summary>
        [XmlArray("service_list")]
        [XmlArrayItem("transport_service_recommend_item")]
        public List<TransportServiceRecommendItem> ServiceList { get; set; }
    }
}
