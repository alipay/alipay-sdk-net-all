using System;
using System.Xml.Serialization;
using System.Collections.Generic;
using Aop.Api.Domain;

namespace Aop.Api.Response
{
    /// <summary>
    /// AlipayFinanceQuotationQuotetradeopenKlineBatchqueryResponse.
    /// </summary>
    public class AlipayFinanceQuotationQuotetradeopenKlineBatchqueryResponse : AopResponse
    {
        /// <summary>
        /// null
        /// </summary>
        [XmlArray("data")]
        [XmlArrayItem("quotation_k_line_d_t_o")]
        public List<QuotationKLineDTO> Data { get; set; }

        /// <summary>
        /// null
        /// </summary>
        [XmlArray("failures")]
        [XmlArrayItem("k_line_failure_open_api_d_t_o")]
        public List<KLineFailureOpenApiDTO> Failures { get; set; }
    }
}
