using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// GrandsecurityBizrisksCacertapplyVerifyresultQueryModel Data Structure.
    /// </summary>
    [Serializable]
    public class GrandsecurityBizrisksCacertapplyVerifyresultQueryModel : AopObject
    {
        /// <summary>
        /// 拓展参数
        /// </summary>
        [XmlElement("ext_params")]
        public string ExtParams { get; set; }

        /// <summary>
        /// 用户号
        /// </summary>
        [XmlElement("user_no")]
        public string UserNo { get; set; }

        /// <summary>
        /// 初始化接口返回的核身唯一 ID
        /// </summary>
        [XmlElement("verify_id")]
        public string VerifyId { get; set; }
    }
}
