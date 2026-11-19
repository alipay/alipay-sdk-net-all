using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// AlipayAipayNowpayProductModifyModel Data Structure.
    /// </summary>
    [Serializable]
    public class AlipayAipayNowpayProductModifyModel : AopObject
    {
        /// <summary>
        /// 外部平台商品所有者标识
        /// </summary>
        [XmlElement("external_owner_id")]
        public string ExternalOwnerId { get; set; }

        /// <summary>
        /// 外部平台商品/应用标识
        /// </summary>
        [XmlElement("out_product_id")]
        public string OutProductId { get; set; }

        /// <summary>
        /// 新简短描述
        /// </summary>
        [XmlElement("product_description")]
        public string ProductDescription { get; set; }

        /// <summary>
        /// 新图标地址
        /// </summary>
        [XmlElement("product_icon_url")]
        public string ProductIconUrl { get; set; }

        /// <summary>
        /// 新商品名称
        /// </summary>
        [XmlElement("product_name")]
        public string ProductName { get; set; }

        /// <summary>
        /// 新商品详情地址
        /// </summary>
        [XmlElement("product_url")]
        public string ProductUrl { get; set; }
    }
}
