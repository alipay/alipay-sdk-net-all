using System;
using System.Xml.Serialization;
using System.Collections.Generic;

namespace Aop.Api.Domain
{
    /// <summary>
    /// RegisterNumber Data Structure.
    /// </summary>
    [Serializable]
    public class RegisterNumber : AopObject
    {
        /// <summary>
        /// 科室id
        /// </summary>
        [XmlElement("department_id")]
        public string DepartmentId { get; set; }

        /// <summary>
        /// 医生id
        /// </summary>
        [XmlElement("doctor_id")]
        public string DoctorId { get; set; }

        /// <summary>
        /// 医院id
        /// </summary>
        [XmlElement("hospital_id")]
        public string HospitalId { get; set; }

        /// <summary>
        /// 服务商编码
        /// </summary>
        [XmlElement("isv_code")]
        public string IsvCode { get; set; }

        /// <summary>
        /// 号源id集合
        /// </summary>
        [XmlArray("number_ids")]
        [XmlArrayItem("string")]
        public List<string> NumberIds { get; set; }

        /// <summary>
        /// 号源序号集合
        /// </summary>
        [XmlArray("number_seq_nos")]
        [XmlArrayItem("string")]
        public List<string> NumberSeqNos { get; set; }

        /// <summary>
        /// 号源排班标签描述
        /// </summary>
        [XmlElement("number_tag_desc")]
        public string NumberTagDesc { get; set; }

        /// <summary>
        /// 时段   上午    下午    晚上
        /// </summary>
        [XmlElement("period")]
        public string Period { get; set; }

        /// <summary>
        /// 平台编码
        /// </summary>
        [XmlElement("platform_code")]
        public string PlatformCode { get; set; }

        /// <summary>
        /// 就诊日期
        /// </summary>
        [XmlElement("register_date")]
        public string RegisterDate { get; set; }

        /// <summary>
        /// 挂号费
        /// </summary>
        [XmlElement("register_fee")]
        public string RegisterFee { get; set; }

        /// <summary>
        /// 排班id
        /// </summary>
        [XmlElement("register_id")]
        public string RegisterId { get; set; }

        /// <summary>
        /// 就诊时间 08:36-09:36 或者  08:36
        /// </summary>
        [XmlElement("register_time")]
        public string RegisterTime { get; set; }

        /// <summary>
        /// 挂号费单位
        /// </summary>
        [XmlElement("unit")]
        public string Unit { get; set; }

        /// <summary>
        /// 初复诊类型 INITIAL_VISIT：初诊 FOLLOW_UP：复诊 INITIAL_AND_FOLLOW_UP：初诊/ 复诊
        /// </summary>
        [XmlElement("visit_type")]
        public string VisitType { get; set; }

        /// <summary>
        /// 初复诊类型描述 INITIAL_VISIT:仅初诊  FOLLOW_UP:仅复诊 INITIAL_AND_FOLLOW_UP: 初复诊均可
        /// </summary>
        [XmlElement("visit_type_desc")]
        public string VisitTypeDesc { get; set; }
    }
}
