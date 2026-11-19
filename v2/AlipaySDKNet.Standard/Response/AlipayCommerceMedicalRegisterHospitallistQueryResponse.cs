using System;
using System.Xml.Serialization;
using System.Collections.Generic;
using Aop.Api.Domain;

namespace Aop.Api.Response
{
    /// <summary>
    /// AlipayCommerceMedicalRegisterHospitallistQueryResponse.
    /// </summary>
    public class AlipayCommerceMedicalRegisterHospitallistQueryResponse : AopResponse
    {
        /// <summary>
        /// 会话id
        /// </summary>
        [XmlElement("chat_id")]
        public string ChatId { get; set; }

        /// <summary>
        /// 是否还有更多数据
        /// </summary>
        [XmlElement("has_more")]
        public bool HasMore { get; set; }

        /// <summary>
        /// null
        /// </summary>
        [XmlArray("hospital_list")]
        [XmlArrayItem("register_hospital_info_d_t_o")]
        public List<RegisterHospitalInfoDTO> HospitalList { get; set; }

        /// <summary>
        /// isv展示信息
        /// </summary>
        [XmlElement("isv_display")]
        public RegisterIsvDisplayVO IsvDisplay { get; set; }

        /// <summary>
        /// 分页key
        /// </summary>
        [XmlElement("page_key")]
        public string PageKey { get; set; }

        /// <summary>
        /// 可挂号医院列表查询返回属性
        /// </summary>
        [XmlElement("res_prop")]
        public string ResProp { get; set; }

        /// <summary>
        /// 二级缓存key
        /// </summary>
        [XmlElement("second_page_key")]
        public string SecondPageKey { get; set; }

        /// <summary>
        /// 排序类型
        /// </summary>
        [XmlElement("sort_type")]
        public string SortType { get; set; }

        /// <summary>
        /// 总条数
        /// </summary>
        [XmlElement("total_count")]
        public long TotalCount { get; set; }

        /// <summary>
        /// 类型，枚举值 LOCAL_HOSPITAL：本地医院 NON_HOSPITAL：其他城市医院
        /// </summary>
        [XmlElement("type")]
        public string Type { get; set; }
    }
}
