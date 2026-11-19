using System;
using System.Xml.Serialization;
using System.Collections.Generic;
using Aop.Api.Domain;

namespace Aop.Api.Response
{
    /// <summary>
    /// AlipayCommerceMedicalServiceuserUserQueryResponse.
    /// </summary>
    public class AlipayCommerceMedicalServiceuserUserQueryResponse : AopResponse
    {
        /// <summary>
        /// null
        /// </summary>
        [XmlArray("user_ref_list")]
        [XmlArrayItem("user_ref")]
        public List<UserRef> UserRefList { get; set; }
    }
}
