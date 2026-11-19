using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// AlipayCommerceMedicalPatientsigninPatientdataSendModel Data Structure.
    /// </summary>
    [Serializable]
    public class AlipayCommerceMedicalPatientsigninPatientdataSendModel : AopObject
    {
        /// <summary>
        /// 2088用户
        /// </summary>
        [XmlElement("alipay_user")]
        public string AlipayUser { get; set; }

        /// <summary>
        /// 2089用户
        /// </summary>
        [XmlElement("aq_user")]
        public string AqUser { get; set; }

        /// <summary>
        /// hdf用户id
        /// </summary>
        [XmlElement("hdf_user")]
        public string HdfUser { get; set; }

        /// <summary>
        /// 场景编码
        /// </summary>
        [XmlElement("scene")]
        public string Scene { get; set; }
    }
}
