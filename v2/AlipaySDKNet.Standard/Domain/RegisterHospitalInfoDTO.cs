using System;
using System.Xml.Serialization;
using System.Collections.Generic;

namespace Aop.Api.Domain
{
    /// <summary>
    /// RegisterHospitalInfoDTO Data Structure.
    /// </summary>
    [Serializable]
    public class RegisterHospitalInfoDTO : AopObject
    {
        /// <summary>
        /// 医院地址
        /// </summary>
        [XmlElement("address")]
        public string Address { get; set; }

        /// <summary>
        /// 非直连号源，光华服务编码
        /// </summary>
        [XmlElement("app_code")]
        public string AppCode { get; set; }

        /// <summary>
        /// 非直连号源，光华服务名称
        /// </summary>
        [XmlElement("app_name")]
        public string AppName { get; set; }

        /// <summary>
        /// 院区名称
        /// </summary>
        [XmlElement("campus_name")]
        public string CampusName { get; set; }

        /// <summary>
        /// 医院类型 MAIN_CAMPUS 主院区 BRANCH_AREA 分院区
        /// </summary>
        [XmlElement("campus_type")]
        public string CampusType { get; set; }

        /// <summary>
        /// null
        /// </summary>
        [XmlArray("depart_feature")]
        [XmlArrayItem("string")]
        public List<string> DepartFeature { get; set; }

        /// <summary>
        /// null
        /// </summary>
        [XmlArray("department")]
        [XmlArrayItem("string")]
        public List<string> Department { get; set; }

        /// <summary>
        /// 医院详情页链接 直连号源：跳转至医院科室列表页 非直连号源：跳转至频道医院挂号主页
        /// </summary>
        [XmlElement("detail_url")]
        public string DetailUrl { get; set; }

        /// <summary>
        /// 直连链接类型：HOS_MAIN_URL：医院主页链接，HOS_DEPART_URL：医院科室列表链接
        /// </summary>
        [XmlElement("detail_url_type")]
        public string DetailUrlType { get; set; }

        /// <summary>
        /// 医院距离 单位：米
        /// </summary>
        [XmlElement("distance")]
        public string Distance { get; set; }

        /// <summary>
        /// null
        /// </summary>
        [XmlArray("feature")]
        [XmlArrayItem("string")]
        public List<string> Feature { get; set; }

        /// <summary>
        /// 医院id
        /// </summary>
        [XmlElement("hospital_id")]
        public string HospitalId { get; set; }

        /// <summary>
        /// 医院简介
        /// </summary>
        [XmlElement("hospital_introduction")]
        public string HospitalIntroduction { get; set; }

        /// <summary>
        /// 医院级别 ALL：全部 三甲：THIRD_CLASS 三级：THREE_LEVEL 二级：SECOND_LEVEL 一级：FIRST_LEVEL 社区卫生服务中心：HEALTH_CENTER 其他：OTHER
        /// </summary>
        [XmlElement("hospital_level")]
        public string HospitalLevel { get; set; }

        /// <summary>
        /// 医院头像
        /// </summary>
        [XmlElement("hospital_logo")]
        public string HospitalLogo { get; set; }

        /// <summary>
        /// 医院名称
        /// </summary>
        [XmlElement("hospital_name")]
        public string HospitalName { get; set; }

        /// <summary>
        /// 行业医院id
        /// </summary>
        [XmlElement("hospital_uniq_code")]
        public string HospitalUniqCode { get; set; }

        /// <summary>
        /// 机构编码
        /// </summary>
        [XmlElement("institution_code")]
        public string InstitutionCode { get; set; }

        /// <summary>
        /// 服务商编码
        /// </summary>
        [XmlElement("isv_code")]
        public string IsvCode { get; set; }

        /// <summary>
        /// 医院位置纬度
        /// </summary>
        [XmlElement("latitude")]
        public string Latitude { get; set; }

        /// <summary>
        /// 医院位置经度
        /// </summary>
        [XmlElement("longitude")]
        public string Longitude { get; set; }

        /// <summary>
        /// 平台编码
        /// </summary>
        [XmlElement("platform_code")]
        public string PlatformCode { get; set; }

        /// <summary>
        /// 1直连 0非直连
        /// </summary>
        [XmlElement("register_flag")]
        public string RegisterFlag { get; set; }
    }
}
