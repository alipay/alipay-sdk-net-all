using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// AlipayDigitalmgmtEmbenefitCoursetreeQueryModel Data Structure.
    /// </summary>
    [Serializable]
    public class AlipayDigitalmgmtEmbenefitCoursetreeQueryModel : AopObject
    {
        /// <summary>
        /// 课程 id（精确匹配，二选一，优先）通过线下数据提供给用户
        /// </summary>
        [XmlElement("course_id")]
        public long CourseId { get; set; }

        /// <summary>
        /// 课程名（精确匹配，二选一；同名课程返回列表）
        /// </summary>
        [XmlElement("course_name")]
        public string CourseName { get; set; }
    }
}
