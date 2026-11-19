using System;
using System.Xml.Serialization;

namespace Aop.Api.Response
{
    /// <summary>
    /// GrandsecurityBizrisksCacertapplyVerifyInitializeResponse.
    /// </summary>
    public class GrandsecurityBizrisksCacertapplyVerifyInitializeResponse : AopResponse
    {
        /// <summary>
        /// 失败码
        /// </summary>
        [XmlElement("error_code")]
        public string ErrorCode { get; set; }

        /// <summary>
        /// 失败信息
        /// </summary>
        [XmlElement("error_msg")]
        public string ErrorMsg { get; set; }

        /// <summary>
        /// 扩展返回参数，无数据时返回 {}
        /// </summary>
        [XmlElement("ext_params")]
        public string ExtParams { get; set; }

        /// <summary>
        /// 成功是true，失败是false
        /// </summary>
        [XmlElement("init_success")]
        public bool InitSuccess { get; set; }

        /// <summary>
        /// 核身唯一 ID；初始化成功时必返，失败时为 null
        /// </summary>
        [XmlElement("verify_id")]
        public string VerifyId { get; set; }
    }
}
