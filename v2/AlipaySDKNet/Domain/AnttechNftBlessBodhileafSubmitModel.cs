using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// AnttechNftBlessBodhileafSubmitModel Data Structure.
    /// </summary>
    [Serializable]
    public class AnttechNftBlessBodhileafSubmitModel : AopObject
    {
        /// <summary>
        /// 通过 OAuth 授权流程获取，用于解析用户 openUserId
        /// </summary>
        [XmlElement("access_token")]
        public string AccessToken { get; set; }

        /// <summary>
        /// 租户内唯一
        /// </summary>
        [XmlElement("biz_no")]
        public string BizNo { get; set; }

        /// <summary>
        /// 运营后台已配置且已上线
        /// </summary>
        [XmlElement("event_code")]
        public string EventCode { get; set; }
    }
}
