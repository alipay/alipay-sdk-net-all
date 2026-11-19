using System;
using System.Xml.Serialization;

namespace Aop.Api.Response
{
    /// <summary>
    /// AlipayCommerceOperationScantradeReportBatchsendResponse.
    /// </summary>
    public class AlipayCommerceOperationScantradeReportBatchsendResponse : AopResponse
    {
        /// <summary>
        /// 成功接收条数
        /// </summary>
        [XmlElement("success_count")]
        public string SuccessCount { get; set; }
    }
}
