using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// AnttechNftBlessGoodwillSubmitModel Data Structure.
    /// </summary>
    [Serializable]
    public class AnttechNftBlessGoodwillSubmitModel : AopObject
    {
        /// <summary>
        /// 用户授权令牌
        /// </summary>
        [XmlElement("access_token")]
        public string AccessToken { get; set; }

        /// <summary>
        /// 三方唯一流水号（幂等号）
        /// </summary>
        [XmlElement("biz_no")]
        public string BizNo { get; set; }

        /// <summary>
        /// 交易事件code
        /// </summary>
        [XmlElement("event_code")]
        public string EventCode { get; set; }
    }
}
