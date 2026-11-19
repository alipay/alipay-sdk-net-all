using System;
using System.Xml.Serialization;
using System.Collections.Generic;

namespace Aop.Api.Response
{
    /// <summary>
    /// AlipayCommerceMedicalReportCategorytextQueryResponse.
    /// </summary>
    public class AlipayCommerceMedicalReportCategorytextQueryResponse : AopResponse
    {
        /// <summary>
        /// null
        /// </summary>
        [XmlArray("texts")]
        [XmlArrayItem("string")]
        public List<string> Texts { get; set; }
    }
}
