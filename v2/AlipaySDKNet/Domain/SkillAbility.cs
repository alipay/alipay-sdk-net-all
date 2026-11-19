using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// SkillAbility Data Structure.
    /// </summary>
    [Serializable]
    public class SkillAbility : AopObject
    {
        /// <summary>
        /// 下载地址
        /// </summary>
        [XmlElement("download_url")]
        public string DownloadUrl { get; set; }

        /// <summary>
        /// 文件名
        /// </summary>
        [XmlElement("file_name")]
        public string FileName { get; set; }

        /// <summary>
        /// SKILL.md 文件内容
        /// </summary>
        [XmlElement("skill_md")]
        public string SkillMd { get; set; }
    }
}
