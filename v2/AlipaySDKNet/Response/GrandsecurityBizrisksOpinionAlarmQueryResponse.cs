using System;
using System.Xml.Serialization;
using Aop.Api.Domain;

namespace Aop.Api.Response
{
    /// <summary>
    /// GrandsecurityBizrisksOpinionAlarmQueryResponse.
    /// </summary>
    public class GrandsecurityBizrisksOpinionAlarmQueryResponse : AopResponse
    {
        /// <summary>
        /// 返回参数
        /// </summary>
        [XmlElement("data")]
        public JSON Data { get; set; }
    }
}
