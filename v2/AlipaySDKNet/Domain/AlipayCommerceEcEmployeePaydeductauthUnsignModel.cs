using System;
using System.Xml.Serialization;
using System.Collections.Generic;

namespace Aop.Api.Domain
{
    /// <summary>
    /// AlipayCommerceEcEmployeePaydeductauthUnsignModel Data Structure.
    /// </summary>
    [Serializable]
    public class AlipayCommerceEcEmployeePaydeductauthUnsignModel : AopObject
    {
        /// <summary>
        /// 员工id
        /// </summary>
        [XmlElement("employee_id")]
        public string EmployeeId { get; set; }

        /// <summary>
        /// 企业id
        /// </summary>
        [XmlElement("enterprise_id")]
        public string EnterpriseId { get; set; }

        /// <summary>
        /// null
        /// </summary>
        [XmlArray("receiver_pids")]
        [XmlArrayItem("string")]
        public List<string> ReceiverPids { get; set; }
    }
}
