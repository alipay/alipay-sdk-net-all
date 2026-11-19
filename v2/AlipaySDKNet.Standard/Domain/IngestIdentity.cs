using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// IngestIdentity Data Structure.
    /// </summary>
    [Serializable]
    public class IngestIdentity : AopObject
    {
        /// <summary>
        /// 系统名称code
        /// </summary>
        [XmlElement("app_code")]
        public string AppCode { get; set; }

        /// <summary>
        /// 分类编码
        /// </summary>
        [XmlElement("category")]
        public string Category { get; set; }

        /// <summary>
        /// 完整分类编码
        /// </summary>
        [XmlElement("full_business_code")]
        public string FullBusinessCode { get; set; }

        /// <summary>
        /// 租户ID
        /// </summary>
        [XmlElement("tenant_id")]
        public string TenantId { get; set; }
    }
}
