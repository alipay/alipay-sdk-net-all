using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// AlipayOpenSpSkillPreviewGenerateModel Data Structure.
    /// </summary>
    [Serializable]
    public class AlipayOpenSpSkillPreviewGenerateModel : AopObject
    {
        /// <summary>
        /// SKILL能力编码
        /// </summary>
        [XmlElement("ability_code")]
        public string AbilityCode { get; set; }

        /// <summary>
        /// SKILL版本号，不传默认最新版本
        /// </summary>
        [XmlElement("ability_version")]
        public string AbilityVersion { get; set; }

        /// <summary>
        /// 服务商名下操作员
        /// </summary>
        [XmlElement("operator_account")]
        public string OperatorAccount { get; set; }

        /// <summary>
        /// 预览二维码有效时长,默认最大300秒
        /// </summary>
        [XmlElement("timeout_seconds")]
        public string TimeoutSeconds { get; set; }
    }
}
