using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// AlipayCommerceEducateRosterDormitoryTransferModel Data Structure.
    /// </summary>
    [Serializable]
    public class AlipayCommerceEducateRosterDormitoryTransferModel : AopObject
    {
        /// <summary>
        /// 学生学号
        /// </summary>
        [XmlElement("employee_no")]
        public string EmployeeNo { get; set; }

        /// <summary>
        /// 学校表示
        /// </summary>
        [XmlElement("inst_id")]
        public string InstId { get; set; }

        /// <summary>
        /// 操作人openapi
        /// </summary>
        [XmlElement("open_id")]
        public string OpenId { get; set; }

        /// <summary>
        /// 目标寝室外部编号
        /// </summary>
        [XmlElement("place_out_biz_no")]
        public string PlaceOutBizNo { get; set; }

        /// <summary>
        /// 原寝室外部编号
        /// </summary>
        [XmlElement("pre_place_out_biz_no")]
        public string PrePlaceOutBizNo { get; set; }

        /// <summary>
        /// 操作人uid
        /// </summary>
        [XmlElement("uid")]
        public string Uid { get; set; }
    }
}
