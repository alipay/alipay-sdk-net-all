using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// AlipayDigitalmgmtAdassetsAssetsCreateModel Data Structure.
    /// </summary>
    [Serializable]
    public class AlipayDigitalmgmtAdassetsAssetsCreateModel : AopObject
    {
        /// <summary>
        /// 系统名称
        /// </summary>
        [XmlElement("app_code")]
        public string AppCode { get; set; }

        /// <summary>
        /// 待推送资产List<AssetPushItem>
        /// </summary>
        [XmlElement("assets")]
        public AssetPushItem Assets { get; set; }

        /// <summary>
        /// 资产分类编码
        /// </summary>
        [XmlElement("category")]
        public string Category { get; set; }

        /// <summary>
        /// 租户ID
        /// </summary>
        [XmlElement("tenant_id")]
        public string TenantId { get; set; }
    }
}
