using System;
using System.Xml.Serialization;

namespace Aop.Api.Response
{
    /// <summary>
    /// AlipayEbppInvoiceEnterpriseinvoiceReissueCreateResponse.
    /// </summary>
    public class AlipayEbppInvoiceEnterpriseinvoiceReissueCreateResponse : AopResponse
    {
        /// <summary>
        /// 申请流水ID
        /// </summary>
        [XmlElement("apply_flow_id")]
        public string ApplyFlowId { get; set; }

        /// <summary>
        /// SUCCESS: 换开成功 ING: 换开中
        /// </summary>
        [XmlElement("apply_status")]
        public string ApplyStatus { get; set; }
    }
}
