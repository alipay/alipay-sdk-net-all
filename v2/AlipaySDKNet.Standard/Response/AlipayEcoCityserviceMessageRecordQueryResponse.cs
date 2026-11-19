using System;
using System.Xml.Serialization;
using System.Collections.Generic;
using Aop.Api.Domain;

namespace Aop.Api.Response
{
    /// <summary>
    /// AlipayEcoCityserviceMessageRecordQueryResponse.
    /// </summary>
    public class AlipayEcoCityserviceMessageRecordQueryResponse : AopResponse
    {
        /// <summary>
        /// null
        /// </summary>
        [XmlArray("data")]
        [XmlArrayItem("message_record_d_t_o")]
        public List<MessageRecordDTO> Data { get; set; }
    }
}
