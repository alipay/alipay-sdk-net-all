using System;
using System.Xml.Serialization;

namespace Aop.Api.Response
{
    /// <summary>
    /// AlipaySecurityRiskRiskagentSessionQueryResponse.
    /// </summary>
    public class AlipaySecurityRiskRiskagentSessionQueryResponse : AopResponse
    {
        /// <summary>
        /// 查询终态报告全文;
        /// </summary>
        [XmlElement("result_data")]
        public string ResultData { get; set; }
    }
}
