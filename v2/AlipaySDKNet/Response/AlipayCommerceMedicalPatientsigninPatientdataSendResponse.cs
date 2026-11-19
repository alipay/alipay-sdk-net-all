using System;
using System.Xml.Serialization;

namespace Aop.Api.Response
{
    /// <summary>
    /// AlipayCommerceMedicalPatientsigninPatientdataSendResponse.
    /// </summary>
    public class AlipayCommerceMedicalPatientsigninPatientdataSendResponse : AopResponse
    {
        /// <summary>
        /// 标识
        /// </summary>
        [XmlElement("pushflag")]
        public bool Pushflag { get; set; }
    }
}
