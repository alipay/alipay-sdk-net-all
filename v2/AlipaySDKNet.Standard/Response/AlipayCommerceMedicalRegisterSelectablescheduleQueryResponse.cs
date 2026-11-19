using System;
using System.Xml.Serialization;
using System.Collections.Generic;
using Aop.Api.Domain;

namespace Aop.Api.Response
{
    /// <summary>
    /// AlipayCommerceMedicalRegisterSelectablescheduleQueryResponse.
    /// </summary>
    public class AlipayCommerceMedicalRegisterSelectablescheduleQueryResponse : AopResponse
    {
        /// <summary>
        /// 是否命中已下载阿福人群包
        /// </summary>
        [XmlElement("afu_download_match_crowd")]
        public bool AfuDownloadMatchCrowd { get; set; }

        /// <summary>
        /// 科室名称
        /// </summary>
        [XmlElement("department_name")]
        public string DepartmentName { get; set; }

        /// <summary>
        /// 医生黄页链接
        /// </summary>
        [XmlElement("detail_url")]
        public string DetailUrl { get; set; }

        /// <summary>
        /// 医生简介
        /// </summary>
        [XmlElement("doctor_desc")]
        public string DoctorDesc { get; set; }

        /// <summary>
        /// 医生性别
        /// </summary>
        [XmlElement("doctor_gender")]
        public string DoctorGender { get; set; }

        /// <summary>
        /// 医生id
        /// </summary>
        [XmlElement("doctor_id")]
        public string DoctorId { get; set; }

        /// <summary>
        /// 灵知医生id
        /// </summary>
        [XmlElement("doctor_inner_id")]
        public string DoctorInnerId { get; set; }

        /// <summary>
        /// 医生头像
        /// </summary>
        [XmlElement("doctor_logo")]
        public string DoctorLogo { get; set; }

        /// <summary>
        /// 医生姓名
        /// </summary>
        [XmlElement("doctor_name")]
        public string DoctorName { get; set; }

        /// <summary>
        /// 学术职称
        /// </summary>
        [XmlElement("education_title")]
        public string EducationTitle { get; set; }

        /// <summary>
        /// 切流阿福文案信息
        /// </summary>
        [XmlElement("flow_to_aq_model")]
        public string FlowToAqModel { get; set; }

        /// <summary>
        /// 医生是否存在近14天可用号源
        /// </summary>
        [XmlElement("has_available_source")]
        public bool HasAvailableSource { get; set; }

        /// <summary>
        /// 是否还有更多数据
        /// </summary>
        [XmlElement("has_more")]
        public bool HasMore { get; set; }

        /// <summary>
        /// null
        /// </summary>
        [XmlArray("hospital_dep_feature_tags")]
        [XmlArrayItem("string")]
        public List<string> HospitalDepFeatureTags { get; set; }

        /// <summary>
        /// 医院级别，枚举值 THIRD_CLASS : 三甲 THREE_LEVEL：三级 SECOND_LEVEL：二级 FIRST_LEVEL：一级 HEALTH_CENTER ： 社区卫生服务中心 OTHER ：其他
        /// </summary>
        [XmlElement("hospital_level")]
        public string HospitalLevel { get; set; }

        /// <summary>
        /// 医院名称
        /// </summary>
        [XmlElement("hospital_name")]
        public string HospitalName { get; set; }

        /// <summary>
        /// null
        /// </summary>
        [XmlArray("hospital_register_info_list")]
        [XmlArrayItem("doctor_hospital_schedule_info_d_t_o")]
        public List<DoctorHospitalScheduleInfoDTO> HospitalRegisterInfoList { get; set; }

        /// <summary>
        /// 民营公立
        /// </summary>
        [XmlElement("hospital_type")]
        public string HospitalType { get; set; }

        /// <summary>
        /// 灵知医院主院id
        /// </summary>
        [XmlElement("hospital_uinq_code")]
        public string HospitalUinqCode { get; set; }

        /// <summary>
        /// true-走多isv聚合模式
        /// </summary>
        [XmlElement("muti_isv")]
        public bool MutiIsv { get; set; }

        /// <summary>
        /// 分页key
        /// </summary>
        [XmlElement("page_key")]
        public string PageKey { get; set; }

        /// <summary>
        /// 平台编码
        /// </summary>
        [XmlElement("platform_code")]
        public string PlatformCode { get; set; }

        /// <summary>
        /// 医生擅长
        /// </summary>
        [XmlElement("proficiency")]
        public string Proficiency { get; set; }

        /// <summary>
        /// 医生可选预约信息查询返回属性
        /// </summary>
        [XmlElement("res_prop")]
        public string ResProp { get; set; }

        /// <summary>
        /// 若无排班时，则该字段返回描述内容
        /// </summary>
        [XmlElement("schedule_desc")]
        public string ScheduleDesc { get; set; }

        /// <summary>
        /// scm埋点
        /// </summary>
        [XmlElement("scm_info")]
        public string ScmInfo { get; set; }

        /// <summary>
        /// 二级页key
        /// </summary>
        [XmlElement("second_page_key")]
        public string SecondPageKey { get; set; }

        /// <summary>
        /// null
        /// </summary>
        [XmlArray("service_info_list")]
        [XmlArrayItem("reigster_service_info")]
        public List<ReigsterServiceInfo> ServiceInfoList { get; set; }

        /// <summary>
        /// 医生职称，枚举值： CHIEF_PHYSICIANS ： 主任医师 DEPUTY_CHIEF_PHYSICIANS ：副主任医师 ATTENDING_PHYSICIANS：主治医师 PHYSICIANS ：医师
        /// </summary>
        [XmlElement("title")]
        public string Title { get; set; }

        /// <summary>
        /// 总条数
        /// </summary>
        [XmlElement("total_count")]
        public long TotalCount { get; set; }
    }
}
