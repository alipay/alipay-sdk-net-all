using System;
using System.Xml.Serialization;
using System.Collections.Generic;
using Aop.Api.Domain;

namespace Aop.Api.Response
{
    /// <summary>
    /// AnttechOceanbaseDocsyncBanklogQueryResponse.
    /// </summary>
    public class AnttechOceanbaseDocsyncBanklogQueryResponse : AopResponse
    {
        /// <summary>
        /// null
        /// </summary>
        [XmlArray("bank_log_dto_list")]
        [XmlArrayItem("bank_log_open_api_d_t_o")]
        public List<BankLogOpenApiDTO> BankLogDtoList { get; set; }

        /// <summary>
        /// 总条数
        /// </summary>
        [XmlElement("total_items")]
        public long TotalItems { get; set; }
    }
}
