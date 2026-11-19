using System;
using System.Xml.Serialization;
using System.Collections.Generic;
using Aop.Api.Domain;

namespace Aop.Api.Response
{
    /// <summary>
    /// AlipayCommerceEducateRosterDormitoryQueryResponse.
    /// </summary>
    public class AlipayCommerceEducateRosterDormitoryQueryResponse : AopResponse
    {
        /// <summary>
        /// null
        /// </summary>
        [XmlArray("candidate_place_list")]
        [XmlArrayItem("place_info")]
        public List<PlaceInfo> CandidatePlaceList { get; set; }

        /// <summary>
        /// 宿舍编号
        /// </summary>
        [XmlElement("current_out_biz_no")]
        public string CurrentOutBizNo { get; set; }

        /// <summary>
        /// 宿舍楼Id
        /// </summary>
        [XmlElement("current_parent_place_id")]
        public string CurrentParentPlaceId { get; set; }

        /// <summary>
        /// 宿舍楼名称
        /// </summary>
        [XmlElement("current_parent_place_name")]
        public string CurrentParentPlaceName { get; set; }

        /// <summary>
        /// 宿舍Id
        /// </summary>
        [XmlElement("current_place_id")]
        public string CurrentPlaceId { get; set; }

        /// <summary>
        /// 宿舍名称
        /// </summary>
        [XmlElement("current_place_name")]
        public string CurrentPlaceName { get; set; }

        /// <summary>
        /// 学号
        /// </summary>
        [XmlElement("employee_no")]
        public string EmployeeNo { get; set; }

        /// <summary>
        /// 学生姓名
        /// </summary>
        [XmlElement("name")]
        public string Name { get; set; }

        /// <summary>
        /// 计算机技术2026级
        /// </summary>
        [XmlElement("node_name")]
        public string NodeName { get; set; }
    }
}
