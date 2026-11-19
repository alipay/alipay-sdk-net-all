using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// MiniAppInfo Data Structure.
    /// </summary>
    [Serializable]
    public class MiniAppInfo : AopObject
    {
        /// <summary>
        /// appId
        /// </summary>
        [XmlElement("mini_app_id")]
        public string MiniAppId { get; set; }
    }
}
