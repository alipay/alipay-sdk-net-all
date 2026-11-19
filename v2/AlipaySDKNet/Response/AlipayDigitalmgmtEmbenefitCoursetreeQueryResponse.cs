using System;
using System.Xml.Serialization;
using System.Collections.Generic;
using Aop.Api.Domain;

namespace Aop.Api.Response
{
    /// <summary>
    /// AlipayDigitalmgmtEmbenefitCoursetreeQueryResponse.
    /// </summary>
    public class AlipayDigitalmgmtEmbenefitCoursetreeQueryResponse : AopResponse
    {
        /// <summary>
        /// null
        /// </summary>
        [XmlArray("attachments")]
        [XmlArrayItem("y_x_t_attachment_d_t_o")]
        public List<YXTAttachmentDTO> Attachments { get; set; }

        /// <summary>
        /// 课程id
        /// </summary>
        [XmlElement("course_id")]
        public long CourseId { get; set; }

        /// <summary>
        /// 课程名称
        /// </summary>
        [XmlElement("course_name")]
        public string CourseName { get; set; }

        /// <summary>
        /// 课程封面地址；示例地址仅供参考
        /// </summary>
        [XmlElement("image")]
        public string Image { get; set; }

        /// <summary>
        /// 课程状态：ONLINE 上架；OFFLINE 下架
        /// </summary>
        [XmlElement("status")]
        public string Status { get; set; }

        /// <summary>
        /// 租户ID
        /// </summary>
        [XmlElement("tenant_id")]
        public long TenantId { get; set; }

        /// <summary>
        /// 课程视频数
        /// </summary>
        [XmlElement("total_video_count")]
        public long TotalVideoCount { get; set; }
    }
}
