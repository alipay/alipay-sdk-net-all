using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// AlipayCommerceMedicalIsvInquiryorderCreateModel Data Structure.
    /// </summary>
    [Serializable]
    public class AlipayCommerceMedicalIsvInquiryorderCreateModel : AopObject
    {
        /// <summary>
        /// 订单金额 0元默认传0.00 单位：元
        /// </summary>
        [XmlElement("amount")]
        public string Amount { get; set; }

        /// <summary>
        /// aq就诊人id
        /// </summary>
        [XmlElement("aq_patient_id")]
        public string AqPatientId { get; set; }

        /// <summary>
        /// 业务类型 报到：BAODAO_GIVE_TIMES
        /// </summary>
        [XmlElement("business_type")]
        public string BusinessType { get; set; }

        /// <summary>
        /// 头疼
        /// </summary>
        [XmlElement("disease_desc")]
        public string DiseaseDesc { get; set; }

        /// <summary>
        /// 图文问诊：IMAGE_INQUIRY
        /// </summary>
        [XmlElement("inquiry_mode")]
        public string InquiryMode { get; set; }

        /// <summary>
        /// 复诊： FURTHER_CONSULTATION
        /// </summary>
        [XmlElement("inquiry_type")]
        public string InquiryType { get; set; }

        /// <summary>
        /// ISV编码
        /// </summary>
        [XmlElement("isv_code")]
        public string IsvCode { get; set; }

        /// <summary>
        /// 报到送次数默认 IN_INQUIRY
        /// </summary>
        [XmlElement("order_status")]
        public string OrderStatus { get; set; }

        /// <summary>
        /// 三方医生id
        /// </summary>
        [XmlElement("out_doctor_id")]
        public string OutDoctorId { get; set; }

        /// <summary>
        /// 幂等key out_order_id
        /// </summary>
        [XmlElement("out_order_id")]
        public string OutOrderId { get; set; }

        /// <summary>
        /// 2000-01-11
        /// </summary>
        [XmlElement("patient_birthday")]
        public string PatientBirthday { get; set; }

        /// <summary>
        /// 就诊人性别 男：MALE
        /// </summary>
        [XmlElement("patient_gender")]
        public string PatientGender { get; set; }

        /// <summary>
        /// 就诊人姓名
        /// </summary>
        [XmlElement("patient_name")]
        public string PatientName { get; set; }

        /// <summary>
        /// 平台编码
        /// </summary>
        [XmlElement("platform_code")]
        public string PlatformCode { get; set; }

        /// <summary>
        /// 商品id
        /// </summary>
        [XmlElement("service_id")]
        public string ServiceId { get; set; }

        /// <summary>
        /// 阿福userId
        /// </summary>
        [XmlElement("user_id")]
        public string UserId { get; set; }
    }
}
