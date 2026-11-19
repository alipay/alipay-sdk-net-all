using System;
using System.Xml.Serialization;

namespace Aop.Api.Response
{
    /// <summary>
    /// AlipayOpenSpSkillPreviewGenerateResponse.
    /// </summary>
    public class AlipayOpenSpSkillPreviewGenerateResponse : AopResponse
    {
        /// <summary>
        /// SKILL能力编码
        /// </summary>
        [XmlElement("ability_code")]
        public string AbilityCode { get; set; }

        /// <summary>
        /// SKILL版本号
        /// </summary>
        [XmlElement("ability_version")]
        public string AbilityVersion { get; set; }

        /// <summary>
        /// 剩余有效秒数
        /// </summary>
        [XmlElement("expire_seconds")]
        public string ExpireSeconds { get; set; }

        /// <summary>
        /// 到期时间戳
        /// </summary>
        [XmlElement("expire_time")]
        public string ExpireTime { get; set; }

        /// <summary>
        /// 预览链接
        /// </summary>
        [XmlElement("preview_url")]
        public string PreviewUrl { get; set; }

        /// <summary>
        /// 二维码图片URL
        /// </summary>
        [XmlElement("qr_code_url")]
        public string QrCodeUrl { get; set; }
    }
}
