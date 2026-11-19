using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// AlipayCommerceMedicalMedinqpPackagemateriaCreateModel Data Structure.
    /// </summary>
    [Serializable]
    public class AlipayCommerceMedicalMedinqpPackagemateriaCreateModel : AopObject
    {
        /// <summary>
        /// 医生科室
        /// </summary>
        [XmlElement("department")]
        public string Department { get; set; }

        /// <summary>
        /// 医生id
        /// </summary>
        [XmlElement("doctor_id")]
        public string DoctorId { get; set; }

        /// <summary>
        /// 医生头像链接
        /// </summary>
        [XmlElement("doctor_image")]
        public string DoctorImage { get; set; }

        /// <summary>
        /// 医生名称
        /// </summary>
        [XmlElement("doctor_name")]
        public string DoctorName { get; set; }

        /// <summary>
        /// 医生职称
        /// </summary>
        [XmlElement("doctor_title")]
        public string DoctorTitle { get; set; }

        /// <summary>
        /// 医生教学职称
        /// </summary>
        [XmlElement("education_title")]
        public string EducationTitle { get; set; }

        /// <summary>
        /// 医院名称
        /// </summary>
        [XmlElement("hospital_name")]
        public string HospitalName { get; set; }

        /// <summary>
        /// 二维码类型
        /// </summary>
        [XmlElement("qr_type")]
        public long QrType { get; set; }

        /// <summary>
        /// 服务包id
        /// </summary>
        [XmlElement("service_package_id")]
        public string ServicePackageId { get; set; }

        /// <summary>
        /// 服务包类型：1=好大夫服务包，2=履约平台服务包
        /// </summary>
        [XmlElement("service_package_type")]
        public long ServicePackageType { get; set; }
    }
}
