using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// RedirectUrls Data Structure.
    /// </summary>
    [Serializable]
    public class RedirectUrls : AopObject
    {
        /// <summary>
        /// 重定向的链接
        /// </summary>
        [XmlElement("redirect_url")]
        public string RedirectUrl { get; set; }

        /// <summary>
        /// 重定向链接的对应的枚举类型，● TEACHER ● STUDENT
        /// </summary>
        [XmlElement("verify_type")]
        public string VerifyType { get; set; }
    }
}
