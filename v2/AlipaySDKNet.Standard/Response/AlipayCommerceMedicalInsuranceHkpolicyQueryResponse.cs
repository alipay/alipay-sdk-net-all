using System;
using System.Xml.Serialization;
using System.Collections.Generic;
using Aop.Api.Domain;

namespace Aop.Api.Response
{
    /// <summary>
    /// AlipayCommerceMedicalInsuranceHkpolicyQueryResponse.
    /// </summary>
    public class AlipayCommerceMedicalInsuranceHkpolicyQueryResponse : AopResponse
    {
        /// <summary>
        /// null
        /// </summary>
        [XmlArray("policy_info_list")]
        [XmlArrayItem("policy_info")]
        public List<PolicyInfo> PolicyInfoList { get; set; }
    }
}
