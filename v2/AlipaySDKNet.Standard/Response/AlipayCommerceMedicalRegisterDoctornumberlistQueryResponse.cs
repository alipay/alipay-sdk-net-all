using System;
using System.Xml.Serialization;
using System.Collections.Generic;
using Aop.Api.Domain;

namespace Aop.Api.Response
{
    /// <summary>
    /// AlipayCommerceMedicalRegisterDoctornumberlistQueryResponse.
    /// </summary>
    public class AlipayCommerceMedicalRegisterDoctornumberlistQueryResponse : AopResponse
    {
        /// <summary>
        /// 服务商编码
        /// </summary>
        [XmlElement("isv_code")]
        public string IsvCode { get; set; }

        /// <summary>
        /// 平台编码
        /// </summary>
        [XmlElement("platform_code")]
        public string PlatformCode { get; set; }

        /// <summary>
        /// null
        /// </summary>
        [XmlArray("register_clinic_list")]
        [XmlArrayItem("register_clinic")]
        public List<RegisterClinic> RegisterClinicList { get; set; }

        /// <summary>
        /// 医生出诊日期及时间查询返回属性
        /// </summary>
        [XmlElement("res_prop")]
        public string ResProp { get; set; }
    }
}
