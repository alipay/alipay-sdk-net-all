using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// AnttechNftBlessGoodwillQueryModel Data Structure.
    /// </summary>
    [Serializable]
    public class AnttechNftBlessGoodwillQueryModel : AopObject
    {
        /// <summary>
        /// 通过 OAuth 授权流程获取，用于解析用户 信息
        /// </summary>
        [XmlElement("access_token")]
        public string AccessToken { get; set; }
    }
}
