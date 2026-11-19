using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// AlipayCommerceEducateStudentverifyPhotoSyncModel Data Structure.
    /// </summary>
    [Serializable]
    public class AlipayCommerceEducateStudentverifyPhotoSyncModel : AopObject
    {
        /// <summary>
        /// 宿主小程序 ID
        /// </summary>
        [XmlElement("isv_app_id")]
        public string IsvAppId { get; set; }

        /// <summary>
        /// 学生 ID（省码 2 位 + 全省统一学号）
        /// </summary>
        [XmlElement("out_student_id")]
        public string OutStudentId { get; set; }

        /// <summary>
        /// 注册底片地址AFTS _URL 当前字段已废弃(该字段有数据泄漏风险，安全组要求废弃，已采用新字段process_file_id代替)
        /// </summary>
        [XmlElement("photo_url")]
        public string PhotoUrl { get; set; }

        /// <summary>
        /// 注册底片地址AFTS的FileID
        /// </summary>
        [XmlElement("process_file_id")]
        public string ProcessFileId { get; set; }
    }
}
