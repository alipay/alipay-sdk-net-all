using System;
using System.Xml.Serialization;
using System.Collections.Generic;
using Aop.Api.Domain;

namespace Aop.Api.Response
{
    /// <summary>
    /// AlipayCommerceMedicalDoctorAgentBatchqueryResponse.
    /// </summary>
    public class AlipayCommerceMedicalDoctorAgentBatchqueryResponse : AopResponse
    {
        /// <summary>
        /// null
        /// </summary>
        [XmlArray("agent_info_list")]
        [XmlArrayItem("doctor_agent_info")]
        public List<DoctorAgentInfo> AgentInfoList { get; set; }
    }
}
